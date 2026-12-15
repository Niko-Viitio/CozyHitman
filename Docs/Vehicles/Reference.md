# Vehicles: Reference

All scripts are in the Vehicles namespace, in Assets/_Project/Scripts/Vehicles.

## VehicleController

Inherits MonoBehaviour.

The brain of the car. Owns the shared data (Rigidbody, config, input, speeds) and calls the vehicle parts in a fixed order every physics step: suspension, then drive, steering, grip and parking. The parts have no FixedUpdate of their own.

Requires Rigidbody, VehicleSuspension, VehicleDrive, VehicleSteering, VehicleGrip and VehicleParking components.

### Properties

`[SerializeField] private VehicleConfig config`

The tuning asset for this car. If it's missing, an error is logged and the controller disables itself.

`[SerializeField] private bool ShowDebug`

Shows the debug text in the Game view while playing.

`public VehicleConfig Config`

Read-only access to config.

`public Rigidbody Rb`

The car's Rigidbody. Interpolation is switched on in Awake.

`public IVehicleInput InputSource`

Who is driving right now. Null means nobody drives.

`public float ForwardSpeed`

Speed along the car's nose in m/s. Negative when reversing. Updated every physics step.

`public float SideWaySpeed`

Speed across the car in m/s. Positive means sliding to the right.

`public float Speed01`

Forward speed as 0 to 1 of the config's max speed. Used as the X axis of the tuning curves.

`public bool IsGrounded`

True when at least one wheel touches the ground.

`public float Throttle`, `public float Steer`, `public bool Handbrake`

The current input from InputSource, or 0 / false when nobody drives. The parts read these, so they never need their own null checks.

### Methods

`public void SetInputSource(IVehicleInput source)`

Sets who drives the car. Null means nobody drives and the car coasts. Called by VehicleSeats.

`private void FixedUpdate()`

Splits the velocity into ForwardSpeed and SideWaySpeed, runs the suspension, and if the car is grounded runs drive, steering, grip and parking in that order.

`private void OnGUI()`

Draws the debug text: speed, grounded wheels, input, sideways speed and parked state.

`private void OnDrawGizmos()`

Draws the car's forward direction (blue) and right direction (red).

## VehicleConfig

Inherits ScriptableObject.

All tuning values for one type of car. Create one with Create > Scriptable Objects > VehicleConfig. Values changed on the asset during Play mode are kept afterwards.

### Properties

Engine

`public float maxSpeed` (30) - top speed forward in m/s.

`public float acceleration` (12) - acceleration at full throttle from standstill, in m/s².

`public float maxReverseSpeed` (8) - top speed in reverse in m/s.

`public float brakeDeceleration` (25) - deceleration when pressing against the direction of travel.

`public float handbrakeDeceleration` (15) - how quickly the handbrake stops the car when there's no throttle.

`public float coastDeceleration` (3) - how quickly the car slows down with no throttle.

`public AnimationCurve accelerationBySpeed` - acceleration multiplier. X is speed as 0 to 1 of max speed, Y is the multiplier. Falls from 1 to 0, which creates the top speed.

Steering

`public float turnRate` (120) - maximum turning speed in degrees per second.

`public AnimationCurve turnRateBySpeed` - turn rate multiplier by speed. Falls from 1 to 0.5, so the car turns less at high speed.

`public float fullSteerSpeed` (4) - below this speed in m/s steering fades out, so the car can't turn on the spot.

`public float steerResponse` (8) - how quickly turning reaches its target. Higher is snappier.

`public float visualSteerAngle` (30) - visual only: the front wheels' angle at full steering.

`public float visualSteerResponse` (10) - visual only: how quickly the front wheels turn.

Grip

`public float sidewaysGrip` (12) - how quickly sideways sliding is removed, per second. Higher means more grip.

`public float handbrakeGrip` (1.5) - grip while the handbrake is held. Lower means longer drifts.

`public float handbrakeMinSpeed` (3) - below this speed the handbrake doesn't lower grip, so a standing car doesn't slide.

Suspension

`public float restLength` (0.4) - spring length at rest, from the wheel point down to the wheel centre.

`public float wheelRadius` (0.35) - wheel radius in metres.

`public float springStrength` (30000) - spring stiffness per wheel, in newtons per metre of compression.

`public float damperStrength` (2500) - damping per wheel. Stops the car from bouncing.

Parking

`public float parkDelay` (1) - seconds of standing still without throttle before the car is held in place.

`public float parkSpeedThreshold` (0.2) - below this speed the car counts as standing still.

`public float parkReleaseSpeed` (1.5) - a hit that pushes the car faster than this releases park mode.

## VehicleSuspension

Inherits MonoBehaviour.

Raycast suspension. Shoots a ray down from each wheel point. If it hits the ground, a spring and damper push the car up at that corner, which also makes the car lean over bumps.

### Properties

`[SerializeField] private Transform[] wheelPoints`

Empty child objects where each spring starts, in the order FL, FR, RL, RR.

`[SerializeField] private LayerMask groundMask`

Layers the wheels can stand on. Should be Ground only.

`public struct WheelState`

The state of one wheel: grounded, springLength, contactPoint and contactNormal.

`public Transform[] WheelPoints`

Read-only access to wheelPoints.

`public WheelState[] Wheels`

The state of each wheel, updated every physics step.

`public int GroundedWheelCount`

How many wheels touch the ground right now.

### Methods

`public void Tick(float deltaTime)`

Called by VehicleController every physics step. Raycasts each wheel, applies the spring force at the wheel point and updates Wheels and GroundedWheelCount. Springs only push, never pull.

`private void OnDrawGizmosSelected()`

Draws each spring and wheel when the car is selected: green when grounded, yellow in the air, a red dot at the contact point and a dotted line for the ray's full reach.

## VehicleDrive

Inherits MonoBehaviour.

Pushes the car along its forward axis. Uses ForceMode.Acceleration, so changing the Rigidbody's mass doesn't change the tuning.

### Methods

`public void Tick(float deltaTime)`

Called by VehicleController every physics step while grounded. Picks one of four cases: with no throttle the car coasts (or stops quickly with the handbrake), against the direction of travel it brakes, forward it accelerates along accelerationBySpeed, and backward it reverses at half strength. Braking and coasting never overshoot past zero.

## VehicleSteering

Inherits MonoBehaviour.

Arcade steering. Sets the car's turning speed directly instead of simulating tyres.

### Methods

`public void Tick(float deltaTime)`

Called by VehicleController every physics step while grounded. Works out the target turning speed from the steer input, turnRate, turnRateBySpeed and the low-speed fade, mirrors it when reversing, and smoothly moves the car's yaw towards it. Only the yaw is changed; roll and pitch from the suspension stay untouched.

## VehicleGrip

Inherits MonoBehaviour.

Removes sideways sliding so the car moves where it points. Stands in for tyre friction.

### Methods

`public void Tick(float deltaTime)`

Called by VehicleController every physics step while grounded, after steering. Removes part of the sideways speed each step. Holding the handbrake above handbrakeMinSpeed uses handbrakeGrip instead, which makes the car drift.

## VehicleParking

Inherits MonoBehaviour.

Park mode. Once the car has stood still for a moment without throttle, it is held in place, even on slopes.

### Properties

`private float stillTimer`

How long the car has been nearly still.

`public bool IsParked`

True while the car is held in place.

### Methods

`public void Tick(float deltaTime)`

Called by VehicleController every physics step while grounded, after grip. Counts how long the car has been still and parks it after parkDelay. While parked, cancels any movement along the ground (never the suspension's up and down movement). Throttle or a hard hit above parkReleaseSpeed releases it at once.

## IVehicleInput

Interface.

Anything that can drive a car: the player, an AI, a replay.

### Properties

`float Throttle`

-1 is full brake or reverse, 1 is full throttle.

`float Steer`

-1 is full left, 1 is full right.

`bool Handbrake`

True while the handbrake is held.

## PlayerVehicleInput

Inherits MonoBehaviour. Implements IVehicleInput.

Reads the player's driving input from the Vehicle action map. See Docs/input-system.md.

### Properties

`private InputAction throttleAction`, `steerAction`, `handbrakeAction`

Vehicle/Throttle, Vehicle/Steer and Vehicle/Handbrake, found in Awake. A wrong action name throws an error right away.

`public float Throttle`, `public float Steer`, `public bool Handbrake`

Read straight from the actions whenever they're asked for.

### Methods

`private void OnEnable()`, `private void OnDisable()`

Enable and disable the three actions. Actions only give values while enabled.

## VehicleSeats

Inherits MonoBehaviour.

The car's seating manager. Puts occupants into free seats, takes them out again, and only lets the car be driven from the driver seat.

Requires VehicleController component.

### Properties

`[SerializeField] private VehicleSeat[] vehicleSeats`

All seats in the car, in switching order. Element 0 should be the driver seat.

`[SerializeField] private bool driveWithoutOccupant`

Testing option. While nobody is in the car, it can still be driven.

`public IVehicleOccupant Occupant`

Who is in the car, or null.

`public VehicleSeat CurrentSeat`

The seat the occupant sits in, or null.

`public bool HasOccupant`

True when someone is in the car.

### Methods

`public bool TryEnter(IVehicleOccupant occupant)`

Seats the occupant in a free seat, preferring the driver seat. Returns false if the occupant is null, the car is already occupied or there's no free seat.

`public void Exit()`

Takes the occupant out of the car. Clears the seat and the records first, then tells the occupant to stand at the seat's exit point, upright. If the seat has no exit point, logs a warning and the occupant stays in.

`public void SwitchSeats()`

Moves the occupant to the next seat in vehicleSeats, wrapping from the last seat back to the first. Clears the old seat, then sits in the new one, which also updates the driver input. Does nothing if nobody is in the car.

`private void Start()`

Sets the starting driver input. Runs after every Awake, so VehicleController is ready.

`private VehicleSeat FindFreeSeat()`

Returns the first free driver seat, otherwise the first free seat, otherwise null. Skips empty slots in the array.

`private void SitIn(VehicleSeat seat)`

Remembers the seat, tells the seat and the occupant, and updates the driver input.

`private void UpdateDriverInput()`

Gives the car its input when someone sits in a driver seat (or when the car is empty and driveWithoutOccupant is on). Otherwise gives it null, so the car coasts.

## VehicleSeat

Inherits MonoBehaviour.

One seat in a vehicle. Place it at eye level with the blue arrow facing forward. Remembers who is sitting in it.

### Properties

`[SerializeField] private Transform exitPoint`

Where the occupant stands after getting out.

`[SerializeField] private bool isDriver`

Tick for the driver seat: whoever sits here controls the car.

`public Transform ExitPoint`, `public bool IsDriver`

Read-only access to the settings above.

`public IVehicleOccupant Occupant`

Who is sitting in this seat, or null.

`public bool IsFree`

True when nobody sits in this seat.

### Methods

`public void SetOccupant(IVehicleOccupant occupant)`

Sets who sits in this seat. Used by VehicleSeats.

`private void OnDrawGizmos()`

Draws the seat (green for the driver seat, yellow for others) with its forward direction, and a cyan line to the exit point.

## IVehicleOccupant

Interface.

Anything that can sit in a vehicle seat, for example the player. The vehicle only talks to this, never to the occupant's own scripts.

### Methods

`void OnEnterVehicle(VehicleSeat seat)`

Called when the occupant is placed in a seat, also when switching seats.

`void OnExitVehicle(Vector3 exitPosition, Quaternion exitRotation)`

Called when the occupant leaves the vehicle. Stand at exitPosition, facing exitRotation.

## PlayerVehicleOccupant

Inherits MonoBehaviour. Implements IVehicleOccupant.

Goes on the player. Lets the player sit in vehicles without changing the player's own scripts.

Requires CharacterController component.

### Properties

`[SerializeField] private Behaviour[] disabledWhileSeated`

Components switched off while seated, normally PlayerController and InputHandler. Disabling InputHandler also switches off the Move, Jump, Sprint and Crouch actions.

`[SerializeField] private Transform view`

The player's camera. Used to measure where the eyes are.

`private Transform originalParent`

Where the player belonged before getting in, so it can be put back when getting out.

`public bool IsSeated`

True while the player sits in a vehicle.

### Methods

`public void OnEnterVehicle(VehicleSeat seat)`

The first time getting in, remembers the original parent and switches walking off. Then attaches the player to the seat, faces the seat's direction and moves the whole player so that its camera lands exactly on the seat point. The camera itself is never moved, so the player's own camera system keeps working. When switching seats, walking is already off, so it only attaches the player to the new seat and moves the camera there.

`public void OnExitVehicle(Vector3 exitPosition, Quaternion exitRotation)`

Puts the player back under its original parent, at the exit position and rotation, then switches walking back on.

`private void SetWalking(bool walking)`

Switches the CharacterController and every component in disabledWhileSeated on or off. The CharacterController must be off while seated: it's a collider (it would become part of the car's physics) and it overrides positions set by hand.

## WheelVisuals

Inherits MonoBehaviour.

Cosmetic only. Moves the wheel meshes with the suspension, turns the front wheels and spins all wheels. The physics never reads it.

Requires VehicleController and VehicleSuspension components.

### Properties

`[SerializeField] private Transform[] WheelPivots`

A pivot object per wheel, with the wheel mesh inside it. Same order as the suspension's wheel points.

`[SerializeField] private bool[] SteeringWheels`

Which wheels turn with the steering, normally the front two.

### Methods

`private void LateUpdate()`

Runs after the car has moved. Places each pivot at the end of its spring, smoothly turns the steering wheels towards the steer angle and spins all wheels according to the car's speed.

## VehicleEnterTester

Inherits MonoBehaviour.

For sandbox testing only. Will be replaced by the interaction system.

Requires PlayerVehicleOccupant component.

### Properties

`[SerializeField] private VehicleSeats seats`

The car to get into.

`[SerializeField] private float enterDistance`

How close the player has to be to get in.

### Methods

`private void Update()`

When F is pressed: gets out if seated, otherwise gets in if close enough.