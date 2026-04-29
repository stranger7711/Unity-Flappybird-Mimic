      using UnityEngine;



public class PlayerMoveForwardState : PlayerGroundedState
{
    public PlayerMoveForwardState(Player player, StateMachine stateMachine) : base(player, stateMachine)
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
            if (player.movementInput.x != player.facingDirection)
            {
                stateMachine.ChangeState(player.moveBackwardState);
                return;
            }
            if (player.movementInput.x == player.facingDirection)
            {
                player.SetVelocity(player.moveForwardSpeed * player.facingDirection, player.rb2d.linearVelocityY);
            }

        }

        if (player.movementInput == Vector2.zero)
        {
            stateMachine.ChangeState(player.idleState);
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, player.rb2d.linearVelocityY);
    }
}



