"""Prepare a verified public source tree. Only --build runs project code."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import urllib.request
import zipfile

PINS = json.loads(Path(__file__).with_name("pinned-inputs.json").read_text("utf-8"))
REPOS = PINS["repositories"]
FONT = "https://raw.githubusercontent.com/goatcorp/DalamudAssets/a26502fb3320b852c3f35c40770f945a8c9f3c50/UIRes/FontAwesomeFreeSolid.otf"
FONT_HASH = "72c42629cf97c33c19dd910185ea6aa95f34f27fb95f84ed15fe74359f910aaa"


def environment(root):
    # Keep user profiles, Git credentials and normal game files outside the build.
    env = {k: v for k, v in os.environ.items() if k.upper() in {
        "PATH", "PATHEXT", "SYSTEMROOT", "WINDIR", "SYSTEMDRIVE", "COMSPEC",
        "PROCESSOR_ARCHITECTURE", "PROGRAMFILES", "PROGRAMFILES(X86)", "PROGRAMW6432",
        "NUMBER_OF_PROCESSORS", "PROGRAMDATA", "DOTNET_ROOT"}}
    for folder, keys in (
        ("home", "HOME USERPROFILE DOTNET_CLI_HOME"),
        ("roaming", "APPDATA"), ("local", "LOCALAPPDATA"),
        ("packages", "NUGET_PACKAGES"), ("temp", "TEMP TMP RUNNER_TEMP"),
        ("cargo", "CARGO_HOME"), ("rustup", "RUSTUP_HOME")):
        path = root / folder
        path.mkdir()
        env.update({k: str(path) for k in keys.split()})
    env.update(GIT_TERMINAL_PROMPT="0", GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1",
               GITHUB_ENV=str(root / "env.txt"), DOTNET_CLI_TELEMETRY_OPTOUT="1",
               DALAMUD_HOME=str(root / "roaming/XIVLauncher/addon/Hooks/dev"),
               RUSTUP_TOOLCHAIN="1.94.0")
    # MSBuild uses these standard CI flags for deterministic source paths.
    env.update(CI="true", GITHUB_ACTIONS="true")
    return env


def checkout(name, target, env):
    entry = REPOS[name]
    target.mkdir(exist_ok=True)
    if target.is_symlink() or any(target.iterdir()):
        raise ValueError("Expected a new checkout directory")

    def git(*args):
        return subprocess.check_output(["git", "-c", "core.autocrlf=true" if os.name=="nt" else "core.autocrlf=false", *args],
                                       cwd=target, env=env, text=True).strip()

    git("init", "-q")
    git("remote", "add", "origin", f"https://github.com/MarshalTitan/{name}")
    ref = "refs/tags/" + entry["tag"]
    git("fetch", "--depth=1", "--no-tags", "origin", f"{ref}:{ref}")
    if git("rev-parse", ref + "^{commit}") != entry["commit"]:
        raise ValueError(f"{name} tag moved. Review the public release before rebuilding.")
    git("checkout", "--detach", "-q", entry["commit"])
    sdk = target / "global.json"
    if sdk.exists() and json.loads(sdk.read_text("utf-8-sig")) != {
            "sdk": {"version": PINS["sdk"], "rollForward": "disable"}}:
        raise ValueError("Unexpected SDK override")
    if name == "SentinelHUD":
        # The tagged HUD keeps the Core gitlink it shipped with, even when
        # the standalone Core baseline advances.
        if git("rev-parse", "HEAD:external/SentinelCore") != entry["coreCommit"]:
            raise ValueError("Unexpected HUD submodule")
        if (target / "external").is_symlink():
            raise ValueError("Unexpected HUD link")
        git("submodule", "update", "--init", "--recursive", "--", "external/SentinelCore")
    if git("status", "--porcelain"):
        raise ValueError("Checkout contains changes")


def download(url, dest, expected):
    with urllib.request.urlopen(url, timeout=90) as response, dest.open("xb") as out:
        shutil.copyfileobj(response, out)
    with dest.open("rb") as stream:
        if hashlib.file_digest(stream, "sha256").hexdigest() != expected:
            raise ValueError(f"Digest mismatch for {dest.name}")


def api_pin(name):
    return PINS[REPOS.get(name, {}).get("api", "api15")]


def prepare_api(root, env, name=None):
    api = api_pin(name)
    archive = root / "api15.zip"
    download(f"https://raw.githubusercontent.com/goatcorp/dalamud-distrib/{api['commit']}/latest.zip",
             archive, api["sha256"])
    dev = Path(env["DALAMUD_HOME"])
    dev.mkdir(parents=True)
    with zipfile.ZipFile(archive) as package:
        for item in package.namelist():
            if item.startswith("/") or ":" in item or "\\" in item or ".." in item.split("/"):
                raise ValueError("Invalid API archive path")
        package.extractall(dev)
    if not (dev / "Dalamud.dll").is_file():
        raise ValueError("Incomplete API archive")


def prepare_hub(src, env):
    # The tagged Prepare.ps1 also overwrites API references with a moving archive.
    package_dir = src / ".packages"
    package_dir.mkdir()
    for package in json.loads((src / "sentinelcore-packages.json").read_text("utf-8-sig"))["packages"]:
        download(package["url"], package_dir / package["file"], package["sha256"])
    font = Path(env["RUNNER_TEMP"]) / "FontAwesomeFreeSolid.otf"
    download(FONT, font, FONT_HASH)
    env["DALAMUD_ICON_FONT"] = str(font)


def recipe(name):
    """Local validation commands only. Never interpret commands from workflow YAML."""
    entry = REPOS[name]
    if name == "SentinelCore":
        return ["dotnet restore SentinelCore.slnx -m:1",
                "dotnet build SentinelCore.slnx -c Release --no-restore -m:1",
                "dotnet run --project tests/SentinelCore.Tests/SentinelCore.Tests.csproj -c Release --no-build",
                "dotnet run --project tests/SentinelCore.UI.Tests/SentinelCore.UI.Tests.csproj -c Release --no-build"]
    if entry["workflow"] == "release.yml":
        steps = ["python .github/package.py prepare"]
        if name == "SentinelWorkshop":
            steps += ["rustup toolchain install 1.94.0 --profile minimal --no-self-update", "python Crafting/build.py"]
        steps += ["dotnet restore tests/Tests.csproj --locked-mode",
                  "dotnet build tests/Tests.csproj -c Release --no-restore",
                  "dotnet run --project tests/Tests.csproj -c Release --no-build" +
                  (" -- --ui" if name == "SentinelInventory" else "")]
        if name == "SentinelDuo":
            steps.append("dotnet run --project relay/tests/Loopback.csproj -c Release")
        return steps + ["python .github/package.py check"]

    setup = {
        "SRankSentinel": ["Prepare-SentinelCore"],
        "ClassySentinel": ["Verify-SentinelCore"],
        "SentinelProfiles": ["Prepare-NavigationCore"],
        "SentinelRelay": ["Validate-SentinelCore"],
        "SentinelHUD": ["Verify-SentinelCore"],
        "SentinelHub": ["Prepare-AntiAfk-Fixture", "Prepare-Quest-Fixture"],
    }
    test = {
        "SRankSentinel": ["SRankSentinel.RemoteTests", "SRankSentinel.StateTests"],
        "ClassySentinel": ["tests/ClassySentinel.PositionTests"],
        "SentinelProfiles": ["SentinelProfiles.Core.Tests"],
        "SentinelRelay": ["tests/SentinelRelay.Core.Tests"],
        "SentinelHUD": ["tests/SentinelHUD.Core.Tests"],
        "SentinelHub": ["tests/SentinelHub.Tests.csproj"]
    }
    ui = {"SRankSentinel": "SRankSentinel.UiTests", "SentinelHUD": "tests/SentinelHUD.UI.Tests",
          "ClassySentinel": "tests/ClassySentinel.UiTests",
          "SentinelHub": "tests/UiTests/SentinelHub.UiTests.csproj"}

    def run_test(path):
        project = path if path.endswith(".csproj") else path + "/" + path.split("/")[-1] + ".csproj"
        return f"dotnet run --project {project} -c Release"

    prefix = "src/SentinelHUD/" if name == "SentinelHUD" else ""
    project = prefix + name + ".csproj"
    restore = "SentinelHUD.slnx" if prefix else project
    steps = [f"./.github/scripts/{script}.ps1" for script in setup[name]]
    steps.append(f"dotnet restore {restore} --locked-mode")
    if name == "SRankSentinel":
        steps.append("./.github/scripts/Prepare-SentinelCore.ps1 -VerifyOnly -AssetsPath obj/project.assets.json")
    steps += [run_test(path) for path in test[name]]
    if name == "SentinelHub":
        steps.append("./.github/scripts/Test-QuestPrivacy.ps1")
    steps.append(f"dotnet build {project} -c Release --no-restore")
    if name == "SRankSentinel":
        steps += ["./.github/scripts/Prepare-UiTestFont.ps1",
                  "$env:DALAMUD_ICON_FONT = Join-Path $env:RUNNER_TEMP 'Sentinel-FontAwesomeFreeSolid.otf'"]
    if name in ui:
        steps.append(run_test(ui[name]))
    steps.append(f"./.github/scripts/Validate-Package.ps1 -PackagePath {prefix}bin/Release/{name}/latest.zip" +
                 ("" if name == "SentinelHub" else f" -ExpectedVersion {entry['tag'][1:]}"))
    return steps


def prepare(name, root, api=False, build=False):
    root.mkdir()  # Never reuse an existing directory.
    env = environment(root)
    sdk = PINS["sdk"]
    (root / "global.json").write_text(json.dumps({"sdk": {"version": sdk, "rollForward": "disable"}}))
    src = root / name
    checkout(name, src, env)
    if api or build:
        prepare_api(root, env, name)
    if build:
        if subprocess.check_output(["dotnet", "--version"], cwd=src, env=env, text=True).strip() != sdk:
            raise ValueError(f"Expected SDK {sdk}")
        if name == "SentinelWorkshop":
            # Rustup expects its proxy executables in the isolated CARGO_HOME.
            rust = shutil.which("rustup.exe", path=env["PATH"])
            if not rust:
                raise ValueError("Install rustup first")
            proxies = Path(env["CARGO_HOME"]) / "bin"
            proxies.mkdir()
            for name_in_path in ("rustup.exe", "cargo.exe", "rustc.exe", "rustdoc.exe"):
                shutil.copyfile(rust, proxies / name_in_path)
            env["PATH"] = str(proxies) + os.pathsep + env["PATH"]
        if name == "SentinelHub":
            prepare_hub(src, env)
        script = root / "validate.ps1"
        script.write_text("\n".join(["$ErrorActionPreference = 'Stop'",
                                      "$PSNativeCommandUseErrorActionPreference = $true", *recipe(name)]),
                          encoding="utf-8")
        subprocess.run(["pwsh", "-NoProfile", "-NonInteractive", "-File", str(script)],
                       cwd=src, env=env, check=True)


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("name", choices=sorted(REPOS))
    cli.add_argument("--into", type=Path, help="new directory for public source and SDK pin")
    cli.add_argument("--api", action="store_true", help="also unpack verified API 15 references")
    cli.add_argument("--build", action="store_true", help="Windows only, run local build and tests")
    args = cli.parse_args()
    if (args.api or args.build) and not args.into:
        cli.error("supply --into with a new directory")
    if args.build and os.name != "nt":
        cli.error("run the native build on Windows")
    name = args.name
    entry = REPOS[name]
    print(name, entry["tag"], entry["commit"], "SDK", PINS["sdk"])
    print(f"https://github.com/MarshalTitan/{name}/blob/{entry['commit']}/.github/workflows/{entry['workflow']}")
    if name == "SentinelHub":
        print("Preload verified Core packages and the pinned icon font before script execution.")
    print("\n".join(recipe(name)))
    if args.into:
        prepare(name, args.into.absolute(), args.api, args.build)


if __name__ == "__main__":
    main()
