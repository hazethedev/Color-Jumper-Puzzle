using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostEffectNEW : MonoBehaviour
{
    public Transform spawnPoint;
    public Material ghostMat;

    Queue<GhostNEW> ghostQueue;
    Dictionary<int, SkinnedMeshRenderer> skinnedMeshRendererMap;

    void Start()
    {
        SkinnedMeshRenderer[] skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
        ghostQueue = new Queue<GhostNEW>();
        skinnedMeshRendererMap = new Dictionary<int, SkinnedMeshRenderer>();

        for (int i = 0; i < 50; i++)
        {
            GameObject ghostGO = new GameObject("Ghost");
            GhostNEW ghost = new GhostNEW(ghostGO.transform);

            for (int j = 0; j < skinnedMeshRenderers.Length; j++)
            {
                GameObject go = new GameObject("GhostPart");

                MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
                MeshFilter meshFilter = go.AddComponent<MeshFilter>();

                GhostPart part = new GhostPart(go.transform, meshRenderer, meshFilter);

                ghost.AddGhostPart(part);
            }
        }

        int id = 0;
        foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
        {
            skinnedMeshRendererMap.Add(id, skinnedMeshRenderer);
            id++;
        }
    }

    void Update()
    {
        
    }
}

public class GhostNEW
{
    public Transform transform;
    public List<GhostPart> parts;

    public GhostNEW(Transform transform)
    {
        parts = new List<GhostPart>();
        this.transform = transform;
    }

    public void AddGhostPart(GhostPart part)
    {
        parts.Add(part);
        part.transform.parent = transform;
    }
}

public class GhostPart
{
    public int id;
    public Transform transform;
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;

    public GhostPart(Transform transform, MeshRenderer meshRenderer, MeshFilter meshFilter)
    {
        this.transform = transform;
        this.meshRenderer = meshRenderer;
        this.meshFilter = meshFilter;
    }

    public void SetId(int id)
    {
        this.id = id;
    }
}
