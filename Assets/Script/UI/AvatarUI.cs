using UnityEngine;
using UnityEngine.UI;

public class AvatarUI : MonoBehaviour
{
    private PlayerHeal playerHeal;
    private Image imageAvatar;
    private Sprite[] spriteArray;

    private void Awake()
    {
        imageAvatar = GetComponent<Image>();
        spriteArray = Resources.LoadAll<Sprite>("UI/Hub/LambHeadHurt");

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerHeal = playerObj.GetComponent<PlayerHeal>();
        }
    }

    private void OnEnable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnHealthChanged += HandleHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (imageAvatar == null || spriteArray == null || spriteArray.Length < 3) return;

        float healthPercent = maxHealth > 0f ? (currentHealth / maxHealth) * 100f : currentHealth;

        if (healthPercent >= 75f)
        {
            imageAvatar.sprite = spriteArray[0];
        }
        else if (healthPercent >= 40f)
        {
            imageAvatar.sprite = spriteArray[1];
        }
        else
        {
            imageAvatar.sprite = spriteArray[2];
        }
    }
}