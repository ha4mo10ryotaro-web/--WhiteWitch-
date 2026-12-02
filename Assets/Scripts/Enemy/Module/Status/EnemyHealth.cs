using UnityEngine;
using System;

[RequireComponent(typeof(EnemyController))]
public sealed class EnemyHealth : MonoBehaviour
{
    private EnemyController enemy;
    private EnemyStatusModule status;
    private int currentHealth;
    private int maxHealth;

    public event Action<int, int> HealthChanged;
    public event Action Died;

    //外部から読み取る用プロパティ
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public bool IsDead => currentHealth <= 0f;

    private void Awake()
    {
        enemy = GetComponent<EnemyController>();
        status = GetComponent<EnemyStatusModule>();

        if(status.Stats == null)
        {
            Debug.LogError(
                $"{name}:EnemyStatsDataが設定されていません",this
            );
        }
        
        maxHealth = status.Stats.MaxHealth;
        currentHealth = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        if(IsDead)
        {
            return;
        }

        currentHealth = Mathf.CeilToInt(Mathf.Max(
            currentHealth - damage,
            0f
        ));

        Debug.Log(
            $"{name}被弾！ {damage}ダメージ / " +
            $"HP {currentHealth}/{MaxHealth}");

        InformHealthChanged();

        if(IsDead)
        {
            enemy.RequestDeath();
            Debug.Log($"{name}:HPが0になりました");
            Died.Invoke();
        }
    }
    
    private void InformHealthChanged()
    {
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}