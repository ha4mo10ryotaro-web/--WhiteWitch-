public interface IPlayerNormalContext
{
    PlayerInputReader Input {get;}
    PlayerMovement Movement{get;}
    PlayerStatusModule Status {get;}
    PlayerCombat Combat {get;}
    PlayerDodge Dodge {get;}

}
