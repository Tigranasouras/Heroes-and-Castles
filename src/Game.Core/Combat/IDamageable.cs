namespace Game.Core.Combat;



public interface IDamageable
{
    // doesn't contain health component, Describes what an
    // implementing object Must expose
    bool IsAlive { get; }

    void TakeDamage(double damage);


}