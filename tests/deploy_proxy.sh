#!/bin/sh
set -eu
work=$(mktemp -d)
trap 'kill ${app_pid:-} ${nginx_pid:-} 2>/dev/null || true; rm -rf "$work"' EXIT
cp -R /source/client /source/admin /source/server "$work/"
rm -rf "$work/server/data" "$work/server/uploads" "$work/server/bin" "$work/server/obj"
cd "$work"
dotnet publish server/UrduYoshlarServer.csproj -c Release -o server/publish >/dev/null
URDU_ENV=development dotnet server/publish/UrduYoshlarServer.dll 8080 8081 >app.log 2>&1 &
app_pid=$!
for i in $(seq 1 60); do curl -fsS http://127.0.0.1:8080/api/health >/dev/null 2>&1 && break; sleep 1; done
curl -fsS http://127.0.0.1:8080/api/health >/dev/null
openssl req -x509 -newkey rsa:2048 -nodes -subj /CN=volunteers.example.org -keyout "$work/key" -out "$work/cert" -days 1 >/dev/null 2>&1
sed -e "s@/etc/letsencrypt/live/volunteers.example.org/fullchain.pem@$work/cert@g" -e "s@/etc/letsencrypt/live/volunteers.example.org/privkey.pem@$work/key@g" -e "s@/etc/letsencrypt/live/admin.example.org/fullchain.pem@$work/cert@g" -e "s@/etc/letsencrypt/live/admin.example.org/privkey.pem@$work/key@g" /source/deploy/nginx.conf >/etc/nginx/sites-enabled/default
nginx -t
nginx -g 'daemon off;' >nginx.log 2>&1 &
nginx_pid=$!
sleep 1
curl -kfsS --resolve volunteers.example.org:443:127.0.0.1 --noproxy '*' https://volunteers.example.org/api/health | grep -q '"status":"ok"'
curl -kfsS --resolve admin.example.org:443:127.0.0.1 --noproxy '*' https://admin.example.org/api/health | grep -q '"status":"ok"'
curl -kfsS --resolve volunteers.example.org:443:127.0.0.1 --noproxy '*' https://volunteers.example.org/ | grep -qi 'volontyor'
curl -kfsS --resolve admin.example.org:443:127.0.0.1 --noproxy '*' https://admin.example.org/ | grep -qi 'admin'
echo 'Published application and HTTPS proxy routing: passed'
