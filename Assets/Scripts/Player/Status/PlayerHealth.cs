using UnityEngine;
using System;

public sealed class PlayerHealth : MonoBehaviour
{
    private PlayerStatusModule status;
    private PlayerController player;
    private int currentHealth;

    //hp変わったよ！と発信するTriggerCustomEvent的なやつ
    //UIが発信源を登録・この発信を拾うので、PlayerHealthがUIの存在を知る必要はない
    public event Action<int, int> HealthChanged;
    //外部から読み取る用プロパティ
    public int CurrentHealth => currentHealth;
    public int MaxHealth => status.Stats.MaxHealth;
    public bool IsDead => currentHealth <= 0f;

    public void Initialze(PlayerStatusModule statusModule)
    {
        status = statusModule;
        player = GetComponent<PlayerController>();
        currentHealth = MaxHealth;
    }

    public void TakeDamage(float Damage)
    {
        if(IsDead)
        {
            return;
        }

        //残りHpを切り上げてint型に
        currentHealth = Mathf.CeilToInt(Mathf.Max(
            currentHealth - Damage,
            0f
        ));

        Debug.Log(
            $"Player被弾！ {Damage}ダメージ / " +
            $"HP {currentHealth}/{MaxHealth}");

        InformHealthChanged();

        if(IsDead)
        {
            Debug.Log("Player HPが0になりました");
            player.RequestDeath();
        }


    }

    private void InformHealthChanged()
    {
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

}