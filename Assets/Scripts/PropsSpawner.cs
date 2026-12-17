using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropsSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Prop
    {
        public GameObject prefab;
        public int Count = 10;
        public float spacing = 0.5f;                     
        public Vector2 scaleRange = new Vector2(1f, 1f);  
        [Min(1)] public int clusterSize = 1;              
        public float clusterRadius = 1.5f;             
    }

    [SerializeField] private Prop[] props;                
    [SerializeField] private Vector2 maxHalf = new Vector2(40, 40);
    [SerializeField] private float edgeMargin = 3f;
    [SerializeField] private float startClearRadius = 4f;
    [SerializeField] private Transform parent;

    [SerializeField] private LayerMask obstacleMask;     
    [SerializeField] private int maxAttempts = 30;
    [SerializeField] private int spawnPerFrame = 15;

    struct Info { public float radius; public float bottomOffset; }
    readonly Dictionary<GameObject, Info> cache = new Dictionary<GameObject, Info>();

    IEnumerator Start()
    {
        int spawned = 0;
        int failed = 0;

        foreach (var prop in props)
        {
            if (prop.prefab == null) continue;

            Info info = GetInfo(prop.prefab);
            int size = Mathf.Max(1, prop.clusterSize);
            bool clustered = size > 1;
            int remaining = prop.Count;

            while (remaining > 0)
            {
                int group = Mathf.Min(size, remaining);
                remaining -= group;

            
                Vector3 center = Vector3.zero;
                if (clustered && !TryFindPosition(info.radius + prop.spacing, out center))
                {
                    failed += group;
                    continue;
                }

                for (int i = 0; i < group; i++)
                {
                    float s = Random.Range(prop.scaleRange.x, prop.scaleRange.y);
                    float checkRadius = info.radius * s + prop.spacing;

                    Vector3 position;
                    bool found = clustered
                        ? TryFindAround(center, prop.clusterRadius, checkRadius, out position)
                        : TryFindPosition(checkRadius, out position);

                    if (!found) { failed++; continue; }

                    position.y = info.bottomOffset * s;   
                    Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                    GameObject obj = Instantiate(prop.prefab, position, rotation, parent);
                    if (!Mathf.Approximately(s, 1f)) obj.transform.localScale *= s;

                    Physics.SyncTransforms();             

                    spawned++;
                    if (spawned % spawnPerFrame == 0) yield return null;
                }
            }
        }

        Debug.Log("Spawned " + spawned + " props, skipped " + failed);
    }

    
    bool TryFindPosition(float checkRadius, out Vector3 position)
    {
        float hx = Mathf.Max(0f, maxHalf.x - edgeMargin);
        float hz = Mathf.Max(0f, maxHalf.y - edgeMargin);

        for (int j = 0; j < maxAttempts; j++)
        {
            position = new Vector3(Random.Range(-hx, hx), 0f, Random.Range(-hz, hz));
            if (IsFree(position, checkRadius)) return true;
        }
        position = default;
        return false;
    }

    bool TryFindAround(Vector3 center, float spread, float checkRadius, out Vector3 position)
    {
        for (int j = 0; j < maxAttempts; j++)
        {
            Vector2 o = Random.insideUnitCircle * spread;
            position = new Vector3(center.x + o.x, 0f, center.z + o.y);
            if (IsFree(position, checkRadius)) return true;
        }
        position = default;
        return false;
    }

    bool IsFree(Vector3 p, float checkRadius)
    {
      
        if (Mathf.Abs(p.x) > maxHalf.x - edgeMargin || Mathf.Abs(p.z) > maxHalf.y - edgeMargin)
            return false;

    
        if (new Vector2(p.x, p.z).magnitude < startClearRadius + checkRadius)
            return false;

        return !Physics.CheckSphere(p, checkRadius, obstacleMask, QueryTriggerInteraction.Ignore);
    }


    Info GetInfo(GameObject prefab)
    {
        if (cache.TryGetValue(prefab, out Info info)) return info;

        var tmp = Instantiate(prefab, new Vector3(0f, 1000f, 0f), Quaternion.identity);
        var rends = tmp.GetComponentsInChildren<Renderer>();

        if (rends.Length > 0)
        {
            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            info.radius = Mathf.Max(b.size.x, b.size.z) * 0.5f;
            info.bottomOffset = tmp.transform.position.y - b.min.y;
        }
        else
        {
            info.radius = 0.5f;
            info.bottomOffset = 0f;
        }

        Destroy(tmp);
        cache[prefab] = info;
        return info;
    }
}