using System;
using UnityEngine;

public class TakeDamage : MonoBehaviour, IDamageable
{
    [SerializeField] private RegenerableStat health = new RegenerableStat();

    public Faction TargetFaction => Faction.Enemy;
    public float CurrentHealth => health.Current;
    public float MaxHealth => health.Max;
    public bool IsAlive => health.Current > 0f;

    public event Action<float> OnDamageTaken;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        health.OnValueChanged += (cur, max) => OnHealthChanged?.Invoke(cur, max);
        health.OnDepleted += () => OnDied?.Invoke();
    }

    private void Start()
    {
        health.Initialize();
    }

    public void ApplyDamage(DamageData damageData)
    {
        if (!IsAlive) return;

        health.Decrease(damageData.Amount);
        OnDamageTaken?.Invoke(damageData.Amount);
    }

    public void ApplyDamage(float amount)
    {
        ApplyDamage(new DamageData(amount, Faction.Player));
    }

    void IDamageable.TakeDamage(DamageData damageData)
    {
        ApplyDamage(damageData);
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.collider != null && collision2D.collider.isTrigger) return;

        if (collision2D.gameObject.TryGetComponent<ICombatData>(out var combatData))
        {
            if (combatData.SourceFaction != TargetFaction)
            {
                ApplyDamage(new DamageData(combatData.Damage, combatData.SourceFaction, collision2D.gameObject));
            }
        }
    }
}
