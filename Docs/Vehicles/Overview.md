# Vehicles: Overview

The vehicle system is an arcade style car with raycast suspension. The player drives it in first person from the driver seat, and can sit in other seats as a passenger.

TODO: AI Police vehicle patrol, vehicle NPC traffic, vehicle window mounting.

## How the car works

VehicleController is the "brain" of the car. It holds the shared data that every part needs: the Rigidbody, the VehicleConfig with all tuning values, the current input and the car's speed. Every physics step (FixedUpdate) it calls the vehicle parts one by one in a fixed order. The parts don't have a FixedUpdate of their own, so the order is always clear and easy to follow.

The order is: suspension first, then drive, steering, grip and parking. If no wheel touches the ground after the suspension step, the car stops there, so there's no driving, steering or grip in the air.

VehicleSuspension holds the car up. It shoots a ray down from each of the four wheel points. If a ray hits the ground, the spring at that corner is compressed and pushes the car up at that point. A damper slows the movement down so the car doesn't bounce forever. Because each corner is pushed separately, the car leans naturally over bumps.

VehicleDrive pushes the car forward or backward along its nose. With no input the car coasts slowly to a stop. Pressing against the direction of travel brakes, and when the car is almost stopped it starts reversing. Acceleration fades out near top speed, following a curve in the config. Holding the handbrake without throttle stops the car quickly.

VehicleSteering turns the car by setting its turning speed directly, instead of simulating tyres. The car can't turn while standing still, steering is mirrored when reversing, and it turns less at high speed.

VehicleGrip makes the car go where it points. Rotating a car doesn't change the direction it's moving, so grip removes the sideways part of the movement a little every step. Holding the handbrake at speed lowers the grip, which makes the car drift.

VehicleParking holds the car in place when it has stood still for a moment without throttle, so it doesn't slowly slide on slopes. Throttle, or a hard hit from something else, releases it.

All tuning values are in a VehicleConfig asset, so different cars can feel different without any code changes.

## Input

The car never reads the keyboard directly. It asks an IVehicleInput for throttle, steering and handbrake. PlayerVehicleInput is the player's version, and it reads these from the Vehicle action map (see Docs/input-system.md). An AI driver would simply be another IVehicleInput.

## Seats

VehicleSeats on the car is the seating manager. It knows which seats the car has, who is sitting where, and it decides whether the car gets driving input. Only someone in a driver seat can drive. When nobody drives, the car gets no input and coasts.

VehicleSeat is one seat. It is placed where the occupant's eyes should be, facing forward. It knows whether it's the driver seat, where its exit point is, and who is sitting in it.

IVehicleOccupant is how the car talks to whoever sits down, without knowing who it is. The car only tells the occupant two things: "you're now in this seat" and "you're getting out, stand here". PlayerVehicleOccupant is the player's version. When the player gets in, it switches walking off (PlayerController, InputHandler and the CharacterController), attaches the player to the seat, and moves the whole player so that its own camera ends up exactly at the seat point. The player's camera keeps working as normal and moves with the car. When the player gets out, it puts the player at the exit point standing upright and switches walking back on.

While seated, the player can switch seats with X (the SwitchSeat action in the Vehicle map, read by PlayerVehicleInteraction). VehicleSeats moves the occupant to the next seat in its seats array and wraps from the last seat back to the first, so the array order is the switching order and element 0 should be the driver seat. Moving out of the driver seat takes the driving input away, so the car coasts and then parks. For now the car holds one occupant at a time, so the next seat is always free.

## Wheels

WheelVisuals is only for looks. It moves the wheel meshes to the end of each spring, turns the front wheels smoothly with the steering and spins all wheels with the car's speed. The physics never reads it.