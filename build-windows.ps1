# Windows only. Requires .NET 8 SDK and Inno Setup 6.3+.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Zainstaluj .NET 8 SDK.' }
$roots = @([Environment]::GetFolderPath('ProgramFilesX86'),[Environment]::GetFolderPath('ProgramFiles')) | Where-Object { $_ } | Select-Object -Unique
$iscc = $roots | ForEach-Object { Join-Path $_ 'Inno Setup 6\ISCC.exe' } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (!$iscc) { throw 'Zainstaluj Inno Setup 6.3 lub nowszy.' }
$publish = Join-Path $PSScriptRoot 'desktop5\publish\x86'
$out = Join-Path $PSScriptRoot 'desktop5\out\CCTVG_6_1_1_PRO_FIX_Setup_x86.exe'
if (Test-Path $publish) { Remove-Item -Recurse -Force -LiteralPath $publish }
if (Test-Path $out) { Remove-Item -Force -LiteralPath $out }
function Assert-PE32X86([string]$Path) {
  $b = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Path))
  if ($b.Length -lt 128 -or [BitConverter]::ToUInt16($b,0) -ne 0x5a4d) { throw "Not a PE: $Path" }
  $offset = [BitConverter]::ToInt32($b,60)
  if ($offset -lt 64 -or $offset -gt ($b.Length-26) -or [BitConverter]::ToUInt32($b,$offset) -ne 0x4550 -or [BitConverter]::ToUInt16($b,$offset+4) -ne 0x14c -or [BitConverter]::ToUInt16($b,$offset+24) -ne 0x10b) { throw "Not PE32 x86: $Path" }
}
dotnet publish desktop5/CCTVG.csproj -c Release -r win-x86 --self-contained true -p:PlatformTarget=x86 -o $publish
if ($LASTEXITCODE -ne 0) { throw 'Build x86 failed.' }
Assert-PE32X86 (Join-Path $publish 'CCTVG.exe')
Assert-PE32X86 (Join-Path $publish 'coreclr.dll')
$loaders = @(Get-ChildItem -LiteralPath $publish -Filter WebView2Loader.dll -File -Recurse)
if ($loaders.Count -eq 0) { throw 'Missing WebView2Loader.dll.' }
foreach ($loader in $loaders) { Assert-PE32X86 $loader.FullName }
& $iscc 'desktop5/installer.iss'
if ($LASTEXITCODE -ne 0 -or !(Test-Path $out)) { throw 'Installer build failed.' }
Assert-PE32X86 $out
Get-FileHash -LiteralPath $out -Algorithm SHA256
Write-Host "Installer x86: $out"
