# Runtime mobile HUD

Add `MobileTruckHud` to an active scene object and assign `MobileTruckInput` and `TrailerCouplingController` in the Inspector. If left unassigned, the HUD searches the scene for those components when it starts.

The HUD creates an overlay Canvas with:
- Left/right steering hold buttons.
- Throttle and service-brake hold buttons.
- Clutch and parking-brake hold buttons.
- R, N and 1–6 gear selection.
- Trailer coupling action.

Hold controls use pointer IDs and separate pointer-down/up events, allowing simultaneous touch input on supported touch screens. The controls are a functional first-pass layout, not a final polished interface.

## Unity setup

1. Ensure the scene contains a truck with `TruckVehicleController`, `TruckDrivetrain`, four configured WheelColliders and `MobileTruckInput`.
2. Add `MobileTruckHud` to a scene object.
3. Assign the input and trailer coupling references.
4. Configure the truck's wheel references and trailer hitch points in the Inspector.
5. Test touch behaviour on a physical Android device. The current code uses Unity's legacy UI input module; projects configured for the new Input System only may need the matching UI input module enabled.

This component creates UI at runtime. It does not create a truck, scene, camera, road or vehicle physics configuration automatically.