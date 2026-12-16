#!/usr/bin/env python3
"""Isolated runtime smoke test. Pass a test face JPEG as the first argument."""
import base64
import csv
import io
import json
import os
import signal
import shutil
import socket
import struct
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
FACE = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else None
if not FACE or not FACE.is_file():
    sys.exit("Usage: python3 tests/ubuntu_smoke.py /path/to/test-face.jpg")


def free_port():
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        return sock.getsockname()[1]


def request(base, path, body=None, token=None, method=None):
    data = None if body is None else json.dumps(body).encode()
    headers = {} if data is None else {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = "Bearer " + token
    with urllib.request.urlopen(urllib.request.Request(base + path, data=data, headers=headers, method=method), timeout=30) as response:
        return response.status, response.read(), response.headers


def snapshot(action, source, destination, error=None):
    proc = subprocess.run([sys.executable, ROOT / "server/snapshot.py", action, source, destination],
                          capture_output=True, timeout=30)
    if error:
        assert proc.returncode and error in proc.stderr, proc.stderr
    else:
        assert not proc.returncode, proc.stderr


def fresh_production_checks(root, env, client, admin, ports, temp):
    runtime = temp / "fresh-runtime"
    (runtime / "data").mkdir(parents=True)
    (runtime / "uploads").mkdir()
    binary = ["dotnet", "server/bin/Debug/net10.0/UrduYoshlarServer.dll"]
    password = base64.b64encode(os.urandom(24)).decode()
    production = dict(env, URDU_ENV="production", URDU_RUNTIME_DIR=str(runtime),
                      JWT_SECRET=base64.b64encode(os.urandom(32)).decode(),
                      URDU_ADMIN_NAME="First Admin", URDU_ADMIN_EMAIL="first@example.org",
                      URDU_ADMIN_PASSWORD=password)
    def initialize(overrides=None):
        return subprocess.run(binary + ["--init-production"], cwd=root, env=dict(production, **(overrides or {})), capture_output=True, timeout=30)
    partial = data_marker = runtime / "data" / "events.json"
    partial.write_text('[{"id":"preserve"}]')
    assert initialize().returncode != 0 and partial.read_text() == '[{"id":"preserve"}]'
    partial.unlink()
    failed = initialize({"URDU_ADMIN_PASSWORD": "short"})
    assert failed.returncode and not list((runtime / "data").glob("*.json"))
    result = initialize()
    assert result.returncode == 0, result.stderr
    assert password.encode() not in result.stdout + result.stderr
    data = runtime / "data"
    users = json.loads((data / "users.json").read_text())
    assert len(users) == 1 and users[0]["email"] == "first@example.org" and users[0]["role"] == "superadmin"
    assert password not in (data / "users.json").read_text()
    for path in data.glob("*.json"):
        if path.name not in ("users.json", "settings.json"):
            assert json.loads(path.read_text()) == []
    before = {p.name: p.read_bytes() for p in data.glob("*.json")}
    assert initialize().returncode != 0
    assert before == {p.name: p.read_bytes() for p in data.glob("*.json")}
    assert "jwtSecret" not in (data / "settings.json").read_text()
    runtime_env = dict(production)
    for name in ("URDU_ADMIN_PASSWORD", "URDU_ADMIN_EMAIL", "URDU_ADMIN_NAME"):
        runtime_env.pop(name)
    for _ in range(2):
        proc = subprocess.Popen(binary + ports, env=runtime_env, cwd=root, stdout=subprocess.DEVNULL)
        try:
            for attempt in range(100):
                assert proc.poll() is None
                try:
                    request(client, "/api/health")
                    break
                except OSError:
                    time.sleep(0.1)
            else:
                raise RuntimeError("Fresh production startup timed out")
            token = json.loads(request(admin, "/api/auth/login", {"email": "first@example.org", "password": password})[1])["token"]
            assert json.loads(request(client, "/api/me", token=token)[1])["role"] == "superadmin"
        finally:
            proc.terminate()
            proc.wait(timeout=10)
    print("Fresh production initialization, safe retry and restart login: passed")


def production_checks(root, env, client, admin, ports, runtime):
    binary = ["dotnet", "server/bin/Debug/net10.0/UrduYoshlarServer.dll"]
    production = dict(env, URDU_ENV="production", URDU_RUNTIME_DIR=str(runtime))
    settings = runtime / "data/settings.json"
    legacy = base64.b64encode(os.urandom(32)).decode()
    settings.write_text(json.dumps(dict(json.loads(settings.read_text()), jwtSecret=legacy)))

    def run(args, key, message=None, **extra):
        result = subprocess.run(binary + args, env=dict(production, JWT_SECRET=key, **extra),
                                cwd=root, capture_output=True, timeout=20)
        output = result.stdout + result.stderr
        if message:
            assert result.returncode and message in output, output
        else:
            assert result.returncode == 0, output
        assert len(key) < 16 or key.encode() not in output

    key = base64.b64encode(os.urandom(32)).decode()
    password = base64.b64encode(os.urandom(24)).decode()
    run(ports, "", b"JWT_SECRET")
    run(ports, "weak", b"JWT_SECRET")
    run(ports, legacy, b"Rotate")
    run(ports, key, b"prepare-production")
    run(["--prepare-production"], key, b"URDU_ADMIN_PASSWORD")
    assert legacy in settings.read_text()
    run(["--prepare-production"], key, URDU_ADMIN_PASSWORD=password)
    assert "jwtSecret" not in settings.read_text()
    assert all(key not in f.read_text() for f in runtime.glob("data/*.json"))
    users = json.loads((runtime / "data/users.json").read_text())
    assert any(u["status"] == "blocked" and not u["passwordHash"] for u in users)
    previous = None
    for secret in (key, base64.b64encode(os.urandom(32)).decode()):
        proc = subprocess.Popen(binary + ports, env=dict(production, JWT_SECRET=secret),
                                cwd=root, stdout=subprocess.DEVNULL)
        try:
            for _ in range(100):
                assert proc.poll() is None
                try:
                    request(client, "/api/health")
                    break
                except OSError:
                    time.sleep(0.1)
            else:
                raise RuntimeError("Production startup timed out")
            snapshot("backup", runtime, runtime.parent / "busy", b"Stop the server")
            if previous:
                try:
                    request(client, "/api/me", token=previous)
                    raise AssertionError("Old session still active")
                except urllib.error.HTTPError as error:
                    assert error.code == 401
            auth = request(admin, "/api/auth/login", {"email": "admin@urdu.uz", "password": password})
            previous = json.loads(auth[1])["token"]
            assert json.loads(request(client, "/api/me", token=previous)[1])["role"] == "superadmin"
            assert request(client, "/api/auth/login", {"email": "test@example.org", "password": "testpass123"})[0] == 200
        finally:
            proc.terminate()
            proc.wait(timeout=10)
    print("Production migration, admin and user login, JWT rotation: passed")


with tempfile.TemporaryDirectory(prefix="urdu-smoke-") as temporary:
    root = Path(temporary) / "project"
    for directory in ("client", "admin", "server"):
        shutil.copytree(ROOT / directory, root / directory, ignore=shutil.ignore_patterns("data", "uploads", "bin", "obj"))
    shutil.copytree(ROOT / "tests/json_compat", root / "tests/json_compat", ignore=shutil.ignore_patterns("bin", "obj"))
    client_port, admin_port = free_port(), free_port()
    while client_port == admin_port:
        admin_port = free_port()
    client = f"http://127.0.0.1:{client_port}"
    admin = f"http://127.0.0.1:{admin_port}"
    env = dict(os.environ, URDU_ENV="development", CORS_ALLOWED_ORIGINS="https://allowed.example", PUBLIC_CLIENT_URL="https://volunteers.example.edu/",
               CLIENT_PORT=str(client_port), ADMIN_PORT=str(admin_port))
    for name in ("JWT_SECRET", "URDU_RUNTIME_DIR", "URDU_ADMIN_PASSWORD"):
        env.pop(name, None)
    command = ["dotnet", "run", "--project", "server/UrduYoshlarServer.csproj", "--", str(client_port), str(admin_port)]
    with open(root / "server.log", "w+") as log:
        server = subprocess.Popen(["sh", "server/run-server.sh"], cwd=root, env=env, stdout=log,
                                  stderr=subprocess.STDOUT, start_new_session=True)
        try:
            for _ in range(180):
                if server.poll() is not None:
                    log.seek(0)
                    raise RuntimeError("Server exited before startup:\n" + log.read())
                try:
                    if json.loads(request(client, "/api/health")[1])["status"] == "ok":
                        break
                except (OSError, ValueError):
                    time.sleep(1)
            else:
                raise RuntimeError("Server did not start in time")

            subprocess.run(["dotnet", "run", "--project", "tests/json_compat/JsonCompat.csproj", "--",
                            str(root / "server/data")], cwd=root, check=True)
            public = json.loads(request(client, "/api/public/bootstrap")[1])
            fields = {"fullName", "faculty", "course", "avatarUrl", "hours", "coins"}
            assert public["topVolunteers"] and "jwtSecret" not in public["settings"]
            assert all(row.keys() <= fields for row in public["topVolunteers"])
            rating = json.loads(request(client, "/api/rating")[1])
            assert rating and all(row.keys() <= fields | {"rank", "position", "eventsCount"} for row in rating)
            # Header terminator begins exactly at the 16 KiB limit.
            prefix = b"GET /api/health HTTP/1.1\r\nHost: x\r\nX: "
            for length, accepted in ((16384, True), (16385, False)):
                with socket.create_connection(("127.0.0.1", client_port), timeout=5) as header:
                    header.sendall(prefix + b"a" * (length - len(prefix)) + b"\r\n\r\n")
                    try:
                        response = header.recv(256)
                    except ConnectionResetError:
                        response = b""
                    assert response.startswith(b"HTTP/1.1 200") if accepted else not response
            # Encoded traversal and symlinks must not expose files outside public roots.
            secret = root / "server" / "secret-test.txt"
            secret.write_text("private")
            (root / "client" / "linked-test.txt").symlink_to(secret)
            (root / "client" / "linked-dir").symlink_to(root / "server", target_is_directory=True)
            for path in ("/%2e%2e/server/secret-test.txt", "/linked-test.txt", "/linked-dir/secret-test.txt"):
                try:
                    request(client, path)
                    raise AssertionError("Static traversal accepted: " + path)
                except urllib.error.HTTPError as error:
                    assert error.code == 403
            # A body exactly at the limit must be accepted and dispatched.
            with socket.create_connection(("127.0.0.1", client_port), timeout=15) as boundary:
                boundary.sendall(b"POST /api/unknown HTTP/1.1\r\nHost: x\r\nContent-Length: 8388608\r\n\r\n")
                boundary.sendall(b" " * 8388608)
                assert boundary.recv(256).startswith(b"HTTP/1.1 401")
            # Malformed and oversized requests must not reach application handlers.
            for raw in (b"POST /api/messages HTTP/1.1\r\nHost: x\r\nContent-Length: 8388609\r\n\r\n",
                        b"POST /api/messages HTTP/1.1\r\nHost: x\r\nContent-Length: 1\r\nContent-Length: 2\r\n\r\n",
                        b"POST /api/messages HTTP/1.1\r\nHost: x\r\nTransfer-Encoding: chunked\r\n\r\n",
                        b"GET / HTTP/1.1\r\nX: " + b"a" * 17000):
                with socket.create_connection(("127.0.0.1", client_port), timeout=5) as sock:
                    sock.sendall(raw)
                    try:
                        assert not sock.recv(256)
                    except ConnectionResetError:
                        pass
            # Bytes arriving periodically must not extend the total deadline.
            with socket.create_connection(("127.0.0.1", client_port), timeout=5) as slow:
                slow.settimeout(4)
                slow.sendall(b"GET / HTTP/1.1\r\nHost: x\r\nX: ")
                started = time.monotonic()
                while time.monotonic() - started < 32:
                    time.sleep(3)
                    try:
                        slow.sendall(b"a")
                    except OSError:
                        break
                try:
                    assert not slow.recv(256)
                except ConnectionResetError:
                    pass
                assert time.monotonic() - started < 36
            # Occupy all request slots with incomplete headers, then release them.
            held = []
            try:
                for _ in range(64):
                    sock = socket.create_connection(("127.0.0.1", client_port), timeout=5)
                    sock.sendall(b"GET / HTTP/1.1\r\nHost: x\r\n")
                    held.append(sock)
                time.sleep(1)
                with socket.create_connection(("127.0.0.1", client_port), timeout=5) as excess:
                    excess.sendall(b"GET / HTTP/1.1\r\nHost: x\r\n\r\n")
                    try:
                        assert not excess.recv(256)
                    except ConnectionResetError:
                        pass
            finally:
                for sock in held:
                    sock.close()
            for _ in range(30):
                try:
                    if request(client, "/api/health")[0] == 200:
                        break
                except OSError:
                    time.sleep(0.1)
            else:
                raise AssertionError("Request slots were not released")
            for origin, allowed in (("https://allowed.example", True), ("https://evil.example", False)):
                with urllib.request.urlopen(urllib.request.Request(client + "/api/health", headers={"Origin": origin})) as response:
                    assert (response.headers.get("Access-Control-Allow-Origin") == origin) == allowed
            assert request(client, "/")[0] == 200
            assert request(admin, "/")[0] == 200
            assert json.loads(request(admin, "/api/public/config")[1])["clientUrl"] == env["PUBLIC_CLIENT_URL"]
            face = "data:image/jpeg;base64," + base64.b64encode(FACE.read_bytes()).decode()
            logo = "data:image/jpeg;base64," + base64.b64encode((root / "client/assets/urdu-logo.jpg").read_bytes()).decode()
            assert json.loads(request(client, "/api/face-check", {"base64Data": face})[1])["isHuman"] is True
            assert json.loads(request(client, "/api/face-check", {"base64Data": logo})[1])["isHuman"] is False
            registration = {"fullName": "Test Student", "email": "test@example.org", "password": "testpass123",
                            "faculty": "Test", "course": "1", "phone": "998901234567", "avatarData": face}
            try:
                request(client, "/api/auth/register", dict(registration, avatarData=logo))
                raise AssertionError("Registration accepted a non-face image")
            except urllib.error.HTTPError as error:
                assert error.code == 400
            status, payload, _ = request(client, "/api/auth/register", registration)
            assert status == 201
            token = json.loads(payload)["token"]
            assert json.loads(request(client, "/api/me", token=token)[1])["email"] == registration["email"]
            assert request(client, "/api/auth/login", {"email": "test@example.org", "password": "testpass123"})[0] == 200
            status, uploaded, _ = request(client, "/api/upload", {"base64Data": face, "fileName": "face.jpg", "requireFace": True}, token)
            assert status == 201
            avatar_url = json.loads(uploaded)["url"]
            assert json.loads(request(client, "/api/me", {"avatarUrl": avatar_url}, token, "PUT")[1])["avatarUrl"] == avatar_url
            for invalid in ("https://evil.example/avatar.jpg", "/uploads/../data/users.json", "/uploads/missing.jpg"):
                try:
                    request(client, "/api/me", {"avatarUrl": invalid}, token, "PUT")
                    raise AssertionError("Invalid avatar URL accepted")
                except urllib.error.HTTPError as error:
                    assert error.code == 400
            try:
                request(client, "/api/upload", {"base64Data": logo, "fileName": "logo.jpg", "requireFace": False}, token)
                raise AssertionError("A non-face avatar was accepted")
            except urllib.error.HTTPError as error:
                assert error.code == 400
            try:
                request(client, "/api/upload", {"base64Data": base64.b64encode(b"x" * 200).decode(), "fileName": "fake.jpg", "requireFace": False}, token)
                raise AssertionError("Invalid image accepted")
            except urllib.error.HTTPError as error:
                assert error.code == 400
            admin_login = json.loads(request(client, "/api/auth/login", {"email": "admin@urdu.uz", "password": "Admin2026!"})[1])
            admin_token = admin_login["token"]
            assert request(client, "/api/upload", {"base64Data": logo, "fileName": "logo.jpg", "requireFace": False}, admin_token)[0] == 201
            user_id = json.loads(request(client, "/api/me", token=token)[1])["id"]
            role_url = "/api/admin/users/" + user_id
            def expect_status(expected, call):
                try:
                    call()
                    raise AssertionError("Expected HTTP " + str(expected))
                except urllib.error.HTTPError as error:
                    assert error.code == expected
            expect_status(403, lambda: request(client, role_url, {"role": "superadmin"}, token, "PUT"))
            expect_status(400, lambda: request(client, role_url, {"role": "invalid"}, admin_token, "PUT"))
            assert request(client, role_url, {"role": "admin"}, admin_token, "PUT")[0] == 200
            expect_status(403, lambda: request(client, role_url, {"role": "superadmin"}, token, "PUT"))
            assert request(client, role_url, {"role": "student"}, admin_token, "PUT")[0] == 200
            request(client, role_url, {"status": "blocked"}, admin_token, "PUT")
            expect_status(403, lambda: request(client, "/api/auth/login", {"email": registration["email"], "password": registration["password"]}))
            expect_status(401, lambda: request(client, "/api/me", token=token))
            request(client, role_url, {"status": "active"}, admin_token, "PUT")
            news = json.loads(request(client, "/api/admin/news", {"title": "Test news", "body": "Body", "published": True}, admin_token)[1])
            assert any(n["id"] == news["id"] for n in json.loads(request(client, "/api/public/bootstrap")[1])["news"])
            request(client, "/api/admin/news/" + news["id"], {"title": "Updated"}, admin_token, "PUT")
            request(client, "/api/admin/news/" + news["id"], token=admin_token, method="DELETE")
            resource = json.loads(request(client, "/api/admin/resources", {"title": "Guide", "content": "Test"}, admin_token)[1])
            assert any(x["id"] == resource["id"] for x in json.loads(request(client, "/api/public/bootstrap")[1])["resources"])
            request(client, "/api/admin/resources/" + resource["id"], token=admin_token, method="DELETE")
            msg = json.loads(request(client, "/api/messages", {"subject": "Test", "body": "Hello", "senderName": "Tester", "senderEmail": "t@example.org"})[1])
            assert any(x["id"] == msg["id"] for x in json.loads(request(client, "/api/admin/messages", token=admin_token)[1]))
            request(client, "/api/admin/messages/" + msg["id"] + "/reply", {"reply": "Answer"}, admin_token, "PUT")
            dangerous = '=SUM(1,2) "quoted"\nsecond line'
            assert request(client, role_url, {"fullName": dangerous, "faculty": "+1,2"}, admin_token, "PUT")[0] == 200
            exported = request(client, "/api/admin/users/export", token=admin_token)[1].decode("utf-8-sig")
            rows = list(csv.reader(io.StringIO(exported, newline="")))
            row = next(row for row in rows if row[0] == user_id)
            assert len(row) == len(rows[0]) == 11 and row[1] == "'" + dangerous and row[4] == "'+1,2"
            for bad in ({"hours": -1}, {"coins": "abc"}, {"capacity": 1.5}, {"status": "unknown"}):
                payload = dict(title="Validation test", **bad)
                expect_status(400, lambda: request(client, "/api/admin/events", payload, admin_token))
            event = json.loads(request(client, "/api/admin/events", {"title": "Validation test", "hours": 0, "coins": 0, "capacity": 0, "status": "closed"}, admin_token)[1])
            for bad in ({"hours": -1}, {"coins": "abc"}, {"capacity": -1}, {"status": "unknown"}):
                expect_status(400, lambda: request(client, "/api/admin/events/" + event["id"], bad, admin_token, "PUT"))
            event = json.loads(request(client, "/api/admin/events", {"title": "Zero reward", "hours": 0, "coins": 7, "capacity": 10, "status": "open"}, admin_token)[1])
            app = json.loads(request(client, "/api/events/" + event["id"] + "/apply", {}, token)[1])
            public_events = json.loads(request(client, "/api/public/bootstrap")[1])["events"]
            assert next(x for x in public_events if x["id"] == event["id"])["registeredCount"] == 1
            app_url = "/api/admin/applications/" + app["id"]
            before_certs = len(json.loads(request(client, "/api/me/certificates", token=token)[1]))
            before = json.loads(request(client, "/api/me", token=token)[1])
            assert request(client, app_url, {"status": "approved"}, admin_token, "PUT")[0] == 200
            assert request(client, app_url, {"status": "completed"}, admin_token, "PUT")[0] == 200
            after = json.loads(request(client, "/api/me", token=token)[1])
            assert after["coins"] == before["coins"] + 7 and after["eventsCount"] == before["eventsCount"] + 1
            assert request(client, app_url, {"status": "completed"}, admin_token, "PUT")[0] == 200
            expect_status(400, lambda: request(client, app_url, {"status": "approved"}, admin_token, "PUT"))
            assert json.loads(request(client, "/api/me", token=token)[1])["coins"] == after["coins"]
            assert len(json.loads(request(client, "/api/me/certificates", token=token)[1])) == before_certs + 1
            request(client, "/api/admin/users/" + user_id + "/reward", {"coins": 100}, admin_token)
            item = json.loads(request(client, "/api/admin/market", {"title": "Test", "price": 10, "stock": 3}, admin_token)[1])
            buy = "/api/market/" + item["id"] + "/buy"
            coins = json.loads(request(client, "/api/me", token=token)[1])["coins"]
            first = json.loads(request(client, buy, {}, token)[1])["order"]
            request(client, "/api/orders/" + first["id"], token=token, method="DELETE")
            assert json.loads(request(client, "/api/me", token=token)[1])["coins"] == coins
            second = json.loads(request(client, buy, {}, token)[1])["order"]
            assert first["code"] != second["code"]
            order_url = "/api/admin/orders/" + second["id"]
            request(client, order_url, {"status": "rejected"}, admin_token, "PUT")
            request(client, order_url, {"status": "rejected"}, admin_token, "PUT")
            expect_status(400, lambda: request(client, order_url, {"status": "delivered"}, admin_token, "PUT"))
            assert json.loads(request(client, "/api/me", token=token)[1])["coins"] == coins
            third = json.loads(request(client, buy, {}, token)[1])["order"]
            order_url = "/api/admin/orders/" + third["id"]
            request(client, order_url, {"status": "approved"}, admin_token, "PUT")
            request(client, order_url, {"status": "delivered"}, admin_token, "PUT")
            expect_status(400, lambda: request(client, order_url, {"status": "rejected"}, admin_token, "PUT"))
            assert json.loads(request(client, "/api/me", token=token)[1])["coins"] == coins - 10
            market = json.loads(request(client, "/api/admin/market", token=admin_token)[1])
            assert next(x for x in market if x["id"] == item["id"])["stock"] == 2
            certificates = json.loads((root / "server/data/certificates.json").read_text(encoding="utf-8-sig"))
            code = certificates[0]["code"]
            assert json.loads(request(client, "/api/certificates/verify?code=" + code)[1])["code"] == code
            status, png, headers = request(client, "/api/certificates/render?code=" + code + "&download=1")
            assert status == 200 and headers.get_content_type() == "image/png"
            assert headers.get("Content-Disposition", "").startswith("attachment;")
            assert png[:8] == b"\x89PNG\r\n\x1a\n" and struct.unpack(">II", png[16:24]) == (3508, 2480)
            assert png[37:41] == b"pHYs" and struct.unpack(">IIB", png[41:50]) == (11811, 11811, 1)
            if shutil.which("zbarimg") and shutil.which("rsvg-convert"):
                qr_svg = request(client, "/api/certificates/qr?code=" + code)[1]
                svg_path, qr_path, cert_path = root / "qr.svg", root / "qr.png", root / "certificate.png"
                svg_path.write_bytes(qr_svg)
                cert_path.write_bytes(png)
                subprocess.run(["rsvg-convert", "-w", "500", "-h", "500", "-o", str(qr_path), str(svg_path)], check=True)
                expected = "https://volunteers.example.edu/?cert=" + code + "#verify"
                for picture in (qr_path, cert_path):
                    result = subprocess.run(["zbarimg", "--quiet", "--raw", str(picture)], capture_output=True, text=True, check=True)
                    assert result.stdout.strip() == expected, (picture, result.stdout)
                print("SVG and A4 PNG QR scan: passed")
            output = os.environ.get("URDU_TEST_CERT_OUT")
            if output:
                Path(output).write_bytes(png)
            # Repeated bad logins are rate limited, independently of other routes.
            seen = []
            for _ in range(22):
                try:
                    request(client, "/api/auth/login", {"email": "missing@example.org", "password": "bad"})
                except urllib.error.HTTPError as error:
                    seen.append(error.code)
            assert 401 in seen and 429 in seen
            assert request(client, "/api/health")[0] == 200
            for route, limit in (("/api/messages", 20), ("/api/face-check", 30)):
                statuses = []
                for _ in range(limit + 1):
                    try:
                        request(client, route, {})
                    except urllib.error.HTTPError as error:
                        statuses.append(error.code)
                assert 400 in statuses and 429 in statuses
            (root / "server/haarcascade_frontalface_default.xml").unlink()
            missing_model = subprocess.run(command[:2] + ["--no-build"] + command[2:], cwd=root, env=env,
                                           stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=30)
            assert missing_model.returncode != 0 and b"Face detector model missing" in missing_model.stdout
            print("Ubuntu smoke: portals, URL config, face/non-face, registration, login, certificate PNG: passed")
        finally:
            if server.poll() is None:
                os.killpg(server.pid, signal.SIGTERM)
            try:
                server.wait(timeout=10)
            except subprocess.TimeoutExpired:
                os.killpg(server.pid, signal.SIGKILL)
                server.wait()

    shutil.copy(ROOT / "server/haarcascade_frontalface_default.xml", root / "server")
    runtime = Path(temporary) / "runtime"
    source = root / "server"
    backup = runtime.parent / "backup"
    snapshot("backup", source, backup)
    snapshot("restore", backup, runtime)
    snapshot("restore", backup, runtime, b"new destination")
    for directory in ("data", "uploads"):
        for file in (source / directory).rglob("*"):
            if file.is_file() and file.name != ".lock":
                assert file.read_bytes() == (runtime / file.relative_to(source)).read_bytes()
    invalid = runtime.parent / "invalid"
    (backup / "uploads/linked").symlink_to(backup / "data/settings.json")
    snapshot("restore", backup, invalid, b"Links")
    (backup / "uploads/linked").unlink()
    (backup / "data/.transaction.json").write_text("{}")
    snapshot("restore", backup, invalid, b"journal")
    (backup / "data/.transaction.json").unlink()
    (backup / "data/users.json").write_text("[]")
    snapshot("restore", backup, invalid, b"checksum")
    assert not invalid.exists()
    print("Offline backup, byte comparison, overwrite and corruption guards: passed")
    production_checks(root, env, client, admin, command[-2:], runtime)
    fresh_production_checks(root, env, client, admin, command[-2:], Path(temporary))
