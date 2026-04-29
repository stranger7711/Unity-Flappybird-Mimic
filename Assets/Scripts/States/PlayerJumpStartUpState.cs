using UnityEngine;

public class PlayerJumpStartUpState : PlayerGroundedState
{
    public PlayerJumpStartUpState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
        
    }
    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.rb2d.linearVelocityX, player.jumpForce);
    }
}
