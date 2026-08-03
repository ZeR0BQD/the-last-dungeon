using UnityEngine;

public enum SkillType
{
    Projectile,
    Instant
}

[CreateAssetMenu(fileName = "NewSkill", menuName = "Game/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("Basic Info")]
    public string skillName;
    public KeyCode inputKey;

    [Header("Prefab")]
    public GameObject skillPrefab;

    [Header("Cost & Cooldown")]
    public float manaCost;
    public float cooldown;

    [Header("Combat")]
    public float damage;

    [Header("Heal (chi dung cho Instant skill)")]
    public float healAmount;

    [Header("Behavior")]
    public SkillType skillType;
    public float projectileOffset = 1.65f;

    [Header("UI")]
    public string cooldownUIName;
}
