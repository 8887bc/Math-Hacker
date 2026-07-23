using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MysteryEnemy : Enemy
{
    private int lowRange;
    private int highRange;

    private int trueID; 
    private bool revealed = false;

    private Text numText; 
    private Text num2Text;
    private Text num3Text;

    protected override void Awake()
    {
        lowRange = Random.Range(5, 26);
        highRange = lowRange + 25;
        trueID = Random.Range(lowRange, highRange + 1);

        // False ID for attack values
        ID = Random.Range(lowRange, highRange + 1);

        currentHealth = MaxHealth;

        numText = transform.Find("Num").GetComponent<Text>();
        num2Text = transform.Find("Num2").GetComponent<Text>();
        num3Text = transform.Find("Num3").GetComponent<Text>();

        UpdateIDText();
    }

    protected override void UpdateIDText()
    {
        // Hide ID
        if (numText != null)
        {
            if (!revealed)
                numText.text = "??";
            else
                numText.text = trueID.ToString();
        }

        // Show range of potential ID
        if (num2Text != null)
            num2Text.text = lowRange.ToString();

        if (num3Text != null)
            num3Text.text = highRange.ToString();
    }

    public override void Attack()
    {
        base.Attack();
        StartCoroutine(EndTurn());
    }

    private IEnumerator EndTurn()
    {
        yield return new WaitForSeconds(0.8f);
        ID = Random.Range(lowRange, highRange + 1);

        if (revealed)
            UpdateIDText();
    }

    // Reveal ID when hit
    public override void Damage(int answer)
    {
        bool wasHidden = !revealed;
        base.Damage(answer);

        if (wasHidden && currentHealth < MaxHealth)
        {
            revealed = true;
            UpdateIDText();
        }
    }
}