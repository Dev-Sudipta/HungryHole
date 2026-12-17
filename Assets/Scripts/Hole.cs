using UnityEngine;

using UnityEngine;

public class Hole : MonoBehaviour
{
    [SerializeField] float startRadius = 1f;
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float xpPerGrowth = 5f;
    [SerializeField] float growthPerLevel = 0.25f;
    [SerializeField] LayerMask swallowableMask;
    [SerializeField] Transform holeVisual;          
    [SerializeField] TopDownCamera cam;
    [SerializeField] private VirtualJoystick joystick;
    readonly Collider[] buffer = new Collider[64];
    int fallingLayer;
    float radius, targetRadius, xp;
    Vector2 inputDir;
    Vector3 dragStart;
    public Vector2 MoveDir => inputDir;
    public float Radius => radius;
    void Awake()
    {
        fallingLayer = LayerMask.NameToLayer("Falling");
        radius = targetRadius = startRadius;
    }

    void Update()
    {
        ReadInput();
        transform.position += new Vector3(inputDir.x, 0, inputDir.y) * moveSpeed * Time.deltaTime;

        radius = Mathf.Lerp(radius, targetRadius, Time.deltaTime * 4f);
        if (holeVisual) holeVisual.localScale = new Vector3(radius * 2, 0.02f, radius * 2);
        if (cam) cam.TargetZoom = radius / startRadius;

        Shader.SetGlobalVector("_HolePos", transform.position);
        Shader.SetGlobalFloat("_HoleRadius", radius);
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

    public void AddXP(float amount)
    {
        xp += amount;
        if (xp >= xpPerGrowth)
        {
            xp -= xpPerGrowth;
            targetRadius += growthPerLevel;
            xpPerGrowth *= 1.3f;
        }
    }
}
