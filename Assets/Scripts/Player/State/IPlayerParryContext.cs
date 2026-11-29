public interface IPlayerParryContext
{
    PlayerInvincibility Invincibility {get;}

    PlayerParry Parry {get;}
    PlayerHitResolver Resolver {get;}
    
    PlayerDodge Dodge {get;}
    PlayerMovement Movement { get; }
    PlayerCombat Combat { get; }
    PlayerInputReader Input { get; }
    PlayerStatusModule Status { get; }
}