using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private Transform cameraTransform;

    [SerializeField, Min(0f)]
    private float gravity = 20f;

    private CharacterController characterController;
    private PlayerStatusModule status;

    private float verticalVelocity;
    private bool movementEnabled = true;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        status = GetComponent<PlayerStatusModule>();
    }

    private void Update()
    {
        if(!movementEnabled)
        {
            return;
        }

        UpdateGravity(Time.deltaTime);
    }
    
    //Normal状態移動用
    public void MoveNormal(Vector3 direction, float deltaTime)
    {
        if (status.Health.IsDead || !movementEnabled)
        {
            return;
        }

        float moveSpeed = status.Stats.MoveSpeed;

        Vector3 velocity =
            direction * moveSpeed;

        velocity.y = verticalVelocity;

        characterController.Move(
            velocity * deltaTime
        );

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.forward = direction.normalized;
        }
    }

    //CharacterControllerに物理演算は無いため、重力を与える
    private void UpdateGravity(float deltaTIme)
    {

        if(characterController.isGrounded 
                && verticalVelocity < 0f)
        {
            //地面に押し付けるための重力
            verticalVelocity = -2f;
        }
        else
        {
            //下向きに重力を与える
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 gravityMove = 
            Vector3.up * verticalVelocity * deltaTIme;

        characterController.Move(gravityMove);
    }

    public Vector3 ToCameraRelative(Vector2 input)
    {
        Vector3 forward =
            cameraTransform.forward;
        Vector3 right =
            cameraTransform.right;

        //y軸の傾きは無視する
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        return(
            forward * input.y
            + right * input.x
        ).normalized;
    }

    //入力ベクトルそのものを補間。Clampの割合補間と違い定量補間
    public Vector3 MoveDirectionTowards(
        Vector3 currentDirection,
        Vector3 targetDirection,
        float changeSpeed,
        float deltaTime)
    {
        return Vector3.MoveTowards(
            currentDirection,
            targetDirection,
            changeSpeed * deltaTime
        );
    }

    //移動方向の”向き”のみ定量補間。移動ベクトルの大きさは変えない
    public Vector3 RotateDirectionTowards(
        Vector3 currentDirection,
        Vector3 targetDirection,
        float turnSpeed,
        float deltaTime)
    {
        if (targetDirection.sqrMagnitude <= 0.001f)
        {
            return currentDirection;
        }

        //xz平面のベクトルのみ扱う
        currentDirection.y = 0f;
        targetDirection.y = 0f;

        if (currentDirection.sqrMagnitude <= 0.001f)
        {
            return targetDirection.normalized;
        }

        //ベクトルの大きさで補間に差が出ないように
        currentDirection.Normalize();
        targetDirection.Normalize();

        Vector3 result = Vector3.RotateTowards(
            currentDirection,
            targetDirection,
            turnSpeed * Mathf.Deg2Rad * deltaTime,
            0f
        );

        result.y = 0f;

        return result.normalized;
    }


    public void Move (Vector3 force)
    {
        if(status.Health.IsDead)
        {
            return;
        }

        characterController.Move(force);
    }


    public void SetEnabled(bool enabled)
    {
        movementEnabled = enabled;

        Debug.Log(
         $"PlayerMovement.SetEnabled({enabled})\n" +
         System.Environment.StackTrace);
    }

    public void Stop()
    {
        
    }
}
