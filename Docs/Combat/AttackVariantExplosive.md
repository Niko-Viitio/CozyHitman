# AttackVariantExplosive
> Inherits `AttackVariant`.

A data-driven class that provides calling AttackManager methods with pre-filled arguments. Used for explosive attacks.

## Properties
### _[SerializeField]_ _protected_ `float` lowestDamage
The minimum damage of an explosion's damage falloff.
## Methods
### _public_ `AttackVariantExplosive`(`float` lowestDamage, `float` highestDamage, `float` distance, `float` consequentHitPowerCoefficient)
Constructor.
### _public_ _virtual_ `AttackResults` Attack(`Vector3` origin, `Vector3` direction, `int` layerMask = Physics.DefaultRaycastLayers, `Predicate<IDamageable>` additionalCheck = null)
`AttackVariant.Attack` override, calling `AttackVariantExplosive.Attack` that goes without `direction` argument.
### _public_ _virtual_ `AttackResults` Attack(`Vector3` origin, `int` layerMask = Physics.DefaultRaycastLayers, `Predicate<IDamageable>` additionalCheck = null)
Calls `AttackManager.Explode` with given arguments and properties.