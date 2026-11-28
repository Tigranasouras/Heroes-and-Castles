namespace Game.Core.Combat;

public class Table : IDamageable
{
    public HealthComponent Health {get;}

    public Table (double startingHealth)
    {
        Health = new HealthComponent(startingHealth);

    }
    public void TakeDamage(double damage)
    {
        Health.TakeDamage(damage);
    }

    public bool IsAlive => Health.IsAlive;


    


}