using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformManager : Singleton<PlatformManager>
{
    public List<PlatformController> platforms;

    void Start()
    {
        platforms = new List<PlatformController>();

        foreach (PlatformController platform in FindObjectsOfType<PlatformController>())
        {
            platforms.Add(platform);
        }
    }

    public List<PlatformController> FindPlatformsContainingColor(InGameColorType colorType)
    {
        return platforms.FindAll(platform => platform.slices.Exists(slice => slice.color == colorType));
    }
}
