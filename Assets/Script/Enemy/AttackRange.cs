using UnityEngine;

public class AttackRange : MonoBehaviour
{
    public float damage = 10f;
    private PlayerHeal playerHeal;

    [HideInInspector] public bool isAttack = false;
    private bool isPlayerInRange = false;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerHeal = playerObj.GetComponent<PlayerHeal>();
        }
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            isAttack = true;
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            isAttack = false;
            isPlayerInRange = false;
        }
    }

    public void HitPlayer()
    {
        if (isPlayerInRange && playerHeal != null && playerHeal.IsAlive)
        {
            playerHeal.TakeDamage(damage);
        }
    }
}
