using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player player, StateMachine stateMachine, FrameDataList frameDataList, FrameAnimator frameAnimator) : base(player, stateMachine, frameDataList, frameAnimator)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Tick()
    {
        base.Tick();
        if (player.movementInput.x != 0)
        {
            if (player.movementInput.x == player.facingDirection)
            {
                stateMachine.ChangeState(player.moveForwardState);
            }
            else if (player.movementInput.x != player.facingDirection)
            {
                stateMachine.ChangeState(player.moveBackwardState);
            }
        }
    }

}
