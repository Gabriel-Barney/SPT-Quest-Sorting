param(
    [Parameter(Mandatory = $true)][string]$SptRoot
)
$ErrorActionPreference = 'Stop'
$managed = Join-Path $SptRoot 'EscapeFromTarkov_Data\Managed'
$core = Join-Path $SptRoot 'BepInEx\core'
$sdk = (dotnet --list-sdks | Select-Object -Last 1)
if ($sdk -notmatch '^([^ ]+) \[(.+)\]$') { throw 'A .NET SDK is required.' }
$compiler = Join-Path $Matches[2] "$($Matches[1])\Roslyn\bincore\csc.dll"
$output = Join-Path $PSScriptRoot 'build\BepInEx\plugins\RememberQuestSort'
New-Item -ItemType Directory -Force $output | Out-Null
$references = @(
    foreach ($name in 'mscorlib','System','System.Core','netstandard','UnityEngine','UnityEngine.CoreModule','Assembly-CSharp') {
        "/reference:$(Join-Path $managed ($name + '.dll'))"
    }
    foreach ($name in 'BepInEx','0Harmony') {
        "/reference:$(Join-Path $core ($name + '.dll'))"
    }
)
$dll = Join-Path $output 'RememberQuestSort.dll'
& dotnet $compiler /nologo /target:library /nostdlib+ /optimize+ /deterministic+ "/out:$dll" @references (Join-Path $PSScriptRoot 'Plugin.cs')
if ($LASTEXITCODE -ne 0) { throw 'Plugin compilation failed.' }
Compress-Archive -Path (Join-Path $PSScriptRoot 'build\BepInEx') -DestinationPath (Join-Path $PSScriptRoot 'RememberQuestSort-1.0.1.zip') -Force
