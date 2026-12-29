# AI traffic prototype setup

## Components

- `TrafficVehicleAI`: attach to a traffic-car prefab with a Rigidbody and solid collider.
- `TrafficVehicleSpawner`: attach to a scene manager and assign the prefab plus spawn transforms.
- `TrafficSignalController`: attach to a traffic-light object with a collider placed across the approaching lane.
- `TrafficSignalCycleController`: add to the same signal object to cycle green, yellow and red automatically. Adjust phase durations in the Inspector.

## Route setup

1. Create empty waypoint transforms along one lane, in driving order.
2. Assign the transforms to the AI prefab's `waypoints` array.
3. Keep waypoint heights near the road surface and space them more closely around bends.
4. Enable `loopRoute` for a circular test route. Disable it for a route that ends and despawns only when a later lifecycle system is added; currently it stops at the final waypoint.
5. Set the spawner's spawn points so their forward direction matches the first route segment.

## Prototype behaviour and limits

Vehicles follow one fixed route, slow near waypoints, brake for detected obstacles, stop for a red signal collider, and reduce speed when approaching a yellow signal. The signal cycle is independent per signal object; coordinated multi-direction intersection phases are not implemented. Spawning is capped and checks nearby AI vehicles before creating another one.

This is a first traffic prototype, not a full traffic simulation. It has no lane changing, intersections/right-of-way logic, pedestrian awareness, traffic density adaptation, vehicle pooling, damage, or route finding. Layer masks, colliders, Rigidbody mass/drag, routes, and performance must be tuned and tested in Unity Play Mode and on Android.
