#!/bin/sh
set -eu

root_dir=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
cd "$root_dir"
exec dotnet run --project server/UrduYoshlarServer.csproj --no-launch-profile -- "${CLIENT_PORT:-8080}" "${ADMIN_PORT:-8081}"
