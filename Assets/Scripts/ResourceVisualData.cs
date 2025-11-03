// ResourceVisualData.cs
using UnityEngine;


    [System.Serializable]
public class ResourceVisualData
{
    public ResourceType type;
    public Sprite inactiveSprite;
    public Sprite activeSprite;
}

// ResourceTimingData.cs
[System.Serializable]
public class ResourceTimingData
{
    public ResourceType type;
    public float enrichmentTime;
    public float decayTime;
}

// ResourceSpritesSO.cs
[CreateAssetMenu(fileName = "ResourceSprites", menuName = "Reactors/Resource Sprites")]
public class ResourceSpritesSO : ScriptableObject
{
    public ResourceVisualData[] resources;
}

// ResourceTimersSO.cs
[CreateAssetMenu(fileName = "ResourceTimers", menuName = "Reactors/Resource Timers")]
public class ResourceTimersSO : ScriptableObject
{
    public ResourceTimingData[] timers;
}