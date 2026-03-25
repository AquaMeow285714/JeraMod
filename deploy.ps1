$src="C:\Users\yuzhu\Downloads\STS2-Mod-Template-main\mods\AquaIronclad"
$dst="C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\mods\AquaIronclad"

New-Item -ItemType Directory -Force -Path $dst | Out-Null

Copy-Item "$src\AquaIronclad.pck" -Destination $dst -Force
Copy-Item "$src\AquaIronclad.dll" -Destination $dst -Force

Write-Host "✅ Mod deployed!"