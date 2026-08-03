using UnityEngine;

public class SkillEffect : MonoBehaviour, ICombatData
{
    private SkillData skillData;

    public float Damage => skillData != null ? skillData.damage : 0f;
    public Faction SourceFaction => Faction.Player;

    private void Start()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            AnimationClip[] clips = anim.runtimeAnimatorController.animationClips;
            if (clips != null && clips.Length > 0)
            {
                Destroy(gameObject, clips[0].length);
                return;
            }
        }
    }

    public void Initialize(SkillData data, Transform player, Transform aim,
                           PlayerHeal playerHeal, cdSpell cd)
    {
        skillData = data;

        if (cd != null)
        {
            cd.setMaxCD(data.cooldown);
        }

        switch (data.skillType)
        {
            case SkillType.Projectile:
                SetupProjectile(player, aim);
                break;
            case SkillType.Instant:
                ApplyInstantEffect(playerHeal);
                break;
        }
    }

    private void SetupProjectile(Transform player, Transform aim)
    {
        if (aim == null)
        {
            GameObject aimObj = GameObject.Find("AimPos");
            if (aimObj != null) aim = aimObj.transform;
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) playerObj = GameObject.Find("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (player == null && aim != null)
        {
            player = aim.root != null ? aim.root : aim;
        }

        if (aim != null && player != null)
        {
            Vector3 direction = aim.position - player.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                transform.position = player.position + direction.normalized * (direction.magnitude * skillData.projectileOffset);
                transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
            }
        }
    }

    private void ApplyInstantEffect(PlayerHeal playerHeal)
    {
        if (playerHeal != null && skillData.healAmount > 0f)
        {
            playerHeal.Heal(skillData.healAmount);
        }

        Destroy(gameObject);
    }
}
