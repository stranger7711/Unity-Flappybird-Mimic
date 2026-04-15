using UnityEngine;

public class PlayerNeutralJumpState : PlayerInAirState
{
    public PlayerNeutralJumpState(Player player, StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(player, stateMachine, frameDataList, spriteRenderer)
    {
    }
    public override void Enter()
    {
        base.Enter();
    }
    public override void Update()
    {
        base.Update();
        if (player.isGrounded)
        {
            if (player.movementInput.x == player.facingDirection)
            {
                stateMachine.ChangeState(player.moveForwardState);
            }
            else if (player.movementInput.x != player.facingDirection && player.movementInput.x != 0)
            {
                stateMachine.ChangeState(player.moveBackwardState);
            }
            else if (player.movementInput == Vector2.zero)
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}


