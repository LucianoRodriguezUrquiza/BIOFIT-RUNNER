import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
SCRIPT=(ROOT/"tools/Vincular-Runner-Existente.ps1").read_text(encoding="utf-8")

class SinglePublicRepoBootstrapContracts(unittest.TestCase):
    """Estructurales: NO ejecutan PowerShell Windows, Git ni Unity."""

    def test_one_existing_repo_and_branch(self):
        for p in (
            'LucianoRodriguezUrquiza/BIOFIT-RUNNER.git',
            'feat/trash-dash-bootstrap',
            'ExpectedCommit',
            'clone --single-branch --branch $branch --no-recurse-submodules',
            'rev-parse HEAD',
            'remote get-url origin',
            'Move-Item -LiteralPath (Join-Path $staging ".git")',
        ):
            self.assertIn(p,SCRIPT)

    def test_collision_preflight_before_local_writes(self):
        before = SCRIPT.index('if ($collisions.Count -gt 0)')
        copy = SCRIPT.index('Copy-Item -LiteralPath $item.From')
        move = SCRIPT.index('Move-Item -LiteralPath (Join-Path $staging ".git")')
        self.assertLess(before,copy)
        self.assertLess(copy,move)
        self.assertIn('Get-FileHash -Algorithm SHA256',SCRIPT)
        self.assertIn('Test-Path -LiteralPath (Join-Path $root ".gitignore")',SCRIPT)
        self.assertIn('Get-Process -Name Unity',SCRIPT)
        self.assertIn('Packages\\manifest.json',SCRIPT)
        self.assertIn('Main.unity',SCRIPT)

    def test_no_destructive_git_or_asset_upload(self):
        for term in (
            'git init ', 'git add ', 'git reset ', 'git clean ',
            'git push ', 'git checkout ', 'git pull ', 'git commit ',
            'git remote add', 'File.Copy(', 'UnityTechnologies\\', 'git -C $root add',
        ):
            self.assertNotIn('& '+term,SCRIPT)
        self.assertIn('No hace commit, push, reset, clean ni git add',SCRIPT)
        self.assertIn('No se modifico nada',SCRIPT)
        self.assertIn('ThirdParty/TrashDash-Upstream',SCRIPT)

    def test_public_repo_plan_documented(self):
        doc=(ROOT/"docs/FLUJO_UNICO_PUBLICO.md").read_text(encoding="utf-8")
        for term in (
            'BIOFIT-RUNNER', 'público', 'un solo repositorio', 'git pull --ff-only',
            'Main.unity', 'PowerShell', 'GitHub',
            'excluye los originales', 'git status', 'Unity',
        ):
            self.assertIn(term,doc)
        readme=(ROOT/"README.md").read_text(encoding="utf-8")
        self.assertIn('FLUJO_UNICO_PUBLICO.md',readme)

if __name__=="__main__":
    unittest.main()
