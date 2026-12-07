using System;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class PooledParticle : MonoBehaviour
{
    private Action<PooledParticle> _returnAction;

    public void Initialize(Action<PooledParticle> returnAction)
    {
        _returnAction = returnAction;
    }

    private void OnParticleSystemStopped()
    {
        _returnAction?.Invoke(this);
    }
}
