[CmdletBinding()]
param(
    [string]$FrostyDir = "",
    [string]$TemplatesZip = ""
)

$ErrorActionPreference = "Stop"
$Root = $PSScriptRoot

if ([string]::IsNullOrWhiteSpace($TemplatesZip)) {
    $TemplatesZip = Join-Path $Root "templates.zip"
}

function Test-FrostyDir {
    param([string]$Dir)
    if ([string]::IsNullOrWhiteSpace($Dir)) { return $false }
    return (Test-Path (Join-Path $Dir "FrostySdk.dll")) -and
           (Test-Path (Join-Path $Dir "FrostyCore.dll")) -and
           (Test-Path (Join-Path $Dir "Profiles\PVZ2SDK.dll"))
}

if (-not $FrostyDir) {
    $FrostyDir = $env:FROSTY_DIR
}
if (-not $FrostyDir) {
    $candidates = @(
        "D:\frosty\FrostyModManager",
        "D:\frosty\FrostyEditor",
        "C:\frosty\FrostyModManager",
        "C:\frosty\FrostyEditor",
        (Join-Path $env:LOCALAPPDATA "Programs\FrostyModManager"),
        (Join-Path $env:LOCALAPPDATA "Programs\FrostyEditor")
    )
    foreach ($candidate in $candidates) {
        if (Test-FrostyDir $candidate) {
            $FrostyDir = $candidate
            break
        }
    }
}
if (-not (Test-FrostyDir $FrostyDir)) {
    throw "找不到有效的 Frosty Mod Manager/Editor 目录。请传入 -FrostyDir 参数，例如：.\build.ps1 -FrostyDir `"D:\frosty\FrostyModManager`""
}

if (-not (Test-Path $TemplatesZip)) {
    throw "找不到 templates.zip。发布版 EXE 已经内嵌了生成 Mod 所需的基础模板；要自行构建，请提供本机生成的 templates.zip（详见 BUILDING.md）。"
}

$fw = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319"
if (-not (Test-Path (Join-Path $fw "csc.exe"))) {
    $fw = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319"
}
$csc = Join-Path $fw "csc.exe"
if (-not (Test-Path $csc)) {
    throw "找不到 C# 编译器 csc.exe。请确保系统已安装 .NET Framework 4.8。"
}

$dist = Join-Path $Root "dist"
if (Test-Path $dist) {
    Remove-Item $dist -Recurse -Force
}
New-Item -ItemType Directory -Path $dist | Out-Null

$exe = Join-Path $dist "GW2RangeTool.exe"
$icon = Join-Path $Root "app.ico"
$sourceFiles = @(Get-ChildItem (Join-Path $Root "src") -Filter "*.cs" | ForEach-Object { $_.FullName })

$cscArgs = @(
    "/nologo",
    "/codepage:65001",
    "/target:winexe",
    "/platform:anycpu",
    "/optimize+",
    "/out:$exe",
    "/win32icon:$icon",
    "/resource:$TemplatesZip,GW2RangeTool.templates.zip",
    "/r:$fw\System.dll",
    "/r:$fw\System.Core.dll",
    "/r:$fw\System.Drawing.dll",
    "/r:$fw\System.Windows.Forms.dll",
    "/r:$fw\System.IO.Compression.dll",
    "/r:$fw\System.IO.Compression.FileSystem.dll",
    "/r:$(Join-Path $FrostyDir 'FrostySdk.dll')",
    "/r:$(Join-Path $FrostyDir 'FrostyCore.dll')"
) + $sourceFiles

Write-Host "Compiling GW2RangeTool.exe..."
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "编译失败。"
}

Copy-Item (Join-Path $Root "docs\README_program.txt") (Join-Path $dist "README.txt") -Force
Copy-Item (Join-Path $Root "docs\screenshot.png") (Join-Path $dist "screenshot.png") -Force

$zip = Join-Path $dist "GW2RangeTool_v1.0.zip"
Compress-Archive -Path (Join-Path $dist "GW2RangeTool.exe"), (Join-Path $dist "README.txt"), (Join-Path $dist "screenshot.png") -DestinationPath $zip -Force

Write-Host "Build complete:"
Write-Host "  EXE: $exe"
Write-Host "  ZIP: $zip"
