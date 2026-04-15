using UnityEngine;

public class PlayerInAirState : PlayerState
{
    public PlayerInAirState(Player player, StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer) : base(player, stateMachine, frameDataList, spriteRenderer)
    {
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
