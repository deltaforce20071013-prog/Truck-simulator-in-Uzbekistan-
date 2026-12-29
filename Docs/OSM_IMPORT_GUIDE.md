# Samarkand OSM Road Import

## What this adds
The Unity Editor tool imports OpenStreetMap road ways inside the configured 4 x 4 km test rectangle and creates Unity road meshes at geographic scale.

## Area
- Origin: 39.65500 N, 66.97570 E (Samarkand city centre reference).
- Bounds: 39.63700 to 39.67300 N, 66.94500 to 67.00500 E.
- Conversion: local equirectangular projection around the origin.
- Scale: 1 Unity unit = 1 metre.

The rectangle is a development test area, not the complete administrative city boundary.

## Run
1. Open or create a Unity project.
2. Copy the repository's `Assets` folder into the Unity project's root.
3. Wait for Unity to compile scripts.
4. Open **Tools → Uzbekistan Truck Simulator → Import Samarkand Roads**.
5. Press **Download and Build Road Meshes**.
6. Wait for the import to finish, then save the current scene.

Internet access is required. The importer queries the public Overpass API. Public instances can be busy or rate-limited; retry later rather than sending repeated rapid requests.

## Current limitations
- This first pass imports road centre lines and builds simple flat road strips.
- Road widths are approximate defaults based on OSM highway classes; verified lane counts and explicit width tags are not yet used.
- Junction shaping, terrain elevation, sidewalks, markings, signs, traffic lights, buildings and AI traffic are future steps.
- The map rectangle is only the initial prototype, not a claim of full 1:1 coverage.
- The imported scene objects must be saved in Unity. The GitHub repository stores the importer and configuration, not a generated Unity scene or APK.

## Data attribution
© OpenStreetMap contributors. OpenStreetMap data is available under the Open Database License (ODbL). See https://www.openstreetmap.org/copyright.
