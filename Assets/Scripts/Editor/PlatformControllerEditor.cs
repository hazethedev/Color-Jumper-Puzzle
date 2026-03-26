using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR

[CustomEditor(typeof(PlatformController))]
public class PlatformControllerEditor : Editor
{
    void OnEnable()
    {
        if (((PlatformController)target).slices != null)
        {
            ((PlatformController)target).slices.Clear();

            Transform[] children = ((PlatformController)target).GetComponentsInChildren<Transform>();

            for (int i = 1; i < children.Length; i++)
            {
                if (children[i].parent != ((PlatformController)target).transform)
                    continue;

                if (!children[i].TryGetComponent(out SubPlatformController _))
                    continue;


                Transform boxSliceTransform = children[i];
                BoxSlice bs = new BoxSlice();

                if (ColorManager.Instance.materials.Exists(mat => mat.material == boxSliceTransform.GetComponent<Renderer>().sharedMaterial))
                {
                    InGameMaterial inGameMaterial = ColorManager.Instance.materials.Find(mat => mat.material == boxSliceTransform.GetComponent<Renderer>().sharedMaterial);

                    for (int j = 0; j < Enum.GetNames(typeof(InGameColorType)).Length; j++)
                    {
                        if (Enum.GetNames(typeof(InGameColorType))[j] == inGameMaterial.tag)
                        {
                            InGameColorType colorType = (InGameColorType)Enum.GetValues(typeof(InGameColorType)).GetValue(j);
                            bs.color = colorType;
                            break;
                        }
                    }
                }
                else
                {
                    bs.color = InGameColorType.None;
                }

                bs.transform = boxSliceTransform;
                bs.controller = boxSliceTransform.GetComponent<SubPlatformController>();

                ((PlatformController)target).slices.Add(bs);
            }
        }
    }

    void OnDisable()
    {
        if (((PlatformController)target).slices != null)
        {
            ((PlatformController)target).slices.Clear();
        }
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        List<BoxSlice> boxSlices = ((PlatformController)target).slices;

        foreach (BoxSlice boxSlice in boxSlices)
        {
            Material boxMat = boxSlice.transform.GetComponent<Renderer>().sharedMaterial;
            string tag = boxSlice.color.ToString();

            if (boxSlice.color == InGameColorType.None)
                return;

            if (ColorManager.Instance.materials.Find(mat => mat.tag == tag).material != boxMat)
            {
                InGameMaterial inGameMaterial = ColorManager.Instance.materials.Find(igm => igm.tag == tag);
                boxSlice.transform.GetComponent<Renderer>().sharedMaterial = inGameMaterial.material;
            }
        }
    }
}


#endif
