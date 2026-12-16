Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!include "FileFunc.nsh"
!define PRODUCT "QR Code Generator and Reader"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\AMRZueib.QrTool"
!define APP "QrTool.Avalonia.exe"
!define SITE "https://github.com/AMRZueib/QR-Barcode-generation"
Name "${PRODUCT}"
OutFile "${DEST}/QrTool-${VERSION}-win-x64-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\AMRZueib\QrTool"
RequestExecutionLevel user
SetCompressor /SOLID lzma
VIProductVersion "${VERSION}.0"
VIAddVersionKey "ProductName" "QR-Barcode-generation"
VIAddVersionKey "ProductVersion" "${VERSION}"
VIAddVersionKey "CompanyName" "AMRZueib"
VIAddVersionKey "LegalCopyright" "Copyright 2026 AMRZueib"
VIAddVersionKey "FileDescription" "${PRODUCT} Setup"
VIAddVersionKey "FileVersion" "${VERSION}.0"

!define MUI_ICON "../src/QrTool.Avalonia/Assets/QRlogo.ico"
!define MUI_ABORTWARNING
!define MUI_LANGDLL_REGISTRY_ROOT HKCU
!define MUI_LANGDLL_REGISTRY_KEY "${KEY}"
!define MUI_LANGDLL_REGISTRY_VALUENAME "InstallerLanguage"
!define MUI_WELCOMEPAGE_TITLE "$(Welcome)"
!define MUI_WELCOMEPAGE_TEXT "$(Intro)"
!insertmacro MUI_PAGE_WELCOME
!define MUI_COMPONENTSPAGE_NODESC
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\${APP}"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Arabic"

LangString Welcome ${LANG_ENGLISH} "Install QR Code Generator and Reader"
LangString Welcome ${LANG_ARABIC} "تثبيت مولّد وقارئ رموز QR"
LangString Intro ${LANG_ENGLISH} "Create and read QR codes offline, in English or Arabic.$\r$\n$\r$\nVersion ${VERSION} installs for your Windows account and includes the .NET runtime. Close the app before upgrading.$\r$\n$\r$\nChoose Next to continue."
LangString Intro ${LANG_ARABIC} "أنشئ رموز QR واقرأها دون اتصال بالإنترنت، بالعربية أو الإنكليزية.$\r$\n$\r$\nسيُثبَّت الإصدار ${VERSION} لحسابك فقط مع بيئة التشغيل اللازمة. أغلق البرنامج قبل التحديث.$\r$\n$\r$\nاضغط على التالي للمتابعة."
LangString Required ${LANG_ENGLISH} "Application and Start menu shortcut"
LangString Required ${LANG_ARABIC} "البرنامج واختصار قائمة ابدأ"
LangString DesktopLink ${LANG_ENGLISH} "Create a desktop shortcut"
LangString DesktopLink ${LANG_ARABIC} "إنشاء اختصار على سطح المكتب"
LangString Platform ${LANG_ENGLISH} "This installer requires 64-bit Windows."
LangString Platform ${LANG_ARABIC} "يتطلب التثبيت نظام Windows بمعمارية 64 بت."

Function .onInit
  !insertmacro MUI_LANGDLL_DISPLAY
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "$(Platform)" /SD IDOK
    Abort
  ${EndIf}
FunctionEnd

Section "$(Required)"
  SectionIn RO
  SetOutPath "$INSTDIR"
  File "${SOURCE}/${APP}"
  File "/oname=LICENSE.txt" "../LICENSE"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$SMPROGRAMS\${PRODUCT}.lnk" "$INSTDIR\${APP}"
  WriteRegStr HKCU "${KEY}" "DisplayName" "${PRODUCT}"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${KEY}" "Publisher" "AMRZueib"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\${APP}"
  WriteRegStr HKCU "${KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${KEY}" "URLInfoAbout" "${SITE}"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "${KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKCU "${KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  WriteRegDWORD HKCU "${KEY}" "EstimatedSize" $0
SectionEnd

Section /o "$(DesktopLink)"
  CreateShortcut "$DESKTOP\${PRODUCT}.lnk" "$INSTDIR\${APP}"
  WriteRegDWORD HKCU "${KEY}" "DesktopShortcut" 1
SectionEnd

Function un.onInit
  !insertmacro MUI_UNGETLANGUAGE
FunctionEnd

Section "Uninstall"
  Delete "$INSTDIR\${APP}"
  IfFileExists "$INSTDIR\${APP}" 0 +2
    Abort
  ReadRegDWORD $0 HKCU "${KEY}" "DesktopShortcut"
  ${If} $0 == 1
    Delete "$DESKTOP\${PRODUCT}.lnk"
  ${EndIf}
  Delete "$SMPROGRAMS\${PRODUCT}.lnk"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  DeleteRegKey HKCU "${KEY}"
SectionEnd
