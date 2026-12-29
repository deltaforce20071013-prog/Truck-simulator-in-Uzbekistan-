# Technical Roadmap

## Milestone 0 — Project foundation
- Create a Unity project with Android as the primary platform.
- Use a version-controlled Unity folder layout.
- Set a minimum supported Android version after device testing.
- Establish profiling on a physical Android phone.

## Milestone 1 — Driving vertical slice
- One truck with a correctly scaled chassis and wheel pivots.
- WheelCollider-based prototype physics, tuned against measured vehicle specifications.
- Steering, throttle, service brake, parking brake and gear selection.
- One trailer with a configurable fifth-wheel / hitch connection.
- FPP cockpit camera and TPP chase camera.
- Main left/right, blind-spot, front-down and right-down mirror camera feeds.
- Mobile UI with multi-touch input.

## Milestone 2 — Samarkand test region
- Build a small road section from verified OpenStreetMap geometry.
- Preserve geographic scale and coordinate reference.
- Add road surface types, junctions, signs and traffic lights.
- Add a limited AI traffic test with safe following distances and lane rules.

## Milestone 3 — Regional streaming
- Divide the road network into geographic chunks.
- Load nearby chunks asynchronously and unload distant chunks.
- Add city blocks, terrain, bridges and service areas progressively.
- Validate memory, draw calls, GPU load and storage on target Android devices.

## Milestone 4 — National map
- Expand region by region across Uzbekistan.
- Maintain a source-data attribution and update process.
- Verify road geometry and routing against current sources.
- Do not claim complete 1:1 coverage until all regions are imported and checked.

## Implemented prototype systems
- `TruckDrivetrain.cs`: diesel RPM/torque model, six forward ratios, reverse and neutral, final-drive multiplication, and clutch cut-out.
- `TruckVehicleController.cs`: applies calculated axle torque to the two driven rear wheels and retains steering/braking/downforce.
- `MobileTruckInput.cs`: exposes gear selection and clutch methods for touch UI button wiring.
- `TruckDashboardDisplay.cs`: displays live speed, engine RPM and selected gear through Unity UI Text fields.

These are early simulation components, not a validated real-truck physics model. Gear ratios, engine torque, axle loads, suspension, tire friction and braking still need calibration and testing in Unity on a real Android device.

## Vehicle simulation requirements
- Separate engine torque curve, gearbox ratios, differential ratio and wheel radius.
- Model vehicle mass, axle loads, suspension and tire grip.
- Add air-brake pressure and retarder systems after basic braking is stable.
- Trailer mass and load distribution must affect acceleration, braking and handling.
- Dashboard instruments must read from the simulation state, not decorative values.

## Mirror requirements
- Each mirror has its own correctly positioned camera and field of view.
- Mirror feeds update while the vehicle and surrounding traffic move.
- Mirror display orientation must be configurable per mirror; horizontal flip is applied at the UI display layer where required.
- Use low-resolution render textures and controlled update rates on mobile to manage GPU cost.
- Check blind-spot coverage with test vehicles before calling the system complete.

## Performance gates
- Profile on the actual target phone, not only in the editor.
- Use LODs, occlusion, baked lighting where practical, texture compression and chunk streaming.
- Mirror cameras and AI traffic must have adjustable quality settings.
- Keep a stable frame-time budget before adding more map detail.
