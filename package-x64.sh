#!/usr/bin/env bash
# Build from a clean checkout with the .NET 8 SDK and NSIS 3.
set -euo pipefail
cd "$(dirname "$0")"
if [[ -e portable ]]; then
    echo "Use a clean checkout to avoid bundling stale files." >&2
    exit 1
fi
for project in WinUpdateHelper BulkCrapUninstaller BCU-console UniversalUninstaller UninstallerAutomatizer StoreAppHelper SteamHelper OculusHelper ScriptHelper; do
    dotnet publish "source/$project" -c Release -r win-x64 --self-contained true \
        -p:EnableWindowsTargeting=true -p:RunAnalyzers=false -p:DebugType=None -o "$PWD/portable"
done
runtime=$(python3 -c 'import json; print(next(x["version"] for x in json.load(open("portable/BCUninstaller.runtimeconfig.json"))["runtimeOptions"]["includedFrameworks"] if x["name"]=="Microsoft.NETCore.App"))')
cp "${NUGET_PACKAGES:-$HOME/.nuget/packages}/microsoft.netcore.app.runtime.win-x64/$runtime/"{THIRD-PARTY-NOTICES,LICENSE}.TXT portable/
makensis portable.nsi
sha256sum Uninstaller-Pro-Max-x64.exe >SHA256SUMS
