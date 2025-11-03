using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ResourceDataService.cs
public class ResourceDataService
{
    private static ResourceDataService instance;
    public static ResourceDataService Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ResourceDataService();
            }
            return instance;
        }
    }

    private ResourceTimersSO timersSO;

    private ResourceDataService()
    {
        timersSO = Resources.Load<ResourceTimersSO>("ResourceTimers");
        if (timersSO == null)
        {
            Debug.LogError("ResourceTimersSO not found in Resources!");
        }
    }

    public ResourceTimingData GetTimingData(ResourceType type)
    {
        foreach (var timer in timersSO.timers)
        {
            if (timer.type == type)
                return timer;
        }
        return null;
    }
}
