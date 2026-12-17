Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
Name "Uninstaller Pro Max"
OutFile "Uninstaller-Pro-Max-x64.exe"
InstallDir "$LOCALAPPDATA\Uninstaller Pro Max"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 16
!define MUI_ICON "source\BulkCrapUninstaller\Resources\logo.ico"
!define MUI_DIRECTORYPAGE_TEXT_TOP "Choose a new folder for the portable app and its bundled .NET runtime. Keep the files together. Open BCUninstaller.exe to run it again."
!define MUI_DIRECTORYPAGE_TEXT_DESTINATION "Portable app folder"
!define MUI_PAGE_CUSTOMFUNCTION_LEAVE CheckDestination
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_FUNCTION LaunchApp
!define MUI_FINISHPAGE_RUN_TEXT "Open Uninstaller Pro Max"
!define MUI_FINISHPAGE_TEXT "Open BCUninstaller.exe in the folder below to start the app again.$\r$\n$\r$\n$INSTDIR"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_LANGUAGE "English"
Function .onInit
  ${IfNot} ${IsNativeAMD64}
    MessageBox MB_OK "This build requires Windows x64."
    Abort
  ${EndIf}
FunctionEnd
Function CheckDestination
  IfFileExists "$INSTDIR\*.*" 0 +3
  MessageBox MB_OK "Please choose a new folder to avoid overwriting existing files."
  Abort
FunctionEnd
Function LaunchApp
  ExecShell "open" "$INSTDIR\BCUninstaller.exe"
FunctionEnd
Section
  IfFileExists "$INSTDIR\*.*" 0 +2
  Abort
  SetOutPath "$INSTDIR"
  File /r "portable\*.*"
SectionEnd
