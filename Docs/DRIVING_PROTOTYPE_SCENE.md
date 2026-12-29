# Driving prototype scene builder

The Unity Editor menu command:

`Tools > Uzbekistan Truck Simulator > Create Driving Prototype Scene`

creates `Assets/Scenes/TruckDrivingPrototype.unity` with:
- A short flat test road and ground collider.
- A blockout tractor with Rigidbody, four WheelColliders, drivetrain and wheel visual synchronizer.
- A blockout trailer with a kingpin transform and trailer axle colliders.
- Trailer coupling controller.
- A smooth third-person follow camera.
- Runtime-generated touch HUD.

## Important limitations

This is a physics and wiring test scene, not a finished truck model or finished game. The truck and trailer are primitive blockout geometry. The current trailer wheel setup is minimal and must be improved before realistic handling claims. The scene does not contain licensed truck assets, detailed cockpit, mirror camera mounts, AI traffic, sound, or the national map.

After generating the scene, enter Play Mode in Unity and verify component references and console output. Then build to Android and test touch input, frame rate, braking, coupling and stability on the target device. The source repository's GitHub checks do not run Unity Editor and cannot prove the scene compiles or plays correctly.