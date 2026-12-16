<img src="source/BulkCrapUninstaller/Resources/3.png" width="64" height="64" alt="Uninstaller Pro Max app icon">

# Uninstaller Pro Max

Remove several Windows apps in one go, check what they leave behind, and review files and registry entries before deleting them.

**[Windows builds](https://github.com/koptii/Uninstaller-Pro-Max/actions/workflows/ci.yaml?query=branch%3Amaster)** · [Getting started](#getting-started) · [Preview a batch](#preview-a-batch)

Requires **Windows 10 or 11** and the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

## What should I try first?

| I want to… | Where to start |
| --- | --- |
| Free up disk space | Sort by estimated size. Check the publisher and install folder before you choose a large app. |
| Remove several apps | Select them together, choose **Uninstall** and review the list before confirming. |
| Check for leftovers | After removal, review the scan results. Leave shared files and unfamiliar registry entries alone. |
| Reuse a saved list | [Preview the matches](#preview-a-batch) in PowerShell before running the batch. |

## Getting started

1. Sign in to GitHub and open [Windows builds](https://github.com/koptii/Uninstaller-Pro-Max/actions/workflows/ci.yaml?query=branch%3Amaster). Choose a successful run on `master`.
2. Under **Artifacts**, download the ZIP beginning with `Uninstaller-Pro-Max_`. Choose **Extract All** and keep the extracted files together.
3. Open **BCUninstaller.exe** and wait for the app list to load. Back up important data before removing software.

The [source ZIP](https://github.com/koptii/Uninstaller-Pro-Max/archive/refs/heads/master.zip) is for building the app yourself.

## Preview a batch

Open PowerShell in the extracted folder. Replace the sample path with your saved uninstall list.

```powershell
.\BCU-console.exe uninstall ".\Office tools.bcul" --dry-run --max=3
```

Check the version, publisher and install path for each match. The preview skips the uninstall task. Add `/J` to see possible leftovers. Results can change after removal.

To continue with interactive confirmation, remove `--dry-run` and keep `--max=3`. The console checks the list again. Four or more matches stop the entire batch, even in unattended mode. The limit checks the count only, so review the names again.

<details>
<summary>Console safeguards and exit codes</summary>

- **1** — A preview found no matches or a command was invalid.
- **2** — An uninstall failed or was skipped. The console skips cleanup for the entire batch. Earlier removals remain in effect.
- **87** — The batch exceeded the limit or the syntax was invalid. Check for misspelled switches, repeated limits or numeric cleanup levels.
- **1223** — You cancelled the operation.

Run `.\BCU-console.exe help` for all options. The [upstream manual](doc/BCU_manual.html) covers the desktop tools.

</details>

<details>
<summary>Build and test on Windows</summary>

Open [BulkCrapUninstaller.sln](source/BulkCrapUninstaller.sln) in Visual Studio 2022 with the .NET desktop and C++ desktop workloads. Restore packages and build **Release / Any CPU**. The Windows build uses COM interop and requires Visual Studio MSBuild.

Use Test Explorer to run [the tests](source/BulkCrapUninstallerTests), including the [console option checks](source/BulkCrapUninstallerTests/UninstallOptionsTests.cs). The [Windows workflow](.github/workflows/ci.yaml) contains the build and test commands.

</details>

## Credits and license

Uninstaller Pro Max builds on [Bulk Crap Uninstaller by Klocman and contributors](https://github.com/Klocman/Bulk-Crap-Uninstaller). This fork adds batch limits, stricter console options, detailed previews and cleanup safeguards. It keeps the original executable names for compatibility.

[Apache 2.0 license](Licence.txt) · [Notices](NOTICE) · [Privacy policy](PrivacyPolicy.txt)
