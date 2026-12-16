using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace UrduYoshlarServer
{
    class HttpRequestData
    {
        public string Method;
        public string Path;
        public Dictionary<string, string> Query = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public string Body;
    }

    public class FaceJob
    {
        public byte[] Bytes;
        public ManualResetEventSlim Done = new ManualResetEventSlim(false);
        public int Count = -1;
        public string Error = "";
    }

    public class Program
    {
        private static Database _db;
        private static string _verificationBase;
        private static string VerificationUrl(string code)
        {
            return _verificationBase + "?cert=" + Uri.EscapeDataString(code) + "#verify";
        }
        private static string _jwtSecret;
        private static bool _production;

        private static void OpenRuntime(string rootDir, bool prepare, bool initialize = false)
        {
            string mode = Environment.GetEnvironmentVariable("URDU_ENV") ??
                (Path.DirectorySeparatorChar == '/' ? "production" : "development");
            if (mode != "production" && mode != "development")
                throw new InvalidOperationException("URDU_ENV must be production or development");
            _production = mode == "production";
            string runtime = Environment.GetEnvironmentVariable("URDU_RUNTIME_DIR");
            if (_production)
            {
                string key = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "";
                byte[] bytes;
                try { bytes = Convert.FromBase64String(key); }
                catch (FormatException) { bytes = new byte[0]; }
                if (bytes.Length != 32 || bytes.Distinct().Count() < 16 || Convert.ToBase64String(bytes) != key)
                    throw new InvalidOperationException("JWT_SECRET must be a fresh random 32-byte Base64 key");
                _jwtSecret = key;
                if (String.IsNullOrWhiteSpace(runtime) || !Path.IsPathRooted(runtime) ||
                    Path.GetFullPath(runtime).TrimEnd(Path.DirectorySeparatorChar).Equals(Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase) ||
                    Path.GetFullPath(runtime).StartsWith(Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                    !Directory.Exists(Path.Combine(runtime, "uploads")) || !Directory.Exists(Path.Combine(runtime, "data")))
                    throw new InvalidOperationException("URDU_RUNTIME_DIR must contain data and uploads outside the project");
            }
            else
            {
                if (prepare || initialize || !String.IsNullOrEmpty(runtime) || !String.IsNullOrEmpty(Environment.GetEnvironmentVariable("JWT_SECRET")))
                    throw new InvalidOperationException("Production configuration requires URDU_ENV=production");
                runtime = Path.Combine(rootDir, "server");
                byte[] key = new byte[32];
                using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create()) rng.GetBytes(key);
                _jwtSecret = Convert.ToBase64String(key);
            }
            _uploadsDir = Path.Combine(runtime, "uploads");
            Directory.CreateDirectory(_uploadsDir);
            Dictionary<string, object> initialAdmin = null;
            if (initialize)
            {
                string name = (Environment.GetEnvironmentVariable("URDU_ADMIN_NAME") ?? "").Trim();
                string email = (Environment.GetEnvironmentVariable("URDU_ADMIN_EMAIL") ?? "").Trim().ToLowerInvariant();
                string password = Environment.GetEnvironmentVariable("URDU_ADMIN_PASSWORD") ?? "";
                if (name.Length == 0 || name.Length > 200 || email.Length > 254 || email.IndexOf('@') <= 0 || email.EndsWith("@") || email.Any(char.IsWhiteSpace))
                    throw new InvalidOperationException("Set URDU_ADMIN_NAME and a valid URDU_ADMIN_EMAIL");
                if (password.Trim().Length < 16 || password == _jwtSecret || password == SeedData.DemoAdminPassword || password == SeedData.DemoStudentPassword)
                    throw new InvalidOperationException("Set an independent URDU_ADMIN_PASSWORD (16+ characters)");
                initialAdmin = new Dictionary<string, object> {
                    { "id", "usr_" + Guid.NewGuid().ToString("N") }, { "fullName", name }, { "email", email },
                    { "passwordHash", SecurityHelper.HashPassword(password) }, { "role", "superadmin" },
                    { "status", "active" }, { "studentId", "" }, { "faculty", "" }, { "course", "" },
                    { "phone", "" }, { "telegram", "" }, { "hours", 0 }, { "coins", 0 }, { "eventsCount", 0 },
                    { "bio", "" }, { "skills", new List<string>() }, { "avatarUrl", "" }, { "createdAt", DateTime.UtcNow.ToString("o") }
                };
            }
            _db = new Database(Path.Combine(runtime, "data"), _production, initialAdmin);
            if (!_production) return;
            if (_jwtSecret == JsonHelper.Str(_db.Settings, "jwtSecret"))
                throw new InvalidOperationException("Rotate the legacy JWT_SECRET");
            if (prepare) PrepareProduction();
            else if (_db.Settings.ContainsKey("jwtSecret") || _db.Users.Any(UsesDemoPassword))
                throw new InvalidOperationException("Run --prepare-production on a backup copy first");
        }

        private static bool UsesDemoPassword(Dictionary<string, object> user)
        {
            string hash = JsonHelper.Str(user, "passwordHash");
            return SecurityHelper.VerifyPassword(SeedData.DemoAdminPassword, hash) ||
                SecurityHelper.VerifyPassword(SeedData.DemoStudentPassword, hash);
        }

        private static void PrepareProduction()
        {
            _db.EnterWrite();
            try
            {
                _db.Settings.Remove("jwtSecret");
                if (_db.Settings.Count == 0) throw new InvalidDataException("Empty settings after migration");
                foreach (var user in _db.Users.Where(UsesDemoPassword))
                {
                    if (JsonHelper.Str(user, "id") == "usr_admin_1" && IsAdmin(user))
                    {
                        string password = Environment.GetEnvironmentVariable("URDU_ADMIN_PASSWORD") ?? "";
                        if (password.Trim().Length < 16 || password == _jwtSecret)
                            throw new InvalidOperationException("Set an independent URDU_ADMIN_PASSWORD (16+ characters)");
                        user["passwordHash"] = SecurityHelper.HashPassword(password);
                    }
                    else
                    {
                        user["passwordHash"] = "";
                        user["status"] = "blocked";
                    }
                }
                if (!_db.Users.Any(u => IsAdmin(u) && JsonHelper.Str(u, "status") == "active" &&
                    !String.IsNullOrEmpty(JsonHelper.Str(u, "passwordHash"))))
                    throw new InvalidDataException("No active administrator");
                _db.CommitPending();
            }
            finally { _db.ExitWrite(); }
        }
        private static string _baseDir;
        private static string _clientDir;
        private static string _adminDir;
        private static string _uploadsDir;
        private static volatile bool _running = true;
        public static volatile bool UseFaceQueue = false;
        public static BlockingCollection<FaceJob> FaceQueue = new BlockingCollection<FaceJob>();

        public static int DetectFaces(byte[] imgBytes, out string errMsg)
        {
#if NET8_0_OR_GREATER
            return PortableFaceDetector.Detect(imgBytes, out errMsg);
#else
            errMsg = "";
            if (!UseFaceQueue)
            {
                errMsg = "Yuzni tekshirish xizmati mavjud emas.";
                return -1;
            }
            var job = new FaceJob { Bytes = imgBytes };
            FaceQueue.Add(job);
            if (!job.Done.Wait(15000))
            {
                errMsg = "Rasmni tekshirish vaqti tugadi.";
                return -1;
            }
            errMsg = job.Error;
            return job.Count;
#endif
        }

        private static byte[] DecodeImageBase64(string b64, out string ext, out string err)
        {
            ext = ".jpg";
            err = "";
            if (string.IsNullOrWhiteSpace(b64))
            {
                err = "Rasm yuklanishi majburiy.";
                return null;
            }
            string lowerHead = b64.Length > 40 ? b64.Substring(0, 40).ToLowerInvariant() : b64.ToLowerInvariant();
            if (lowerHead.Contains("image/png")) ext = ".png";
            else if (lowerHead.Contains("image/webp")) ext = ".webp";
            else ext = ".jpg";

            int comma = b64.IndexOf(',');
            string raw = comma >= 0 ? b64.Substring(comma + 1) : b64;
            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(raw);
            }
            catch
            {
                err = "Rasm formati noto'g'ri.";
                return null;
            }
            if (bytes.Length < 100 || bytes.Length > 5 * 1024 * 1024)
            {
                err = "Rasm hajmi 5 MB dan oshmasligi va bo'sh bo'lmasligi kerak.";
                return null;
            }
            if (bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff) ext = ".jpg";
            else if (bytes.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) ext = ".png";
            else if (Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF" && Encoding.ASCII.GetString(bytes, 8, 4) == "WEBP") ext = ".webp";
            else { err = "Rasm formati noto'g'ri."; return null; }
            try
            {
#if NET8_0_OR_GREATER
                using (var image = OpenCvSharp.Cv2.ImDecode(bytes, OpenCvSharp.ImreadModes.Color))
                    if (image.Empty()) throw new InvalidDataException();
#else
                using (var memory = new MemoryStream(bytes))
                using (var image = System.Drawing.Image.FromStream(memory, true, true)) { }
#endif
            }
            catch { err = "Rasm formati noto'g'ri."; return null; }
            return bytes;
        }

        public static void Start(string rootDir, int clientPort, int adminPort, bool blockUntilCancel)
        {
            Console.OutputEncoding = Encoding.UTF8;
            _running = true;
            string configuredBase = Environment.GetEnvironmentVariable("PUBLIC_CLIENT_URL") ?? "";
            Uri configuredUri;
            if (configuredBase.Length == 0) configuredBase = "http://localhost:" + clientPort + "/";
            if (!Uri.TryCreate(configuredBase, UriKind.Absolute, out configuredUri) || (configuredUri.Scheme != "https" && configuredUri.Scheme != "http") || configuredUri.Query.Length != 0 || configuredUri.Fragment.Length != 0) throw new InvalidOperationException("PUBLIC_CLIENT_URL must be an absolute HTTP(S) URL without query or fragment");
            _verificationBase = configuredUri.AbsoluteUri;
            _clientDir = Path.Combine(rootDir, "client");
            _adminDir = Path.Combine(rootDir, "admin");
            OpenRuntime(rootDir, false);

            var listeners = new List<Thread>();
            StartPortListeners(clientPort, "client", listeners);
            StartPortListeners(adminPort, "admin", listeners);

            Console.WriteLine("============================================================");
            Console.WriteLine("  UrDU Yoshlar Ittifoqi — Volontyorlar Platformasi Serveri");
            Console.WriteLine("============================================================");
            Console.WriteLine("  [Foydalanuvchi portali] -> http://localhost:" + clientPort);
            Console.WriteLine("  [Admin boshqaruv paneli] -> http://localhost:" + adminPort);
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("  To'xtatish uchun Ctrl+C bosing.");
            Console.WriteLine("============================================================");

            if (blockUntilCancel)
            {
                var exitEvent = new ManualResetEvent(false);
                Console.CancelKeyPress += (s, e) =>
                {
                    e.Cancel = true;
                    _running = false;
                    exitEvent.Set();
                };
                exitEvent.WaitOne();
            }
        }

        public static void Stop()
        {
            _running = false;
        }

        public static void Main(string[] args)
        {
            _baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string rootDir = File.Exists(Path.Combine(_baseDir, "client", "index.html"))
                ? _baseDir
                : Directory.GetParent(_baseDir.TrimEnd('\\', '/')).FullName;

            if (!Directory.Exists(Path.Combine(rootDir, "client")) && Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "client")))
            {
                rootDir = Directory.GetCurrentDirectory();
            }

            if (args.Length == 1 && args[0] == "--init-production")
            {
                OpenRuntime(rootDir, false, true);
                _db.Dispose();
                Console.WriteLine("Production database initialized.");
                return;
            }
            if (args.Length == 1 && args[0] == "--prepare-production")
            {
                OpenRuntime(rootDir, true);
                _db.Dispose();
                return;
            }
            int clientPort = 8080;
            int adminPort = 8081;
            if (args.Length >= 1) int.TryParse(args[0], out clientPort);
            if (args.Length >= 2) int.TryParse(args[1], out adminPort);

#if NET8_0_OR_GREATER
            PortableFaceDetector.Initialize(Path.Combine(rootDir, "server", "haarcascade_frontalface_default.xml"));
#endif
            Start(rootDir, clientPort, adminPort, true);
        }

        static void StartPortListeners(int port, string appMode, List<Thread> threads)
        {
            StartSingleListener(IPAddress.Loopback, port, appMode, threads);
            try
            {
                if (Socket.OSSupportsIPv6)
                {
                    StartSingleListener(IPAddress.IPv6Loopback, port, appMode, threads);
                }
            }
            catch
            {
                // IPv6 loopback optional
            }
        }

        private static readonly SemaphoreSlim RequestSlots = new SemaphoreSlim(64, 64);

        static void StartSingleListener(IPAddress addr, int port, string appMode, List<Thread> threads)
        {
            var listener = new TcpListener(addr, port);
            listener.Start();
            var t = new Thread(() =>
            {
                while (_running)
                {
                    try
                    {
                        var client = listener.AcceptTcpClient();
                        if (!RequestSlots.Wait(0)) { client.Close(); continue; }
                        try { ThreadPool.QueueUserWorkItem(_ => { try { HandleTcpClient(client, appMode); } finally { RequestSlots.Release(); } }); }
                        catch { RequestSlots.Release(); client.Close(); throw; }
                    }
                    catch
                    {
                        if (!_running) break;
                    }
                }
            });
            t.IsBackground = true;
            t.Start();
            threads.Add(t);
        }

        [ThreadStatic] private static string _corsOrigin;
        private static readonly object RateLock = new object();
        private static readonly Dictionary<string, Queue<DateTime>> Attempts = new Dictionary<string, Queue<DateTime>>();

        private static bool AllowAttempt(string address, string path)
        {
            int limit = path == "/api/auth/login" ? 20 : path == "/api/face-check" ? 30 : 20;
            string key = address + "|" + path;
            lock (RateLock)
            {
                DateTime now = DateTime.UtcNow;
                foreach (var entry in Attempts.ToList())
                {
                    while (entry.Value.Count > 0 && now - entry.Value.Peek() >= TimeSpan.FromMinutes(1)) entry.Value.Dequeue();
                    if (entry.Value.Count == 0) Attempts.Remove(entry.Key);
                }
                Queue<DateTime> queue;
                if (!Attempts.TryGetValue(key, out queue))
                {
                    if (Attempts.Count >= 10000) return false;
                    Attempts[key] = queue = new Queue<DateTime>();
                }
                while (queue.Count > 0 && now - queue.Peek() >= TimeSpan.FromMinutes(1)) queue.Dequeue();
                if (queue.Count >= limit) return false;
                queue.Enqueue(now);
                return true;
            }
        }

        static void HandleTcpClient(TcpClient client, string appMode)
        {
            using (client)
            {
                client.ReceiveTimeout = 15000;
                client.SendTimeout = 15000;
                try
                {
                    _corsOrigin = null;
                    var stream = client.GetStream();
                    var req = ReadHttpRequest(stream);
                    if (req == null) return;

                    string origin;
                    if (req.Headers.TryGetValue("Origin", out origin))
                    {
                        var configured = (Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS") ?? "").Split(',');
                        if (configured.Any(value => String.Equals(value.Trim().TrimEnd('/'), origin, StringComparison.OrdinalIgnoreCase))) _corsOrigin = origin;
                    }
                    if (req.Method == "POST" && (req.Path == "/api/auth/login" || req.Path == "/api/messages" || req.Path == "/api/face-check") &&
                        !AllowAttempt(((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString(), req.Path))
                    {
                        SendError(stream, 429, "Juda ko'p so'rov. Keyinroq urinib ko'ring.");
                        return;
                    }
                    if (req.Method == "OPTIONS")
                    {
                        SendResponse(stream, 204, "No Content", "text/plain; charset=utf-8", new byte[0]);
                        return;
                    }

                    if (req.Path.StartsWith("/api/"))
                    {
                        HandleApiRequest(stream, req);
                    }
                    else if (req.Path.StartsWith("/uploads/"))
                    {
                        ServeStaticFile(stream, _uploadsDir, req.Path.Substring("/uploads/".Length), false);
                    }
                    else
                    {
                        string staticRoot = appMode == "admin" ? _adminDir : _clientDir;
                        string rel = req.Path.TrimStart('/');
                        if (string.IsNullOrEmpty(rel)) rel = "index.html";
                        ServeStaticFile(stream, staticRoot, rel, true);
                    }
                }
                catch
                {
                    // Ignore client disconnect
                }
            }
        }

        static HttpRequestData ReadHttpRequest(NetworkStream stream)
        {
            var ms = new MemoryStream();
            byte[] buf = new byte[4096];
            int headerEnd = -1;
            var deadline = System.Diagnostics.Stopwatch.StartNew();

            while (headerEnd == -1)
            {
                SetRequestDeadline(stream, deadline);
                int read = stream.Read(buf, 0, buf.Length);
                if (read <= 0) return null;
                ms.Write(buf, 0, read);
                byte[] current = ms.ToArray();
                headerEnd = FindHeaderEnd(current);
                if (current.Length > 16384 && headerEnd == -1) return null;
            }

            if (headerEnd > 16384) return null;
            byte[] allBytes = ms.ToArray();
            string headerText = Encoding.UTF8.GetString(allBytes, 0, headerEnd);
            string[] lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length == 0) return null;

            string[] reqLine = lines[0].Split(' ');
            if (reqLine.Length < 2) return null;

            var req = new HttpRequestData();
            req.Method = reqLine[0].ToUpperInvariant();

            string rawUrl = reqLine[1];
            int qIdx = rawUrl.IndexOf('?');
            if (qIdx >= 0)
            {
                req.Path = Uri.UnescapeDataString(rawUrl.Substring(0, qIdx));
                string qs = rawUrl.Substring(qIdx + 1);
                foreach (var pair in qs.Split('&'))
                {
                    if (string.IsNullOrEmpty(pair)) continue;
                    int eq = pair.IndexOf('=');
                    if (eq >= 0)
                    {
                        string k = Uri.UnescapeDataString(pair.Substring(0, eq).Replace('+', ' '));
                        string v = Uri.UnescapeDataString(pair.Substring(eq + 1).Replace('+', ' '));
                        req.Query[k] = v;
                    }
                    else
                    {
                        req.Query[Uri.UnescapeDataString(pair)] = "";
                    }
                }
            }
            else
            {
                req.Path = Uri.UnescapeDataString(rawUrl);
            }

            for (int i = 1; i < lines.Length; i++)
            {
                int colon = lines[i].IndexOf(':');
                if (colon > 0)
                {
                    string name = lines[i].Substring(0, colon).Trim();
                    string val = lines[i].Substring(colon + 1).Trim();
                    if (req.Headers.ContainsKey(name)) return null;
                    req.Headers[name] = val;
                }
            }

            int contentLength = 0;
            if (req.Headers.ContainsKey("Content-Length"))
            {
                if (!int.TryParse(req.Headers["Content-Length"], out contentLength) || contentLength < 0 || contentLength > 8 * 1024 * 1024) return null;
            }

            if (req.Headers.ContainsKey("Transfer-Encoding")) return null;
            int bodyStart = headerEnd + 4;
            int alreadyHave = allBytes.Length - bodyStart;
            if (contentLength > 0)
            {
                byte[] bodyBytes = new byte[contentLength];
                int copied = Math.Min(alreadyHave, contentLength);
                if (copied > 0) Array.Copy(allBytes, bodyStart, bodyBytes, 0, copied);
                while (copied < contentLength)
                {
                    SetRequestDeadline(stream, deadline);
                    int r = stream.Read(bodyBytes, copied, contentLength - copied);
                    if (r <= 0) return null;
                    copied += r;
                }
                req.Body = Encoding.UTF8.GetString(bodyBytes, 0, copied);
            }
            else
            {
                req.Body = "";
            }

            return req;
        }

        static void SetRequestDeadline(NetworkStream stream, System.Diagnostics.Stopwatch deadline)
        {
            long remaining = 30000 - deadline.ElapsedMilliseconds;
            if (remaining <= 0) throw new IOException("Request deadline exceeded");
            stream.ReadTimeout = (int)Math.Min(15000, remaining);
        }

        static int FindHeaderEnd(byte[] data)
        {
            for (int i = 0; i <= data.Length - 4; i++)
            {
                if (data[i] == 13 && data[i + 1] == 10 && data[i + 2] == 13 && data[i + 3] == 10)
                    return i;
            }
            return -1;
        }

        static void SendResponse(NetworkStream stream, int code, string statusText, string contentType, byte[] body, Dictionary<string, string> extraHeaders = null)
        {
            if (code >= 200 && code < 300 && _db != null && _db.IsWriteLockHeld) _db.CommitPending();
            var sb = new StringBuilder();
            sb.AppendFormat("HTTP/1.1 {0} {1}\r\n", code, statusText);
            sb.AppendFormat("Content-Type: {0}\r\n", contentType);
            sb.AppendFormat("Content-Length: {0}\r\n", body.Length);
            if (_corsOrigin != null) sb.Append("Access-Control-Allow-Origin: " + _corsOrigin + "\r\nVary: Origin\r\n");
            sb.Append("Access-Control-Allow-Methods: GET, POST, PUT, PATCH, DELETE, OPTIONS\r\n");
            sb.Append("Access-Control-Allow-Headers: Content-Type, Authorization\r\n");
            sb.Append("Cache-Control: no-cache\r\n");
            sb.Append("Connection: close\r\n");
            if (extraHeaders != null)
            {
                foreach (var kv in extraHeaders)
                {
                    sb.AppendFormat("{0}: {1}\r\n", kv.Key, kv.Value);
                }
            }
            sb.Append("\r\n");
            byte[] headerBytes = Encoding.ASCII.GetBytes(sb.ToString());
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (body.Length > 0) stream.Write(body, 0, body.Length);
            stream.Flush();
        }

        static void SendJson(NetworkStream stream, int code, object data)
        {
            string json = JsonHelper.Serialize(data);
            SendResponse(stream, code, code >= 400 ? "Error" : "OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(json));
        }

        private static string CsvCell(object value)
        {
            string text = Convert.ToString(value) ?? "";
            string trimmed = text.TrimStart(' ', '\t', '\r', '\n');
            if (text.Length > 0 && (text[0] == '\t' || text[0] == '\r' || text[0] == '\n' ||
                (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0))) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        static void SendError(NetworkStream stream, int code, string message)
        {
            SendJson(stream, code, new Dictionary<string, object> { { "error", message } });
        }

        private static bool HasLinkedComponent(string root, string target)
        {
            string current = root;
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return true;
            foreach (string part in target.Substring(root.TrimEnd(Path.DirectorySeparatorChar).Length).TrimStart(Path.DirectorySeparatorChar).Split(Path.DirectorySeparatorChar))
            {
                current = Path.Combine(current, part);
                if ((File.Exists(current) || Directory.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return true;
            }
            return false;
        }

        static void ServeStaticFile(NetworkStream stream, string rootDir, string relPath, bool spaFallback)
        {
            string cleanRel = relPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string fullPath = Path.GetFullPath(Path.Combine(rootDir, cleanRel));
            string fullRoot = Path.GetFullPath(rootDir);
            var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            string rootPrefix = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(rootPrefix, comparison) || HasLinkedComponent(fullRoot, fullPath))
            {
                SendError(stream, 403, "Forbidden");
                return;
            }
            if (!File.Exists(fullPath))
            {
                if (spaFallback && !cleanRel.Contains("."))
                {
                    fullPath = Path.Combine(fullRoot, "index.html");
                    if (HasLinkedComponent(fullRoot, fullPath)) { SendError(stream, 403, "Forbidden"); return; }
                }
                if (!File.Exists(fullPath))
                {
                    SendResponse(stream, 404, "Not Found", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Topilmadi"));
                    return;
                }
            }

            byte[] content = File.ReadAllBytes(fullPath);
            string ext = Path.GetExtension(fullPath).ToLowerInvariant();
            string mime = "application/octet-stream";
            switch (ext)
            {
                case ".html": mime = "text/html; charset=utf-8"; break;
                case ".css": mime = "text/css; charset=utf-8"; break;
                case ".js": mime = "application/javascript; charset=utf-8"; break;
                case ".json": mime = "application/json; charset=utf-8"; break;
                case ".jpg":
                case ".jpeg": mime = "image/jpeg"; break;
                case ".png": mime = "image/png"; break;
                case ".svg": mime = "image/svg+xml"; break;
                case ".webp": mime = "image/webp"; break;
                case ".ico": mime = "image/x-icon"; break;
                case ".csv": mime = "text/csv; charset=utf-8"; break;
            }
            SendResponse(stream, 200, "OK", mime, content);
        }

        static Dictionary<string, object> PublicFields(Dictionary<string, object> record, params string[] names)
        {
            return names.Where(record.ContainsKey).ToDictionary(name => name, name => record[name]);
        }

        static Dictionary<string, object> PublicVolunteer(Dictionary<string, object> user)
        {
            return PublicFields(user, "fullName", "faculty", "course", "avatarUrl", "hours", "coins");
        }

        static Dictionary<string, object> SanitizeUser(Dictionary<string, object> u)
        {
            if (u == null) return null;
            var copy = new Dictionary<string, object>(u);
            copy.Remove("passwordHash");
            return copy;
        }

        static Dictionary<string, object> Authenticate(HttpRequestData req)
        {
            if (!req.Headers.ContainsKey("Authorization")) return null;
            string auth = req.Headers["Authorization"];
            if (!auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return null;
            string token = auth.Substring(7).Trim();

            _db.EnterRead();
            try
            {
                string secret = _jwtSecret;
                var payload = SecurityHelper.VerifyToken(token, secret);
                if (payload == null) return null;
                string uid = JsonHelper.Str(payload, "sub");
                var user = _db.Users.FirstOrDefault(u => JsonHelper.Str(u, "id") == uid);
                if (user == null || JsonHelper.Str(user, "status") == "blocked") return null;
                return user;
            }
            finally
            {
                _db.ExitRead();
            }
        }

        static bool IsAdmin(Dictionary<string, object> user)
        {
            if (user == null) return false;
            string role = JsonHelper.Str(user, "role");
            return role == "admin" || role == "superadmin";
        }

        static string ComputeRank(int hours)
        {
            if (hours >= 100) return "Oltin lider";
            if (hours >= 50) return "Yetakchi volontyor";
            if (hours >= 20) return "Faol volontyor";
            return "Yangi ko'ngilli";
        }

        static void RecountEventRegistrations(string eventId)
        {
            var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eventId);
            if (evt == null) return;
            int cnt = _db.Applications.Count(a =>
                JsonHelper.Str(a, "eventId") == eventId &&
                (JsonHelper.Str(a, "status") == "pending" ||
                 JsonHelper.Str(a, "status") == "approved" ||
                 JsonHelper.Str(a, "status") == "completed"));
            evt["registeredCount"] = cnt;
        }

        static void HandleApiRequest(NetworkStream stream, HttpRequestData req)
        {
            string path = req.Path.TrimEnd('/');
            string method = req.Method;

            try
            {
                if (_db.RequiresRecovery)
                {
                    SendError(stream, 503, "Database requires recovery");
                    return;
                }
                // Health
                if (path == "/api/health" && method == "GET")
                {
                    SendJson(stream, 200, new Dictionary<string, object>
                    {
                        { "status", "ok" },
                        { "service", "UrDU Yoshlar Ittifoqi Volontyorlar Platformasi" },
                        { "time", DateTime.UtcNow.ToString("o") }
                    });
                    return;
                }

                if (path == "/api/public/config" && method == "GET")
                {
                    string configuredUrl = Environment.GetEnvironmentVariable("PUBLIC_CLIENT_URL") ?? "";
                    Uri clientUri;
                    if (!Uri.TryCreate(configuredUrl, UriKind.Absolute, out clientUri) ||
                        (clientUri.Scheme != Uri.UriSchemeHttp && clientUri.Scheme != Uri.UriSchemeHttps))
                        configuredUrl = "";
                    SendJson(stream, 200, new Dictionary<string, object> { { "clientUrl", configuredUrl } });
                    return;
                }

                // Public Bootstrap
                if (path == "/api/public/bootstrap" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        var publicSettings = PublicFields(_db.Settings, "siteTitle", "universityName", "heroTitle",
                            "heroSubtitle", "contactPhone", "contactEmail", "telegramUrl", "address", "faculties");

                        var students = _db.Users
                            .Where(u => JsonHelper.Str(u, "role") == "student" && JsonHelper.Str(u, "status") == "active")
                            .OrderByDescending(u => JsonHelper.Int(u, "hours"))
                            .ThenByDescending(u => JsonHelper.Int(u, "coins"))
                            .ToList();

                        int totalHours = students.Sum(u => JsonHelper.Int(u, "hours"));
                        var stats = new Dictionary<string, object>
                        {
                            { "volunteersCount", students.Count },
                            { "eventsCount", _db.Events.Count },
                            { "openEventsCount", _db.Events.Count(e => JsonHelper.Str(e, "status") == "open") },
                            { "totalHours", totalHours },
                            { "certificatesCount", _db.Certificates.Count(c => JsonHelper.Str(c, "status") == "valid") },
                            { "facultiesCount", JsonHelper.StrList(_db.Settings, "faculties").Count }
                        };

                        var topVolunteers = students.Take(3).Select(u =>
                        {
                            return PublicVolunteer(u);
                        }).ToList();

                        var publishedNews = _db.News.Where(n => JsonHelper.Bool(n, "published", true)).ToList();

                        SendJson(stream, 200, new Dictionary<string, object>
                        {
                            { "settings", publicSettings },
                            { "stats", stats },
                            { "events", _db.Events },
                            { "topVolunteers", topVolunteers },
                            { "news", publishedNews },
                            { "resources", _db.Resources },
                            { "marketItems", _db.MarketItems.Where(m => JsonHelper.Bool(m, "active", true)).ToList() }
                        });
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public Events
                if (path == "/api/events" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        IEnumerable<Dictionary<string, object>> list = _db.Events;
                        string q = req.Query.ContainsKey("q") ? req.Query["q"].ToLowerInvariant() : "";
                        string cat = req.Query.ContainsKey("category") ? req.Query["category"] : "";
                        string fmt = req.Query.ContainsKey("format") ? req.Query["format"] : "";
                        string status = req.Query.ContainsKey("status") ? req.Query["status"] : "";

                        if (!string.IsNullOrEmpty(q))
                            list = list.Where(e => JsonHelper.Str(e, "title").ToLowerInvariant().Contains(q) || JsonHelper.Str(e, "description").ToLowerInvariant().Contains(q));
                        if (!string.IsNullOrEmpty(cat) && cat != "Barchasi")
                            list = list.Where(e => JsonHelper.Str(e, "category") == cat);
                        if (!string.IsNullOrEmpty(fmt) && fmt != "Barchasi")
                            list = list.Where(e => JsonHelper.Str(e, "format") == fmt);
                        if (!string.IsNullOrEmpty(status) && status != "Barchasi")
                            list = list.Where(e => JsonHelper.Str(e, "status") == status);

                        SendJson(stream, 200, list.ToList());
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public Rating
                if (path == "/api/rating" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        string faculty = req.Query.ContainsKey("faculty") ? req.Query["faculty"] : "";
                        string q = req.Query.ContainsKey("q") ? req.Query["q"].ToLowerInvariant() : "";

                        var list = _db.Users
                            .Where(u => JsonHelper.Str(u, "role") == "student" && JsonHelper.Str(u, "status") == "active")
                            .Where(u => string.IsNullOrEmpty(faculty) || faculty == "Barcha fakultetlar" || JsonHelper.Str(u, "faculty") == faculty)
                            .Where(u => string.IsNullOrEmpty(q) || JsonHelper.Str(u, "fullName").ToLowerInvariant().Contains(q) || JsonHelper.Str(u, "faculty").ToLowerInvariant().Contains(q))
                            .OrderByDescending(u => JsonHelper.Int(u, "hours"))
                            .ThenByDescending(u => JsonHelper.Int(u, "coins"))
                            .Select((u, idx) =>
                            {
                                var s = PublicVolunteer(u);
                                s["eventsCount"] = JsonHelper.Int(u, "eventsCount");
                                s["position"] = idx + 1;
                                s["rank"] = ComputeRank(JsonHelper.Int(u, "hours"));
                                return s;
                            }).ToList();

                        SendJson(stream, 200, list);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public News
                if (path == "/api/news" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        SendJson(stream, 200, _db.News.Where(n => JsonHelper.Bool(n, "published", true)).ToList());
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public Resources
                if (path == "/api/resources" && method == "GET")
                {
                    _db.EnterRead();
                    try { SendJson(stream, 200, _db.Resources); }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public Market Items
                if (path == "/api/market" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        IEnumerable<Dictionary<string, object>> items = _db.MarketItems.Where(m => JsonHelper.Bool(m, "active", true));
                        string q = req.Query.ContainsKey("q") ? req.Query["q"].ToLowerInvariant() : "";
                        string cat = req.Query.ContainsKey("category") ? req.Query["category"] : "";
                        if (!string.IsNullOrEmpty(q))
                            items = items.Where(m => JsonHelper.Str(m, "title").ToLowerInvariant().Contains(q) || JsonHelper.Str(m, "description").ToLowerInvariant().Contains(q));
                        if (!string.IsNullOrEmpty(cat) && cat != "Barchasi")
                            items = items.Where(m => JsonHelper.Str(m, "category") == cat);
                        SendJson(stream, 200, items.ToList());
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                if (path == "/api/certificates/qr" && method == "GET")
                {
                    string qrCode = req.Query.ContainsKey("code") ? req.Query["code"].Trim().ToUpperInvariant() : "";
                    _db.EnterRead();
                    try
                    {
                        if (!_db.Certificates.Any(c => JsonHelper.Str(c, "code").ToUpperInvariant() == qrCode && JsonHelper.Str(c, "status") == "valid"))
                        { SendError(stream, 404, "Sertifikat topilmadi."); return; }
                    }
                    finally { _db.ExitRead(); }
                    SendResponse(stream, 200, "OK", "image/svg+xml; charset=utf-8", Encoding.UTF8.GetBytes(VerificationQr.Svg(VerificationUrl(qrCode))));
                    return;
                }

                // Public Certificate Render (300 DPI A4 Landscape PNG for Lossless Download & Print)
                if (path == "/api/certificates/render" && method == "GET")
                {
                    string code = req.Query.ContainsKey("code") ? req.Query["code"].Trim().ToUpperInvariant() : "";
                    bool isDownload = req.Query.ContainsKey("download") && req.Query["download"] == "1";
                    if (string.IsNullOrEmpty(code))
                    {
                        SendError(stream, 400, "Sertifikat kodi kiritilmadi.");
                        return;
                    }
                    Dictionary<string, object> certCopy = null;
                    _db.EnterRead();
                    try
                    {
                        var cert = _db.Certificates.FirstOrDefault(c => JsonHelper.Str(c, "code").ToUpperInvariant() == code);
                        if (cert == null || JsonHelper.Str(cert, "status") != "valid")
                        {
                            SendError(stream, 404, "Bunday haqiqiy sertifikat topilmadi.");
                            return;
                        }
                        certCopy = new Dictionary<string, object>(cert);
                    }
                    finally { _db.ExitRead(); }

                    certCopy["verificationUrl"] = VerificationUrl(code);
                    byte[] pngBytes = CertificateRenderer.RenderA4LandscapePng(certCopy, Path.Combine(_clientDir, "assets"));
                    var extra = new Dictionary<string, string>();
                    if (isDownload)
                    {
                        extra["Content-Disposition"] = "attachment; filename=\"Sertifikat-" + code + ".png\"";
                    }
                    SendResponse(stream, 200, "OK", "image/png", pngBytes, extra);
                    return;
                }

                // Public Certificate Verify
                if (path == "/api/certificates/verify" && method == "GET")
                {
                    string code = req.Query.ContainsKey("code") ? req.Query["code"].Trim().ToUpperInvariant() : "";
                    if (string.IsNullOrEmpty(code))
                    {
                        SendError(stream, 400, "Sertifikat kodi kiritilmadi.");
                        return;
                    }
                    _db.EnterRead();
                    try
                    {
                        var cert = _db.Certificates.FirstOrDefault(c => JsonHelper.Str(c, "code").ToUpperInvariant() == code);
                        if (cert == null)
                        {
                            SendError(stream, 404, "Bunday kodli sertifikat topilmadi.");
                            return;
                        }
                        if (JsonHelper.Str(cert, "status") != "valid") { SendError(stream, 410, "Sertifikat bekor qilingan."); return; }
                        SendJson(stream, 200, cert);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public Face Check
                if (path == "/api/face-check" && method == "POST")
                {
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string b64 = JsonHelper.Str(body, "base64Data");
                    string ext, decErr;
                    byte[] bytes = DecodeImageBase64(b64, out ext, out decErr);
                    if (bytes == null)
                    {
                        SendError(stream, 400, decErr);
                        return;
                    }
                    string faceErr;
                    int faces = DetectFaces(bytes, out faceErr);
                    if (faces < 0)
                    {
                        SendError(stream, 400, string.IsNullOrEmpty(faceErr) ? "Rasmni o'qib bo'lmadi. JPG yoki PNG rasm yuklang." : faceErr);
                        return;
                    }
                    bool isHuman = faces >= 1;
                    SendJson(stream, 200, new Dictionary<string, object>
                    {
                        { "isHuman", isHuman },
                        { "faceCount", faces },
                        { "message", isHuman
                            ? "Inson yuzi aniqlandi."
                            : "Yuklangan rasmda inson yuzi aniqlanmadi! Buyum, logotip yoki boshqa rasm qabul qilinmaydi." }
                    });
                    return;
                }

                // Auth: Register
                if (path == "/api/auth/register" && method == "POST")
                {
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string fullName = JsonHelper.Str(body, "fullName").Trim();
                    string email = JsonHelper.Str(body, "email").Trim().ToLowerInvariant();
                    string password = JsonHelper.Str(body, "password");
                    string studentId = JsonHelper.Str(body, "studentId").Trim().ToUpperInvariant();
                    string faculty = JsonHelper.Str(body, "faculty").Trim();
                    string course = JsonHelper.Str(body, "course").Trim();
                    string phone = JsonHelper.Str(body, "phone").Trim();
                    string telegram = JsonHelper.Str(body, "telegram").Trim();
                    string avatarData = JsonHelper.Str(body, "avatarData");

                    if (_production && (password == SeedData.DemoAdminPassword || password == SeedData.DemoStudentPassword))
                    {
                        SendError(stream, 400, "Boshqa parol tanlang.");
                        return;
                    }
                    int phoneDigits = phone.Count(char.IsDigit);
                    if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || !email.Contains("@") ||
                        string.IsNullOrEmpty(faculty) || string.IsNullOrEmpty(course) ||
                        phoneDigits < 9 || password.Length < 6 || string.IsNullOrEmpty(avatarData))
                    {
                        SendError(stream, 400, "Rasm, F.I.Sh., Email, Fakultet, Kurs, Telefon raqami (kamida 9 ta raqam) va Parol (kamida 6 belgi) kiritilishi majburiy.");
                        return;
                    }

                    string avatarExt, decErr;
                    byte[] avatarBytes = DecodeImageBase64(avatarData, out avatarExt, out decErr);
                    if (avatarBytes == null)
                    {
                        SendError(stream, 400, decErr);
                        return;
                    }
                    string faceErr;
                    int faceCount = DetectFaces(avatarBytes, out faceErr);
                    if (faceCount < 1)
                    {
                        SendError(stream, 400, string.IsNullOrEmpty(faceErr)
                            ? "Yuklangan rasmda inson yuzi aniqlanmadi! Iltimos, yuzingiz aniq ko'ringan shaxsiy rasmingizni yuklang (buyum yoki boshqa narsalar qabul qilinmaydi)."
                            : faceErr);
                        return;
                    }

                    string avatarFileName = "av_" + Guid.NewGuid().ToString("N").Substring(0, 12) + avatarExt;

                    _db.EnterWrite();
                    try
                    {
                        if (_db.Users.Any(u => JsonHelper.Str(u, "email").ToLowerInvariant() == email))
                        {
                            SendError(stream, 409, "Ushbu email allaqachon ro'yxatdan o'tgan.");
                            return;
                        }
                        if (string.IsNullOrEmpty(studentId))
                        {
                            studentId = "URDU-2026-" + (_db.Users.Count + 1001);
                        }

                        File.WriteAllBytes(Path.Combine(_uploadsDir, avatarFileName), avatarBytes);
                        string avatarUrl = "/uploads/" + avatarFileName;

                        var newUser = new Dictionary<string, object>
                        {
                            { "id", "usr_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                            { "fullName", fullName },
                            { "email", email },
                            { "passwordHash", SecurityHelper.HashPassword(password) },
                            { "role", "student" },
                            { "studentId", studentId },
                            { "faculty", faculty },
                            { "course", course },
                            { "phone", phone },
                            { "telegram", telegram },
                            { "hours", 0 },
                            { "coins", 20 }, // Welcome bonus
                            { "eventsCount", 0 },
                            { "bio", "UrDU Yoshlar Ittifoqi volontyori." },
                            { "skills", JsonHelper.StrList(body, "skills") },
                            { "status", "active" },
                            { "avatarUrl", avatarUrl },
                            { "createdAt", DateTime.UtcNow.ToString("o") }
                        };
                        _db.Users.Add(newUser);
                        _db.AddLog(fullName, email, "Yangi talaba ro'yxatdan o'tdi", faculty);

                        string secret = _jwtSecret;
                        string token = SecurityHelper.CreateToken(JsonHelper.Str(newUser, "id"), "student", email, secret);
                        var safe = SanitizeUser(newUser);
                        safe["rank"] = ComputeRank(0);
                        SendJson(stream, 201, new Dictionary<string, object> { { "token", token }, { "user", safe } });
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Auth: Login
                if (path == "/api/auth/login" && method == "POST")
                {
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string email = JsonHelper.Str(body, "email").Trim().ToLowerInvariant();
                    string password = JsonHelper.Str(body, "password");
                    bool adminOnly = JsonHelper.Bool(body, "adminOnly", false);

                    _db.EnterRead();
                    try
                    {
                        var user = _db.Users.FirstOrDefault(u => JsonHelper.Str(u, "email").ToLowerInvariant() == email);
                        if (user == null || !SecurityHelper.VerifyPassword(password, JsonHelper.Str(user, "passwordHash")))
                        {
                            SendError(stream, 401, "Email yoki parol noto'g'ri.");
                            return;
                        }
                        if (JsonHelper.Str(user, "status") == "blocked")
                        {
                            SendError(stream, 403, "Hisobingiz vaqtincha bloklangan. Administratorga murojaat qiling.");
                            return;
                        }
                        if (adminOnly && !IsAdmin(user))
                        {
                            SendError(stream, 403, "Kirish rad etildi: faqat administratorlar uchun.");
                            return;
                        }
                        string secret = _jwtSecret;
                        string role = JsonHelper.Str(user, "role");
                        string token = SecurityHelper.CreateToken(JsonHelper.Str(user, "id"), role, email, secret);
                        var safe = SanitizeUser(user);
                        safe["rank"] = ComputeRank(JsonHelper.Int(user, "hours"));
                        SendJson(stream, 200, new Dictionary<string, object> { { "token", token }, { "user", safe } });
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Public/Student Contact Message
                if (path == "/api/messages" && method == "POST")
                {
                    var authUser = Authenticate(req);
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string subject = JsonHelper.Str(body, "subject").Trim();
                    string msgBody = JsonHelper.Str(body, "body").Trim();
                    string senderName = authUser != null ? JsonHelper.Str(authUser, "fullName") : JsonHelper.Str(body, "senderName").Trim();
                    string senderEmail = authUser != null ? JsonHelper.Str(authUser, "email") : JsonHelper.Str(body, "senderEmail").Trim();

                    if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(msgBody) || string.IsNullOrEmpty(senderName))
                    {
                        SendError(stream, 400, "Mavzu, xabar matni va ismingizni kiriting.");
                        return;
                    }

                    _db.EnterWrite();
                    try
                    {
                        var msg = new Dictionary<string, object>
                        {
                            { "id", "msg_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                            { "userId", authUser != null ? JsonHelper.Str(authUser, "id") : "" },
                            { "senderName", senderName },
                            { "senderEmail", senderEmail },
                            { "subject", subject },
                            { "body", msgBody },
                            { "reply", "" },
                            { "status", "new" },
                            { "createdAt", DateTime.UtcNow.ToString("o") },
                            { "repliedAt", "" }
                        };
                        _db.Messages.Insert(0, msg);
                        SendJson(stream, 201, msg);
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Authenticated User Routes
                var currentUser = Authenticate(req);
                if (currentUser == null)
                {
                    SendError(stream, 401, "Tizimga kirishingiz kerak.");
                    return;
                }
                string currentUserId = JsonHelper.Str(currentUser, "id");

                if (path == "/api/me" && method == "GET")
                {
                    var safe = SanitizeUser(currentUser);
                    safe["rank"] = ComputeRank(JsonHelper.Int(currentUser, "hours"));
                    SendJson(stream, 200, safe);
                    return;
                }

                if (path == "/api/me" && method == "PUT")
                {
                    var body = JsonHelper.DeserializeDict(req.Body);
                    _db.EnterWrite();
                    try
                    {
                        var u = _db.Users.First(x => JsonHelper.Str(x, "id") == currentUserId);
                        string nextName = body.ContainsKey("fullName") ? JsonHelper.Str(body, "fullName").Trim() : JsonHelper.Str(u, "fullName");
                        string nextFaculty = body.ContainsKey("faculty") ? JsonHelper.Str(body, "faculty").Trim() : JsonHelper.Str(u, "faculty");
                        string nextCourse = body.ContainsKey("course") ? JsonHelper.Str(body, "course").Trim() : JsonHelper.Str(u, "course");
                        string nextPhone = body.ContainsKey("phone") ? JsonHelper.Str(body, "phone").Trim() : JsonHelper.Str(u, "phone");

                        if (string.IsNullOrWhiteSpace(nextName) || string.IsNullOrWhiteSpace(nextFaculty) ||
                            string.IsNullOrWhiteSpace(nextCourse) || nextPhone.Count(char.IsDigit) < 9)
                        {
                            SendError(stream, 400, "F.I.Sh., Fakultet, Kurs va Telefon raqami (kamida 9 ta raqam) bo'sh bo'lishi mumkin emas.");
                            return;
                        }

                        if (body.ContainsKey("avatarUrl"))
                        {
                            string url = JsonHelper.Str(body, "avatarUrl");
                            string name = url.StartsWith("/uploads/", StringComparison.Ordinal) ? url.Substring(9) : "";
                            string imagePath = Path.Combine(_uploadsDir, name);
                            if (name.Length == 0 || name != Path.GetFileName(name) || !File.Exists(imagePath) || HasLinkedComponent(_uploadsDir, imagePath))
                            { SendError(stream, 400, "Profil rasmi noto'g'ri."); return; }
                            byte[] imageBytes = File.ReadAllBytes(imagePath);
                            string imageExt, imageError, faceError;
                            if (DecodeImageBase64(Convert.ToBase64String(imageBytes), out imageExt, out imageError) == null || DetectFaces(imageBytes, out faceError) < 1)
                            { SendError(stream, 400, "Profil rasmida yuz aniqlanmadi."); return; }
                        }
                        u["fullName"] = nextName;
                        u["faculty"] = nextFaculty;
                        u["course"] = nextCourse;
                        u["phone"] = nextPhone;
                        if (body.ContainsKey("telegram")) u["telegram"] = JsonHelper.Str(body, "telegram").Trim();
                        if (body.ContainsKey("bio")) u["bio"] = JsonHelper.Str(body, "bio").Trim();
                        if (body.ContainsKey("skills")) u["skills"] = JsonHelper.StrList(body, "skills");
                        if (body.ContainsKey("avatarUrl") && !string.IsNullOrWhiteSpace(JsonHelper.Str(body, "avatarUrl")))
                            u["avatarUrl"] = JsonHelper.Str(body, "avatarUrl");

                        var safe = SanitizeUser(u);
                        safe["rank"] = ComputeRank(JsonHelper.Int(u, "hours"));
                        SendJson(stream, 200, safe);
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Upload base64 image
                if (path == "/api/upload" && method == "POST")
                {
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string b64 = JsonHelper.Str(body, "base64Data");
                    string fileName = JsonHelper.Str(body, "fileName", "image.png");
                    bool requireFace = !IsAdmin(currentUser) || JsonHelper.Bool(body, "requireFace", true);
                    string decExt, decErr;
                    byte[] bytes = DecodeImageBase64(b64, out decExt, out decErr);
                    if (bytes == null)
                    {
                        SendError(stream, 400, decErr);
                        return;
                    }
                    if (requireFace)
                    {
                        string faceErr;
                        int faces = DetectFaces(bytes, out faceErr);
                        if (faces < 1)
                        {
                            SendError(stream, 400, string.IsNullOrEmpty(faceErr)
                                ? "Yuklangan rasmda inson yuzi aniqlanmadi! Buyum yoki boshqa rasm qabul qilinmaydi."
                                : faceErr);
                            return;
                        }
                    }
                    string ext = decExt;
                    string savedName = "up_" + Guid.NewGuid().ToString("N").Substring(0, 12) + ext;
                    File.WriteAllBytes(Path.Combine(_uploadsDir, savedName), bytes);
                    SendJson(stream, 201, new Dictionary<string, object> { { "url", "/uploads/" + savedName } });
                    return;
                }

                // Student's Applications
                if (path == "/api/me/applications" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        var apps = _db.Applications
                            .Where(a => JsonHelper.Str(a, "userId") == currentUserId)
                            .OrderByDescending(a => JsonHelper.Str(a, "createdAt"))
                            .Select(a =>
                            {
                                var copy = new Dictionary<string, object>(a);
                                string eid = JsonHelper.Str(a, "eventId");
                                var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eid);
                                copy["event"] = evt;
                                return copy;
                            }).ToList();
                        SendJson(stream, 200, apps);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Student's Certificates
                if (path == "/api/me/certificates" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        var certs = _db.Certificates
                            .Where(c => JsonHelper.Str(c, "userId") == currentUserId && JsonHelper.Str(c, "status") == "valid")
                            .ToList();
                        SendJson(stream, 200, certs);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Student's Messages
                if (path == "/api/me/messages" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        var msgs = _db.Messages
                            .Where(m => JsonHelper.Str(m, "userId") == currentUserId)
                            .OrderByDescending(m => JsonHelper.Str(m, "createdAt"))
                            .ToList();
                        SendJson(stream, 200, msgs);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Student's Market Orders
                if (path == "/api/me/orders" && method == "GET")
                {
                    _db.EnterRead();
                    try
                    {
                        var orders = _db.Orders
                            .Where(o => JsonHelper.Str(o, "userId") == currentUserId)
                            .OrderByDescending(o => JsonHelper.Str(o, "createdAt"))
                            .ToList();
                        SendJson(stream, 200, orders);
                    }
                    finally { _db.ExitRead(); }
                    return;
                }

                // Buy Market Item: POST /api/market/:id/buy
                if (path.StartsWith("/api/market/") && path.EndsWith("/buy") && method == "POST")
                {
                    string itemId = path.Substring("/api/market/".Length);
                    itemId = itemId.Substring(0, itemId.Length - "/buy".Length).Trim('/');
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string note = JsonHelper.Str(body, "note").Trim();

                    _db.EnterWrite();
                    try
                    {
                        var item = _db.MarketItems.FirstOrDefault(m => JsonHelper.Str(m, "id") == itemId);
                        if (item == null || !JsonHelper.Bool(item, "active", true))
                        {
                            SendError(stream, 404, "Mahsulot topilmadi yoki sotuvda emas.");
                            return;
                        }
                        int stock = JsonHelper.Int(item, "stock");
                        if (stock <= 0)
                        {
                            SendError(stream, 400, "Ushbu mahsulot omborda tugagan.");
                            return;
                        }
                        int price = JsonHelper.Int(item, "price");
                        var u = _db.Users.First(x => JsonHelper.Str(x, "id") == currentUserId);
                        int userCoins = JsonHelper.Int(u, "coins");
                        if (userCoins < price)
                        {
                            SendError(stream, 400, "Hisobingizda UrDU Coin yetarli emas (" + userCoins + " / " + price + " Coin).");
                            return;
                        }

                        u["coins"] = userCoins - price;
                        item["stock"] = stock - 1;

                        string code = "MKT-" + DateTime.UtcNow.Year + "-" + Guid.NewGuid().ToString("N").ToUpperInvariant();
                        var order = new Dictionary<string, object>
                        {
                            { "id", "ord_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                            { "code", code },
                            { "userId", currentUserId },
                            { "studentName", JsonHelper.Str(u, "fullName") },
                            { "faculty", JsonHelper.Str(u, "faculty") },
                            { "phone", JsonHelper.Str(u, "phone") },
                            { "itemId", itemId },
                            { "itemTitle", JsonHelper.Str(item, "title") },
                            { "price", price },
                            { "note", note },
                            { "adminComment", "" },
                            { "status", "pending" },
                            { "refunded", false },
                            { "createdAt", DateTime.UtcNow.ToString("o") },
                            { "updatedAt", DateTime.UtcNow.ToString("o") }
                        };
                        _db.Orders.Insert(0, order);
                        _db.AddLog(JsonHelper.Str(u, "fullName"), JsonHelper.Str(u, "email"), "Market buyurtmasi", JsonHelper.Str(item, "title") + " (" + price + " Coin)");

                        var safe = SanitizeUser(u);
                        safe["rank"] = ComputeRank(JsonHelper.Int(u, "hours"));
                        SendJson(stream, 201, new Dictionary<string, object> { { "order", order }, { "user", safe } });
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Cancel own pending market order: DELETE /api/orders/:id
                if (path.StartsWith("/api/orders/") && method == "DELETE")
                {
                    string oid = path.Substring("/api/orders/".Length).Trim('/');
                    _db.EnterWrite();
                    try
                    {
                        var ord = _db.Orders.FirstOrDefault(o => JsonHelper.Str(o, "id") == oid);
                        if (ord == null) { SendError(stream, 404, "Buyurtma topilmadi."); return; }
                        if (JsonHelper.Str(ord, "userId") != currentUserId && !IsAdmin(currentUser))
                        {
                            SendError(stream, 403, "Ruxsat yo'q.");
                            return;
                        }
                        if (JsonHelper.Str(ord, "status") != "pending")
                        {
                            SendError(stream, 400, "Faqat kutilayotgan buyurtmani bekor qilish mumkin.");
                            return;
                        }
                        if (!JsonHelper.Bool(ord, "refunded", false))
                        {
                            var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(ord, "userId"));
                            if (u != null) u["coins"] = JsonHelper.Int(u, "coins") + JsonHelper.Int(ord, "price");
                            var item = _db.MarketItems.FirstOrDefault(m => JsonHelper.Str(m, "id") == JsonHelper.Str(ord, "itemId"));
                            if (item != null) item["stock"] = JsonHelper.Int(item, "stock") + 1;
                        }
                        _db.Orders.Remove(ord);
                        SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Apply to Event: POST /api/events/:id/apply
                if (path.StartsWith("/api/events/") && path.EndsWith("/apply") && method == "POST")
                {
                    string eventId = path.Substring("/api/events/".Length);
                    eventId = eventId.Substring(0, eventId.Length - "/apply".Length).Trim('/');
                    var body = JsonHelper.DeserializeDict(req.Body);
                    string note = JsonHelper.Str(body, "note").Trim();

                    _db.EnterWrite();
                    try
                    {
                        var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eventId);
                        if (evt == null) { SendError(stream, 404, "Tadbir topilmadi."); return; }
                        if (JsonHelper.Str(evt, "status") != "open") { SendError(stream, 400, "Bu tadbirga qabul yopilgan."); return; }

                        var existing = _db.Applications.FirstOrDefault(a =>
                            JsonHelper.Str(a, "eventId") == eventId &&
                            JsonHelper.Str(a, "userId") == currentUserId &&
                            JsonHelper.Str(a, "status") != "cancelled");
                        if (existing != null)
                        {
                            SendError(stream, 409, "Siz ushbu tadbirga allaqachon ariza topshirgansiz.");
                            return;
                        }

                        int cap = JsonHelper.Int(evt, "capacity");
                        int reg = JsonHelper.Int(evt, "registeredCount");
                        if (cap > 0 && reg >= cap)
                        {
                            SendError(stream, 400, "Tadbirdagi barcha o'rinlar to'lgan.");
                            return;
                        }

                        var app = new Dictionary<string, object>
                        {
                            { "id", "app_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                            { "eventId", eventId },
                            { "userId", currentUserId },
                            { "status", "pending" },
                            { "note", note },
                            { "adminComment", "" },
                            { "hoursAwarded", 0 },
                            { "coinsAwarded", 0 },
                            { "createdAt", DateTime.UtcNow.ToString("o") },
                            { "updatedAt", DateTime.UtcNow.ToString("o") }
                        };
                        _db.Applications.Insert(0, app);
                        RecountEventRegistrations(eventId);
                        SendJson(stream, 201, app);
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // Cancel own pending application: DELETE /api/applications/:id
                if (path.StartsWith("/api/applications/") && method == "DELETE")
                {
                    string appId = path.Substring("/api/applications/".Length).Trim('/');
                    _db.EnterWrite();
                    try
                    {
                        var app = _db.Applications.FirstOrDefault(a => JsonHelper.Str(a, "id") == appId);
                        if (app == null) { SendError(stream, 404, "Ariza topilmadi."); return; }
                        if (JsonHelper.Str(app, "userId") != currentUserId && !IsAdmin(currentUser))
                        {
                            SendError(stream, 403, "Ruxsat yo'q.");
                            return;
                        }
                        if (JsonHelper.Str(app, "status") == "completed")
                        {
                            SendError(stream, 400, "Yakunlangan arizani bekor qilib bo'lmaydi.");
                            return;
                        }
                        string eid = JsonHelper.Str(app, "eventId");
                        _db.Applications.Remove(app);
                        RecountEventRegistrations(eid);
                        SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                    }
                    finally { _db.ExitWrite(); }
                    return;
                }

                // ==================== ADMIN ROUTES ====================
                if (path.StartsWith("/api/admin/"))
                {
                    if (!IsAdmin(currentUser))
                    {
                        SendError(stream, 403, "Administrator huquqi talab qilinadi.");
                        return;
                    }
                    HandleAdminRoute(stream, req, path, method, currentUser);
                    return;
                }

                SendError(stream, 404, "API marshruti topilmadi: " + path);
            }
            catch (Exception ex)
            {
                SendError(stream, 500, "Server xatoligi: " + ex.Message);
            }
        }

        private static bool ValidEventFields(Dictionary<string, object> body)
        {
            foreach (string field in new[] { "hours", "coins", "capacity" })
            {
                if (!body.ContainsKey(field)) continue;
                object value = body[field];
                int parsed;
                if (value == null || value is bool || !int.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out parsed) || parsed < 0) return false;
            }
            if (body.ContainsKey("status"))
            {
                string status = JsonHelper.Str(body, "status");
                if (status != "open" && status != "closed" && status != "completed") return false;
            }
            return true;
        }

        static void CompleteApplicationAndReward(Dictionary<string, object> app, Dictionary<string, object> evt, string adminName)
        {
            if (JsonHelper.Bool(app, "rewarded", false) || JsonHelper.Str(app, "status") == "completed" || JsonHelper.Int(app, "hoursAwarded") > 0 || JsonHelper.Int(app, "coinsAwarded") > 0) return;

            int hours = evt != null ? JsonHelper.Int(evt, "hours", 4) : 4;
            int coins = evt != null ? JsonHelper.Int(evt, "coins", 30) : 30;
            string uid = JsonHelper.Str(app, "userId");
            var student = _db.Users.FirstOrDefault(u => JsonHelper.Str(u, "id") == uid);
            if (student != null)
            {
                student["hours"] = JsonHelper.Int(student, "hours") + hours;
                student["coins"] = JsonHelper.Int(student, "coins") + coins;
                student["eventsCount"] = JsonHelper.Int(student, "eventsCount") + 1;

                // Issue certificate automatically
                string code = "URDU-2026-" + (_db.Certificates.Count + 1).ToString("D4");
                _db.Certificates.Insert(0, new Dictionary<string, object>
                {
                    { "id", "cert_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                    { "code", code },
                    { "userId", uid },
                    { "studentName", JsonHelper.Str(student, "fullName") },
                    { "faculty", JsonHelper.Str(student, "faculty") },
                    { "eventTitle", evt != null ? JsonHelper.Str(evt, "title") : "UrDU Volontyorlik tadbiri" },
                    { "hours", hours },
                    { "issuedAt", DateTime.Now.ToString("yyyy-MM-dd") },
                    { "status", "valid" }
                });
            }
            app["status"] = "completed";
            app["rewarded"] = true;
            app["hoursAwarded"] = hours;
            app["coinsAwarded"] = coins;
            app["updatedAt"] = DateTime.UtcNow.ToString("o");
        }

        static void HandleAdminRoute(NetworkStream stream, HttpRequestData req, string path, string method, Dictionary<string, object> admin)
        {
            string adminName = JsonHelper.Str(admin, "fullName");
            string adminEmail = JsonHelper.Str(admin, "email");

            // Admin Dashboard
            if (path == "/api/admin/dashboard" && method == "GET")
            {
                _db.EnterRead();
                try
                {
                    var students = _db.Users.Where(u => JsonHelper.Str(u, "role") == "student").ToList();
                    var facultyGroups = students
                        .GroupBy(u => JsonHelper.Str(u, "faculty"))
                        .Select(g => new Dictionary<string, object>
                        {
                            { "faculty", g.Key },
                            { "count", g.Count() },
                            { "hours", g.Sum(x => JsonHelper.Int(x, "hours")) },
                            { "coins", g.Sum(x => JsonHelper.Int(x, "coins")) }
                        })
                        .OrderByDescending(x => (int)x["hours"])
                        .ToList();

                    SendJson(stream, 200, new Dictionary<string, object>
                    {
                        { "kpis", new Dictionary<string, object> {
                            { "studentsCount", students.Count },
                            { "eventsCount", _db.Events.Count },
                            { "openEventsCount", _db.Events.Count(e => JsonHelper.Str(e, "status") == "open") },
                            { "pendingAppsCount", _db.Applications.Count(a => JsonHelper.Str(a, "status") == "pending") },
                            { "pendingOrdersCount", _db.Orders.Count(o => JsonHelper.Str(o, "status") == "pending") },
                            { "newMessagesCount", _db.Messages.Count(m => JsonHelper.Str(m, "status") == "new") },
                            { "totalHours", students.Sum(u => JsonHelper.Int(u, "hours")) },
                            { "totalCoins", students.Sum(u => JsonHelper.Int(u, "coins")) },
                            { "certificatesCount", _db.Certificates.Count(c => JsonHelper.Str(c, "status") == "valid") }
                        }},
                        { "facultyStats", facultyGroups },
                        { "recentLogs", _db.Logs.Take(12).ToList() },
                        { "pendingApps", _db.Applications.Where(a => JsonHelper.Str(a, "status") == "pending").Take(8).Select(a => {
                            var d = new Dictionary<string, object>(a);
                            var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(a, "userId"));
                            var e = _db.Events.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(a, "eventId"));
                            d["studentName"] = u != null ? JsonHelper.Str(u, "fullName") : "Noma'lum";
                            d["faculty"] = u != null ? JsonHelper.Str(u, "faculty") : "";
                            d["eventTitle"] = e != null ? JsonHelper.Str(e, "title") : "Tadbir";
                            return d;
                        }).ToList() }
                    });
                }
                finally { _db.ExitRead(); }
                return;
            }

            // Admin Events CRUD
            if (path == "/api/admin/events" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Events); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/events" && method == "POST")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                string title = JsonHelper.Str(body, "title").Trim();
                if (!ValidEventFields(body)) { SendError(stream, 400, "Tadbir maydonlari noto‘g‘ri."); return; }
                if (string.IsNullOrEmpty(title)) { SendError(stream, 400, "Tadbir nomi majburiy."); return; }

                _db.EnterWrite();
                try
                {
                    var evt = new Dictionary<string, object>
                    {
                        { "id", "evt_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                        { "title", title },
                        { "category", JsonHelper.Str(body, "category", "Ijtimoiy") },
                        { "format", JsonHelper.Str(body, "format", "Oflayn") },
                        { "date", JsonHelper.Str(body, "date", DateTime.Now.AddDays(7).ToString("yyyy-MM-dd")) },
                        { "time", JsonHelper.Str(body, "time", "10:00") },
                        { "location", JsonHelper.Str(body, "location", "UrDU Bosh bino") },
                        { "faculty", JsonHelper.Str(body, "faculty", "Barcha fakultetlar") },
                        { "capacity", JsonHelper.Int(body, "capacity", 30) },
                        { "registeredCount", 0 },
                        { "hours", JsonHelper.Int(body, "hours", 4) },
                        { "coins", JsonHelper.Int(body, "coins", 40) },
                        { "status", JsonHelper.Str(body, "status", "open") },
                        { "organizer", JsonHelper.Str(body, "organizer", "UrDU Yoshlar Ittifoqi") },
                        { "benefits", JsonHelper.StrList(body, "benefits") },
                        { "description", JsonHelper.Str(body, "description", "") },
                        { "createdAt", DateTime.UtcNow.ToString("o") }
                    };
                    _db.Events.Insert(0, evt);
                    _db.AddLog(adminName, adminEmail, "Yangi tadbir yaratildi", title);
                    SendJson(stream, 201, evt);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/events/") && path.EndsWith("/complete") && method == "POST")
            {
                string eid = path.Substring("/api/admin/events/".Length);
                eid = eid.Substring(0, eid.Length - "/complete".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eid);
                    if (evt == null) { SendError(stream, 404, "Tadbir topilmadi."); return; }
                    evt["status"] = "completed";
                    int rewarded = 0;
                    foreach (var app in _db.Applications.Where(a => JsonHelper.Str(a, "eventId") == eid && JsonHelper.Str(a, "status") == "approved"))
                    {
                        CompleteApplicationAndReward(app, evt, adminName);
                        rewarded++;
                    }
                    _db.AddLog(adminName, adminEmail, "Tadbir yakunlandi", JsonHelper.Str(evt, "title") + " (" + rewarded + " ta talaba taqdirlandi)");
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true }, { "rewardedCount", rewarded } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/events/") && method == "PUT")
            {
                string eid = path.Substring("/api/admin/events/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                if (!ValidEventFields(body)) { SendError(stream, 400, "Tadbir maydonlari noto‘g‘ri."); return; }
                _db.EnterWrite();
                try
                {
                    var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eid);
                    if (evt == null) { SendError(stream, 404, "Tadbir topilmadi."); return; }
                    string[] strFields = { "title", "category", "format", "date", "time", "location", "faculty", "status", "organizer", "description" };
                    foreach (var f in strFields) if (body.ContainsKey(f)) evt[f] = JsonHelper.Str(body, f);
                    string[] intFields = { "capacity", "hours", "coins" };
                    foreach (var f in intFields) if (body.ContainsKey(f)) evt[f] = JsonHelper.Int(body, f);
                    if (body.ContainsKey("benefits")) evt["benefits"] = JsonHelper.StrList(body, "benefits");
                    _db.AddLog(adminName, adminEmail, "Tadbir tahrirlandi", JsonHelper.Str(evt, "title"));
                    SendJson(stream, 200, evt);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/events/") && method == "DELETE")
            {
                string eid = path.Substring("/api/admin/events/".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == eid);
                    if (evt == null) { SendError(stream, 404, "Tadbir topilmadi."); return; }
                    string title = JsonHelper.Str(evt, "title");
                    _db.Events.Remove(evt);
                    _db.Applications.RemoveAll(a => JsonHelper.Str(a, "eventId") == eid);
                    _db.AddLog(adminName, adminEmail, "Tadbir o'chirildi", title);
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Applications
            if (path == "/api/admin/applications" && method == "GET")
            {
                _db.EnterRead();
                try
                {
                    var list = _db.Applications.Select(a =>
                    {
                        var copy = new Dictionary<string, object>(a);
                        var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(a, "userId"));
                        var e = _db.Events.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(a, "eventId"));
                        copy["student"] = u != null ? SanitizeUser(u) : null;
                        copy["event"] = e;
                        return copy;
                    }).ToList();
                    SendJson(stream, 200, list);
                }
                finally { _db.ExitRead(); }
                return;
            }

            if (path.StartsWith("/api/admin/applications/") && method == "PUT")
            {
                string aid = path.Substring("/api/admin/applications/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                string newStatus = JsonHelper.Str(body, "status");
                string comment = JsonHelper.Str(body, "adminComment");

                _db.EnterWrite();
                try
                {
                    var app = _db.Applications.FirstOrDefault(a => JsonHelper.Str(a, "id") == aid);
                    if (app == null) { SendError(stream, 404, "Ariza topilmadi."); return; }
                    var evt = _db.Events.FirstOrDefault(e => JsonHelper.Str(e, "id") == JsonHelper.Str(app, "eventId"));
                    var student = _db.Users.FirstOrDefault(u => JsonHelper.Str(u, "id") == JsonHelper.Str(app, "userId"));

                    if ((JsonHelper.Bool(app, "rewarded", false) || JsonHelper.Str(app, "status") == "completed" || JsonHelper.Int(app, "hoursAwarded") > 0 || JsonHelper.Int(app, "coinsAwarded") > 0) && newStatus != "completed")
                    { SendError(stream, 400, "Yakunlangan ariza holatini o'zgartirib bo'lmaydi."); return; }
                    if (!string.IsNullOrEmpty(comment) || body.ContainsKey("adminComment"))
                        app["adminComment"] = comment;

                    if (newStatus == "completed")
                    {
                        CompleteApplicationAndReward(app, evt, adminName);
                        _db.AddLog(adminName, adminEmail, "Ariza yakunlandi va sertifikat berildi",
                            (student != null ? JsonHelper.Str(student, "fullName") : "") + " — " + (evt != null ? JsonHelper.Str(evt, "title") : ""));
                    }
                    else if (newStatus == "approved" || newStatus == "rejected" || newStatus == "pending")
                    {
                        app["status"] = newStatus;
                        app["updatedAt"] = DateTime.UtcNow.ToString("o");
                        RecountEventRegistrations(JsonHelper.Str(app, "eventId"));
                        _db.AddLog(adminName, adminEmail, "Ariza holati o'zgartirildi: " + newStatus,
                            (student != null ? JsonHelper.Str(student, "fullName") : aid));
                    }
                    SendJson(stream, 200, app);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Users CRUD & Export & Reward
            if (path == "/api/admin/users" && method == "GET")
            {
                _db.EnterRead();
                try
                {
                    var list = _db.Users.Select(u =>
                    {
                        var s = SanitizeUser(u);
                        s["rank"] = ComputeRank(JsonHelper.Int(u, "hours"));
                        return s;
                    }).ToList();
                    SendJson(stream, 200, list);
                }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/users/export" && method == "GET")
            {
                _db.EnterRead();
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ID,F.I.Sh.,Email,TalabaID,Fakultet,Kurs,Telefon,Soatlar,Coinlar,Tadbirlar,Holat");
                    foreach (var u in _db.Users.Where(x => JsonHelper.Str(x, "role") == "student"))
                    {
                        string[] fields = { "id", "fullName", "email", "studentId", "faculty", "course", "phone", "hours", "coins", "eventsCount", "status" };
                        sb.AppendLine(string.Join(",", fields.Select(field => CsvCell(u.ContainsKey(field) ? u[field] : ""))));
                    }
                    byte[] csvBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
                    var extra = new Dictionary<string, string> { { "Content-Disposition", "attachment; filename=\"urdu-volontyorlar.csv\"" } };
                    SendResponse(stream, 200, "OK", "text/csv; charset=utf-8", csvBytes, extra);
                }
                finally { _db.ExitRead(); }
                return;
            }

            if (path.StartsWith("/api/admin/users/") && path.EndsWith("/reward") && method == "POST")
            {
                string uid = path.Substring("/api/admin/users/".Length);
                uid = uid.Substring(0, uid.Length - "/reward".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                int addHours = JsonHelper.Int(body, "hours");
                int addCoins = JsonHelper.Int(body, "coins");
                string reason = JsonHelper.Str(body, "reason", "Admin rag'batlantirishi");

                _db.EnterWrite();
                try
                {
                    var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == uid);
                    if (u == null) { SendError(stream, 404, "Foydalanuvchi topilmadi."); return; }
                    u["hours"] = Math.Max(0, JsonHelper.Int(u, "hours") + addHours);
                    u["coins"] = Math.Max(0, JsonHelper.Int(u, "coins") + addCoins);
                    _db.AddLog(adminName, adminEmail, "Volontyor rag'batlantirildi",
                        JsonHelper.Str(u, "fullName") + ": " + addHours + " soat, " + addCoins + " coin (" + reason + ")");
                    var s = SanitizeUser(u);
                    s["rank"] = ComputeRank(JsonHelper.Int(u, "hours"));
                    SendJson(stream, 200, s);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/users/") && method == "PUT")
            {
                string uid = path.Substring("/api/admin/users/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == uid);
                    if (u == null) { SendError(stream, 404, "Foydalanuvchi topilmadi."); return; }
                    if (body.ContainsKey("role"))
                    {
                        string nextRole = JsonHelper.Str(body, "role");
                        if (JsonHelper.Str(admin, "role") != "superadmin") { SendError(stream, 403, "Rolni faqat bosh administrator o'zgartiradi."); return; }
                        if (nextRole != "student" && nextRole != "admin" && nextRole != "superadmin") { SendError(stream, 400, "Noto'g'ri rol."); return; }
                        if (uid == JsonHelper.Str(admin, "id") && nextRole != "superadmin") { SendError(stream, 400, "O'z rolingizni o'zgartira olmaysiz."); return; }
                    }
                    if (body.ContainsKey("status"))
                    {
                        string nextStatus = JsonHelper.Str(body, "status");
                        if (nextStatus == "blocked" && (uid == JsonHelper.Str(admin, "id") || JsonHelper.Str(u, "role") == "superadmin"))
                        {
                            SendError(stream, 400, "O'zingizni yoki bosh administratorni bloklay olmaysiz.");
                            return;
                        }
                        u["status"] = nextStatus;
                    }
                    if (body.ContainsKey("role")) u["role"] = JsonHelper.Str(body, "role");
                    if (body.ContainsKey("faculty")) u["faculty"] = JsonHelper.Str(body, "faculty");
                    if (body.ContainsKey("course")) u["course"] = JsonHelper.Str(body, "course");
                    if (body.ContainsKey("fullName")) u["fullName"] = JsonHelper.Str(body, "fullName");
                    _db.AddLog(adminName, adminEmail, "Foydalanuvchi ma'lumoti yangilandi", JsonHelper.Str(u, "fullName"));
                    SendJson(stream, 200, SanitizeUser(u));
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin News CRUD
            if (path == "/api/admin/news" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.News); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/news" && method == "POST")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                string title = JsonHelper.Str(body, "title").Trim();
                if (string.IsNullOrEmpty(title)) { SendError(stream, 400, "Sarlavha majburiy."); return; }
                _db.EnterWrite();
                try
                {
                    var item = new Dictionary<string, object>
                    {
                        { "id", "news_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                        { "title", title },
                        { "category", JsonHelper.Str(body, "category", "Yangilik") },
                        { "summary", JsonHelper.Str(body, "summary", "") },
                        { "body", JsonHelper.Str(body, "body", "") },
                        { "images", JsonHelper.StrList(body, "images") },
                        { "published", JsonHelper.Bool(body, "published", true) },
                        { "author", JsonHelper.Str(body, "author", adminName) },
                        { "createdAt", DateTime.UtcNow.ToString("o") }
                    };
                    _db.News.Insert(0, item);
                    _db.AddLog(adminName, adminEmail, "Yangilik qo'shildi", title);
                    SendJson(stream, 201, item);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/news/") && method == "PUT")
            {
                string nid = path.Substring("/api/admin/news/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    var item = _db.News.FirstOrDefault(n => JsonHelper.Str(n, "id") == nid);
                    if (item == null) { SendError(stream, 404, "Yangilik topilmadi."); return; }
                    if (body.ContainsKey("title")) item["title"] = JsonHelper.Str(body, "title");
                    if (body.ContainsKey("category")) item["category"] = JsonHelper.Str(body, "category");
                    if (body.ContainsKey("summary")) item["summary"] = JsonHelper.Str(body, "summary");
                    if (body.ContainsKey("body")) item["body"] = JsonHelper.Str(body, "body");
                    if (body.ContainsKey("images")) item["images"] = JsonHelper.StrList(body, "images");
                    if (body.ContainsKey("published")) item["published"] = JsonHelper.Bool(body, "published", true);
                    SendJson(stream, 200, item);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/news/") && method == "DELETE")
            {
                string nid = path.Substring("/api/admin/news/".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    _db.News.RemoveAll(n => JsonHelper.Str(n, "id") == nid);
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Resources CRUD
            if (path == "/api/admin/resources" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Resources); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/resources" && method == "POST")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    var item = new Dictionary<string, object>
                    {
                        { "id", "res_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                        { "title", JsonHelper.Str(body, "title") },
                        { "category", JsonHelper.Str(body, "category", "Qo'llanma") },
                        { "readTime", JsonHelper.Str(body, "readTime", "3 daqiqa") },
                        { "content", JsonHelper.Str(body, "content") }
                    };
                    _db.Resources.Insert(0, item);
                    SendJson(stream, 201, item);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/resources/") && method == "DELETE")
            {
                string rid = path.Substring("/api/admin/resources/".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    _db.Resources.RemoveAll(r => JsonHelper.Str(r, "id") == rid);
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Messages
            if (path == "/api/admin/messages" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Messages); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path.StartsWith("/api/admin/messages/") && path.EndsWith("/reply") && method == "PUT")
            {
                string mid = path.Substring("/api/admin/messages/".Length);
                mid = mid.Substring(0, mid.Length - "/reply".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                string reply = JsonHelper.Str(body, "reply").Trim();
                if (string.IsNullOrEmpty(reply)) { SendError(stream, 400, "Javob matni bo'sh bo'lmasligi kerak."); return; }

                _db.EnterWrite();
                try
                {
                    var m = _db.Messages.FirstOrDefault(x => JsonHelper.Str(x, "id") == mid);
                    if (m == null) { SendError(stream, 404, "Xabar topilmadi."); return; }
                    m["reply"] = reply;
                    m["status"] = "replied";
                    m["repliedAt"] = DateTime.UtcNow.ToString("o");
                    _db.AddLog(adminName, adminEmail, "Murojaatga javob berildi", JsonHelper.Str(m, "subject"));
                    SendJson(stream, 200, m);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/messages/") && method == "DELETE")
            {
                string mid = path.Substring("/api/admin/messages/".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    _db.Messages.RemoveAll(m => JsonHelper.Str(m, "id") == mid);
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Certificates
            if (path == "/api/admin/certificates" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Certificates); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/certificates" && method == "POST")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                string uid = JsonHelper.Str(body, "userId");
                string eventTitle = JsonHelper.Str(body, "eventTitle");
                int hours = JsonHelper.Int(body, "hours", 4);

                _db.EnterWrite();
                try
                {
                    var student = _db.Users.FirstOrDefault(u => JsonHelper.Str(u, "id") == uid);
                    if (student == null) { SendError(stream, 404, "Talaba topilmadi."); return; }
                    string code = "URDU-2026-" + (_db.Certificates.Count + 1).ToString("D4");
                    var cert = new Dictionary<string, object>
                    {
                        { "id", "cert_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                        { "code", code },
                        { "userId", uid },
                        { "studentName", JsonHelper.Str(student, "fullName") },
                        { "faculty", JsonHelper.Str(student, "faculty") },
                        { "eventTitle", eventTitle },
                        { "hours", hours },
                        { "issuedAt", DateTime.Now.ToString("yyyy-MM-dd") },
                        { "status", "valid" }
                    };
                    _db.Certificates.Insert(0, cert);
                    _db.AddLog(adminName, adminEmail, "Yangi sertifikat berildi", code + " — " + JsonHelper.Str(student, "fullName"));
                    SendJson(stream, 201, cert);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/certificates/") && method == "PUT")
            {
                string cid = path.Substring("/api/admin/certificates/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    var cert = _db.Certificates.FirstOrDefault(c => JsonHelper.Str(c, "id") == cid);
                    if (cert == null) { SendError(stream, 404, "Sertifikat topilmadi."); return; }
                    if (body.ContainsKey("status")) cert["status"] = JsonHelper.Str(body, "status");
                    SendJson(stream, 200, cert);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Market Items & Orders
            if (path == "/api/admin/market" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.MarketItems); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/market" && method == "POST")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                string title = JsonHelper.Str(body, "title").Trim();
                if (string.IsNullOrEmpty(title)) { SendError(stream, 400, "Mahsulot nomi majburiy."); return; }

                _db.EnterWrite();
                try
                {
                    var item = new Dictionary<string, object>
                    {
                        { "id", "mkt_" + Guid.NewGuid().ToString("N").Substring(0, 10) },
                        { "title", title },
                        { "category", JsonHelper.Str(body, "category", "Aksessuarlar") },
                        { "price", Math.Max(1, JsonHelper.Int(body, "price", 100)) },
                        { "stock", Math.Max(0, JsonHelper.Int(body, "stock", 10)) },
                        { "emoji", JsonHelper.Str(body, "emoji", "🎁") },
                        { "imageUrl", JsonHelper.Str(body, "imageUrl", "") },
                        { "active", JsonHelper.Bool(body, "active", true) },
                        { "description", JsonHelper.Str(body, "description", "") },
                        { "createdAt", DateTime.UtcNow.ToString("o") }
                    };
                    _db.MarketItems.Insert(0, item);
                    _db.AddLog(adminName, adminEmail, "Market mahsuloti qo'shildi", title + " (" + item["price"] + " Coin)");
                    SendJson(stream, 201, item);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/market/") && method == "PUT")
            {
                string mid = path.Substring("/api/admin/market/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    var item = _db.MarketItems.FirstOrDefault(m => JsonHelper.Str(m, "id") == mid);
                    if (item == null) { SendError(stream, 404, "Mahsulot topilmadi."); return; }
                    if (body.ContainsKey("title")) item["title"] = JsonHelper.Str(body, "title");
                    if (body.ContainsKey("category")) item["category"] = JsonHelper.Str(body, "category");
                    if (body.ContainsKey("price")) item["price"] = Math.Max(1, JsonHelper.Int(body, "price"));
                    if (body.ContainsKey("stock")) item["stock"] = Math.Max(0, JsonHelper.Int(body, "stock"));
                    if (body.ContainsKey("emoji")) item["emoji"] = JsonHelper.Str(body, "emoji");
                    if (body.ContainsKey("imageUrl")) item["imageUrl"] = JsonHelper.Str(body, "imageUrl");
                    if (body.ContainsKey("description")) item["description"] = JsonHelper.Str(body, "description");
                    if (body.ContainsKey("active")) item["active"] = JsonHelper.Bool(body, "active", true);
                    _db.AddLog(adminName, adminEmail, "Market mahsuloti tahrirlandi", JsonHelper.Str(item, "title"));
                    SendJson(stream, 200, item);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path.StartsWith("/api/admin/market/") && method == "DELETE")
            {
                string mid = path.Substring("/api/admin/market/".Length).Trim('/');
                _db.EnterWrite();
                try
                {
                    var item = _db.MarketItems.FirstOrDefault(m => JsonHelper.Str(m, "id") == mid);
                    if (item == null) { SendError(stream, 404, "Mahsulot topilmadi."); return; }
                    string title = JsonHelper.Str(item, "title");
                    _db.MarketItems.Remove(item);
                    _db.AddLog(adminName, adminEmail, "Market mahsuloti o'chirildi", title);
                    SendJson(stream, 200, new Dictionary<string, object> { { "ok", true } });
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path == "/api/admin/orders" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Orders); }
                finally { _db.ExitRead(); }
                return;
            }

            if (path.StartsWith("/api/admin/orders/") && method == "PUT")
            {
                string oid = path.Substring("/api/admin/orders/".Length).Trim('/');
                var body = JsonHelper.DeserializeDict(req.Body);
                string newStatus = JsonHelper.Str(body, "status");
                string comment = JsonHelper.Str(body, "adminComment");

                _db.EnterWrite();
                try
                {
                    var ord = _db.Orders.FirstOrDefault(o => JsonHelper.Str(o, "id") == oid);
                    if (ord == null) { SendError(stream, 404, "Buyurtma topilmadi."); return; }
                    string oldStatus = JsonHelper.Str(ord, "status");
                    bool refunded = JsonHelper.Bool(ord, "refunded", false);
                    bool allowed = newStatus == oldStatus ||
                        (!refunded && oldStatus == "pending" && (newStatus == "approved" || newStatus == "rejected")) ||
                        (!refunded && oldStatus == "approved" && (newStatus == "delivered" || newStatus == "rejected"));
                    if (!allowed || (refunded && newStatus != "rejected")) { SendError(stream, 400, "Buyurtma holatini o'zgartirib bo'lmaydi."); return; }
                    if (body.ContainsKey("adminComment")) ord["adminComment"] = comment;

                    if (newStatus == "rejected" && !JsonHelper.Bool(ord, "refunded", false))
                    {
                        var u = _db.Users.FirstOrDefault(x => JsonHelper.Str(x, "id") == JsonHelper.Str(ord, "userId"));
                        if (u != null) u["coins"] = JsonHelper.Int(u, "coins") + JsonHelper.Int(ord, "price");
                        var item = _db.MarketItems.FirstOrDefault(m => JsonHelper.Str(m, "id") == JsonHelper.Str(ord, "itemId"));
                        if (item != null) item["stock"] = JsonHelper.Int(item, "stock") + 1;
                        ord["refunded"] = true;
                    }

                    if (newStatus == "pending" || newStatus == "approved" || newStatus == "delivered" || newStatus == "rejected")
                    {
                        ord["status"] = newStatus;
                        ord["updatedAt"] = DateTime.UtcNow.ToString("o");
                        _db.AddLog(adminName, adminEmail, "Market buyurtmasi yangilandi: " + newStatus, JsonHelper.Str(ord, "code") + " — " + JsonHelper.Str(ord, "studentName"));
                    }
                    SendJson(stream, 200, ord);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            // Admin Settings & Logs
            if (path == "/api/admin/settings" && method == "GET")
            {
                _db.EnterRead();
                try
                {
                    var safe = new Dictionary<string, object>(_db.Settings);
                    safe.Remove("jwtSecret");
                    SendJson(stream, 200, safe);
                }
                finally { _db.ExitRead(); }
                return;
            }

            if (path == "/api/admin/settings" && method == "PUT")
            {
                var body = JsonHelper.DeserializeDict(req.Body);
                _db.EnterWrite();
                try
                {
                    string[] keys = { "siteTitle", "universityName", "heroTitle", "heroSubtitle", "contactPhone", "contactEmail", "telegramUrl", "address" };
                    foreach (var k in keys)
                    {
                        if (body.ContainsKey(k)) _db.Settings[k] = JsonHelper.Str(body, k);
                    }
                    if (body.ContainsKey("faculties")) _db.Settings["faculties"] = JsonHelper.StrList(body, "faculties");
                    _db.AddLog(adminName, adminEmail, "Tizim sozlamalari yangilandi", "Asosiy ma'lumotlar saqlandi");
                    var safe = new Dictionary<string, object>(_db.Settings);
                    safe.Remove("jwtSecret");
                    SendJson(stream, 200, safe);
                }
                finally { _db.ExitWrite(); }
                return;
            }

            if (path == "/api/admin/logs" && method == "GET")
            {
                _db.EnterRead();
                try { SendJson(stream, 200, _db.Logs); }
                finally { _db.ExitRead(); }
                return;
            }

            SendError(stream, 404, "Admin marshruti topilmadi.");
        }
    }
}
