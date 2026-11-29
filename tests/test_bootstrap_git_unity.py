import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
PATH=ROOT/"tools/Preparar-GitUnity.ps1"

class GitUnityBootstrapContracts(unittest.TestCase):
    """Static checks only; not a Windows PowerShell/Unity or git-init test."""

    @classmethod
    def setUpClass(cls):
        cls.text=PATH.read_text(encoding="utf-8")

    def test_no_destructive_or_network_git_actions(self):
        src=self.text
        for forbidden in (
            "git push", "git pull", "git clean", "git reset", "git checkout",
            "git commit", "git remote add", "Remove-Item", "Force -Recurse",
            "Invoke-WebRequest", "Import-Module",
        ):
            self.assertNotIn("& "+forbidden,src)
        self.assertIn("git init -b main",src)
        self.assertIn("git add -- .gitignore .gitattributes Assets Packages ProjectSettings",src)

    def test_preflight_before_init(self):
        src=self.text
        for guard in (
            'Get-Process -Name Unity',
            'Join-Path $directory.FullName ".git"',
            'Test-Path -LiteralPath $ignorePath',
            'Test-Path -LiteralPath $attrsPath',
            'Main.unity',
            'Packages\\manifest.json',
            'ProjectSettings\\ProjectVersion.txt',
            '$_.Length -ge 90MB',
        ):
            self.assertIn(guard,src)
        self.assertLess(src.index('if ((Test-Path -LiteralPath $ignorePath)'),
                        src.index('git init -b main'))

    def test_unity_and_secrets_exclusions(self):
        src=self.text
        for expected in (
            '/[Ll]ibrary/', '/[Tt]emp/', '/[Bb]uilds/', '/Backups/',
            '/[Uu]ser[Ss]ettings/', '*.keystore', '*.jks', '*.pem',
            '/Assets/StreamingAssets/aa/',
            '*.unity text eol=lf',
            'if ($files -notcontains "Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity")',
            'NO se creo commit', 'NO se subieron archivos'
        ):
            self.assertIn(expected,src)

if __name__=="__main__":
    unittest.main()
