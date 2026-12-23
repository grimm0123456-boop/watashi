Unicode true
!include "MUI2.nsh"
Name "Veil"
OutFile "out\Veil-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\Veil"
RequestExecutionLevel user
SetCompressor /SOLID lzma
Icon "Veil.ico"
UninstallIcon "Veil.ico"
VIProductVersion "0.1.0.0"
VIAddVersionKey "ProductName" "Veil"
VIAddVersionKey "FileDescription" "Veil Setup"
VIAddVersionKey "FileVersion" "0.1.0"
VIAddVersionKey "LegalCopyright" "Veil"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Veil.exe"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Russian"
Section
 SetShellVarContext current
 SetOutPath "$INSTDIR"
 File "Veil.exe"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 CreateShortcut "$DESKTOP\Veil.lnk" "$INSTDIR\Veil.exe"
 CreateShortcut "$SMPROGRAMS\Veil.lnk" "$INSTDIR\Veil.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeilPlanner" "DisplayName" "Veil"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeilPlanner" "DisplayVersion" "0.1.0"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeilPlanner" "DisplayIcon" "$INSTDIR\Veil.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeilPlanner" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
 SetShellVarContext current
 Delete "$DESKTOP\Veil.lnk"
 Delete "$SMPROGRAMS\Veil.lnk"
 Delete "$INSTDIR\Veil.exe"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
 DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\VeilPlanner"
SectionEnd