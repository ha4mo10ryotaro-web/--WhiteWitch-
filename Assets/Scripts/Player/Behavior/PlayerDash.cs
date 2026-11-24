using UnityEngine;

public class PlayerDash : MonoBehaviour
{

    [Tooltip("ダッシュ時の旋回速度。単位は角度/毎秒")]
    [SerializeField, Min(0f)] private float turnSpeed = 360f;
    public float TurnSpeed => turnSpeed;

    public bool IsDashing {get; private set;}

    

    public Vector3 BeginDash(Vector3 inputDirection)
    {

        IsDashing = true;

        if(inputDirection.sqrMagnitude > 0.001f)
        {
            return inputDirection.normalized;
        }
        
        Vector3 forwardDirection = transform.forward;
        forwardDirection.y = 0f;
        return forwardDirection.normalized;
    }

    public void EndDash()
    {
        IsDashing = false;
    }


}
