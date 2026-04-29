using UnityEngine;

public class PlayerNeutralJumpState : PlayerInAirState
{
    public PlayerNeutralJumpState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, player.jumpForce);
    }
    public override void Tick()
    {
        base.Tick();

        if (rb2d.linearVelocityY < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}


