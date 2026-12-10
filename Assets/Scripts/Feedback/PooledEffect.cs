using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(ParticleSystem))]
public class PooledEffect : MonoBehaviour
{
      private IObjectPool<PooledEffect> pool;
    public void SetPool(IObjectPool<PooledEffect> owner)
    {
        pool = owner;
    }

    private void OnParticleSystemStopped()
    {
        if (pool != null)
        {
            pool.Release(this);

        }
        else Destroy(gameObject);
    }

}
