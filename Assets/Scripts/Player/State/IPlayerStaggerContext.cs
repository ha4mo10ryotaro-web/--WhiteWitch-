public interface IPlayerStaggerContext
{
    PlayerMovement Movement { get; }
    PlayerCombat Combat { get; }
    PlayerReactionModule Reaction {get;}
    PlayerStatusModule Status {get;}

    PlayerInputReader Input {get;}
}