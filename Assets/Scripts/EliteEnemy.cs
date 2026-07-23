using UnityEngine;

public class EliteEnemy : Enemy
{
    protected override void Awake()
    {
        ID = Random.Range(51, 81);
        currentHealth = MaxHealth;
        UpdateIDText();
    }
}