using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR

[CustomEditor(typeof(ColorManager))]
public class ColorManagerEditor : Editor
{
    private string _assetsPath;

    List<InGameMaterial> inGameMaterials => ((ColorManager)target).materials;

    void Awake()
    {
        _assetsPath = Path.Combine(Application.dataPath, "Scripts", "Enums", "InGameColorType.cs");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        //File.WriteAllText(_assetsPath, GetEnumAsText());

        if (GUILayout.Button("Generate"))
        {
            File.WriteAllText(_assetsPath, GetEnumAsText());
        }
    }

    string GetEnumAsText()
    {
        StringBuilder sb = new StringBuilder();

        sb = sb.AppendLine("public enum InGameColorType")
            .AppendLine("{");

        sb.AppendLine("None,");
        for (int i = 0; i < inGameMaterials.Count; i++)
        {
            sb.AppendLine("\t" + inGameMaterials[i].tag + ",");
        }

        sb.AppendLine("}");

        return sb.ToString();
    }
}

#endif