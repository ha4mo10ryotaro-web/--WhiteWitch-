using UnityEngine;
using UnityEngine.UI;

public sealed class ActionAvailabilityIcon : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;

    [SerializeField]
    private Color availableColor = Color.white;

    [SerializeField]
    private Color unavailableColor =
        new Color(0.25f, 0.25f, 0.25f, 0.45f);


    //private Image cooldownIconImage;
    //private Image pressedIconImage;

    public void SetAvailable(bool isAvailable)
    {
        iconImage.color =
            isAvailable
                ? availableColor
                : unavailableColor;
    }
}