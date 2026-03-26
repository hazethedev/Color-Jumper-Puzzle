using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ColorManager : Singleton<ColorManager>
{
    public InGameColorType inactiveColor;
    public List<InGameMaterial> materials;
    [HideInInspector] public InGameMaterial currentInGameMaterial;

    Dictionary<string, InGameMaterial> colorDictionary;

    void Start()
    {
        colorDictionary = new Dictionary<string, InGameMaterial>();

        foreach (InGameMaterial inGameMaterial in materials)
        {
            colorDictionary.Add(inGameMaterial.tag, inGameMaterial);
        }

        currentInGameMaterial = GetMaterial(inactiveColor);
    }

    void OnEnable()
    {
        for (int j = 0; j < Enum.GetNames(typeof(InGameColorType)).Length; j++)
        {
            InGameMaterial inGameMaterial = materials.Find(igm => igm.tag == Enum.GetNames(typeof(InGameColorType))[j]);

            if (inGameMaterial != null)
            {
                inGameMaterial.colorType = (InGameColorType)Enum.GetValues(typeof(InGameColorType)).GetValue(j);
            }
        }
    }

    public InGameColorType GetInactiveColor()
    {
        return inactiveColor;
    }

    public InGameMaterial GetMaterial(InGameColorType colorType)
    {
        return materials.Find(igm => igm.tag.Equals(colorType.ToString()));
    }

    public InGameMaterial FindMaterial(Color color)
    {
        float nearest = 99;
        string colorName = "";
        Vector3 colorAsVector = new Vector3(color.r, color.g, color.b);

        foreach (KeyValuePair<string, InGameMaterial> entry in colorDictionary)
        {
            Vector3 found = new Vector3(entry.Value.material.color.r, entry.Value.material.color.g, entry.Value.material.color.b);

            if (Vector3.Distance(found, colorAsVector) < nearest)
            {
                colorName = entry.Key;
                nearest = Vector3.Distance(found, colorAsVector);
            }
        }

        return colorDictionary[colorName];
    }

    public void OnOverColor(Color color)
    {
        InGameMaterial inGameMaterial = FindMaterial(color);

        if (currentInGameMaterial != inGameMaterial)
        {
            InGameMaterial previous = currentInGameMaterial;
            currentInGameMaterial = inGameMaterial;

            GameManager.Instance.inGameEventChannel.RaiseColorChangedEvent(previous, currentInGameMaterial);
        }

        GameManager.Instance.inGameEventChannel.RaiseOverColorEvent(inGameMaterial);
    }

    public void OnColorSelect(Color color)
    {
        InGameMaterial inGameMaterial = FindMaterial(color);

        GameManager.Instance.inGameEventChannel.RaiseColorSelectEvent(inGameMaterial);
    }
}

[System.Serializable]
public class InGameMaterial
{
    public string tag;
    public Material material;
    public InGameColorType colorType { get; set; }
}
