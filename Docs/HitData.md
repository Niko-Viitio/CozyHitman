# HitData

A data-driven class that can be used for passing hit data to `IDamageable` instances.

## Properties
### _public_ `float` inflictedDamage
Amount of hit points inflicted by this hit.
### _public_ `Vector3` hitPoint
A point on the object where the hit has happened.
### _public_ `Vector3` hitDirection
A unit vector that is pointed towards direction of a hit. It can be, for example, bullet fly direction.
### _public_ `Collider` hitCollider
A reference to hit object's collider, if such exists. This field can be null.