using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public string nameScene;
    private SpriteRenderer sprite;
    private float animTimer = 0f;
    private float checkEnemyTimer = 0f;
    private float alpha = 0f;
    private float alphaDir = 1f;
    private bool hasEnemies = true;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        CheckEnemies();
    }

    private void Update()
    {
        checkEnemyTimer += Time.deltaTime;
        if (checkEnemyTimer >= 0.5f)
        {
            checkEnemyTimer = 0f;
            CheckEnemies();
        }

        if (hasEnemies)
        {
            UpdateGlowingEffect();
        }
        else
        {
            SetAlpha(0f);
        }
    }

    private void CheckEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        hasEnemies = enemies != null && enemies.Length > 0;
    }

    private void UpdateGlowingEffect()
    {
        animTimer += Time.deltaTime;
        if (animTimer > 0.1f)
        {
            if (alpha >= 0.3f) alphaDir = -1f;
            else if (alpha <= 0f) alphaDir = 1f;

            animTimer = 0f;
            SetAlpha(alpha);
            alpha += 0.02f * alphaDir;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player"))
        {
            CheckEnemies();
            if (!hasEnemies && !string.IsNullOrEmpty(nameScene))
            {
                SceneManager.LoadScene(nameScene);
            }
        }
    }

    private void SetAlpha(float a)
    {
        if (sprite != null)
        {
            Color color = sprite.color;
            color.a = a;
            sprite.color = color;
        }
    }
}
