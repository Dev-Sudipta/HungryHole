using UnityEngine;
using System;
public class Hole : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float radiusLerpSpeed = 4f;
    [SerializeField] float cameraBaseRadius = 1f;     // camera zoom er reference
    [SerializeField] LayerMask swallowableMask;
    [SerializeField] TopDownCamera cam;
    [SerializeField] VirtualJoystick joystick;
    [SerializeField] bool isPlayer = true;

    public bool IsPlayer => isPlayer;
    public Vector2 MoveDir => inputDir;
    public float Radius => radius;

    readonly Collider[] buffer = new Collider[128];

    LevelData level;
    Vector2 mapHalf = new Vector2(50f, 50f);
    Vector2 inputDir;
    float radius = 1f, targetRadius = 1f;
    int swallowedCount;
    int fallingLayer;
    bool active;

    void Awake() => fallingLayer = LayerMask.NameToLayer("Falling");

    void OnEnable() => Swallowable.OnAnySwallowed += HandleSwallowed;
    void OnDisable() => Swallowable.OnAnySwallowed -= HandleSwallowed;

    // LevelManager level load e eta call kore
    public void Setup(LevelData data)
    {
        level = data;
        active = false;
        swallowedCount = 0;
        mapHalf = data.mapHalfSize;
        transform.position = Vector3.zero;
        radius = targetRadius = data.startRadius;
        inputDir = Vector2.zero;
    }

    public void SetActive(bool value)
    {
        active = value;
        if (!value) inputDir = Vector2.zero;
    }


    void HandleSwallowed(Swallowable s, Hole by)
    {
        if (by != this || level == null) return;

        swallowedCount++;
        float t = Mathf.Clamp01(swallowedCount / (float)level.swallowsToReachEndRadius);
        targetRadius = Mathf.Lerp(level.startRadius, level.endRadius, t);
    }

    void Update()
    {
        if (active) ReadInput(); else inputDir = Vector2.zero;

        float speedScale = Mathf.Sqrt(radius / cameraBaseRadius);
        transform.position += new Vector3(inputDir.x, 0f, inputDir.y) * moveSpeed * speedScale * Time.deltaTime;

        // map er bairey jete dibo na
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -mapHalf.x + radius, mapHalf.x - radius);
        p.z = Mathf.Clamp(p.z, -mapHalf.y + radius, mapHalf.y - radius);
        transform.position = p;

        radius = Mathf.Lerp(radius, targetRadius, Time.deltaTime * radiusLerpSpeed);
        if (cam) cam.TargetZoom = radius / cameraBaseRadius;

        if (isPlayer)
        {
            Shader.SetGlobalVector("_HolePos", transform.position);
            Shader.SetGlobalFloat("_HoleRadius", radius);
        }
    }

    void ReadInput()
    {
        Vector2 d = joystick != null ? joystick.Direction : Vector2.zero;

        if (d == Vector2.zero)   
            d = Vector2.ClampMagnitude(
                new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);

        inputDir = d;
    }

    void FixedUpdate()
    {
        if (!active) return;

        int n = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, swallowableMask);
        for (int i = 0; i < n; i++)
        {
            var h = buffer[i];
            if (!h.TryGetComponent<Swallowable>(out var s) || s.IsSwallowed) continue;
            if (s.size > radius * 1.8f) continue;

            Vector2 a = new Vector2(h.transform.position.x, h.transform.position.z);
            Vector2 b = new Vector2(transform.position.x, transform.position.z);
            if (Vector2.Distance(a, b) < radius * 0.8f)
            {
                h.gameObject.layer = fallingLayer;
                s.Swallow(this);
            }
        }
    }
}