public interface IDamageable
{
    /// <summary>
    /// Event that should be invoked on damageable entity's death.
    /// </summary>
    public event System.Action HasDied;
    /// <summary>
    /// A function that should decrease entity's health. It is supposed that if
    /// health falls to 0 (or under 0), then entity should invoke HasDied event.
    /// </summary>
    /// <param name="amount">Amount of inflicted damage.</param>
    public void TakeDamage(float amount);
}