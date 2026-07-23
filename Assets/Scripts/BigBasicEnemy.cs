using UnityEngine;

public class BigBasicEnemy : Enemy
{
    protected override void Awake()
    {
        ID = Random.Range(21, 50);
        currentHealth = MaxHealth;
        UpdateIDText();
    }
}