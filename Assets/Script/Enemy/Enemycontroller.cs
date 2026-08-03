using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private TakeDamage takeDamage;
    private Patrol patrolGoblin;
    private CapsuleCollider2D goblinCollider;
    private AttackRange attackRange;

    private bool chasePlayer = true;

    public float CurrentHealth => takeDamage != null ? takeDamage.CurrentHealth : 0f;
    public bool IsAlive => takeDamage != null && takeDamage.IsAlive;

    private void Awake()
    {
        takeDamage = GetComponent<TakeDamage>();
        patrolGoblin = GetComponent<Patrol>();
        goblinCollider = GetComponent<CapsuleCollider2D>();
        attackRange = GetComponentInChildren<AttackRange>();
    }

    private void OnEnable()
    {
        if (takeDamage != null)
        {
            takeDamage.OnDied += HandleEnemyDied;
        }
    }

    private void OnDisable()
    {
        if (takeDamage != null)
        {
            takeDamage.OnDied -= HandleEnemyDied;
        }
    }

    private void HandleEnemyDied()
    {
        if (patrolGoblin != null) patrolGoblin.enabled = false;
        if (goblinCollider != null) goblinCollider.enabled = false;
        Invoke(nameof(DestroyGameObject), 3f);
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player") && IsAlive)
        {
            if (patrolGoblin != null) patrolGoblin.enabled = false;

            if (chasePlayer)
            {
                transform.position = Vector2.MoveTowards(transform.position, collider.transform.position, 3f * Time.deltaTime);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player") && IsAlive)
        {
            if (patrolGoblin != null) patrolGoblin.enabled = true;
        }
    }

    private void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    public void StateAttack(int a)
    {
        chasePlayer = a == 0;
    }

    public void MakeHitPlayer()
    {
        if (attackRange != null)
        {
            attackRange.HitPlayer();
        }
    }
}
