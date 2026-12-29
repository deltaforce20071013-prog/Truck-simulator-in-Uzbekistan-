# Unity project setup

This repository is now structured as a minimal Unity project using Unity 2022.3 LTS and the UGUI package.

## Open the project

1. Install Unity Hub and Unity Editor 2022.3.62f1 on a supported computer.
2. Add this repository's root folder in Unity Hub.
3. Allow Unity to resolve the UGUI package and generate missing asset metadata.
4. Open the project and use `Tools > Uzbekistan Truck Simulator > Create Driving Prototype Scene`.
5. Save the generated scene and configure Android Build Support in Unity Hub before attempting an Android build.

The repository does not include Unity's generated Library cache, a prebuilt scene, licensed truck assets, or an APK. Unity must generate and validate these locally. Android-only GitHub editing cannot run Unity Editor or compile an APK by itself.