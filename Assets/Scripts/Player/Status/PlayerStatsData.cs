using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerStatsData",
    menuName = "WhiteWitch/Player/Stats Data")]
public class PlayerStatsData : ScriptableObject
{
    [Header("基本能力")]
    [SerializeField, Min(1f)] private int maxHealth = 100;
    [SerializeField, Min(1f)] private float defence = 100f;
    [SerializeField, Min(0f)] private float moveSpeed = 3.5f;
    [SerializeField, Min(0f)] private float dashSpeedMultiplier = 2f;
    [SerializeField, Min(0f)] private float maxInk = 100f;

    [Header("耐性")]

    [Tooltip("耐衝撃値。攻撃の衝撃値より小さいほど怯みやすい。")]
    [SerializeField, Min(0.01f)] private float impactResistance = 30f;
    [SerializeField, Min(0f)] public float baseStaggerDuration = 0.5f;

    [SerializeField, Min(0f)] private float postImpactResistanceMultipkier = 0.5f;
    
    [Tooltip("怯み時間後に追加で耐衝撃値が補正される時間")]
    [SerializeField, Min(0f)] private float postStaggerProtectionDuration = 1.0f;
   
    [Tooltip("重量。ノックバック耐性などに関わる。")]
    [SerializeField, Min(0.01f)] private float weight = 1f;
    


    public int MaxHealth => maxHealth;
    public float Defence => defence;
    public float MoveSpeed => moveSpeed;
    public float DashSpeedMultiplier => dashSpeedMultiplier;
    public float MaxInk => maxInk; 

    public float ImpactResistance => impactResistance;
    public float BaseStaggerDuration => baseStaggerDuration;

    public float PostImpactResistanceMultiplier => postImpactResistanceMultipkier;
    public float PostStaggerProtectionDuration => postStaggerProtectionDuration;

    public float Weight => weight;

}