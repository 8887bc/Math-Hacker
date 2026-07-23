using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SwitchEnemy : Enemy
{
    private int ID1;
    private int ID2;

    private Text numText;
    private Text num2Text;

    protected override void Awake()
    {
        ID1 = Random.Range(6, 20);
        ID2 = Random.Range(38, 91);

        ID = ID1;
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

    // Switch between two IDs
    private void SwapID()
    {
        if (ID == ID1)
            ID = ID2;
        else
            ID = ID1;

        UpdateIDText();
    }

    // Update text to current ID
    protected override void UpdateIDText()
    {
        if (numText != null)
            numText.text = ID.ToString();

        int standby = (ID == ID1) ? ID2 : ID1;

        if (num2Text != null)
            num2Text.text = standby.ToString();
    }
}