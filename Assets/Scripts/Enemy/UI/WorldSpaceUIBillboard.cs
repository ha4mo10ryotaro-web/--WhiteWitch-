using UnityEngine;

public sealed class WorldSpaceUIBillboard : MonoBehaviour
{
    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
 
        if (targetCamera == null)
        {
            return;
        }

        //UIには常にカメラの方向を向かせる

        transform.rotation =
            targetCamera.transform.rotation;
    }
}