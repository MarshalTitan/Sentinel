"""Check distribution metadata and write a deterministic ZIP with a flat root."""
from pathlib import Path
import hashlib, json, zipfile
root=Path(".scratch/package")
manifest=json.loads((root/"SentinelScheduler.json").read_text(encoding="utf-8-sig"))
[feed]=json.loads(Path("repo.json").read_text(encoding="utf-8-sig"))
version=manifest["AssemblyVersion"]
url=f"https://github.com/MarshalTitan/Sentinel/releases/download/v{version}/SentinelScheduler.zip"
if manifest["InternalName"]!="SentinelScheduler" or manifest["DalamudApiLevel"]!=15:
    raise ValueError("Unexpected Scheduler identity")
if any(feed.get(k)!=v for k,v in manifest.items()) or feed["TestingAssemblyVersion"]!=version:
    raise ValueError("Package and public catalog have different metadata")
if any(feed[k]!=url for k in ["DownloadLinkInstall","DownloadLinkUpdate","DownloadLinkTesting"]):
    raise ValueError("Incorrect distribution URL")
paths=sorted(p for p in root.rglob("*") if p.is_file())
required={"SentinelScheduler.dll","SentinelScheduler.Core.dll","SentinelCore.dll","SentinelCore.UI.dll","SentinelScheduler.deps.json","SentinelScheduler.json","assets/icon.png","LICENSE-Lato.txt","LICENSE-FishTracker.txt","LICENSE-SentinelCore.txt"}
if {p.relative_to(root).as_posix() for p in paths}!=required:
    raise ValueError("Unexpected files in Scheduler package")
out=Path(".scratch/SentinelScheduler.zip")
with zipfile.ZipFile(out,"w") as z:
    for p in paths:
        entry=zipfile.ZipInfo(p.relative_to(root).as_posix(),date_time=(2000,1,1,0,0,0))
        entry.create_system=3
        entry.external_attr=0o100644 << 16
        z.writestr(entry,p.read_bytes(),compress_type=zipfile.ZIP_STORED)
print("SHA256",hashlib.sha256(out.read_bytes()).hexdigest(),out)
