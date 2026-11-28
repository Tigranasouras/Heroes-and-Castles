namespace Game.Core.Combat;

public class HealthComponent
{

    public double CurrentHealth {get; private set;}


    public HealthComponent(double health)
    {
        CurrentHealth = health;
    }


    public void TakeDamage(double damage)
    {
        CurrentHealth = Math.Max(0, CurrentHealth - damage);
        Console.WriteLine("I've been attacked!");
    }
    
}