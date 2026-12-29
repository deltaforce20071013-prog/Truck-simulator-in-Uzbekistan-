# Trailer coupling and brake integration

## Components
- `TrailerPhysicsController`: trailer mass, payload, approximate loaded centre of mass, limited fifth-wheel joint and axle wheel braking.
- `TrailerCouplingController`: finds the nearest unconnected trailer near the tractor hitch and couples/uncouples it.
- `TruckVehicleController`: forwards service-brake and parking-brake input to its assigned trailer.
- `MobileTruckInput`: exposes `ToggleTrailerCoupling()` for a mobile UI button.

## Unity wiring
1. Add a Rigidbody and colliders to the trailer root.
2. Add `TrailerPhysicsController`; assign the kingpin marker and trailer axle WheelColliders.
3. Add `TrailerCouplingController` to the tractor; assign its Rigidbody and fifth-wheel marker.
4. Assign the same trailer reference to `connectedTrailer` on `TruckVehicleController`.
5. Assign the coupling controller to `MobileTruckInput`; connect a UI button to `ToggleTrailerCoupling()`.
6. Configure the trailer LayerMask and call `SetPayloadMass()` to set cargo weight.

## Limitations
Prototype only. No pneumatic pressure delay, EBS/ABS, retarder, independent axle-load calculation, cargo sliding, locking-pin animation, damage, or multi-trailer support. Joint limits and mass properties need Unity play-mode calibration. No Unity compilation or Android device test has been performed.
