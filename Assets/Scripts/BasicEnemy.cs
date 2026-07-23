using UnityEngine;

public class BasicEnemy : Enemy
{
    protected override void Awake()
    {
        ID = Random.Range(11, 19);
        currentHealth = MaxHealth;
        UpdateIDText();
    }
}