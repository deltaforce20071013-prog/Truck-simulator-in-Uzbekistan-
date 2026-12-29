# Repository status

This repository is being developed in GitHub first. Unity Editor execution and Android device testing are not available in the current workflow.

## Present in source control

- Unity 2022.3.62f1 project metadata and UGUI package manifest.
- Early wheel-collider truck controller and diesel drivetrain prototype, including clutch-gated manual gear selection and a low-speed reverse interlock.
- Runtime-generated touch HUD with steering, throttle, service brake, clutch, parking brake, gear selection and trailer coupling controls.
- Wheel visual synchronization and a smooth third-person follow camera.
- Trailer payload, articulated fifth-wheel joint, coupling interaction and trailer brake forwarding.
- Independent mirror camera rig for rear, side, front-down and right-down mirror channels.
- Waypoint-based AI traffic vehicles, obstacle detection, yellow-light caution, red-light stopping, configurable signal states and automatic individual signal cycling.
- OSM road importer now creates directional waypoint routes for supported drivable road ways and connects different OSM way endpoints within 3 metres; AI vehicles can continue onto connected segments. Junction turns are currently random and endpoint-only.
- Prototype scene builder creates a basic AI traffic-car prefab and a capped route-aware traffic spawner. The car is still blockout geometry, and route continuity at junctions is not implemented.
- Samarkand OpenStreetMap road importer and test-area configuration.
- Unity Editor menu tool that generates a primitive driving test scene with a blockout truck, trailer, road, camera and touch HUD.

## GitHub-side validation

GitHub Actions runs a lightweight structural check on C# source files. It checks delimiter balance and the presence of required prototype types. It does not compile Unity scripts, generate the scene, validate physics, or produce an APK.

## Not yet verified

- Unity project package resolution and Editor compilation.
- Scene generation and Play Mode stability.
- WheelCollider tuning and realistic heavy-truck handling.
- Trailer articulation, coupling alignment and braking in Play Mode.
- Mirror camera placement, blind-spot coverage and live rendering performance.
- Android touch behaviour, frame rate, thermal behaviour and APK installation.
- Real licensed truck and trailer models, cockpit instruments, sounds and detailed materials.
- Verified 1:1 national road coverage, terrain, buildings, traffic and navigation.

Do not treat source files being committed or a GitHub Actions structural check passing as proof that the game is playable. The current generated-scene tool creates primitive blockout geometry only; it is a development test scene, not the finished simulator.

- Basic cargo contract prototype: ScriptableObject job definitions, attached-trailer payload assignment, delivery-zone completion, local credit rewards and job events. This is not yet wired to a job-board UI or navigation markers.

- Truck fuel prototype: approximate fuel consumption, engine torque lockout when empty, station trigger access and a mobile REFUEL action paid from the shared local credit balance. The prototype scene builder now places a basic fuel pump and station trigger beside the test road.
