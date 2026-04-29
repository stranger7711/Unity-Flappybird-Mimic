using UnityEngine;

public class PlayerJumpRecoveryState : PlayerGroundedState
{
    public PlayerJumpRecoveryState(Player player, StateMachine stateMachine,int recoveryFrame) : base(player, stateMachine)
    {
        
    }

        public override void Enter()
        {
            base.Enter();
            player.SetVelocity(0, 0);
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
        }
}