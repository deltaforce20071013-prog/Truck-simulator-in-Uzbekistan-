from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
FILES = sorted((ROOT / "Assets").rglob("*.cs"))
errors = []

def strip_comments_and_strings(source):
    pattern = re.compile(
        r'//[^\n]*|/\*[\s\S]*?\*/|@?"(?:""|\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'',
        re.MULTILINE,
    )
    return pattern.sub(lambda match: "\n" * match.group(0).count("\n"), source)

if not FILES:
    errors.append("No C# source files found under Assets/.")

for path in FILES:
    raw = path.read_text(encoding="utf-8")
    clean = strip_comments_and_strings(raw)
    if not raw.strip():
        errors.append(f"{path.relative_to(ROOT)} is empty.")
        continue
    for opening, closing in (("{", "}"), ("(", ")"), ("[", "]")):
        depth = 0
        for line_no, line in enumerate(clean.splitlines(), 1):
            for char in line:
                if char == opening:
                    depth += 1
                elif char == closing:
                    depth -= 1
                    if depth < 0:
                        errors.append(f"{path.relative_to(ROOT)}:{line_no}: unexpected {closing}.")
                        depth = 0
        if depth:
            errors.append(f"{path.relative_to(ROOT)}: unbalanced {opening}{closing} delimiters.")

required_types = {
    "TruckVehicleController",
    "TruckDrivetrain",
    "TrailerPhysicsController",
    "TrailerCouplingController",
    "MobileTruckInput",
    "MirrorDisplay",
    "TruckMirrorCameraRig",
    "TruckHudHoldButton",
    "MobileTruckHud",
    "TruckPrototypeSceneBuilder",
    "TruckFollowCamera",
    "WheelVisualSynchronizer",
    "TrafficSignalController",
    "TrafficVehicleAI",
    "TrafficVehicleSpawner",
    "TrafficSignalCycleController",
    "OsmTrafficRoute",
    "CargoJob",
    "CargoJobManager",
    "CargoDeliveryZone",
    "TruckFuelSystem",
    "FuelStationTrigger",
}
all_source = "\n".join(path.read_text(encoding="utf-8") for path in FILES)
for type_name in sorted(required_types):
    if not re.search(r"\b(class|struct)\s+" + re.escape(type_name) + r"\b", all_source):
        errors.append(f"Required prototype type not found: {type_name}")

if errors:
    print("Source checks failed:")
    for error in errors:
        print(f"- {error}")
    sys.exit(1)

print(f"Source checks passed for {len(FILES)} C# files.")
print("Note: this is a structural check, not a Unity/C# compilation.")
