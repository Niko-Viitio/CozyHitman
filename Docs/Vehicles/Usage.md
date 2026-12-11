# Vehicles: Usage

## Important first

Every surface the car drives on must be on the Ground layer. The suspension rays only hit Ground, so on any other layer the car falls through the floor. The car itself is on the Vehicle layer.

## Putting a car in a scene

Drag Assets/_Project/Prefabs/Vehicles/Car.prefab into the scene and place it slightly above Ground-layer surfaces.

The car only drives when someone sits in the driver seat. If you want to test the car without a player, tick "Drive Without Occupant" on the VehicleSeats component of your car in the scene. You will then need some camera that follows the car.

## Setting up the player for testing

The player prefab and the interaction system aren't connected to the car yet. Until then, set up the Player in your own sandbox scene like this (on the Player in the scene, not on Player.prefab):

Add PlayerVehicleOccupant. Drag the player's camera object into View, and drag PlayerController and InputHandler into Disabled While Seated.

Add VehicleEnterTester and drag the car into Seats. In Play mode, walk close to the car and press F to get in, and press F again to get out.

The sandbox camera, if you have one, should be disabled, because the player uses its own camera.

You can also simply open Sandbox_Jimi, where everything is already set up. Please don't save or commit changes to it.

## Changing the car

Always change the car in Prefab Mode by double-clicking Car.prefab, not on a car that's in a scene. Changes made in a scene only stay in that scene.

The car has only one Rigidbody, on the root object. The root also has VehicleController and its parts, PlayerVehicleInput, VehicleSeats and WheelVisuals, and its scale stays at 1, 1, 1.

CarBody is the body mesh with a BoxCollider. The collider also works as a bump stop if the suspension runs out of travel. WheelPoints holds four empty objects where the springs start, placed inside the body above each wheel. WheelVisuals holds a pivot object for each wheel, with the wheel mesh inside it. Seats holds a VehicleSeat for every seat, placed at eye level with the blue arrow pointing forward. ExitPoints holds one empty object per seat, beside the doors, where the player stands after getting out.

Decorative meshes must not have colliders, because every collider under the car becomes part of its physics. Only CarBody has a collider.

## Tuning

All driving values are in the VehicleConfig asset, and every value has a tooltip explaining it. Note that changes made to the asset during Play mode are kept when you stop playing, so check what changed before committing.

## Debugging

While playing, the Game view shows the speed, how many wheels touch the ground, the input values, the sideways speed and whether the car is parked.

When the car is selected in the Scene view, the suspension is drawn as lines and circles: green means the wheel touches the ground, yellow means it's in the air. Seats are drawn as small spheres (green for the driver seat, yellow for others), and a cyan line shows each seat's exit point.