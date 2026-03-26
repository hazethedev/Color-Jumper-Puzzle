using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Spear : BaseObstacle
{
    public Transform stuckPointRef;
    public bool isStucked = false;

    public Sequence throwingSequence;
    public SpearThrower thrower;
    public PlayerController playerStucked;

    public override void Obstruct(PlayerController player)
    {
        player.PreventKilledByASpear(transform, this);
        playerStucked = player;
        thrower.allowed = false;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);

        if (other.TryGetComponent(out SubPlatformController _))
        {
            
            if (playerStucked)
            {
                throwingSequence.Kill();
                GameObject particleGO = ObjectPooler.Instance.SpawnFromPool("bloodParticle", Vector3.zero, Quaternion.Euler(0f, 0f, -90f), false);
                ParticleSystem particle = particleGO.GetComponent<ParticleSystem>();

                particleGO.transform.parent = playerStucked.PlayerTransform;
                particleGO.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                particleGO.transform.localPosition = Vector3.zero;
                particleGO.SetActive(true);
                particle.Play();

                //StartCoroutine(Utils.PushObjectToPool("bloodParticle", particleGO, 1f));
            }
        }
    }
}
