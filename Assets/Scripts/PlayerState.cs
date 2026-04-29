using UnityEngine;

public class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInput playerInput;

    public PlayerState(Player player, StateMachine stateMachine, FrameDataList frameDataList) : base(stateMachine, frameDataList)
    {
        this.player = player;
        playerInput = player.playerInput;
        rb2d = player.rb2d;
        frameAnimator = player.frameAnimator;
    }


    public override void Enter()
    {
        base.Enter();
    }

    public override void Tick()
    {
        base.Tick();
    }


}
