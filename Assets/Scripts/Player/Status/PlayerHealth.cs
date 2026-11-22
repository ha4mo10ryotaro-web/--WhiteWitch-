using UnityEngine;

public sealed class PlayerHealth : MonoBehaviour
{
    private PlayerStatusModule status;
    private PlayerController player;
    private float currentHealth;
    //外部から読み取る用プロパティ
    public float CurrentHealth => currentHealth;
    public float MaxHealth => status.Stats.MaxHealth;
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

        currentHealth = Mathf.Max(
            currentHealth - Damage,
            0f
        );

        Debug.Log(
            $"Player被弾！ {Damage}ダメージ / " +
            $"HP {currentHealth}/{MaxHealth}");

        if(IsDead)
        {
            Debug.Log("Player HPが0になりました");
            player.RequestDeath();
        }
    }

}