
public interface IPlayerDashContext
{
    public PlayerStatusModule Status {get;}
    public PlayerMovement Movement {get;}
    public PlayerInputReader Input {get;}
    public PlayerDash Dash {get;}
}
