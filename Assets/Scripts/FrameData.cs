using System;
using UnityEngine;

[System.Serializable]
public class FrameData 
{
    public int duration = 1;
    public Sprite sprite;
    public int xPosMove;
    public int yPosMove;
    public float xSpriteOffset ;
    public float ySpriteOffset ;
    public FrameType frameType;
    public bool isActiveHitBox;
    public float hurtBoxSizeX;
    public float hurtBoxSizeY;
    public float hurtBoxOffsetX;
    public float hurtBoxOffsetY;
    public float hitBoxSizeX;
    public float hitBoxSizeY;
    public float hitBoxOffsetX;
    public float hitBoxOffsetY;
    public Color SpriteColor;
    public bool loop;
    public Vector2 GetOffset()
    {
        return new Vector2(xSpriteOffset, ySpriteOffset);
    }
}



public enum FrameType
{
    None,
    startUp,
    active,
    recovery
}


