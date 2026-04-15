using System;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class FrameDataList : ScriptableObject
{
    public FrameData[] frameDataList;

    public FrameData GetFrame(int index)
    {
        if (index >= 0 && index < frameDataList.Length)
            return frameDataList[index];
        return null;
    }

    public int GetFrameCount()
    {
        return frameDataList.Length;
    }
}

[System.Serializable]
public class FrameData 
{
    public Sprite sprite;
    public int xPosMove;
    public int yPosMove;
    public float xSpriteOffSet ;
    public float ySpriteOffSet ;
    public bool isAttackFrame;
    public FrameType frameType;
    public bool isLastFrame;
    public bool isActiveHitBox;
    public float hurtBoxSizeX;
    public float hurtBoxSizeY;
    public float hitBoxSizeX;
    public float hitBoxSizeY;
    public Color SpriteColor;

    public int GetxPosMove()
    {
        return xPosMove;
    }

    public int GetyPosMove()
    {
        return yPosMove;
    }

    public Vector2 GetOffset()
    {
        return new Vector2(xSpriteOffSet, ySpriteOffSet);
    }
}



public enum FrameType
{
    startUp,
    active,
    recovery
}


