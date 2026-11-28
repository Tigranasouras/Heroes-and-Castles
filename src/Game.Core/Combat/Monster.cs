namespace Game.Core.Combat;

public class Monster : IDamageable
{
    public HealthComponent Health {get; }
    private readonly Attack _attack; //prevets field from being reassigned outside iitializatio or construction

    public Monster(double startHealth, Attack attack){ //pass into constructor
        Health = new HealthComponent(startHealth);
        _attack = attack;
    } 


    public void TakeDamage(double damage)
    {
        Health.TakeDamage(damage);
    }
    public bool IsAlive => Health.IsAlive;


    public void Attacking(IDamageable target)
    {
        if (!IsAlive)
        {
            return; //can't attack if we're dead
        }

        _attack.DoDamage(target);
    }

    
    
}