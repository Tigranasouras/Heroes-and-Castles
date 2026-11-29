using Game.Core.Combat;

namespace Game.Tests;

public class CombatTests
{
    [Fact]
    public void Monster_canDamageTable()
    {
        //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(25));
        Table table = new Table(60);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(35.0, table.Health.CurrentHealth);
    }


    [Fact]
    public void Damage_CannotReduceHealthBelowZeroo()
    {
     //overkill damage = 0   

      //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(70));
        Table table = new Table(60);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(0, table.Health.CurrentHealth);
    }


    [Fact]
    public void DeadMonster_CannotAttack()
    {
     //Attacker starts with 0 HP   

      //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(0, new Attack(25));
        Table table = new Table(60);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(60, table.Health.CurrentHealth);
    }


    [Fact]
    public void DeadTable_CannotTakeDamage()
    {
     //Destroyed target  

      //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(25));
        Table table = new Table(0);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(0, table.Health.CurrentHealth);  
    }


    [Fact]
    public void NegativeDamage_DoesNotHeal()
    {
     //Call TakeDamage directly

      //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(-25));
        Table table = new Table(60);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(60, table.Health.CurrentHealth);
    }


    [Fact]
    public void ZeroDamage_DoesNotChangeHealth()
    {
        //Call TakeDamage directly

         //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(0));
        Table table = new Table(60);

        //Act:Execute the behavior being tested
        brute.Attacking(table);

        //Assert: Verify the result matches expectations
        Assert.Equal(60, table.Health.CurrentHealth);
    }

    [Fact]
    public void Monster_CanDamageAnotherMonster()
    {
        //Target is another monster
        
         //Arrange: Create objects and establish initial conditions
        Monster brute = new Monster(100, new Attack(25));
        Monster archer = new Monster(50, new Attack(25));

        //Act:Execute the behavior being tested
        archer.Attacking(brute);

        //Assert: Verify the result matches expectations
        Assert.Equal(75, brute.Health.CurrentHealth);
    }


}