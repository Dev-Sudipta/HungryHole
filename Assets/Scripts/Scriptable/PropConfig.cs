using UnityEngine;
[CreateAssetMenu(fileName = "PropConfig", menuName = "ScriptableObjects/PropConfig", order = 1)]
public class PropConfig : ScriptableObject
{
    public GameObject prefab;
    public PropCataGory category = PropCataGory.OTHER;
    [Header("Placement")]
     public float spacing = 0.5f;
     public Vector2 scaleRange = new Vector2(1f, 1f);
    [Header("Cluster (1 = Single)")]
    [Min(1)] public int clusterSize = 1;
     public float clusterRadius = 1.5f;
    
}
