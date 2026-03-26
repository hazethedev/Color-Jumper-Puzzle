using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GhostEffect : MonoBehaviour
{
    public float activeTime = 2f;
    public float meshRefrestRate = .1f;
    public Transform spawnPosition;
    public Material ghostMat;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    SkinnedMeshRenderer[] skinnedMeshRenderers;
    bool isTrailActive;

    Queue<Ghost> ghostQueue;

    void Awake()
    {
        inGameEventChannel.ColorSelectEvent += OnColorSelect;        
    }

    void OnDestroy()
    {
        inGameEventChannel.ColorSelectEvent -= OnColorSelect;
    }

    void Start()
    {
        skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
        ghostQueue = new Queue<Ghost>();

        for (int i = 0; i < 1000; i++)
        {
            Ghost ghost = new Ghost();
            GameObject go = new GameObject("Ghost");

            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            MeshFilter meshFilter = go.AddComponent<MeshFilter>();

            ghost.transform = go.transform;
            ghost.gameObject = go;
            ghost.meshFilter = meshFilter;
            ghost.meshRenderer = meshRenderer;

            ghostQueue.Enqueue(ghost);
        }
    }

    void Update()
    {
        if (!isTrailActive)
        {
            isTrailActive = true;
            StartCoroutine(ActivateTrail(activeTime));
        }
    }

    IEnumerator ActivateTrail(float activeTime)
    {
        while (activeTime > 0)
        {
            activeTime -= meshRefrestRate;

            foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
            {
                Ghost ghost = ghostQueue.Dequeue();
                ghost.transform.SetPositionAndRotation(spawnPosition.position, spawnPosition.rotation);

                Mesh mesh = new Mesh();
                skinnedMeshRenderer.BakeMesh(mesh);

                ghost.meshFilter.mesh = mesh;
                ghost.meshRenderer.material = ghostMat;

                ghostQueue.Enqueue(ghost);
            }

            yield return Utils.GetWaitForSeconds(meshRefrestRate);
        }

        isTrailActive = false;
    }

    void OnColorSelect(InGameMaterial igm)
    {
        ghostMat.color = igm.material.color;
    }

    IEnumerator DeactiveGhost(Ghost ghost)
    {
        yield return Utils.GetWaitForSeconds(1f);

        ghost.meshFilter.mesh = null;
    }
}

public class Ghost
{
    public Transform transform;
    public GameObject gameObject;
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;
}
