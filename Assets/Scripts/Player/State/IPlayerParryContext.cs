public interface IPlayerParryContext
{
    PlayerInvincibility Invincibility {get;}
    PlayerParry Parry {get;}
    PlayerMovement Movement { get; }
    PlayerInputReader Input { get; }
    PlayerStatusModule Status { get; }
}