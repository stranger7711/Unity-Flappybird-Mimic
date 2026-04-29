using UnityEngine;

public class PlayerFallState : PlayerInAirState
{
    public PlayerFallState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Tick()
    {
        base.Tick();

        if (player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
        }

    }

    public override void Exit()
    {
        base.Exit();
    }
}
