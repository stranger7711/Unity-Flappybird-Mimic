using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected FrameDataList frameDataList;
    protected FrameAnimator frameAnimator;

    protected Rigidbody2D rb2d;

    public EntityState(StateMachine stateMachine, FrameDataList frameDataList)
    {
        this.stateMachine = stateMachine;
        this.frameDataList = frameDataList;
    }

    public virtual void Enter()
    {
        frameAnimator.Play(frameDataList);

    }
    public virtual void Exit()
    { 
    }
    public virtual void Tick()
    {

    }
}