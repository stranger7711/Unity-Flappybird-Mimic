using UnityEngine;

public class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInput playerInput;
    public PlayerState(Player player,StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(stateMachine, frameDataList, spriteRenderer)
    {
        this.player = player;

        playerInput = player.playerInput;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
    }


}
