using UnityEngine;
using UnityEngine.UI;

public sealed class RadialCooldownView : MonoBehaviour
{
    [SerializeField]
    private Image fillImage;

    public void SetNormalizedCooldown(float normalized)
    {
        fillImage.fillAmount =
            Mathf.Clamp01(normalized);
    }

    public void Clear()
    {
        fillImage.fillAmount = 0f;
    }
}