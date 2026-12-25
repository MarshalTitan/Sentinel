"""Offline coverage: python -m unittest discover -s release -p test_rebuild_public.py"""
import hashlib
import importlib.util
import io
import json
import os
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch
import zipfile

spec = importlib.util.spec_from_file_location("replay", Path(__file__).with_name("rebuild-public.py"))
tool = importlib.util.module_from_spec(spec)
spec.loader.exec_module(tool)


class ReplayTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)

    def test_manifest_and_steps(self):
        for name, entry in tool.REPOS.items():
            with self.subTest(name=name):
                self.assertRegex(entry["tag"], r"^v\d+\.\d+\.\d+\.\d+$")
                self.assertRegex(entry["commit"], r"^[a-f0-9]{40}$")
                steps = "\n".join(tool.recipe(name))
                self.assertNotRegex(steps.lower(), "publish|release create|credential|latest.zip.+https")
                self.assertIn("dotnet build", steps)
                self.assertIn("dotnet run", steps)
                if name != "SentinelCore":
                    self.assertIn("--locked-mode", steps)
                    self.assertRegex(steps, r"Validate-Package|package\.py check")
        classy = tool.recipe("ClassySentinel")
        self.assertLess(classy.index("dotnet build ClassySentinel.csproj -c Release --no-restore"),
                        classy.index("dotnet run --project tests/ClassySentinel.UiTests/ClassySentinel.UiTests.csproj -c Release"))
        self.assertIn("python Crafting/build.py", tool.recipe("SentinelWorkshop"))
        self.assertIn("-- --ui", "\n".join(tool.recipe("SentinelInventory")))
        self.assertIn("relay/tests/Loopback", "\n".join(tool.recipe("SentinelDuo")))

    def test_pinned_release_registry(self):
        registry = Path(__file__).resolve().parents[1] / 'generator' / 'source-registry.json'
        rules = json.loads(registry.read_text(encoding='utf-8'))
        ids = set(tool.REPOS) - {'SentinelCore'}
        self.assertEqual(ids | {'SentinelScheduler', 'SentinelTrain', 'SentinelLeves'}, set(rules['plugins']))
        for name in ids:
            with self.subTest(name=name):
                ref = rules['plugins'][name]
                self.assertEqual(ref['repository'], name)
                self.assertEqual('v' + ref['version'], tool.REPOS[name]['tag'])
                self.assertEqual(ref['commit'], tool.REPOS[name]['commit'])
        core = tool.REPOS['SentinelCore']
        self.assertEqual(rules['core'][core['tag']]['commit'], core['commit'])

        self.assertIn(tool.REPOS['SentinelHUD']['coreCommit'],
                      {row['commit'] for row in rules['core'].values()})

    def test_workflow_covers_all_pinned_builds(self):
        workflow = Path(__file__).resolve().parents[1] / '.github/workflows/rebuild-public.yml'
        rows = [line.strip().removeprefix("plugin: [").removesuffix("]").split(", ")
                for line in workflow.read_text(encoding='utf-8').splitlines()
                if line.strip().startswith("plugin: [")]
        self.assertEqual(len(rows), 2)
        self.assertCountEqual(rows[0], list(tool.REPOS))
        self.assertCountEqual(rows[1], ['SentinelLeves', 'SentinelScheduler', 'SentinelTrain'])

    def test_prism_rebuild_uses_release_inputs(self):
        self.assertEqual(tool.recipe('SentinelPrism'), [
            'python .github/package.py prepare',
            'dotnet restore tests/Tests.csproj --locked-mode',
            'dotnet build tests/Tests.csproj -c Release --no-restore',
            'dotnet run --project tests/Tests.csproj -c Release --no-build',
            'python .github/package.py check',
        ])

    def test_environment_is_private(self):
        with patch.dict(os.environ, {"GH_TOKEN": "fixture", "GIT_ASKPASS": "unused", "APPDATA": "original"}):
            env = tool.environment(self.root)
            self.assertNotIn("GH_TOKEN", env)
            self.assertNotIn("GIT_ASKPASS", env)
            self.assertEqual(os.environ["APPDATA"], "original")
            for key in ("APPDATA", "DALAMUD_HOME", "TEMP", "NUGET_PACKAGES", "DOTNET_CLI_HOME"):
                self.assertTrue(Path(env[key]).is_relative_to(self.root))

    def test_no_overwrite(self):
        with self.assertRaises(FileExistsError):
            tool.prepare("SentinelHub", self.root)
        self.assertFalse(list(self.root.iterdir()))

    def test_source_only_pins_compiler_without_running_project(self):
        with patch.object(tool, "checkout") as fetch, patch.object(tool, "prepare_api") as api, \
                patch.object(subprocess, "run") as run:
            tool.prepare("SentinelHub", self.root / "clean")
            fetch.assert_called_once()
            api.assert_not_called()
            run.assert_not_called()
        pin = json.loads((self.root / "clean/global.json").read_text())
        self.assertEqual(pin["sdk"], {"version": "11.0.101", "rollForward": "disable"})

    def test_tag_target_checked_before_checkout(self):
        src = self.root / "fixture"
        src.mkdir()
        env = tool.environment(self.root)
        def git(*args):
            return subprocess.check_output(["git", *args], cwd=src, env=env, text=True).strip()
        git("init", "-q")
        (src / "sample").write_text("approved source")
        git("add", "sample")
        git("-c", "user.name=Fixture", "-c", "user.email=test@example.invalid",
            "commit", "-qm", "Local fixture")
        git("tag", "v1.0.0.0")
        # Only the test process maps the public URL to a local, disposable Git repository.
        env.update(GIT_CONFIG_COUNT="1", GIT_CONFIG_KEY_0=f"url.{src.as_uri()}.insteadOf",
                   GIT_CONFIG_VALUE_0="https://github.com/MarshalTitan/Sample")
        row = {"commit": git("rev-parse", "HEAD"), "tag": "v1.0.0.0"}
        with patch.dict(tool.REPOS, {"Sample": row}):
            tool.checkout("Sample", self.root / "copy", env)
            self.assertEqual((self.root / "copy/sample").read_text(), "approved source")
            row["commit"] = "0" * 40
            with self.assertRaisesRegex(ValueError, "tag moved"):
                tool.checkout("Sample", self.root / "changed", env)
            self.assertFalse((self.root / "changed/sample").exists())

    def archive(self, name, correct=True):
        data = io.BytesIO()
        with zipfile.ZipFile(data, "w") as z:
            z.writestr(name, b"fixture")
        sha = hashlib.sha256(data.getvalue()).hexdigest() if correct else "0" * 64
        data.seek(0)
        env = tool.environment(self.root)
        with patch.dict(tool.PINS["api15"], {"sha256": sha}), \
                patch.object(tool.urllib.request, "urlopen", return_value=data):
            tool.prepare_api(self.root, env)
        return Path(env["DALAMUD_HOME"])

    def test_navigation_reference_for_native_builds(self):
        for project in ["SentinelCore", "SentinelWorkshop", "SRankSentinel", "SentinelAtlas",
                        "SentinelAzure", "SentinelRewind", "SentinelExchange"]:
            self.assertEqual(tool.api_pin(project), tool.PINS["navigationApi"])
        for project in ["SentinelProfiles", "SentinelRelay", "SentinelHub", "ClassySentinel"]:
            self.assertEqual(tool.api_pin(project), tool.PINS["api15"])

    def test_verified_reference_fixture(self):
        self.assertEqual((self.archive("Dalamud.dll") / "Dalamud.dll").read_bytes(), b"fixture")

    def test_corrupt_reference_fixture(self):
        with self.assertRaisesRegex(ValueError, "Digest mismatch"):
            self.archive("Dalamud.dll", False)
        self.assertFalse(list(self.root.rglob("*.dll")))

    def test_unsafe_archive_path(self):
        with self.assertRaisesRegex(ValueError, "Invalid API archive path"):
            self.archive("../escape.dll")
        self.assertFalse(list(self.root.rglob("*.dll")))


if __name__ == "__main__":
    unittest.main()
