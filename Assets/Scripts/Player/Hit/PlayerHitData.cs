using UnityEngine;
public readonly struct PlayerHitData
{
    public float Damage { get; }
    public float Impact { get; }
    public float Knockback { get; } 
    public bool IsParryable { get; }

    public Vector3 Direction { get; }
    public Vector3 HitPosition { get; }

    public GameObject Attacker { get; }
    public EnemyAttackDefinition Definition { get; }

    public PlayerHitData(
        float damage,
        float impact,
        float knockback,
        bool isParyable,
        Vector3 direction,
        Vector3 hitPosition,
        GameObject attacker,
        EnemyAttackDefinition definition)
    {
        Damage = damage;
        Impact = impact;
        Knockback = knockback;
        IsParryable = isParyable;

        Direction = direction;
        HitPosition = hitPosition;
        
        Attacker = attacker;
        Definition = definition;
    }
}
