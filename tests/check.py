import subprocess, pathlib
root = pathlib.Path(__file__).resolve().parents[1]
def run(*args):
    return subprocess.run(["dotnet", "run", "--project", str(root / "WeatherApi.csproj"), "--no-build", "--", *args], text=True, capture_output=True)
r = run("--file", str(root / "tests" / "fixture.json"))
assert r.returncode == 0, r.stderr
assert r.stdout.splitlines() == ["Tallinna ilmaennustus:", "2025-03-18T00:00:00Z -2.5C", "2025-03-18T01:00:00Z 0C", "2025-03-18T02:00:00Z 1.5C", "2025-03-18T03:00:00Z 3C"], r.stdout
print("PASS: JSON, 4 timestamps, negative/zero/decimal temperatures and short array")
r = run("--file", str(root / "tests" / "missing.json"))
assert r.returncode != 0
print("PASS: missing file returns non-zero")
