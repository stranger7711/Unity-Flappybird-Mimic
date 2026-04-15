      using UnityEngine;



public class PlayerMoveForwardState : PlayerGroundedState
{
    public PlayerMoveForwardState(Player player, StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(player, stateMachine, frameDataList, spriteRenderer)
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
            if (player.movementInput.x != player.facingDirection)
            {
                stateMachine.ChangeState(player.moveBackwardState);
                return;
            }
            if (player.movementInput.x == player.facingDirection)
            {
                player.Move(CurrentFrame.GetxPosMove() * player.facingDirection, CurrentFrame.GetyPosMove());
            }

        }

        if (player.movementInput == Vector2.zero)
        {
            stateMachine.ChangeState(player.idleState);
            return;
        }
    }
}



