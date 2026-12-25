#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet ../Tools/Luban/Luban.dll -t client -c cs-newtonsoft-json -d json --conf luban.conf -x outputCodeDir=../../../Assets/Scripts/Game/Generated/Luban -x outputDataDir=../../../Assets/AddressableAssets/Remote/Configs/LubanJson
