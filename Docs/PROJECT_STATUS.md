# Repository status

This repository is being developed in GitHub first. Unity Editor execution and Android device testing are not currently available in this workflow.

## Present in source control
- Early truck wheel-collider controller and diesel drivetrain.
- Mobile input hooks for steering, throttle, brake, clutch and gear selection.
- RenderTexture mirror display component.
- Samarkand OpenStreetMap road importer and test-area configuration.
- Trailer mass/payload model, articulated fifth-wheel joint prototype, coupling interaction and trailer brake forwarding.
- Setup and limitation documentation.

## GitHub-side validation
A GitHub Actions workflow runs a lightweight structural check on C# source files after pushes and pull requests. It checks delimiter balance and the presence of key prototype types. It does not compile Unity scripts, validate physics, or produce an APK.

## Not yet verified
- Unity compilation and scene wiring.
- WheelCollider tuning and realistic heavy-truck handling.
- Trailer articulation and braking in play mode.
- Mirror camera placement and live rendering performance.
- Android performance, thermal behaviour and APK installation.

Do not treat source files being committed or a GitHub Actions structural check passing as proof that the game is playable.
