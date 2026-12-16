using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
#if NET8_0_OR_GREATER
using System.Text.Json;
#else
using System.Web.Script.Serialization;
#endif

namespace UrduYoshlarServer
{
    public static class JsonHelper
    {
#if !NET8_0_OR_GREATER
        public static JavaScriptSerializer CreateSerializer()
        {
            var ser = new JavaScriptSerializer();
            ser.MaxJsonLength = 50 * 1024 * 1024;
            return ser;
        }
#endif

        public static string Serialize(object obj)
        {
#if NET8_0_OR_GREATER
            return JsonSerializer.Serialize(obj);
#else
            return CreateSerializer().Serialize(obj);
#endif
        }

        public static Dictionary<string, object> DeserializeDict(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, object>();
#if NET8_0_OR_GREATER
            using (var doc = JsonDocument.Parse(json))
                return ConvertJson(doc.RootElement) as Dictionary<string, object> ?? new Dictionary<string, object>();
#else
            var obj = CreateSerializer().DeserializeObject(json) as Dictionary<string, object>;
            return obj ?? new Dictionary<string, object>();
#endif
        }

        public static List<Dictionary<string, object>> DeserializeList(string json)
        {
            var result = new List<Dictionary<string, object>>();
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("Empty JSON collection");
#if NET8_0_OR_GREATER
            object[] arr;
            using (var doc = JsonDocument.Parse(json)) arr = ConvertJson(doc.RootElement) as object[];
#else
            var arr = CreateSerializer().DeserializeObject(json) as object[];
#endif
            if (arr == null) throw new InvalidDataException("Expected JSON array");
            foreach (var item in arr)
            {
                var d = item as Dictionary<string, object>;
                if (d == null) throw new InvalidDataException("Expected JSON object");
                result.Add(d);
            }
            return result;
        }

#if NET8_0_OR_GREATER
        private static object ConvertJson(JsonElement value)
        {
            switch (value.ValueKind)
            {
                case JsonValueKind.Object:
                    var dict = new Dictionary<string, object>();
                    foreach (var property in value.EnumerateObject()) dict[property.Name] = ConvertJson(property.Value);
                    return dict;
                case JsonValueKind.Array:
                    return value.EnumerateArray().Select(ConvertJson).ToArray();
                case JsonValueKind.String: return value.GetString();
                case JsonValueKind.Number:
                    int i;
                    if (value.TryGetInt32(out i)) return i;
                    long l;
                    if (value.TryGetInt64(out l)) return l;
                    decimal d;
                    if (value.TryGetDecimal(out d)) return d;
                    return value.GetDouble();
                case JsonValueKind.True: return true;
                case JsonValueKind.False: return false;
                default: return null;
            }
        }
#endif

        public static string Str(Dictionary<string, object> d, string key, string fallback = "")
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return fallback;
            return Convert.ToString(d[key]);
        }

        public static int Int(Dictionary<string, object> d, string key, int fallback = 0)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return fallback;
            int val;
            if (int.TryParse(Convert.ToString(d[key]), out val)) return val;
            return fallback;
        }

        public static bool Bool(Dictionary<string, object> d, string key, bool fallback = false)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return fallback;
            if (d[key] is bool) return (bool)d[key];
            bool val;
            if (bool.TryParse(Convert.ToString(d[key]), out val)) return val;
            return fallback;
        }

        public static List<string> StrList(Dictionary<string, object> d, string key)
        {
            var list = new List<string>();
            if (d == null || !d.ContainsKey(key) || d[key] == null) return list;
            var arr = d[key] as IEnumerable;
            if (arr != null && !(d[key] is string))
            {
                foreach (var item in arr)
                {
                    if (item != null)
                    {
                        var s = Convert.ToString(item).Trim();
                        if (!string.IsNullOrEmpty(s)) list.Add(s);
                    }
                }
            }
            else
            {
                var raw = Convert.ToString(d[key]);
                foreach (var part in raw.Split(','))
                {
                    var s = part.Trim();
                    if (!string.IsNullOrEmpty(s)) list.Add(s);
                }
            }
            return list;
        }
    }

    public static class SecurityHelper
    {
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored) || !stored.Contains(":")) return false;
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                byte[] actual = pbkdf2.GetBytes(32);
                if (actual.Length != expected.Length) return false;
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
        }

        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            string s = input.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Convert.FromBase64String(s);
        }

        public static string CreateToken(string userId, string role, string email, string secret, int expireDays = 7)
        {
            var header = JsonHelper.Serialize(new Dictionary<string, object>
            {
                { "alg", "HS256" },
                { "typ", "JWT" }
            });
            long exp = DateTimeOffset.UtcNow.AddDays(expireDays).ToUnixTimeSeconds();
            var payload = JsonHelper.Serialize(new Dictionary<string, object>
            {
                { "sub", userId },
                { "role", role },
                { "email", email },
                { "exp", exp }
            });
            string hEnc = Base64UrlEncode(Encoding.UTF8.GetBytes(header));
            string pEnc = Base64UrlEncode(Encoding.UTF8.GetBytes(payload));
            string signingInput = hEnc + "." + pEnc;
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
            {
                string sig = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)));
                return signingInput + "." + sig;
            }
        }

        public static Dictionary<string, object> VerifyToken(string token, string secret)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            var parts = token.Split('.');
            if (parts.Length != 3) return null;
            string signingInput = parts[0] + "." + parts[1];
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
            {
                string expectedSig = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)));
                if (expectedSig != parts[2]) return null;
            }
            try
            {
                string payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
                var payload = JsonHelper.DeserializeDict(payloadJson);
                long exp = 0;
                if (payload.ContainsKey("exp")) long.TryParse(Convert.ToString(payload["exp"]), out exp);
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (exp < now) return null;
                return payload;
            }
            catch
            {
                return null;
            }
        }
    }

    public sealed class Database : IDisposable
    {
        private readonly FileStream _lease;
        public void Dispose() { _lease.Dispose(); _lock.Dispose(); }
        private readonly string _dataDir;
        private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();
        private Dictionary<string, string> _beforeWrite;
        private bool _committed;
        private volatile bool _faulted;
        public bool RequiresRecovery { get { return _faulted; } }
        private string JournalPath { get { return Path.Combine(_dataDir, ".transaction.json"); } }

        public List<Dictionary<string, object>> Users { get; private set; }
        public List<Dictionary<string, object>> Events { get; private set; }
        public List<Dictionary<string, object>> Applications { get; private set; }
        public List<Dictionary<string, object>> News { get; private set; }
        public List<Dictionary<string, object>> Resources { get; private set; }
        public List<Dictionary<string, object>> Messages { get; private set; }
        public List<Dictionary<string, object>> Certificates { get; private set; }
        public List<Dictionary<string, object>> Logs { get; private set; }
        public List<Dictionary<string, object>> MarketItems { get; private set; }
        public List<Dictionary<string, object>> Orders { get; private set; }
        public Dictionary<string, object> Settings { get; private set; }

        public Database(string dataDir, bool production = false, Dictionary<string, object> initialAdmin = null)
        {
            _dataDir = dataDir;
            Directory.CreateDirectory(_dataDir);
            _lease = new FileStream(Path.Combine(_dataDir, ".lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            try
            {
                if (initialAdmin != null)
                {
                    if (!production || Directory.EnumerateFileSystemEntries(_dataDir).Any(path => Path.GetFileName(path) != ".lock"))
                        throw new InvalidOperationException("Initialization requires an empty data directory");
                    Users = new List<Dictionary<string, object>> { initialAdmin };
                    Events = new List<Dictionary<string, object>>();
                    Applications = new List<Dictionary<string, object>>();
                    News = new List<Dictionary<string, object>>();
                    Resources = new List<Dictionary<string, object>>();
                    Messages = new List<Dictionary<string, object>>();
                    Certificates = new List<Dictionary<string, object>>();
                    Logs = new List<Dictionary<string, object>>();
                    MarketItems = new List<Dictionary<string, object>>();
                    Orders = new List<Dictionary<string, object>>();
                    Settings = SeedData.CreateSettings();
                    Persist(SnapshotCollections());
                    return;
                }
                RecoverTransaction();
                if (production)
                    foreach (string name in Collections().Keys)
                        if (!File.Exists(FilePath(name)))
                            throw new InvalidDataException("Missing production collection: " + name);
                LoadOrSeed();
            }
            catch { _lease.Dispose(); throw; }
        }

        public void EnterRead()
        {
            _lock.EnterReadLock();
            if (_faulted) { _lock.ExitReadLock(); throw new IOException("Database requires recovery"); }
        }
        public void ExitRead() { _lock.ExitReadLock(); }
        public void EnterWrite()
        {
            _lock.EnterWriteLock();
            if (_faulted) { _lock.ExitWriteLock(); throw new IOException("Ma'lumotlar bazasini tiklash uchun serverni qayta ishga tushiring."); }
            try { _beforeWrite = SnapshotCollections(); }
            catch { _lock.ExitWriteLock(); throw; }
            _committed = false;
        }
        public void ExitWrite()
        {
            try
            {
                if (!_committed && _beforeWrite != null) RestoreCollections(_beforeWrite);
                _beforeWrite = null;
            }
            finally { _lock.ExitWriteLock(); }
        }
        public bool IsWriteLockHeld { get { return _lock.IsWriteLockHeld; } }

        private string FilePath(string name) { return Path.Combine(_dataDir, name + ".json"); }

        private void WriteTextAtomic(string target, string json)
        {
            string tmp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(target)) File.Replace(tmp, target, null);
                else File.Move(tmp, target);
            }
            finally { File.Delete(tmp); }
        }

#if NET8_0_OR_GREATER
        [System.Runtime.InteropServices.DllImport("libc", SetLastError = true)]
        private static extern int open(string path, int flags);
        [System.Runtime.InteropServices.DllImport("libc", SetLastError = true)]
        private static extern int fsync(int fd);
        [System.Runtime.InteropServices.DllImport("libc")]
        private static extern int close(int fd);
#endif
        private void SyncDirectory()
        {
#if NET8_0_OR_GREATER
            if (!OperatingSystem.IsLinux()) return;
            int fd = open(_dataDir, 0);
            if (fd < 0) throw new IOException("Cannot open database directory");
            try { if (fsync(fd) != 0) throw new IOException("Cannot sync database directory"); }
            finally { close(fd); }
#endif
        }

        private Dictionary<string, object> Collections()
        {
            return new Dictionary<string, object> {
                { "users", Users }, { "events", Events }, { "applications", Applications },
                { "news", News }, { "resources", Resources }, { "messages", Messages },
                { "certificates", Certificates }, { "logs", Logs }, { "market", MarketItems },
                { "orders", Orders }, { "settings", Settings }
            };
        }

        private Dictionary<string, string> SnapshotCollections()
        {
            return Collections().ToDictionary(x => x.Key, x => JsonHelper.Serialize(x.Value));
        }

        private void RestoreCollections(Dictionary<string, string> snapshot)
        {
            Users = JsonHelper.DeserializeList(snapshot["users"]); Events = JsonHelper.DeserializeList(snapshot["events"]);
            Applications = JsonHelper.DeserializeList(snapshot["applications"]); News = JsonHelper.DeserializeList(snapshot["news"]);
            Resources = JsonHelper.DeserializeList(snapshot["resources"]); Messages = JsonHelper.DeserializeList(snapshot["messages"]);
            Certificates = JsonHelper.DeserializeList(snapshot["certificates"]); Logs = JsonHelper.DeserializeList(snapshot["logs"]);
            MarketItems = JsonHelper.DeserializeList(snapshot["market"]); Orders = JsonHelper.DeserializeList(snapshot["orders"]);
            Settings = JsonHelper.DeserializeDict(snapshot["settings"]);
        }

        private void ApplyJournal(Dictionary<string, object> entries)
        {
            var allowed = Collections();
            foreach (var entry in entries)
            {
                if (!allowed.ContainsKey(entry.Key) || !(entry.Value is string)) throw new InvalidDataException("Noto'g'ri tranzaksiya jurnali.");
                // Validate the payload before writing any target file.
                if (entry.Key == "settings")
                {
                    if (JsonHelper.DeserializeDict((string)entry.Value).Count == 0)
                        throw new InvalidDataException("Invalid settings");
                }
                else JsonHelper.DeserializeList((string)entry.Value);
            }
            SyncDirectory();
            foreach (var entry in entries) WriteTextAtomic(FilePath(entry.Key), (string)entry.Value);
            SyncDirectory();
            File.Delete(JournalPath);
            SyncDirectory();
        }

        private void RecoverTransaction()
        {
            if (!File.Exists(JournalPath)) return;
            var journal = JsonHelper.DeserializeDict(File.ReadAllText(JournalPath, Encoding.UTF8));
            if (journal.Count == 0) throw new InvalidDataException("Bo'sh tranzaksiya jurnali; zaxiradan tiklash kerak.");
            ApplyJournal(journal);
        }

        // The lock spans a single operation. Persist its complete diff before acknowledging success.
        public void CommitPending()
        {
            if (!_lock.IsWriteLockHeld || _committed) throw new InvalidOperationException("No pending write");
            var changes = SnapshotCollections().Where(pair => pair.Value != _beforeWrite[pair.Key])
                .ToDictionary(pair => pair.Key, pair => pair.Value);
            Persist(changes);
            _committed = true;
        }

        private void Persist(Dictionary<string, string> changes)
        {
            if (changes.Count == 0) return;
            try
            {
                if (File.Exists(JournalPath)) throw new IOException("Oldingi tranzaksiyani tiklash kerak.");
                WriteTextAtomic(JournalPath, JsonHelper.Serialize(changes));
                ApplyJournal(changes.ToDictionary(pair => pair.Key, pair => (object)pair.Value));
            }
            catch { _faulted = true; throw; }
        }

        public void AddLog(string actorName, string actorEmail, string action, string detail)
        {
            Logs.Insert(0, new Dictionary<string, object>
            {
                { "id", "log_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                { "actorName", actorName },
                { "actorEmail", actorEmail },
                { "action", action },
                { "detail", detail },
                { "createdAt", DateTime.UtcNow.ToString("o") }
            });
            if (Logs.Count > 200) Logs.RemoveRange(200, Logs.Count - 200);
        }

        private void LoadOrSeed()
        {
            bool needsSeed = !File.Exists(FilePath("users")) || !File.Exists(FilePath("settings"));
            if (needsSeed)
            {
                // A partial database is never an invitation to overwrite existing data.
                if (Directory.EnumerateFileSystemEntries(_dataDir).Any(path => Path.GetFileName(path) != ".lock"))
                    throw new InvalidOperationException("Ma'lumotlar bazasi to'liq emas: users.json yoki settings.json topilmadi. Mavjud fayllar saqlab qolindi; zaxiradan tiklang.");
                Users = SeedData.CreateUsers();
                Events = SeedData.CreateEvents();
                Applications = SeedData.CreateApplications();
                News = SeedData.CreateNews();
                Resources = SeedData.CreateResources();
                Messages = SeedData.CreateMessages();
                Certificates = SeedData.CreateCertificates();
                Logs = SeedData.CreateLogs();
                MarketItems = SeedData.CreateMarketItems();
                Orders = new List<Dictionary<string, object>>();
                Settings = SeedData.CreateSettings();
                Persist(SnapshotCollections());
            }
            else
            {
                Settings = JsonHelper.DeserializeDict(File.ReadAllText(FilePath("settings"), Encoding.UTF8));
                if (Settings.Count == 0) throw new InvalidDataException("Invalid settings.json");
                Users = JsonHelper.DeserializeList(File.ReadAllText(FilePath("users"), Encoding.UTF8));
                Events = File.Exists(FilePath("events")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("events"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Applications = File.Exists(FilePath("applications")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("applications"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                News = File.Exists(FilePath("news")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("news"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Resources = File.Exists(FilePath("resources")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("resources"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Messages = File.Exists(FilePath("messages")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("messages"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Certificates = File.Exists(FilePath("certificates")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("certificates"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Logs = File.Exists(FilePath("logs")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("logs"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                var additions = new Dictionary<string, string>();
                if (File.Exists(FilePath("market")))
                {
                    MarketItems = JsonHelper.DeserializeList(File.ReadAllText(FilePath("market"), Encoding.UTF8));
                }
                else
                {
                    MarketItems = SeedData.CreateMarketItems();
                    additions["market"] = JsonHelper.Serialize(MarketItems);
                }
                if (File.Exists(FilePath("orders")))
                {
                    Orders = JsonHelper.DeserializeList(File.ReadAllText(FilePath("orders"), Encoding.UTF8));
                }
                else
                {
                    Orders = new List<Dictionary<string, object>>();
                    additions["orders"] = JsonHelper.Serialize(Orders);
                }
                Persist(additions);
            }
        }
    }
}
