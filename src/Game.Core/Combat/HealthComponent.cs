namespace Game.Core.Combat;

public class HealthComponent
{

    public double CurrentHealth {get; private set;}


    public HealthComponent(double health)
    {
        if (health < 0) //Ensures no starting negative health
        {
            health = 0;
        }
        
        CurrentHealth = health;
    }

    public bool IsAlive => CurrentHealth > 0 ;



    public void TakeDamage(double damage)
    {
        if (!double.IsFinite(damage) || damage <= 0 || !IsAlive)
        {
            return;
        }
        CurrentHealth = Math.Max(0, CurrentHealth - damage);
    }
    
}