using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Pool;
using Unity.VisualScripting;

public class FeedbackManager : MonoBehaviour
{
    [SerializeField] private VFXEvent vfxEvent;
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private int maxPerEffect = 30;
    private Dictionary<GameObject, ObjectPool<PooledEffect>> pools = new();
    private void OnEnable() 
    {
        vfxEvent.Raised += Spawn;
    }

    private void OnDisable()
    {
        vfxEvent.Raised -= Spawn;
    }

    private void Spawn(GameObject effect, Vector3 position, Quaternion rotation)
    {
        if (effect == null) return;
        if (!effect.TryGetComponent(out PooledEffect _))
        {
            Instantiate(effect, position, rotation, transform);
            return;
        }
        PooledEffect instance = GetPool(effect).Get();
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.gameObject.SetActive(true);

        
    }
    private ObjectPool<PooledEffect> GetPool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<PooledEffect> existing)) return existing;
        ObjectPool<PooledEffect> pool = null;
        pool = new ObjectPool<PooledEffect>(
            createFunc: () =>
            {
                PooledEffect created = Instantiate(prefab, transform).GetComponent<PooledEffect>();
                created.SetPool(pool);
                created.gameObject.SetActive(false);
                return created;
            },
            actionOnRelease: e => e.gameObject.SetActive(false),
            actionOnDestroy: e => Destroy(e.gameObject),
            maxSize: maxPerEffect);
        pools.Add(prefab, pool);
        return pool;
    }
    public void Shake(float force)

    {
        impulseSource.GenerateImpulseWithForce(force);
    }
}
