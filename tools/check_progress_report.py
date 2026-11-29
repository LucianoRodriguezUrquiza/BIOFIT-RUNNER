#!/usr/bin/env python3
"""CI: avances de código propio deben incluir RCA y estado vigente."""
import os
import subprocess
import sys

REQUIRED = frozenset(("docs/REGISTRO_AVANCES.md", "docs/ESTADO_ACTUAL.md"))
SOURCE_PREFIXES = ("Assets/BIOFIT-RUNNER/", "tools/", "tests/", ".github/workflows/")

def missing_progress_files(changed: set[str]) -> set[str]:
    if not any(path.startswith(SOURCE_PREFIXES) for path in changed):
        return set()
    return set(REQUIRED - changed)

def changed_paths(base: str, head: str = "HEAD") -> set[str]:
    output = subprocess.run(
        ["git", "diff", "--name-only", "--diff-filter=ACMRTD", base, head],
        check=True, capture_output=True, text=True,
    ).stdout
    return {line.strip() for line in output.splitlines() if line.strip()}

def main() -> int:
    if os.getenv("GITHUB_ACTIONS") != "true":
        print("Control de avances: fuera de GitHub Actions, sin rango remoto.")
        return 0
    before = os.getenv("BIOFIT_BASE_SHA", "")
    if not before or before == "0"*40:
        print("Control de avances: base no disponible, se omite primer push.")
        return 0
    try:
        changed = changed_paths(before)
    except (subprocess.CalledProcessError, OSError) as error:
        print(f"::error::No se pudo revisar el diff de Git: {error}")
        return 2
    missing = missing_progress_files(changed)
    print(f"Control de avances: {len(changed)} archivos modificados.")
    if missing:
        print("::error::Falta documentar el lote: "+", ".join(sorted(missing))
              +". Se exige RCA y ESTADO_ACTUAL para cambios de código/herramientas/tests.")
        return 1
    print("Control de avances aprobado: registro actualizado o cambio documental.")
    return 0

if __name__ == "__main__":
    sys.exit(main())
