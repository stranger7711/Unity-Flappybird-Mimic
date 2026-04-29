using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player player, StateMachine stateMachine, FrameDataList frameDataList, FrameAnimator frameAnimator) : base(player, stateMachine, frameDataList, frameAnimator)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Tick()
    {
        base.Tick();

        if (player.movementInput.y > 0)
        {
            if (player.movementInput.x == 0)
            {
                stateMachine.ChangeState(player.neutralJumpState);
            }
            else if (Mathf.RoundToInt(player.movementInput.x)== player.facingDirection)
            {
                stateMachine.ChangeState(player.forwardJumpState);
            }
            else if (Mathf.RoundToInt(player.movementInput.x) != player.facingDirection)
            {
                stateMachine.ChangeState(player.backwardJumpState);
            }

        }

    }

}
