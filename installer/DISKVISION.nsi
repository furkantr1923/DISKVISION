; DISKVISION Kurulum Betiği (NSIS 3, Unicode)
; Kullanıcı bazlı kurulum: yönetici izni gerektirmez, hizmet veya başlangıç kaydı eklemez.

Unicode true
ManifestDPIAware true

!ifndef VERSION
  !define VERSION "1.0.0"
!endif
!ifndef PUBLISH_DIR
  !define PUBLISH_DIR "..\build\publish"
!endif
!ifndef OUT_FILE
  !define OUT_FILE "..\build\DISKVISION-Setup-${VERSION}.exe"
!endif

!define APP_NAME "DISKVISION"
!define APP_EXE "DISKVISION.exe"
!define PUBLISHER "Furkan"
!define UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_NAME}"
!define RUNTIME_URL "https://dotnet.microsoft.com/download/dotnet/10.0"

Name "${APP_NAME}"
OutFile "${OUT_FILE}"
InstallDir "$LOCALAPPDATA\Programs\${APP_NAME}"
InstallDirRegKey HKCU "${UNINST_KEY}" "InstallLocation"
RequestExecutionLevel user
SetCompressor /SOLID lzma
BrandingText "${APP_NAME} ${VERSION}"

VIProductVersion "${VERSION}.0"
VIAddVersionKey /LANG=1055 "ProductName" "${APP_NAME}"
VIAddVersionKey /LANG=1055 "CompanyName" "${PUBLISHER}"
VIAddVersionKey /LANG=1055 "FileDescription" "${APP_NAME} Kurulum"
VIAddVersionKey /LANG=1055 "FileVersion" "${VERSION}"
VIAddVersionKey /LANG=1055 "ProductVersion" "${VERSION}"
VIAddVersionKey /LANG=1055 "LegalCopyright" "© 2026 ${PUBLISHER}"

!include "MUI2.nsh"
!include "FileFunc.nsh"

!define MUI_ICON "..\assets\diskvision.ico"
!define MUI_UNICON "..\assets\diskvision.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TEXT "Bu sihirbaz DISKVISION ${VERSION} uygulamasını bilgisayarınıza kuracaktır.$\r$\n$\r$\nDISKVISION; disk bilgilerini, depolama kullanımını ve performansı gösteren, güvenli geçici dosya temizliği yapan ücretsiz ve çevrimdışı bir araçtır.$\r$\n$\r$\nKurulum yönetici izni gerektirmez, arka plan hizmeti veya başlangıç kaydı eklemez."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${APP_EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "DISKVISION'ı başlat"
!define MUI_COMPONENTSPAGE_NODESC

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "Turkish"

Function .onInit
  SetShellVarContext current
  Call CheckDesktopRuntime
FunctionEnd

; .NET 10 Masaüstü Çalışma Zamanı denetimi (yalnızca yerel dosya/kayıt kontrolü; internete bağlanılmaz).
Function CheckDesktopRuntime
  FindFirst $0 $1 "$PROGRAMFILES64\dotnet\shared\Microsoft.WindowsDesktop.App\10.*"
  FindClose $0
  StrCmp $1 "" 0 found

  StrCpy $2 0
  loop:
    EnumRegValue $3 HKLM "SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App" $2
    StrCmp $3 "" missing
    StrCpy $4 $3 3
    StrCmp $4 "10." found
    IntOp $2 $2 + 1
    Goto loop

  missing:
    MessageBox MB_YESNO|MB_ICONINFORMATION "DISKVISION'ın çalışması için Microsoft .NET 10 Masaüstü Çalışma Zamanı (x64) gereklidir ve bu bilgisayarda bulunamadı.$\r$\n$\r$\nKurulum devam edecek. Çalışma zamanının resmi indirme sayfası şimdi açılsın mı?" /SD IDNO IDNO found
    ExecShell "open" "${RUNTIME_URL}"
  found:
FunctionEnd

Section "DISKVISION (gerekli)" SecMain
  SectionIn RO
  SetOutPath "$INSTDIR"
  File "${PUBLISH_DIR}\${APP_EXE}"
  File "..\assets\diskvision.ico"

  WriteUninstaller "$INSTDIR\Kaldir.exe"

  CreateShortcut "$SMPROGRAMS\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0 SW_SHOWNORMAL "" "Disk Analizi ve Temizlik Aracı"

  WriteRegStr HKCU "${UNINST_KEY}" "DisplayName" "${APP_NAME}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${UNINST_KEY}" "Publisher" "${PUBLISHER}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayIcon" "$INSTDIR\${APP_EXE}"
  WriteRegStr HKCU "${UNINST_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINST_KEY}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
  WriteRegStr HKCU "${UNINST_KEY}" "QuietUninstallString" '"$INSTDIR\Kaldir.exe" /S'
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  IntFmt $0 "0x%08X" $0
  WriteRegDWORD HKCU "${UNINST_KEY}" "EstimatedSize" "$0"
SectionEnd

Section /o "Masaüstü kısayolu" SecDesktop
  CreateShortcut "$DESKTOP\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
SectionEnd

Function un.onInit
  SetShellVarContext current
FunctionEnd

Section "Uninstall"
  Delete "$INSTDIR\${APP_EXE}"
  Delete "$INSTDIR\diskvision.ico"
  Delete "$INSTDIR\Kaldir.exe"
  RMDir "$INSTDIR"

  Delete "$SMPROGRAMS\${APP_NAME}.lnk"
  Delete "$DESKTOP\${APP_NAME}.lnk"

  ; Yalnızca uygulamanın kendi yerel günlük dosyaları silinir.
  Delete "$LOCALAPPDATA\${APP_NAME}\Logs\diskvision.log"
  Delete "$LOCALAPPDATA\${APP_NAME}\Logs\diskvision.old.log"
  RMDir "$LOCALAPPDATA\${APP_NAME}\Logs"
  RMDir "$LOCALAPPDATA\${APP_NAME}"

  DeleteRegKey HKCU "${UNINST_KEY}"
SectionEnd
