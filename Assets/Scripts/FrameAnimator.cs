using System;
using UnityEngine;

public class FrameAnimator 
{
    private FrameDataList currentClip;
    private int currentFrameIndex = 0;
    private bool isPlaying = false;
    private SpriteRenderer spriteRenderer;
    public event Action OnAnimationEnd;


    public FrameAnimator(SpriteRenderer spriteRenderer)
    {
        this.spriteRenderer = spriteRenderer;
    }
    public void Play(FrameDataList clip)
    {
        currentClip = clip;
        currentFrameIndex = 0;
        isPlaying = true;
    }

    public void Stop()
    {
        isPlaying = false;
    }
    public void AdvanceTick()
    {
        if (!isPlaying) return;

        if(currentFrameIndex >= currentClip.GetMaxFrameCount())
        {
            if(currentClip.GetFrame(currentFrameIndex).loop)
            {
                currentFrameIndex = 0;
            }
            else
            {
                Stop();
                OnAnimationEnd?.Invoke();
            }
            return;
        }
        spriteRenderer.sprite = currentClip.GetFrame(currentFrameIndex).sprite;
        
    }

    public FrameData GetCurrentFrame()
    {
        if(isPlaying)
            return currentClip.GetFrame(currentFrameIndex);
        return null;
    }

    public void OnEnable()
    {
        TickClock.OnTick += AdvanceTick;
    }

    public void OnDisable()
    {
        TickClock.OnTick -= AdvanceTick;
    }
}
