using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ChaosEnemy : Enemy
{
    private int ID2;

    private Text numText;
    private Text num2Text;

    protected override void Awake()
    {
        ID = Random.Range(-4, 93);
        ID2 = Random.Range(-4, 93);

        currentHealth = MaxHealth;

        numText = transform.Find("Num").GetComponent<Text>();
        num2Text = transform.Find("Num2").GetComponent<Text>();

        Debug.Log(num2Text);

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
        SwapID();
    }

    // Change ID to random number every turn
    private void SwapID()
    {
        ID = ID2;
        ID2 = Random.Range(-4, 93);

        UpdateIDText();
    }

    // Update number to match ID
    protected override void UpdateIDText()
    {
        if (numText != null)
            numText.text = ID.ToString();

        int standby = ID2;

        if (num2Text != null)
            num2Text.text = standby.ToString();
    }
}