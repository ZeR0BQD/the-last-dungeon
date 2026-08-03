using UnityEngine;

public class DamageSource : MonoBehaviour, ICombatData
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private Faction sourceFaction = Faction.Player;

    public float Damage => damage;
    public Faction SourceFaction => sourceFaction;

    public void SetDamage(float amount) => damage = amount;
    public void SetFaction(Faction faction) => sourceFaction = faction;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;

        ProcessDamage(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.isTrigger) return;

        ProcessDamage(collision.gameObject);
    }

    private void ProcessDamage(GameObject target)
    {
        if (target.TryGetComponent<IDamageable>(out var damageable))
        {
            if (damageable.TargetFaction != sourceFaction && damageable.IsAlive)
            {
                DamageData data = new DamageData(damage, sourceFaction, gameObject);
                damageable.TakeDamage(data);
                OnHitTarget(target);
            }
        }
    }

    protected virtual void OnHitTarget(GameObject hitObject)
    {
    }
}
