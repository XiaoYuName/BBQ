@echo off
setlocal
pushd "%~dp0"
dotnet "..\Tools\Luban\Luban.dll" -t client -c cs-newtonsoft-json -d json --conf "luban.conf" -x outputCodeDir="..\..\..\Assets\Scripts\Game\Generated\Luban" -x outputDataDir="..\..\..\Assets\AddressableAssets\Remote\Configs\LubanJson"
set "RESULT=%ERRORLEVEL%"
popd
exit /b %RESULT%
