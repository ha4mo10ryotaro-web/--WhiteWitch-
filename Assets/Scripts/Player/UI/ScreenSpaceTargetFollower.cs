using UnityEngine;

//targetオブジェクトに追従するUI
public sealed class ScreenSpaceTargetFollower : MonoBehaviour
{
    [SerializeField]
    private RectTransform rectTransform;

    [SerializeField]
    private Transform target;

    [SerializeField]
    private Vector3 worldOffset =
        new Vector3(0f, 1.5f, 0f);

    [SerializeField]
    private Vector2 screenOffset =
        new Vector2(40f, 0f);

    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (targetCamera == null ||
            target == null)
        {
            return;
        }

        Vector3 screenPosition =
            targetCamera.WorldToScreenPoint(
                target.position + worldOffset
            );

        rectTransform.position =
            (Vector2)screenPosition + screenOffset;
    }
}