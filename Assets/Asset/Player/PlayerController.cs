using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerHeal playerHeal;
    [SerializeField] private TakeDmgEffect takeDmgEffect = new TakeDmgEffect();

    private void Awake()
    {
        playerHeal = GetComponent<PlayerHeal>();
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (takeDmgEffect != null)
        {
            takeDmgEffect.Initialize(this, sprite);
        }
    }

    private void OnEnable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnDamageTaken += HandleDamageTaken;
        }
    }

    private void OnDisable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnDamageTaken -= HandleDamageTaken;
        }

        if (takeDmgEffect != null)
        {
            takeDmgEffect.ResetColor();
        }
    }

    private void HandleDamageTaken(float damageAmount)
    {
        if (takeDmgEffect != null)
        {
            takeDmgEffect.PlayEffect();
        }
    }
}
