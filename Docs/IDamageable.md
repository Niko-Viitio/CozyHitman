# IDamageable

`IDamageable` is an interface that should be used on damageable objects such as NPCs, players and explosive barrels.

## Events
### _public_ _event_ `System.Action<HitData>` HasDied
Event that should be invoked on damageable entity's death. Please ensure that this event will not be invoked with every consequential hit after death. This event is supposed to be invoked only once.
As an argument, you can pass last inflicted hit before death or null when invoking this event.

## Methods
### _public_ `void` TakeHit(`HitData` hitData)
A function that should decrease entity's health. It is supposed that if health falls to 0 (or under 0), then entity should invoke HasDied event.