namespace Game.Core.Combat;

public class Monster : IDamageable
{
    public HealthComponent Health {get; }
    private Attack EventAttack { get;}

    public Monster(double startHealth, Attack attack){ //pass into constructor
        Health = new HealthComponent(startHealth);
        EventAttack = attack;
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

        EventAttack.DoDamage(target);
    }

    
    
}