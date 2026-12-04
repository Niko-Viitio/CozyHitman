# AttackManager

A static class used for casting raycast-based attacks on `IDamageable` objects.

## Properties
### _public_ _static_ `float` raycastDefaultMaxDistance = 1000.0f
Default max distance of every raycast. Used if `distance` argument is equal or less to 0 in any `Attack`/`Explode`, `Raycast`, `RaycastAndDamage` methods.
## Methods
### _private_ _static_ `RaycastResults` Raycast(`Vector3` origin, `Vector3` direction, `float` distance = -1f, `int` layerMask = Physics.DefaultRaycastLayers)
Wrapper around `Physics.RaycastAll`. Returns `new RaycastResults(ray, hits)` where `ray` is originally used ray for `Physics.RaycastAll` and `hits` is a sorted `RaycastHit[]` by hit distance.
### _private_ _static_ `AttackResults` RaycastAndDamage(`float` damage, `Vector3` origin, `Vector3` direction, `float` distance = -1f, `float` consequentHitPowerCoefficient = 0.0f, `int` layerMask = Physics.DefaultRaycastLayers, `Predicate<IDamageable>` additionalCheck = null)
Main method that calls `IDamageable.TakeHit` on hit `IDamageable` objects received from `Raycast` method call. It skips non-`IDamageable` objects. Every consequently hit object, even if it's not `IDamageable`, multiplies damage by `consequentHitPowerCoefficient`. This way, if `consequentHitPowerCoefficient` is 0, `RaycastAndDamage` can damage only first object, hit by `Raycast`, and after that no other object on this ray is damaged. But if `consequentHitPowerCoefficient` is 1, then all hit objects are pierced through without any damage decrease.
TODO: add `IDamageable`-specific damage absorption value that will decrease damage as well.
If `additionalCheck` is specified, it will be ran on every hit `IDamageable` object before dealing hit to it (via `IDamageable.TakeHit`). If `additionalCheck` returns false, this `IDamageable` will not receive a hit.
### _public_ _static_ `AttackResults` Attack(...)
Public wrapper method around `RaycastAndDamage`. Uses pretty much the same arguments. Few overrrides with different arguments exist for the sake of usability: some ask for not a direction & distance, but a target `Vector3` or a target `Transform`, making it easier to use when checking for automatic attacks on a specific target object.
### _public_ _static_ `AttackResults` Explode(`float` minDamage, `float` maxDamage, `Vector3` origin, `float` maxExplosionDistance = 10f, `float` consequentHitPowerCoefficient = 0.0f, `int` layerMask = Physics.DefaultRaycastLayers, `Predicate<IDamageable>` additionalCheck = null)
A wrapper around Attack that allows casting attack on all `IDamageable` objects within given radius (`maxExplosionDistance`). The further an object is, the smaller damage is, ranging from `maxDamage` at distance 0 to `minDamage` at distance `maxExplosionDistance`.