using UnityEngine;

public sealed class PlayerHUDInstaller : MonoBehaviour
{
    [Header("Action発火元")]
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private PlayerDodge playerDodge;
    [SerializeField]
    private PlayerController playerController;

    [Header("UI")]
    [SerializeField]
    private PlayerHealthUI healthUI;

    [SerializeField]
    private DodgeIconUI dodgeIconUI;

    private void Start()
    {
        healthUI.Bind(playerHealth);
        dodgeIconUI.Bind(playerController, playerDodge);
    }
}