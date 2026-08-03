using System;
using UnityEngine;

public class PlayerHeal : MonoBehaviour, IDamageable
{
    [SerializeField] private RegenerableStat health = new RegenerableStat();
    [SerializeField] private RegenerableStat mana = new RegenerableStat();

    public Faction TargetFaction => Faction.Player;
    public float CurrentHealth => health.Current;
    public float MaxHealth => health.Max;
    public bool IsAlive => health.Current > 0f;

    public float CurrentMana => mana.Current;
    public float MaxMana => mana.Max;

    public event Action<float> OnDamageTaken;
    public event Action<float> OnHealed;
    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnManaChanged;
    public event Action OnDied;

    private void Awake()
    {
        health.OnValueChanged += (cur, max) => OnHealthChanged?.Invoke(cur, max);
        health.OnDepleted += () => OnDied?.Invoke();
        mana.OnValueChanged += (cur, max) => OnManaChanged?.Invoke(cur, max);
    }

    private void Start()
    {
        health.Initialize();
        mana.Initialize();
    }

    private void Update()
    {
        health.Tick(Time.deltaTime);
        mana.Tick(Time.deltaTime);
    }

    public void TakeDamage(DamageData damageData)
    {
        if (!IsAlive) return;

        health.Decrease(damageData.Amount);
        OnDamageTaken?.Invoke(damageData.Amount);
    }

    public void TakeDamage(float amount)
    {
        TakeDamage(new DamageData(amount, Faction.Enemy));
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;

        health.Increase(amount);
        OnHealed?.Invoke(amount);
    }

    public void UseMana(float amount)
    {
        mana.Decrease(amount);
    }

    public void UsingMP(float mp)
    {
        UseMana(mp);
    }

    public bool HasEnoughMana(float amount)
    {
        return mana.HasEnough(amount);
    }

    public void SetHealthRegen(float rate) => health.SetRegenRate(rate);
    public void SetManaRegen(float rate) => mana.SetRegenRate(rate);
}