using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected FrameDataList frameDataList;

    protected SpriteRenderer spriteRenderer;
    protected int currentFrameIndex = 0;

    protected FrameData CurrentFrame => frameDataList.GetFrame(currentFrameIndex);


    public EntityState(StateMachine stateMachine, FrameDataList frameDataList, SpriteRenderer spriteRenderer)
    {
        this.stateMachine = stateMachine;
        this.frameDataList = frameDataList;
        this.spriteRenderer = spriteRenderer;
    }

    public virtual void Enter()
    { 
        currentFrameIndex = 0;
    }
    public virtual void Exit()
    { 
        spriteRenderer.transform.localPosition = Vector3.zero;
        currentFrameIndex = 0;
    }
    public virtual void Update()
    {
        if (currentFrameIndex >= frameDataList.GetFrameCount())
        {
            currentFrameIndex = 0;
        }
        spriteRenderer.sprite = CurrentFrame.sprite;
        //spriteRenderer.color = CurrentFrame.SpriteColor;
        spriteRenderer.transform.localPosition = CurrentFrame.GetOffset();
        
    }
    //Prepare for the NEXT frame
    public virtual void PostUpdate()
    {
        currentFrameIndex++;
        if (currentFrameIndex >= frameDataList.GetFrameCount())
        {
            currentFrameIndex = 0;
        }
    }
}