using UnityEngine;
[CreateAssetMenu(fileName = "Level_01", menuName = "Level Data")]
public class LevelData : ScriptableObject
{
    [System.Serializable]
    public class PropSpawn
    {
        public PropConfig config;
        [Min(1)] public int count = 10;
    }
    [System.Serializable]
    public class Goal
    {
        public bool anyCategory;
        public PropCataGory category;
        [Min(1)] public int amount = 10;
    }
    [Header("Level")]
    public string levelName = "Level 1";
    [Min(10)] public float timeLimit = 60f;

    [Header("Map")]
    public Vector2 mapHalfSize = new Vector2(40, 40);
    public float edgeMargin = 3f;
    public float startClearRadius = 4f;

    [Header("Hole growth")]
    public float startRadius = 1f;
    public float endRadius = 3f;                       
    [Min(1)] public int swallowsToReachEndRadius = 40;    

    [Header("Goals (shob complete korte hobe)")]
    public Goal[] goals;

    [Header("Props (boro theke choto order e)")]
    public PropSpawn[] props;
}
