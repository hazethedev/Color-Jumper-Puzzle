using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR

[CustomEditor(typeof(FinishPlatformController))]
public class FinishPlatformControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        FinishPlatformController finish = (FinishPlatformController)target;

        if (finish.colorType == InGameColorType.None)
            return;

        finish.transform.GetChild(1).GetComponent<Renderer>().sharedMaterials = 
            new Material[2] { finish.transform.GetChild(1).GetComponent<Renderer>().sharedMaterials[0], ColorManager.Instance.GetMaterial(finish.colorType).material };
    }
}

#endif
