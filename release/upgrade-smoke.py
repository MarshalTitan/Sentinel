"""Exercise real public archives without executing plugins or using a game profile."""
import hashlib
import io
import json
from pathlib import Path, PureWindowsPath
import tempfile
import time
from urllib.request import Request, urlopen
from zipfile import ZipFile


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def require(value, reason):
    if not value:
        raise ValueError(reason)


def fetch_archive(url, digest):
    require(url.startswith("https://github.com/MarshalTitan/"), "Unexpected package host")
    for attempt in range(4):
        try:
            with urlopen(Request(url, headers={"User-Agent": "SentinelUpgradeSmoke/1"}), timeout=90) as response:
                data = response.read(256 * 1024 * 1024)
            break
        except OSError:
            if attempt == 3:
                raise
            time.sleep(2 ** attempt)
    require(hashlib.sha256(data).hexdigest() == digest, "Unexpected package digest for " + url)
    return data


def install(data, target, name, version):
    # Do not import assemblies or run scripts. Use the same case rules on both runners.
    target.mkdir(parents=True)
    seen = set()
    with ZipFile(io.BytesIO(data)) as archive:
        require(sum(i.file_size for i in archive.infolist()) < 1024 ** 3, "Excessive unpacked size")
        for item in archive.infolist():
            path = PureWindowsPath(item.filename)
            require(path.parts and not path.anchor and ".." not in path.parts
                    and ":" not in str(path) and not path.is_reserved(), "Invalid archive path")
            key = str(path).casefold()
            require(key not in seen, "Conflicting archive paths")
            seen.add(key)
            if item.is_dir():
                continue
            file = target.joinpath(*path.parts)
            file.parent.mkdir(exist_ok=True, parents=True)
            file.write_bytes(archive.read(item))
    manifest = load(target / (name + ".json"))
    require(manifest["InternalName"] == name and manifest["AssemblyVersion"] == version,
            "Extracted manifest mismatch for " + name)
    for key in (name + ".dll", name + ".deps.json", "SentinelCore.dll", "SentinelCore.UI.dll"):
        require((target / key).stat().st_size > 0, "Missing installed component " + key)


def test_package(entry, base, current):
    name, version = entry["InternalName"], entry["AssemblyVersion"]
    repo = current["repository"]
    url = f"https://github.com/MarshalTitan/{repo}/releases/download/v{version}/{name}.zip"
    require(entry["DownloadLinkInstall"] == url == entry["DownloadLinkUpdate"]
            and current["version"] == version, "Mismatched catalog and source metadata")
    previous = base["version"]
    require(tuple(map(int, previous.split("."))) < tuple(map(int, version.split("."))), "Expected upgrade")
    data = fetch_archive(url, current["sha256"])
    old = fetch_archive(url.replace("/v" + version + "/", "/v" + previous + "/"), base["sha256"])
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        clean = root / "clean" / name / version
        install(data, clean, name, version)
        profile = root / "upgrade" / "pluginConfigs" / (name + ".json")
        profile.parent.mkdir(parents=True)
        sample = b'{"SpendingEnabled":false,"UserSetting":"keep","Layout":[33,88]}'
        profile.write_bytes(sample)
        location = root / "upgrade" / "installedPlugins" / name
        install(old, location / previous, name, previous)
        updated = location / version
        install(data, updated, name, version)
        for f in clean.rglob("*"):
            if f.is_file():
                require(f.read_bytes() == (updated / f.relative_to(clean)).read_bytes(),
                        "Different file after upgrade")
        require(profile.read_bytes() == sample, "Configuration fixture overwritten")
        require(load(location / previous / (name + ".json"))["AssemblyVersion"] == previous,
                "Previous package overwritten")
    print(f"{name} clean extraction and upgrade {previous} -> {version} passed", flush=True)


if __name__ == "__main__":
    baseline = load("release/upgrade-baseline.json")
    versions = load("generator/appearance-release.json")
    packages = load("generator/source-registry.json")["plugins"]
    require(set(baseline) == set(versions), "Missing upgrade baselines")
    for entry in load("repo.json"):
        key = entry["InternalName"]
        if versions.get(key) == entry["AssemblyVersion"]:
            test_package(entry, baseline[key], packages[key])
