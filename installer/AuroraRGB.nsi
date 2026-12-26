Unicode True
!include "MUI2.nsh"

Name "Aurora RGB"
OutFile "AuroraRGB-Setup.exe"
InstallDir "$PROGRAMFILES64\AuroraRGB"
InstallDirRegKey HKLM "Software\AuroraRGB" "InstallDir"
RequestExecutionLevel admin

VIProductVersion "1.0.0.0"
VIAddVersionKey "ProductName" "Aurora RGB"
VIAddVersionKey "CompanyName" "Aurora RGB contributors"
VIAddVersionKey "FileDescription" "Aurora RGB Setup"
VIAddVersionKey "FileVersion" "1.0.0.0"
VIAddVersionKey "LegalCopyright" "(c) 2026 Aurora RGB contributors"

!define MUI_ICON "..\assets\aurora-icon.ico"
!define MUI_UNICON "..\assets\aurora-icon.ico"
Icon "..\assets\aurora-icon.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\AuroraRGB.exe"
!define MUI_FINISHPAGE_RUN_TEXT "运行 Aurora RGB"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "SimpChinese"

Section "Aurora RGB" SecMain
  SetOutPath "$INSTDIR"
  SetRegView 64
  File /r /x "Program.cs" /x "app.manifest" "..\release\AuroraRGB\*.*"
  WriteRegStr HKLM "Software\AuroraRGB" "InstallDir" "$INSTDIR"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "DisplayName" "Aurora RGB"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "DisplayVersion" "1.0.0"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "Publisher" "Aurora RGB contributors"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "DisplayIcon" "$INSTDIR\AuroraRGB.exe"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "NoModify" 1
  WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB" "NoRepair" 1

  RMDir /r "$SMPROGRAMS\Aurora RGB"
  CreateDirectory "$SMPROGRAMS\Aurora RGB"
  CreateShortCut "$SMPROGRAMS\Aurora RGB\Aurora RGB.lnk" "$INSTDIR\AuroraRGB.exe"
  CreateShortCut "$SMPROGRAMS\Aurora RGB\卸载 Aurora RGB.lnk" "$INSTDIR\Uninstall.exe"
  CreateShortCut "$DESKTOP\Aurora RGB.lnk" "$INSTDIR\AuroraRGB.exe"
  nsExec::ExecToLog 'schtasks /Create /TN "AuroraRGB" /TR "\"$INSTDIR\AuroraRGB.exe\" --autostart" /SC ONLOGON /RL HIGHEST /RU "$%USERDOMAIN%\$%USERNAME%" /IT /F /DELAY 0000:20'
SectionEnd

Section "Uninstall"
  SetRegView 64
  Delete "$DESKTOP\Aurora RGB.lnk"
  Delete "$SMPROGRAMS\Aurora RGB\Aurora RGB.lnk"
  Delete "$SMPROGRAMS\Aurora RGB\卸载 Aurora RGB.lnk"
  RMDir "$SMPROGRAMS\Aurora RGB"
  nsExec::ExecToLog 'schtasks /Delete /TN "AuroraRGB" /F'
  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\AuroraRGB"
  DeleteRegKey HKLM "Software\AuroraRGB"
  RMDir /r "$INSTDIR"
SectionEnd
