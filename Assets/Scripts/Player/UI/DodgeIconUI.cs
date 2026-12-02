using UnityEngine;

public sealed class DodgeIconUI : MonoBehaviour
{
    [Header("見た目")]
    [SerializeField]
    private ActionAvailabilityIcon availabilityIcon;

    [SerializeField]
    private RadialCooldownView cooldownView;

    private PlayerController player;
    private PlayerDodge dodge;

    //Action発火元登録先の更新、初期化
    public void Bind(
        PlayerController playerController,
        PlayerDodge playerDodge)
    {
        Unbind();

        player = playerController;
        dodge = playerDodge;

        player.DodgeAvailabilityChanged += OnAvailabilityChanged;

        //OnAvailabilityChangedが呼ばれなくても初期化用に必ず呼び出す
        availabilityIcon.SetAvailable(
            player.IsDodgeAvailable
        );

        RefreshCooldown();
    }

    private void Update()
    {
        if(dodge == null)
        {
            return;
        }

        RefreshCooldown();
    }

    private void OnDestroy()
    {
        Unbind();
    }

    //登録解除
    private void Unbind()
    {
        if (player != null)
        {
            player.DodgeAvailabilityChanged -= OnAvailabilityChanged;

        }

        player = null;
        dodge = null;
    }



//アイコンの可・不可切り替えやクールダウンの割合表示は汎用部品にやらせる
    private void OnAvailabilityChanged(
        bool isAvailable)
    {
        availabilityIcon.SetAvailable(isAvailable);
    }

    private void RefreshCooldown()
    {
        cooldownView.SetNormalizedCooldown(
            dodge.NormalizedCooldownRemaining);
    }

}
