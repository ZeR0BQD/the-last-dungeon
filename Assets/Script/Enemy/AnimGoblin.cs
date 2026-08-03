using UnityEngine;

public class AnimGoblin : MonoBehaviour
{
    private TakeDamage takeDamage;
    private Animator animator;
    private CheckMove checkMove;
    private AttackRange attackRange;
    [SerializeField] private TakeDmgEffect takeDmgEffect = new TakeDmgEffect();

    private static readonly int MoveHash = Animator.StringToHash("Move");
    private static readonly int DealHash = Animator.StringToHash("Deal");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int IdleHash = Animator.StringToHash("Idle");

    private void Awake()
    {
        takeDamage = GetComponent<TakeDamage>();
        animator = GetComponent<Animator>();
        checkMove = GetComponent<CheckMove>();
        attackRange = GetComponentInChildren<AttackRange>();

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (takeDmgEffect != null)
        {
            takeDmgEffect.Initialize(this, sprite);
        }
    }

    private void OnEnable()
    {
        if (takeDamage != null)
        {
            takeDamage.OnDamageTaken += HandleDamageTaken;
            takeDamage.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (takeDamage != null)
        {
            takeDamage.OnDamageTaken -= HandleDamageTaken;
            takeDamage.OnDied -= HandleDied;
        }

        if (takeDmgEffect != null)
        {
            takeDmgEffect.ResetColor();
        }
    }

    private void Update()
    {
        if (takeDamage != null && !takeDamage.IsAlive) return;

        if (checkMove != null && animator != null)
        {
            animator.SetBool(MoveHash, checkMove.isMove);
        }

        if (attackRange != null && attackRange.isAttack && animator != null)
        {
            animator.Play(HitHash);
        }
    }

    private void HandleDamageTaken(float damageAmount)
    {
        if (takeDmgEffect != null)
        {
            takeDmgEffect.PlayEffect();
        }
    }

    private void HandleDied()
    {
        if (animator != null)
        {
            animator.Play(DealHash);
        }
    }

    public void AttackAnimationEnd()
    {
        if (animator != null)
        {
            animator.Play(IdleHash);
        }
    }
}
