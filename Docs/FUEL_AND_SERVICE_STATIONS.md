# Fuel system prototype

## Components

- Add TruckFuelSystem to the truck root beside TruckDrivetrain.
- Optionally assign the drivetrain reference. Tank capacity and starting fuel can be tuned in the Inspector.
- Add a trigger Collider to a fuel pump/service area and attach FuelStationTrigger.
- Set the station's price per litre.

The fuel system consumes fuel over time using a simple throttle/RPM-based estimate. When the tank is empty, the drivetrain is told that fuel is unavailable and drive torque is disabled. The driver can refuel only while the truck is inside a station trigger.

The HUD has a REFUEL action. It attempts to fill the tank using the local credit balance shared with cargo rewards. Fuel price and credits are prototype values and are not a real-world price model.

## Limitations

- No diesel engine start/stop, fuel pump animation, fuel gauge display or sound yet.
- Fuel consumption is a rough gameplay estimate, not a calibrated engine map.
- Fuel level resets to the configured starting amount on scene load; fuel persistence is not implemented.
- There is no server-authoritative economy or anti-cheat.
- Station zones and the HUD must be present in a Unity scene and tested.
- Not compiled or tested in Unity Editor or on Android.
