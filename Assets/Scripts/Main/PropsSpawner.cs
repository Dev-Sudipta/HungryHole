using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropsSpawner : MonoBehaviour
{
    [SerializeField] private Transform parent;
    [SerializeField] private LayerMask obstacleMask;      
    [SerializeField] private int maxAttempts = 30;
    [SerializeField] private int spawnPerFrame = 15;

    struct Info { public float radius; public float bottomOffset; }
    readonly Dictionary<GameObject, Info> cache = new Dictionary<GameObject, Info>();
    LevelData level;

    Transform Root => parent != null ? parent : transform;

    public void Clear()
    {
        var root = Root;
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            var c = root.GetChild(i).gameObject;
            c.SetActive(false);   
            Destroy(c);
        }
    }

    public IEnumerator Spawn(LevelData data, int[] spawnedByCategory)
    {
        level = data;
        int spawned = 0, failed = 0;

        foreach (var entry in level.props)
        {
            var cfg = entry.config;
            if (cfg == null || cfg.prefab == null) continue;

            Info info = GetInfo(cfg.prefab);
            int size = Mathf.Max(1, cfg.clusterSize);
            bool clustered = size > 1;
            int remaining = entry.count;

            while (remaining > 0)
            {
                int group = Mathf.Min(size, remaining);
                remaining -= group;

                Vector3 center = Vector3.zero;
                if (clustered && !TryFindPosition(info.radius + cfg.spacing, out center))
                {
                    failed += group;
                    continue;
                }

                for (int i = 0; i < group; i++)
                {
                    float s = Random.Range(cfg.scaleRange.x, cfg.scaleRange.y);
                    float checkRadius = info.radius * s + cfg.spacing;

                    Vector3 pos;
                    bool found = clustered
                        ? TryFindAround(center, cfg.clusterRadius, checkRadius, out pos)
                        : TryFindPosition(checkRadius, out pos);

                    if (!found) { failed++; continue; }

                    pos.y = info.bottomOffset * s;
                    var rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                    var obj = Instantiate(cfg.prefab, pos, rot, Root);
                    if (!Mathf.Approximately(s, 1f)) obj.transform.localScale *= s;
                    if (obj.TryGetComponent<Swallowable>(out var sw)) sw.Category = cfg.category;

                    Physics.SyncTransforms();

                    spawnedByCategory[(int)cfg.category]++;
                    spawned++;
                    if (spawned % spawnPerFrame == 0) yield return null;
                }
            }
        }

        Debug.Log($"{level.levelName}: spawned {spawned}, skipped {failed}");
    }

    bool TryFindPosition(float checkRadius, out Vector3 position)
    {
        float hx = Mathf.Max(0f, level.mapHalfSize.x - level.edgeMargin);
        float hz = Mathf.Max(0f, level.mapHalfSize.y - level.edgeMargin);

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
        if (Mathf.Abs(p.x) > level.mapHalfSize.x - level.edgeMargin ||
            Mathf.Abs(p.z) > level.mapHalfSize.y - level.edgeMargin) return false;

        if (new Vector2(p.x, p.z).magnitude < level.startClearRadius + checkRadius) return false;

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