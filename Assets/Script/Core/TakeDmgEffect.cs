using System.Collections;
using UnityEngine;

[System.Serializable]
public class TakeDmgEffect
{
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private int flashCount = 3;
    [SerializeField] private float flashInterval = 0.1f;

    private MonoBehaviour runner;
    private SpriteRenderer targetSprite;
    private Color originalColor = Color.white;
    private Coroutine flashCoroutine;
    private WaitForSeconds waitInterval;

    public TakeDmgEffect()
    {
    }

    public TakeDmgEffect(Color flashColor, int flashCount = 3, float flashInterval = 0.1f)
    {
        this.flashColor = flashColor;
        this.flashCount = flashCount;
        this.flashInterval = flashInterval;
    }

    public void Initialize(MonoBehaviour coroutineRunner, SpriteRenderer sprite)
    {
        runner = coroutineRunner;
        targetSprite = sprite;
        waitInterval = new WaitForSeconds(flashInterval);

        if (targetSprite != null)
        {
            originalColor = targetSprite.color;
        }
    }

    public void PlayEffect()
    {
        if (runner == null || targetSprite == null || !runner.gameObject.activeInHierarchy) return;

        if (flashCoroutine != null)
        {
            runner.StopCoroutine(flashCoroutine);
            targetSprite.color = originalColor;
        }

        flashCoroutine = runner.StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        if (waitInterval == null) waitInterval = new WaitForSeconds(flashInterval);

        for (int i = 0; i < flashCount; i++)
        {
            targetSprite.color = flashColor;
            yield return waitInterval;
            targetSprite.color = originalColor;
            yield return waitInterval;
        }

        flashCoroutine = null;
    }

    public void ResetColor()
    {
        if (runner != null && flashCoroutine != null)
        {
            runner.StopCoroutine(flashCoroutine);
        }

        if (targetSprite != null)
        {
            targetSprite.color = originalColor;
        }

        flashCoroutine = null;
    }
}
