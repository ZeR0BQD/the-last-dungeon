using UnityEngine;

public class SkillCaster : MonoBehaviour
{
    [SerializeField] private SkillData[] skills;
    [SerializeField] private PlayerHeal playerHeal;
    [SerializeField] private Transform aimTransform;
    [SerializeField] private Transform playerTransform;

    private IPlayerInput playerInput;
    private GameObject[] cdSpellObjects;

    private void Awake()
    {
        playerInput = GetComponent<IPlayerInput>();
        if (playerInput == null)
        {
            playerInput = GetComponentInParent<IPlayerInput>();
        }
        if (playerInput == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerInput = playerObj.GetComponent<IPlayerInput>();
        }
    }

    private void Start()
    {
        cdSpellObjects = GameObject.FindGameObjectsWithTag("SpellCD");
    }

    private void Update()
    {
        if (playerInput == null || skills == null) return;

        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i] != null && playerInput.IsSkillKeyDown(skills[i].inputKey))
            {
                TryCastSkill(skills[i]);
            }
        }
    }

    private void TryCastSkill(SkillData skill)
    {
        if (skill == null || skill.skillPrefab == null) return;

        cdSpell cd = FindCooldownUI(skill.cooldownUIName);
        if (cd != null && !cd.checkCD) return;

        if (playerHeal != null && !playerHeal.HasEnoughMana(skill.manaCost)) return;

        Vector3 spawnPos = aimTransform != null ? aimTransform.position : transform.position;
        GameObject instance = Instantiate(skill.skillPrefab, spawnPos, Quaternion.identity);

        SkillEffect effect = instance.GetComponent<SkillEffect>();
        if (effect == null)
        {
            effect = instance.AddComponent<SkillEffect>();
        }

        Transform aim = aimTransform != null ? aimTransform : transform;
        Transform player = playerTransform != null ? playerTransform : (aim.root != null ? aim.root : aim);

        effect.Initialize(skill, player, aim, playerHeal, cd);

        if (playerHeal != null)
        {
            playerHeal.UseMana(skill.manaCost);
        }
    }

    private cdSpell FindCooldownUI(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;

        if (cdSpellObjects == null || cdSpellObjects.Length == 0)
        {
            cdSpellObjects = GameObject.FindGameObjectsWithTag("SpellCD");
        }

        if (cdSpellObjects != null)
        {
            foreach (GameObject obj in cdSpellObjects)
            {
                if (obj != null && obj.name == name)
                {
                    return obj.GetComponentInChildren<cdSpell>();
                }
            }
        }
        return null;
    }
}
