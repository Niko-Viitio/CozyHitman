# AttackVariant

A data-driven class that provides calling AttackManager methods with pre-filled arguments.

## Properties
### _[SerializeField]_ _protected_ `float` baseDamage
The base damage of the attack.
### _[SerializeField]_ _protected_ `float` distance
Maximum distance of a raycast that the attack can use.
### _[SerializeField]_ _protected_ `float` consequentHitPowerCoefficient
Multiplier of the damage per every consequently hit object. If 0, this attack hits only first met object of the attack raycast; If 1, this attack will pierce through all objects in bounds of attack distance.
## Methods
### _public_ `AttackVariant`(`float` baseDamage, `float` distance, `float` consequentHitPowerCoefficient)
Constructor.
### _public_ _virtual_ `AttackResults` Attack(`Vector3` origin, `Vector3` direction, `int` layerMask = Physics.DefaultRaycastLayers, `Predicate<IDamageable>` additionalCheck = null)
A wrapper around `AttackManager.Attack`, using arguments and properties of this instance.