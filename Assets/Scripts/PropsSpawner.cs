
using UnityEngine;

public class PropsSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Prop
    {
        public GameObject prefab;
        public int Count = 10;
    }

    [SerializeField] private Prop[] props;
    [SerializeField] private Vector2 maxHalf = new Vector2(40, 40);
    [SerializeField] private float clearRadius = 2f;
    [SerializeField] private Transform parent;

    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private int maxAttempts = 30;

    void Start()
    {
        foreach (var prop in props)
        {
            if (prop.prefab == null) continue;

            for (int i = 0; i < prop.Count; i++)
            {
                bool positionFound = false;
                Vector3 position = Vector3.zero;

                for (int j = 0; j < maxAttempts; j++)
                {
                    position = new Vector3(
                        Random.Range(-maxHalf.x, maxHalf.x),
                        0f,
                        Random.Range(-maxHalf.y, maxHalf.y)
                    );

                    bool occupied = Physics.CheckSphere(
                        position,
                        clearRadius,
                        obstacleMask,
                        QueryTriggerInteraction.Ignore
                    );

                    if (!occupied)
                    {
                        positionFound = true;
                        break;
                    }
                }

                if (!positionFound)
                {
                    Debug.LogWarning("No position found for " + prop.prefab.name);
                    continue;
                }

                Quaternion rotation = Quaternion.Euler(
                    0f, Random.Range(0f, 360f), 0f
                );

                GameObject obj = Instantiate(
                    prop.prefab, position, rotation, parent
                );

                Collider col = obj.GetComponent<Collider>();

                if (col != null)
                {
                    obj.transform.position +=
                        Vector3.up * col.bounds.extents.y;
                }
            }
        }
    }
}
