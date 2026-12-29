# Manual gearbox controls

The prototype manual gearbox uses these rules:

- Press and hold **CLUTCH** before selecting any gear, including neutral.
- Forward gears are limited to the configured ratio array (six by default).
- Reverse is rejected while absolute vehicle speed is above 2.5 km/h.
- A rejected shift leaves the current gear unchanged. The HUD currently has no dedicated rejection message, so the selected gear display remains the source of truth.
- Release the clutch after selecting a gear to transmit drive torque.

These are prototype gameplay safeguards, not a calibrated simulation of a particular truck transmission. Gear ratios, clutch engagement, engine inertia, synchronizers and drivetrain damage still need vehicle-specific tuning and Play Mode tests.
