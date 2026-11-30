# Clone hoặc cập nhật workspace trên NTFS (tránh exFAT ghost files)
param(
  [string]$Target = "$env:USERPROFILE\TrangTranHair_Web_clean",
  [string]$Repo = "https://github.com/LLLVPN4423/Trang_Tran_Web.git",
  [string]$CopyEnvFrom = ""
)

$ErrorActionPreference = "Stop"

if (Test-Path (Join-Path $Target ".git")) {
  Write-Host "Pull latest in $Target"
  git -C $Target pull origin main
} else {
  Write-Host "Clone -> $Target"
  git clone $Repo $Target
}

if ($CopyEnvFrom -and (Test-Path $CopyEnvFrom)) {
  Copy-Item -Force $CopyEnvFrom (Join-Path $Target ".env")
  Write-Host "Copied .env from $CopyEnvFrom"
}

Write-Host "OK. Open in Cursor: $Target"