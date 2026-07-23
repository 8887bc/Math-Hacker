using UnityEngine;

public class SmallEnemy : Enemy
{
    protected override void Awake()
    {
        ID = Random.Range(2, 9);
        currentHealth = MaxHealth;
        UpdateIDText();
    }
}