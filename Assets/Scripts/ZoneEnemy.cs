using System.Collections;
using UnityEngine;

public class ZoneEnemy : Enemy
{
    protected override void Awake()
    {
        ID = Random.Range(15, 56);
        currentHealth = MaxHealth;
        UpdateIDText();
    }

    // Shift to new ID within 7
    public void ShiftID()
    {
        int newID = ID + Random.Range(-7, 8);
        newID = Mathf.Clamp(newID, 15, 55);
        ID = newID;
        UpdateIDText();
    }

    public override void Attack()
    {
        base.Attack(); 
        StartCoroutine(EndTurn());
    }

    private IEnumerator EndTurn()
    {
        yield return new WaitForSeconds(0.9f);
        ShiftID();
    }
}