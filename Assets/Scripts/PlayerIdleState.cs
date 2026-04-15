using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player player, StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(player, stateMachine, frameDataList, spriteRenderer)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (player.movementInput.x != 0)
        {
            if (player.movementInput.x == player.facingDirection)
            {
                stateMachine.ChangeState(player.moveForwardState);
            }
            else
            {
                stateMachine.ChangeState(player.moveBackwardState);
            }
        }
    }

}
