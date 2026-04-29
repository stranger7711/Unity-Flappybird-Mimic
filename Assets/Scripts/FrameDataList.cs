using UnityEngine;

[CreateAssetMenu]

public class FrameDataList : ScriptableObject
{
    public FrameData[] frameDataList;

    public FrameData GetFrame(int index)
    {
        if (index >= 0 && index < frameDataList.Length)
            return frameDataList[index];
        return null;
    }

    public int GetMaxFrameCount()
    {
        return frameDataList.Length;
    }
}