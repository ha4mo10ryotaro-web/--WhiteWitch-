using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerHealthUI : MonoBehaviour
{
    [SerializeField]
    private Image fillImage;

    //UI自身はHpの実際の値を持たない
    private PlayerHealth health;

    public void Bind(PlayerHealth target)
    {
        if (health != null)
        {
            //既に別のプレイヤーと繋がっていたら発火元との連携を解除（セーフティ）
            health.HealthChanged -= UpdateGauge;
        }

        //新しいイベントの発火元に自身のUpdateGaugeメソッドを登録
        health = target;
        health.HealthChanged += UpdateGauge;

        //初期値設定（Initialize）
        UpdateGauge(health.CurrentHealth, health.MaxHealth);
    }

    private void UpdateGauge(
        int currentHealth,
        int maxHealth)
    {
        fillImage.fillAmount =
            maxHealth > 0   //0除算対策
                ? (float)currentHealth / maxHealth
                : 0f;
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            //もし破棄されたら接続解除。発火元のMissingエラー対策
            health.HealthChanged -= UpdateGauge;
        }
    }

}
