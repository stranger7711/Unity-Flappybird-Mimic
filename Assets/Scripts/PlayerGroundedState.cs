using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player player, StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(player, stateMachine, frameDataList, spriteRenderer)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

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
