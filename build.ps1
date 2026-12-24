# Rebuilds git.exe from src/git.cs using the C# compiler shipped with Windows.
# No external tools needed.
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) { throw "C# compiler not found under $env:WINDIR\Microsoft.NET" }

$out = Join-Path $here 'git.exe'
$src = Join-Path $here 'src\git.cs'
& $csc /nologo /target:exe "/out:$out" "$src"
Write-Host "Built $out"
