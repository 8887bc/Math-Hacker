using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public int ID { get; protected set; }
    public virtual int AttackDamage => ID;
    public int MaxHealth;
    public GameObject Healthbar;
    public Image DeathAnimation;
    public GameObject AttackIndicator;

    public AudioSource SFXEnemyAttack;

    protected int currentHealth;

    public System.Action<Enemy> OnEnemyDeath;

    protected virtual void Awake()
    {
        ID = 5;
        currentHealth = MaxHealth;
        UpdateIDText();
    }

    // Take damage if answer is close enough
    public virtual void Damage(int answer)
    {
        int damage = Mathf.Abs(ID - answer);
        if (damage < 5)
        {
            damage = (0 - damage + 5) * 10;
            damage += Random.Range(0, 10);
            currentHealth -= damage;
            ScaleHealthbar();
            Debug.Log($"Enemy took {damage} damage! It has {currentHealth} health.");
        }
        else
        {
            Debug.Log("Not close enough to hit.");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Handle death
    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} has died.");
        if (DeathAnimation != null)
            StartCoroutine(PlayDeathAnimation());
        else
            FinishDeath();
    }
    private void FinishDeath()
    {
        OnEnemyDeath?.Invoke(this);
        Destroy(gameObject);
    }

    // Death animation
    private IEnumerator PlayDeathAnimation()
    {
        RectTransform rect = DeathAnimation.rectTransform;
        rect.localScale = new Vector3(0, 1, 1);

        float elapsed = 0f;
        float duration = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rect.localScale = new Vector3(t, 1, 1);
            yield return null;
        }

        rect.localScale = new Vector3(1, 1, 1);

        FinishDeath();
    }

    // Adjust healthbar width based on current health
    protected void ScaleHealthbar()
    {
        if (!Healthbar) return;

        Vector3 scale = Healthbar.transform.localScale;
        scale.x = Mathf.Max(0f, (float)currentHealth / MaxHealth);
        Healthbar.transform.localScale = scale;
    }

    // Display ID
    protected virtual void UpdateIDText()
    {
        Text textComponent = GetComponentInChildren<Text>();
        if (textComponent)
            textComponent.text = ID.ToString();
    }

    
    public virtual void Attack()
    {
        if (currentHealth > 0)
        {
            StartCoroutine(AnimateAttack());
        }
    }

    // Attack animation
    private IEnumerator AnimateAttack()
    {
        if (AttackIndicator == null) yield break;

        AttackIndicator.SetActive(false);

        for (int i = 0; i < 2; i++)
        {
            SFXEnemyAttack.Play();
            AttackIndicator.SetActive(true);
            yield return new WaitForSeconds(0.2f);

            AttackIndicator.SetActive(false);
            yield return new WaitForSeconds(0.2f);
        }

        AttackIndicator.SetActive(false);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

}