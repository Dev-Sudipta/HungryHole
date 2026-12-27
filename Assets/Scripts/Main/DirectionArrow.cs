using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DirectionArrow : MonoBehaviour
{
    [SerializeField] private Hole hole;

    [Header("Position")]
    [SerializeField] private float ribbonWidth = 0.18f;   // shader er Ribbon Width er shoman
    [SerializeField] private float gap = 0.12f;           // ribbon er por fanka (x radius)
    [SerializeField] private float height = 0.05f;        // ground er ektu upore

    [Header("Size")]
    [SerializeField] private float lengthFactor = 0.5f;   // arrow er lomba = radius x eta

    [Header("Motion")]
    [SerializeField] private float turnSpeed = 15f;
    [SerializeField] private float bobAmount = 0.05f;     // x radius, aage-pichhe dolon
    [SerializeField] private float bobSpeed = 6f;
    [SerializeField] private float fadeSpeed = 10f;

    SpriteRenderer sr;
    float yaw;
    float alpha;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        alpha = 0f;
        SetAlpha(0f);
    }

    void LateUpdate()
    {
        Vector2 d = hole.MoveDir;
        bool moving = d.sqrMagnitude > 0.01f;

        if (moving)
        {
            float targetYaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            yaw = Mathf.LerpAngle(yaw, targetYaw, Time.deltaTime * turnSpeed);
        }

  
        alpha = Mathf.MoveTowards(alpha, moving ? 1f : 0f, fadeSpeed * Time.deltaTime);
        SetAlpha(alpha);

        float r = hole.Radius;

        float spriteLen = sr.sprite != null ? sr.sprite.bounds.size.y : 1f;
        float scale = lengthFactor * r / Mathf.Max(spriteLen, 0.0001f);
        float bottom = sr.sprite != null ? sr.sprite.bounds.min.y * scale : 0f; 

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount * r;
        float dist = r * (1f + ribbonWidth + gap) + bob;

        Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        transform.position = hole.transform.position + dir * (dist - bottom) + Vector3.up * height;
        transform.rotation = Quaternion.Euler(90f, yaw, 0f);
        transform.localScale = Vector3.one * scale;
    }

    void SetAlpha(float a)
    {
        var c = sr.color;
        c.a = a;
        sr.color = c;
    }
}