using UnityEngine;
using UnityEngine.UI;

public sealed class EnemyHealthUI : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private Image fillImage;

    private EnemyHealth health;

    public void Bind(EnemyHealth source)
    {
        Unbind();

        health = source;

        health.HealthChanged += OnHealthChanged;
        health.Died += OnDied;

        OnHealthChanged(
            health.CurrentHealth,
            health.MaxHealth
        );
    }

    private void OnDestroy()
    {
        Unbind();
    }

    private void Unbind()
    {
        if (health == null)
        {
            return;
        }

        health.HealthChanged -= OnHealthChanged;
        health.Died -= OnDied;
        health = null;
    }

    private void OnHealthChanged(
        int currentHealth,
        int maxHealth)
    {
        fillImage.fillAmount =
            maxHealth > 0
                ? (float)currentHealth / maxHealth
                : 0f;

        bool isDamaged =
            currentHealth < maxHealth &&
            currentHealth > 0;

        //Damageを受けたら不透明度100%(表示),死亡又は100%は0%(非表示)
        canvasGroup.alpha = isDamaged ? 1f : 0f;
    }

    private void OnDied()
    {
        canvasGroup.alpha = 0f;
    }
}