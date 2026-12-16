using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace UrduYoshlarServer
{
    public static class JsonHelper
    {
        public static JavaScriptSerializer CreateSerializer()
        {
            var ser = new JavaScriptSerializer();
            ser.MaxJsonLength = 50 * 1024 * 1024;
            return ser;
        }

        public static string Serialize(object obj)
        {
            return CreateSerializer().Serialize(obj);
        }

        public static Dictionary<string, object> DeserializeDict(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, object>();
            var obj = CreateSerializer().DeserializeObject(json) as Dictionary<string, object>;
            return obj ?? new Dictionary<string, object>();
        }

        public static List<Dictionary<string, object>> DeserializeList(string json)
        {
            var result = new List<Dictionary<string, object>>();
            if (string.IsNullOrWhiteSpace(json)) return result;
            var arr = CreateSerializer().DeserializeObject(json) as object[];
            if (arr == null) return result;
            foreach (var item in arr)
            {
                var d = item as Dictionary<string, object>;
                if (d != null) result.Add(d);
            }
            return result;
        }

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

    public class Database
    {
        private readonly string _dataDir;
        private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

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

        public Database(string dataDir)
        {
            _dataDir = dataDir;
            Directory.CreateDirectory(_dataDir);
            LoadOrSeed();
        }

        public void EnterRead() { _lock.EnterReadLock(); }
        public void ExitRead() { _lock.ExitReadLock(); }
        public void EnterWrite() { _lock.EnterWriteLock(); }
        public void ExitWrite() { _lock.ExitWriteLock(); }

        private string FilePath(string name) { return Path.Combine(_dataDir, name + ".json"); }

        private void WriteJsonAtomic(string name, object data)
        {
            string target = FilePath(name);
            string tmp = target + ".tmp";
            File.WriteAllText(tmp, JsonHelper.Serialize(data), Encoding.UTF8);
            if (File.Exists(target)) File.Delete(target);
            File.Move(tmp, target);
        }

        public void SaveCollection(string name)
        {
            switch (name)
            {
                case "users": WriteJsonAtomic("users", Users); break;
                case "events": WriteJsonAtomic("events", Events); break;
                case "applications": WriteJsonAtomic("applications", Applications); break;
                case "news": WriteJsonAtomic("news", News); break;
                case "resources": WriteJsonAtomic("resources", Resources); break;
                case "messages": WriteJsonAtomic("messages", Messages); break;
                case "certificates": WriteJsonAtomic("certificates", Certificates); break;
                case "logs": WriteJsonAtomic("logs", Logs); break;
                case "market": WriteJsonAtomic("market", MarketItems); break;
                case "orders": WriteJsonAtomic("orders", Orders); break;
                case "settings": WriteJsonAtomic("settings", Settings); break;
            }
        }

        public void SaveAll()
        {
            SaveCollection("users");
            SaveCollection("events");
            SaveCollection("applications");
            SaveCollection("news");
            SaveCollection("resources");
            SaveCollection("messages");
            SaveCollection("certificates");
            SaveCollection("logs");
            SaveCollection("market");
            SaveCollection("orders");
            SaveCollection("settings");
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
            SaveCollection("logs");
        }

        private void LoadOrSeed()
        {
            bool needsSeed = !File.Exists(FilePath("users")) || !File.Exists(FilePath("settings"));
            if (needsSeed)
            {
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
                SaveAll();
            }
            else
            {
                Users = JsonHelper.DeserializeList(File.ReadAllText(FilePath("users"), Encoding.UTF8));
                Events = File.Exists(FilePath("events")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("events"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Applications = File.Exists(FilePath("applications")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("applications"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                News = File.Exists(FilePath("news")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("news"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Resources = File.Exists(FilePath("resources")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("resources"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Messages = File.Exists(FilePath("messages")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("messages"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Certificates = File.Exists(FilePath("certificates")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("certificates"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                Logs = File.Exists(FilePath("logs")) ? JsonHelper.DeserializeList(File.ReadAllText(FilePath("logs"), Encoding.UTF8)) : new List<Dictionary<string, object>>();
                if (File.Exists(FilePath("market")))
                {
                    MarketItems = JsonHelper.DeserializeList(File.ReadAllText(FilePath("market"), Encoding.UTF8));
                }
                else
                {
                    MarketItems = SeedData.CreateMarketItems();
                    SaveCollection("market");
                }
                if (File.Exists(FilePath("orders")))
                {
                    Orders = JsonHelper.DeserializeList(File.ReadAllText(FilePath("orders"), Encoding.UTF8));
                }
                else
                {
                    Orders = new List<Dictionary<string, object>>();
                    SaveCollection("orders");
                }
                Settings = JsonHelper.DeserializeDict(File.ReadAllText(FilePath("settings"), Encoding.UTF8));
            }
        }
    }
}
