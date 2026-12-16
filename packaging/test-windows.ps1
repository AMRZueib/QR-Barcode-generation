param(
    [Parameter(Mandatory)][string]$Installer,
    [Parameter(Mandatory)][string]$Version
)
$ErrorActionPreference = 'Stop'
$dir = Join-Path $env:LOCALAPPDATA 'Programs\AMRZueib\QrTool'
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\AMRZueib.QrTool'
$link = Join-Path ([Environment]::GetFolderPath('Programs')) 'QR Code Generator and Reader.lnk'
if ((Test-Path $dir) -or (Test-Path $key) -or (Test-Path $link)) {
    throw 'Installer test requires a clean profile. Existing installation left untouched.'
}
function Invoke-SetupCheck([string]$Path, [string]$Arguments) {
    $process = Start-Process -FilePath $Path -ArgumentList $Arguments -Wait -PassThru -WindowStyle Hidden
    if ($process.ExitCode -ne 0) { throw "$Path exited with $($process.ExitCode)" }
}
$smoke = Join-Path $env:TEMP ("qrtool-smoke-" + [guid]::NewGuid())
function Test-QrProductMetadata([string]$Path) {
    $info = (Get-Item -LiteralPath $Path).VersionInfo
    if ($info.ProductName -cne 'QR-Barcode-generation' -or $info.ProductVersion -cne $Version) {
        throw "Unexpected signing metadata on $Path"
    }
}
Test-QrProductMetadata $Installer
try {
    Invoke-SetupCheck $Installer '/S'
    Invoke-SetupCheck $Installer '/S'
    if ((Get-ItemPropertyValue $key 'DisplayVersion') -ne $Version -or !(Test-Path $link)) {
        throw 'Missing Windows registration or Start menu shortcut.'
    }
    Test-QrProductMetadata "$dir\QrTool.Avalonia.exe"
    Invoke-SetupCheck "$dir\QrTool.Avalonia.exe" "--smoke `"$smoke`""
    Get-Content "$smoke\spike-ok.txt"
} finally {
    if (Test-Path "$dir\Uninstall.exe") {
        Invoke-SetupCheck "$dir\Uninstall.exe" '/S'
    }
}
if ((Test-Path $dir) -or (Test-Path $key) -or (Test-Path $link)) {
    throw 'Uninstall left application files, registration or shortcut behind.'
}
Write-Output 'PASS install, reinstall, launch and uninstall'
