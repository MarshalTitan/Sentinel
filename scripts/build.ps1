$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
Set-Location (Join-Path $PSScriptRoot '..')
if ((dotnet --version) -ne '11.0.101') { throw 'Install the SDK pinned in global.json.' }
foreach ($dir in 'dalamud','packages','package') {
  New-Item -ItemType Directory -Path ".scratch/$dir" -Force | Out-Null
}
$refs = (Resolve-Path '.scratch/dalamud').Path
$env:DalamudLibPath = $refs
if (!(Test-Path '.scratch/api.zip')) {
  Invoke-WebRequest -MaximumRetryCount 4 -RetryIntervalSec 6 -Uri 'https://raw.githubusercontent.com/goatcorp/dalamud-distrib/a30a47dbb11dbab750bacf8d9a647801d1b9efad/latest.zip' -OutFile .scratch/api.zip
}
if ((git hash-object .scratch/api.zip) -ne 'bb7a2c5f52625b0e9c112064bad25fe7552daa06') { throw 'Unexpected reference archive.' }
Expand-Archive .scratch/api.zip -DestinationPath $refs -Force
$hashes = @{
  'MarshalTitan.SentinelCore' = '183715d987bbe7aa4c628c41693faf4ce43be50d26a84b5aba01145f40170506'
  'MarshalTitan.SentinelCore.UI' = 'd30e38a0145c6effe7fd73713600ed027a16f3eefa3fd2dbbe0f67355217936d'
}
foreach ($name in $hashes.Keys) {
  $file = "$name.0.10.0.1.nupkg"
  if (!(Test-Path ".scratch/packages/$file")) {
    Invoke-WebRequest -MaximumRetryCount 4 -RetryIntervalSec 6 -Uri "https://github.com/MarshalTitan/SentinelCore/releases/download/v0.10.0.1/$file" -OutFile ".scratch/packages/$file"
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
[IO.File]::WriteAllText("$pwd/.scratch/package/SOURCE_COMMIT.txt", $rev)
python scripts/package.py
