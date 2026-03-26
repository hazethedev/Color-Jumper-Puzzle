using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public bool isCollected = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            GameObject particleGO = ObjectPooler.Instance.SpawnFromPool("keyCollectedParticle", transform.position, Quaternion.Euler(-90f, 0f, 0f));
            ParticleSystem particle = particleGO.GetComponent<ParticleSystem>();
            particle.Play();

            StartCoroutine(Utils.PushObjectToPool("keyCollectedParticle", particleGO, 1f));

            player.CollectKey(this);
        }
    }
}
