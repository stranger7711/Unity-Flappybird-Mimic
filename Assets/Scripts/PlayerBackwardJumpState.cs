using UnityEngine;

public class PlayerBackwardJumpState : PlayerInAirState
{
    public PlayerBackwardJumpState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(-player.facingDirection * player.moveBackwardSpeed, player.jumpForce);
    }

    public override void Tick()
    {
        base.Tick();

        if (rb2d.linearVelocityY < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}