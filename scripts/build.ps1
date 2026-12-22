param([switch] $CompareBaseline)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
Set-Location (Join-Path $PSScriptRoot '..')
if (!$CompareBaseline -and (dotnet --version) -ne '10.0.403') { throw 'Install the SDK pinned in global.json.' }
foreach ($dir in 'dalamud','packages','package') {
  New-Item -ItemType Directory -Path ".scratch/$dir" -Force | Out-Null
}
$refs = (Resolve-Path '.scratch/dalamud').Path
$env:DalamudLibPath = $refs
if (!(Test-Path '.scratch/api.zip')) {
  Invoke-WebRequest 'https://raw.githubusercontent.com/goatcorp/dalamud-distrib/a30a47dbb11dbab750bacf8d9a647801d1b9efad/latest.zip' -OutFile .scratch/api.zip
}
if ((git hash-object .scratch/api.zip) -ne 'bb7a2c5f52625b0e9c112064bad25fe7552daa06') { throw 'Unexpected reference archive.' }
Expand-Archive .scratch/api.zip -DestinationPath $refs -Force
$hashes = @{
  'MarshalTitan.SentinelCore' = '760f7d10985ffa970e1016314da677a948e2686d2bd2ae6d0f2d11d02a5d5292'
  'MarshalTitan.SentinelCore.UI' = '35208b1eeee4224ab9d373f0921f32a16d5515cf0755071632b14f11a4c96c39'
}
foreach ($name in $hashes.Keys) {
  $file = "$name.0.9.0.nupkg"
  if (!(Test-Path ".scratch/packages/$file")) {
    Invoke-WebRequest "https://github.com/MarshalTitan/SentinelCore/releases/download/v0.9.0.0/$file" -OutFile ".scratch/packages/$file"
  }
  if ((Get-FileHash ".scratch/packages/$file").Hash -ne $hashes[$name]) { throw "Hash mismatch for $name" }
}
dotnet run --project tests/ScheduleChecks -c Release
dotnet restore src/SentinelScheduler --source ./.scratch/packages --locked-mode
dotnet build src/SentinelScheduler -c Release --no-restore --no-incremental "-p:PathMap=$pwd=/_/"
$out = 'src/SentinelScheduler/bin/Release/net10.0-windows'
foreach ($file in 'SentinelScheduler.dll','SentinelScheduler.Core.dll','SentinelCore.dll','SentinelCore.UI.dll','SentinelScheduler.json','SentinelScheduler.deps.json','assets') {
  Copy-Item "$out/$file" .scratch/package -Recurse -Force
}
Copy-Item LICENSE-*.txt .scratch/package -Force
$manifest = Get-Content .scratch/package/SentinelScheduler.json -Raw | ConvertFrom-Json
if ([Reflection.AssemblyName]::GetAssemblyName("$pwd/.scratch/package/SentinelScheduler.dll").Version.ToString() -ne $manifest.AssemblyVersion) { throw 'Wrong assembly version' }
$rev = git rev-parse HEAD
foreach ($name in 'SentinelScheduler','SentinelScheduler.Core') {
  $info = [System.Diagnostics.FileVersionInfo]::GetVersionInfo("$pwd/.scratch/package/$name.dll")
  if (!$info.ProductVersion.EndsWith("+$rev")) { throw "Incorrect source revision for $name" }
}
dotnet run --project tests/StartupChecks -c Release -- .scratch/package $refs
python scripts/package.py
if ($CompareBaseline) {
  $file = '.scratch/original.zip'
  Invoke-WebRequest 'https://github.com/MarshalTitan/Sentinel/releases/download/v0.1.2.1/SentinelScheduler.zip' -OutFile $file
  if ((Get-FileHash $file).Hash -ne '3429f60099be767d3b51787a856d337cf1daf21c25f847f42ffe55ac8da49c2a') { throw 'Original release mismatch' }
  dotnet run --project tests/CompareBaseline -c Release -- $file .scratch/SentinelScheduler.zip
}
