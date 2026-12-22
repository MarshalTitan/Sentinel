"""Check distribution metadata and write a deterministic ZIP with a flat root."""
from pathlib import Path
import hashlib, json, zipfile, subprocess, re
root=Path(".scratch/package")
manifest=json.loads((root/"SentinelScheduler.json").read_text(encoding="utf-8-sig"))
version=manifest["AssemblyVersion"]
url=f"https://github.com/MarshalTitan/Sentinel/releases/download/v{version}/SentinelScheduler.zip"
if manifest["InternalName"]!="SentinelScheduler" or manifest["DalamudApiLevel"]!=15:
    raise ValueError("Unexpected Scheduler identity")
if not re.fullmatch(r"\d+\.\d+\.\d+\.\d+",version):
    raise ValueError("Unexpected version")
feed=dict(manifest, TestingAssemblyVersion=version, TestingDalamudApiLevel=15,
          IsHide=False, IsTestingExclusive=False, DownloadLinkInstall=url,
          DownloadLinkUpdate=url, DownloadLinkTesting=url,
          LastUpdate=int(subprocess.check_output(["git","log","-1","--format=%ct"])))
Path(".scratch/repo.json").write_bytes((json.dumps([feed],indent=2,ensure_ascii=False)+"\n").encode("utf-8"))
source=(root/"SOURCE_COMMIT.txt").read_text().strip()
if source!=subprocess.check_output(["git","rev-parse","HEAD"],text=True).strip():
    raise ValueError("Wrong Git revision")
paths=sorted(p for p in root.rglob("*") if p.is_file())
required={"SOURCE_COMMIT.txt","SentinelScheduler.dll","SentinelScheduler.Core.dll","SentinelCore.dll","SentinelCore.UI.dll","SentinelScheduler.deps.json","SentinelScheduler.json","assets/icon.png","LICENSE-Lato.txt","LICENSE-FishTracker.txt","LICENSE-SentinelCore.txt"}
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
