# Uzbekistan Truck Simulator

A mobile-first truck simulation project focused on Uzbekistan's road network.

## Project direction
- Android-first development target.
- Unity / C# vehicle simulation architecture.
- Real-world 1:1 geographic coordinates for the road network, built and streamed in regional chunks.
- Modular truck, trailer, traffic, traffic-light, road-sign, cockpit and mirror systems.
- Original or properly licensed vehicle models, sounds, maps and branding.

## Important scope note
A complete 1:1 national map and an ETS2-scale vehicle catalogue are long-term production goals, not assets already included in this repository. The first milestone is a testable driving prototype on a small, accurately placed road section. Performance, physics and mirror rendering must be validated on Android before expanding the map.

## Initial architecture
- `Assets/Scripts/Vehicle`: vehicle physics and drivetrain.
- `Assets/Scripts/Input`: mobile touch input.
- `Assets/Scripts/Mirrors`: real-time mirror camera outputs.
- `Assets/Scripts/World`: streamed road and traffic systems (planned).
- `Docs`: technical decisions and milestones.

## First milestone
1. Establish the Unity project and Android build settings.
2. Add one licensed truck model and a test trailer.
3. Implement wheel-collider vehicle motion and mobile controls.
4. Configure main, blind-spot, front-down and right-down mirror cameras.
5. Validate frame rate and thermal load on a real Android device.

## Data and licensing
OpenStreetMap data is © OpenStreetMap contributors and is available under the ODbL. Truck models, logos, sounds and other third-party assets must be used only under licenses that permit the intended use. This project is not affiliated with SCS Software or any truck manufacturer.


## Samarkand map prototype
The first OpenStreetMap road importer is available at `Assets/Editor/SamarkandOsmRoadImporter.cs`.
See [Docs/OSM_IMPORT_GUIDE.md](Docs/OSM_IMPORT_GUIDE.md) for setup and import steps. The importer currently builds a 4 x 4 km road-mesh prototype; it does not yet include terrain, buildings, traffic or a playable truck scene.

## Driving prototype progress
The repository now includes an early diesel drivetrain (R/N/1–6, RPM and torque multiplication), mobile gear/clutch input hooks, and a live speed/RPM/gear dashboard display. These scripts are committed but have not yet been compiled or play-tested in Unity. See `Docs/TECHNICAL_ROADMAP.md` for scope and calibration requirements.
