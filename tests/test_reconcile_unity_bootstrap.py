import pathlib
import subprocess
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
BOOT = (ROOT / 'tools/Vincular-Runner-Existente.ps1').read_text(encoding='utf-8')

class ReconcileUnityGuidAndAndroidContracts(unittest.TestCase):
    """Static contracts, not a Windows PowerShell or Unity runtime test."""

    def test_meta_folders_are_local_only(self):
        tracked = subprocess.check_output(['git','ls-files'], cwd=ROOT, text=True).splitlines()
        ignore = (ROOT / '.gitignore').read_text(encoding='utf-8')
        for path in ('Assets/BIOFIT-RUNNER.meta','Assets/BIOFIT-RUNNER/Editor.meta'):
            self.assertNotIn(path, tracked)
            self.assertIn('/'+path, ignore)

    def test_only_recognized_android_upgrade_is_allowed(self):
        for token in (
            'function Is-KnownAndroidBuildVersion',
            'function Normalize-Text',
            'using UnityEditor.AddressableAssets.Build;',
            'using UnityEditor.AddressableAssets.Settings;',
            'BuildReport report = BuildPipeline.BuildPlayer(options);',
            'if ($p -eq $androidPath -and (Is-KnownAndroidBuildVersion',
            'Backups\\BIOFIT-RUNNER\\Scripts',
            'Copy-Item -LiteralPath $androidUpgrade.To -Destination $backupAndroid',
            'Hash $androidUpgrade.From',
            'git -C $root config core.autocrlf false',
            'GUID originales de Unity conservados',
        ):
            self.assertIn(token, BOOT)

    def test_rollback_guards_and_no_push(self):
        self.assertLess(BOOT.index('if ($collisions.Count -gt 0)'),
                        BOOT.index('Copy-Item -LiteralPath $androidUpgrade.From'))
        self.assertLess(BOOT.index('Copy-Item -LiteralPath $androidUpgrade.To -Destination $backupAndroid'),
                        BOOT.index('Copy-Item -LiteralPath $androidUpgrade.From'))
        self.assertLess(BOOT.index('Copy-Item -LiteralPath $androidUpgrade.From'),
                        BOOT.index('Move-Item -LiteralPath (Join-Path $staging ".git")'))
        for cmd in ('& git init ', '& git push ', '& git reset ', '& git clean ',
                    '& git commit ', '& git add '):
            self.assertNotIn(cmd, BOOT)

if __name__ == '__main__':
    unittest.main()
