using UnityEngine;
public sealed class PlayerReactionModule :
    MonoBehaviour
{
    public PlayerStagger Stagger { get; private set; }

    public PlayerKnockback Knockback { get; private set; }


    private void Awake()
    {
        Stagger = GetComponent<PlayerStagger>();

        Stagger.Initialize();

        Knockback = GetComponent<PlayerKnockback>();


    }

}