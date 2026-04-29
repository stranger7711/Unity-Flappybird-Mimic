using UnityEngine;

public class PlayerInAirState : PlayerState
{
    public PlayerInAirState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }
    public override void Enter()
    {
        base.Enter();
        rb2d.linearDamping = 0.1f;
    }

    public override void Tick()
    {
        base.Tick();

        //if (playerInput.Player.Attack.WasPressedThisFrame())
        //{
        //    stateMachine.ChangeState(player.jumpAttackState);
        //}
    }
}
