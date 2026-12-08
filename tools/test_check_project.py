"""Exercise failure cases that could otherwise produce a false readiness pass."""
import tempfile
import shutil
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch

from check_project import check, RENDER_METADATA_FILES, extended_path


class ReadinessChecks(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name) / 'project'
        self.editors = Path(self.temp.name) / 'editors'
        for path, text in {
            'Assets/Scenes/DroneRoom.unity': '%YAML 1.1\n',
            'Assets/Scenes/DroneRoom.unity.meta': 'guid: ' + 'a' * 32 + '\n',
            'Packages/manifest.json': '{"dependencies":{"sample":"1.0.0"}}',
            'Packages/packages-lock.json': '{"dependencies":{"sample":{"version":"1.0.0"}}}',
            'ProjectSettings/ProjectVersion.txt': 'm_EditorVersion: 6000.6.7f1\n',
            'ProjectSettings/EditorSettings.asset': 'm_SerializationMode: 2\n',
            'ProjectSettings/VersionControlSettings.asset': 'm_Mode: Visible Meta Files\n',
            'ProjectSettings/EditorBuildSettings.asset': '- enabled: 1\n  path: Assets/Scenes/DroneRoom.unity\n',
        }.items():
            self.write(path, text)
        editor = self.editors / '6000.6.7f1/Editor/Unity.exe'
        editor.parent.mkdir(parents=True)
        editor.touch()
        (editor.parent / 'Data/PlaybackEngines/AndroidPlayer').mkdir(parents=True)

    def write(self, path, text):
        target = self.root / path
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(text, encoding='utf-8')

    def report(self, sparse=False):
        def run(args, **kwargs):
            return SimpleNamespace(returncode=0, stdout=('true' if sparse else 'false') if 'config' in args else 'Git LFS fsck OK', stderr='')
        with patch('check_project.subprocess.run', side_effect=run):
            return check(self.root, self.editors)

    def failed(self, name):
        self.assertEqual(next(x for x in self.report()['checks'] if x['check'] == name)['status'], 'FAIL')

    def test_valid_fixture(self):
        self.assertEqual(self.report()['readiness'], 'PASS')

    def test_missing_editor(self):
        (self.editors / '6000.6.7f1/Editor/Unity.exe').unlink()
        self.failed('Pinned editor installed')

    def test_unresolved_pointer(self):
        self.write('Assets/Scenes/DroneRoom.unity', 'version https://git-lfs.github.com/spec/v1\noid sha256:' + 'b' * 64 + '\nsize 1\n')
        self.failed('No unresolved LFS pointers in Assets')

    def test_duplicate_guid(self):
        self.write('Assets/duplicate.meta', 'guid: ' + 'a' * 32 + '\n')
        self.failed('No duplicate metadata GUIDs')

    def test_missing_meta(self):
        (self.root / 'Assets/Scenes/DroneRoom.unity.meta').unlink()
        self.failed('Asset files have metadata')

    def test_invalid_package_json(self):
        self.write('Packages/manifest.json', '{broken')
        self.failed('Package JSON: Packages/manifest.json')

    def test_missing_enabled_scene(self):
        self.write('ProjectSettings/EditorBuildSettings.asset', '- enabled: 1\n  path: Assets/Scenes/NotHere.unity\n')
        self.failed('Enabled scenes present')

    def test_sparse_checkout(self):
        self.assertEqual(self.report(sparse=True)['readiness'], 'FAIL')

    def test_installer_missing_render_metadata(self):
        self.write('Packages/manifest.json', '{"dependencies":{"com.unity.render-pipelines.universal":"17.6.0"}}')
        builtin = extended_path(self.editors / '6000.6.7f1/Editor/Data/Resources/PackageManager/BuiltInPackages')
        self.addCleanup(lambda: shutil.rmtree(builtin, ignore_errors=True))
        for relative in RENDER_METADATA_FILES:
            source = builtin / relative
            source.parent.mkdir(parents=True, exist_ok=True)
            source.write_text('// fixture', encoding='utf-8')
            Path(str(source) + '.meta').write_text('guid: ' + 'b' * 32, encoding='utf-8')
        self.assertEqual(self.report()['readiness'], 'PASS')
        Path(str(builtin / RENDER_METADATA_FILES[1]) + '.meta').unlink()
        self.failed('Bundled render-pipeline source and metadata')


if __name__ == '__main__':
    unittest.main()
