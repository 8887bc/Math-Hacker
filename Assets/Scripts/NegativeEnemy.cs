using UnityEngine;

public class NegativeEnemy : Enemy
{
    public override int AttackDamage => 30; // Custom attack value
    protected override void Awake()
    {
        ID = Random.Range(-8, 0);
        currentHealth = MaxHealth;
        UpdateIDText();
    }
}