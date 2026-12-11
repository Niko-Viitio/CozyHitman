// Interface that should be implemented on hittable and damageable entities.
// See Docs for more information.

public interface IDamageable
{
    public event System.Action<HitData> HasDied;
    public void TakeHit(HitData hitData);
}