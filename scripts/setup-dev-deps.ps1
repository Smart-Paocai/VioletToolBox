# 开发环境依赖准备脚本
# 用途：源码构建（Debug/Release）缺少官方 Release 包捆绑的运行依赖
#       （platform-tools、avbtool、aria2c、7-Zip 等），此脚本从官方
#       Release 下载依赖包并补齐到 csproj 约定位置和 Debug 输出目录。
# 用法：powershell -NoProfile -ExecutionPolicy Bypass -File scripts\setup-dev-deps.ps1 [-ReleaseTag v3.6.0]
param(
    [string]$ReleaseTag = "v3.6.0"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot   # 仓库根目录
$toolDir  = Join-Path $env:TEMP "violet-deps-download"

Write-Host "==> 下载官方依赖包 ($ReleaseTag)..."
New-Item -ItemType Directory -Force -Path $toolDir | Out-Null
$zipPath = Join-Path $toolDir "VioletToolBox-win-x64.zip.zip"
if (-not (Test-Path $zipPath)) {
    gh release download $ReleaseTag --repo Smart-Paocai/VioletToolBox `
        --pattern "VioletToolBox-win-x64.zip.zip" --dir $toolDir
}
if (-not (Test-Path $zipPath)) {
    # v3.7.0 起依赖改打包进安装器；v3.6.0 的依赖包为唯一独立 zip 资产
    Write-Error "未找到依赖包，请手动从 https://github.com/Smart-Paocai/VioletToolBox/releases/tag/v3.6.0 下载 VioletToolBox-win-x64.zip.zip"
}

Write-Host "==> 解压..."
$extractDir = Join-Path $toolDir "extracted"
if (Test-Path $extractDir) { Remove-Item -Recurse -Force $extractDir }
Expand-Archive -Path $zipPath -DestinationPath $extractDir
$src = Join-Path $extractDir "win-x64"

Write-Host "==> 补齐 csproj 约定的仓库外目录（构建时自动复制）..."
# SmartTool.csproj 通过 Condition="Exists('..\断点续传\aria2c.exe')" 与
# Exists('..\avbtool\tools\pem\*.pem') 引用这两个目录
New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot "..\断点续传") | Out-Null
Copy-Item (Join-Path $src "exe\aria2c.exe") (Join-Path $repoRoot "..\断点续传\") -Force
New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot "..\avbtool\tools\pem") | Out-Null
Copy-Item (Join-Path $src "avbtool\tools\pem\*.pem") (Join-Path $repoRoot "..\avbtool\tools\pem\") -Force

Write-Host "==> 补齐 Debug 输出目录..."
$outDir = Join-Path $repoRoot "VioletToolBox\bin\Debug\net8.0-windows\win-x64"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
foreach ($name in @("platform-tools", "avbtool", "bin")) {
    Copy-Item (Join-Path $src $name) $outDir -Recurse -Force
}
Copy-Item (Join-Path $src "exe\*") (Join-Path $outDir "exe") -Recurse -Force -ErrorAction SilentlyContinue
foreach ($name in @("fh_loader.exe", "magiskboot.exe", "QSaharaServer.exe", "violet_payload.dll")) {
    Copy-Item (Join-Path $src $name) $outDir -Force -ErrorAction SilentlyContinue
}

Write-Host "==> 安装多语言版 CMD.bat..."
# 官方 CMD.bat 为 GBK 单语（中文）且存在乱码问题：其彩色输出引擎 ECHOC 按
# GetConsoleCP() 解码参数，在系统代码页为 65001（Beta UTF-8）的机器上全部乱码。
# 这里改用仓库内的多语言版（scripts/assets/CMD.bat）：
#   - UTF-8 编码 + chcp 65001，GBK / UTF-8 系统上均无乱码；
#   - 通过 VIOLET_LANG 环境变量跟随工具箱 UI 语言（zh/en/ja），
#     由 MainWindow.CmdButton_Click 在启动时设置。
$multiLangCmdBat = Join-Path $PSScriptRoot "assets\CMD.bat"
$cmdBat = Join-Path $outDir "platform-tools\CMD.bat"
if (Test-Path $multiLangCmdBat) {
    Copy-Item $multiLangCmdBat $cmdBat -Force
    Write-Host "    已安装多语言版 CMD.bat (zh/en/ja, UTF-8)"
}
elseif (Test-Path $cmdBat) {
    # 兼容路径：仓库内找不到多语言版时，退回旧的单语编码修复
    $gbk = [Text.Encoding]::GetEncoding(936)
    $text = $gbk.GetString([IO.File]::ReadAllBytes($cmdBat))
    $lines = ($text -replace "`r`n", "`n") -split "`n" | ForEach-Object { $_.TrimEnd("`r") }
    if ($lines[0] -eq "@ECHO OFF") { $body = $lines[1..($lines.Count-1)] } else { $body = $lines }
    $fixed = @("@ECHO OFF", "chcp 65001 >nul") + $body
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($cmdBat, ($fixed -join "`r`n") + "`r`n", $utf8NoBom)
    Write-Host "    CMD.bat 已转为 UTF-8 + chcp 65001（单语兼容模式）"
}

Write-Host ""
Write-Host "完成。已补齐:"
Write-Host "  - $repoRoot\..\断点续传\aria2c.exe   (构建自动复制到 exe\)"
Write-Host "  - $repoRoot\..\avbtool\tools\pem\    (构建自动复制到 avbtool\tools\pem\)"
Write-Host "  - $outDir\platform-tools\  (adb/fastboot/scrcpy/CMD.bat)"
Write-Host "  - $outDir\avbtool\ bin\ exe\ 等运行依赖"
Write-Host ""
Write-Host "现在可以直接运行 Debug 构建的 VioletToolBox.exe，功能与 Release 一致。"
