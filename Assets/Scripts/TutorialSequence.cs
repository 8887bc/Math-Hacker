using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TutorialSequence : MonoBehaviour
{
    public GameObject Part1;
    public GameObject Part2;
    public GameObject Part3;
    public GameObject Part4;
    public GameObject Part5;

    public Image WipeTransition;

    public float waitBefore;
    public float wipeDuration;
    public float holdTime;

    void Start()
    {
        LevelDatabase db = LevelDatabase.Load(); // Load level database

        bool anyUnlocked = db.levels.Exists(l => l.unlocked);

        if (anyUnlocked)
        {
            gameObject.SetActive(false);
            return;
        }
        StartCoroutine(Tutorial());
    }

    IEnumerator Tutorial()
    {
        yield return new WaitForSeconds(waitBefore);
        yield return StartCoroutine(PlayStep(Part1));
        yield return StartCoroutine(PlayStep(Part2));
        yield return StartCoroutine(PlayStep(Part3));
        yield return StartCoroutine(PlayStep(Part4));
        yield return StartCoroutine(PlayStep(Part5));
    }

    IEnumerator PlayStep(GameObject part)
    {
        Part1.SetActive(false);
        Part2.SetActive(false);
        Part3.SetActive(false);
        Part4.SetActive(false);
        Part5.SetActive(false);

        part.SetActive(true);
        yield return StartCoroutine(Wipe(1, 0));
        yield return new WaitForSeconds(holdTime);
        yield return StartCoroutine(Wipe(0, 1));
    }

    // Shrink scale x of wipe transition image
    IEnumerator Wipe(float start, float end)
    {
        float t = 0f;

        while (t < wipeDuration)
        {
            float progress = t / wipeDuration;

            float x = Mathf.Lerp(start, end, progress);
            WipeTransition.rectTransform.localScale = new Vector3(x, 1f, 1f);

            t += Time.deltaTime;
            yield return null;
        }

        WipeTransition.rectTransform.localScale = new Vector3(end, 1f, 1f);
    }

}