$ErrorActionPreference = "Stop"

# ============================================================================
# Character Mod Build Script (Windows only)
# Usage:
#   powershell -NoProfile -ExecutionPolicy Bypass -File build.ps1
# ============================================================================

$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$modName = "AquaIronclad"
$project = Join-Path $projectDir "$modName.csproj"

# 你的当前结构看起来像这样：
# Downloads\STS2-Mod-Template-main\
# ├─ AquaIronclad\
# └─ STS2-Mod-Template-main\
#
# 所以 repoRoot 直接设为 AquaIronclad 的上一层
$repoRoot = Split-Path -Parent $projectDir

$outputDir = Join-Path $repoRoot "mods\$modName"
$buildDir = Join-Path $projectDir "bin\Release\net9.0"
$pckRoot = Join-Path $outputDir "_pck_src"
$assetSourceDir = Join-Path $projectDir "assets"
$pckPath = Join-Path $outputDir "$modName.pck"

function Ensure-Dir {
  param([string]$Path)
  if (-not (Test-Path $Path)) {
    New-Item -ItemType Directory -Force -Path $Path | Out-Null
  }
}

Ensure-Dir $outputDir
Ensure-Dir $pckRoot

# Step 1: Build C# project
Write-Host "Building $modName..."
dotnet build $project -c Release
if ($LASTEXITCODE -ne 0) {
  throw "dotnet build failed with exit code $LASTEXITCODE"
}

# Step 2: Copy DLL + PDB to mod output
$builtDll = Join-Path $buildDir "$modName.dll"
$builtPdb = Join-Path $buildDir "$modName.pdb"

if (-not (Test-Path $builtDll)) {
  throw "Built DLL not found: $builtDll"
}

Copy-Item $builtDll (Join-Path $outputDir "$modName.dll") -Force

if (Test-Path $builtPdb) {
  Copy-Item $builtPdb (Join-Path $outputDir "$modName.pdb") -Force
}

# Step 3: Copy assets to PCK source directory
if (Test-Path $assetSourceDir) {
  Copy-Item (Join-Path $assetSourceDir "*") $pckRoot -Recurse -Force
}

$manifestPath = Join-Path $projectDir "mod_manifest.json"
if (-not (Test-Path $manifestPath)) {
  throw "mod_manifest.json not found: $manifestPath"
}
Copy-Item $manifestPath (Join-Path $pckRoot "mod_manifest.json") -Force

# Step 4 (optional): Generate placeholder images if they don't exist
$placeholderScript = Join-Path $projectDir "generate_placeholders.py"
if (Test-Path $placeholderScript) {
  python $placeholderScript $pckRoot
  if ($LASTEXITCODE -ne 0) {
    Write-Host "WARNING: generate_placeholders.py failed (Pillow may not be installed). Continuing without placeholder images."
  }
}

# Step 5: Locate pack_godot_pck.py
$packCandidates = @(
  (Join-Path $projectDir "_tools\pack_godot_pck.py"),
  (Join-Path $repoRoot "_tools\pack_godot_pck.py"),
  (Join-Path $repoRoot "STS2-Mod-Template-main\_tools\pack_godot_pck.py"),
  (Join-Path $repoRoot "CharacterModTemplate\_tools\pack_godot_pck.py")
)

$packScript = $null
foreach ($candidate in $packCandidates) {
  if (Test-Path $candidate) {
    $packScript = $candidate
    break
  }
}

if (-not $packScript) {
  throw "pack_godot_pck.py not found. Checked:`n$($packCandidates -join "`n")"
}

Write-Host "Using pack script: $packScript"

python $packScript `
  $pckRoot `
  -o $pckPath `
  --engine-version 4.5.1 `
  --pack-version 3

if ($LASTEXITCODE -ne 0) {
  throw "pack_godot_pck.py failed with exit code $LASTEXITCODE"
}

Write-Host ""
Write-Host "Build complete:"
Write-Host "  DLL: $(Join-Path $outputDir "$modName.dll")"
Write-Host "  PCK: $pckPath"