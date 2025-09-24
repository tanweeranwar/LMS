#!/usr/bin/env bash
set -euo pipefail
PROJECT_PATH=
pushd """" >/dev/null
pushd """" >/dev/null
 dotnet tool restore
 dotnet ef migrations add InitialCreate
 dotnet ef database update
popd >/dev/null
popd >/dev/null
