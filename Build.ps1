param(
    [Parameter(Mandatory)]
    [string]$GameDirectory
)

$ErrorActionPreference = 'Stop'
$game = (Resolve-Path -LiteralPath $GameDirectory).Path
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$references = @(
    'dotnet/System.Private.CoreLib.dll'
    'dotnet/System.Runtime.dll'
    'dotnet/netstandard.dll'
    'dotnet/mscorlib.dll'
    'BepInEx/core/BepInEx.Core.dll'
    'BepInEx/core/BepInEx.Unity.IL2CPP.dll'
    'BepInEx/core/0Harmony.dll'
    'BepInEx/core/Il2CppInterop.Runtime.dll'
    'BepInEx/interop/Assembly-CSharp.dll'
    'BepInEx/interop/Henley.dll'
    'BepInEx/interop/Il2Cppmscorlib.dll'
    'BepInEx/interop/UnityEngine.CoreModule.dll'
) | ForEach-Object {
    $path = Join-Path $game $_
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Missing local game reference: $path"
    }
    "/r:$path"
}

$output = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Path $output -Force | Out-Null
$dll = Join-Path $output 'HxHCostumePicker.dll'
$source = Join-Path $PSScriptRoot 'HxHCostumePicker.cs'
& $compiler /nologo /noconfig /nostdlib+ /target:library "/out:$dll" $references $source
if ($LASTEXITCODE -ne 0) { throw "Compiler exited with code $LASTEXITCODE" }
Write-Output $dll
