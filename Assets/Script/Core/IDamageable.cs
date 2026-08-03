public interface IDamageable
{
    Faction TargetFaction { get; }
    float CurrentHealth { get; }
    float MaxHealth { get; }
    bool IsAlive { get; }
    void TakeDamage(DamageData damageData);
}
