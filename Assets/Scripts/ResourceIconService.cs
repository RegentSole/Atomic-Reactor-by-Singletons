using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


// ResourceIconService.cs
public class ResourceIconService
{
    private static ResourceIconService instance;
    public static ResourceIconService Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ResourceIconService();
            }
            return instance;
        }
    }

    private ResourceSpritesSO spritesSO;

    private ResourceIconService()
    {
        spritesSO = Resources.Load<ResourceSpritesSO>("ResourceSprites");
        if (spritesSO == null)
        {
            Debug.LogError("ResourceSpritesSO not found in Resources!");
        }
    }

    public void SetActiveSprite(ResourceType type, Image image)
    {
        var data = GetVisualData(type);
        if (data != null)
        {
            image.sprite = data.activeSprite;
        }
    }

    public void SetInactiveSprite(ResourceType type, Image image)
    {
        var data = GetVisualData(type);
        if (data != null)
        {
            image.sprite = data.inactiveSprite;
        }
    }

    private ResourceVisualData GetVisualData(ResourceType type)
    {
        foreach (var resource in spritesSO.resources)
        {
            if (resource.type == type)
                return resource;
        }
        return null;
    }
}
