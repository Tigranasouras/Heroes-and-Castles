namespace Game.Core.Combat;

public class Monster : IDamageable
{
    public HealthComponent Health {get; }
    public Attack EventAttack { get;}

    public Monster(double startHealth, Attack attack){ //pass into constructor
        Health = new HealthComponent(startHealth);
        EventAttack = attack;
    } 

    public bool IsAlive => Health.CurrentHealth > 0 ;

    public void TakeDamage(double damage)
    {
        if (damage <= 0)
        {
            return;
        }
        Health.TakeDamage(damage);
    }


    public void Attacking(IDamageable target)
    {
        if (!target.IsAlive)
        {
            return; //can't attack a dead person
        }

        EventAttack.DoDamage(target);
    }

    
    
}