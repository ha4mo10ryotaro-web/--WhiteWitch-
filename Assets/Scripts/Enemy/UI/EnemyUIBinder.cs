using UnityEngine;

public sealed class EnemyUIBinder : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField]
    private EnemyHealth enemyHealth;

    [Header("Views")]
    [SerializeField]
    private EnemyHealthUI healthUI;

    private void Start()
    {
        healthUI.Bind(enemyHealth);
    }
}
