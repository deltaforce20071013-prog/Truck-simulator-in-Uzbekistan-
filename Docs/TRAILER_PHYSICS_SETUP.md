# Semi-trailer physics setup

This is a Unity prototype component, not a finished trailer simulation.

## Setup
1. Add `TrailerPhysicsController` to the trailer root GameObject.
2. Add a non-kinematic Rigidbody to the trailer root. Use a suitable collision mesh or compound colliders.
3. Create an empty child transform at the trailer kingpin / hitch point and assign it to **Trailer Hitch**.
4. Create an empty child transform on the tractor at the fifth-wheel position.
5. Assign every trailer axle WheelCollider to **Trailer Wheels**.
6. Call `AttachTo(tractorRigidbody, tractorHitchTransform)` from the vehicle's coupling interaction.
7. Set cargo weight using `SetPayloadMass(kilograms)`. The component clamps it to the configured maximum.
8. Feed the tractor's service brake and parking brake states into `SetBrakeInput(value, handbrake)`.

## Important limitations
- Joint limits and anchor orientation need calibration in the actual truck/trailer prefab. The current defaults are generic prototype values.
- Trailer brake input is exposed but is not automatically linked to the tractor controller yet.
- No ABS, EBS, air-pressure delay, fifth-wheel wear, cargo shifting, articulated multi-trailer train, or damage model is implemented.
- Unity Editor compilation and physics testing have not been run in this repository environment.
- Use correctly scaled colliders and ensure the trailer Rigidbody is not marked kinematic.

## Mass model
The current mass model uses empty trailer mass plus payload mass. It is a starting point only; axle load distribution and centre-of-mass position must be tuned per trailer and cargo type.
