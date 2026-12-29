# Cargo jobs prototype

This source-only milestone adds a basic contract loop. It is not yet connected to a finished garage, map marker, navigation system or polished job-board UI.

## Create a contract

1. In Unity, create an asset with Assets > Create > Uzbekistan Truck Simulator > Cargo Job.
2. Set its cargo name, description, payload mass and reward.
3. Add CargoJobManager to the truck root.
4. Assign the truck's TruckVehicleController and TrailerCouplingController references. Both components should be on the same truck root.
5. Ensure the trailer has TrailerPhysicsController and can be coupled before accepting a job.

Call CargoJobManager.AcceptJob(jobAsset) from a future job-board button. The manager refuses a job if a contract is already active or no attached trailer is available. Accepting a job applies its payload mass to that trailer.

## Delivery depot

1. Create a depot object with a Collider marked Is Trigger.
2. Add CargoDeliveryZone.
3. Assign the truck's CargoJobManager.

Entering the zone with the same truck and the same attached trailer completes the active job, clears the trailer payload and adds the reward to the local PlayerPrefs credit balance. The manager exposes JobAccepted and JobCompleted events for HUD updates.

## Current limitations

- Credits are local PlayerPrefs data, not server-authoritative or cheat-resistant.
- No persistence for an active contract after closing the game.
- No cargo loading animation, cargo model, damage, fuel cost, tolls or route-distance validation.
- A job asset is a prototype data definition; no in-game job board is generated yet.
- This code has not been compiled or tested in Unity Play Mode or on Android.
