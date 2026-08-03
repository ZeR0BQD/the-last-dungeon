using UnityEngine;

public struct DamageData
{
    public float Amount;
    public Faction SourceFaction;
    public GameObject Instigator;

    public DamageData(float amount, Faction sourceFaction, GameObject instigator = null)
    {
        Amount = amount;
        SourceFaction = sourceFaction;
        Instigator = instigator;
    }
}
