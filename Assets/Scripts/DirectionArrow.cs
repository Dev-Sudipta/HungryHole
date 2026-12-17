using UnityEngine;

public class DirectionArrow : MonoBehaviour
{
    [SerializeField] Hole hole;
    [SerializeField] float distanceFromEdge = 0.15f; 
    [SerializeField] float sizeFactor = 1f;        
    [SerializeField] float height = 0.03f;           
    [SerializeField] float turnSpeed = 15f;
    [SerializeField] bool hideWhenIdle = true;

    SpriteRenderer sr;
    float yaw;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        Vector2 d = hole.MoveDir;
        bool moving = d.sqrMagnitude > 0.01f;

        if (hideWhenIdle) sr.enabled = moving;

        if (moving)
        {
            float targetYaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            yaw = Mathf.LerpAngle(yaw, targetYaw, Time.deltaTime * turnSpeed);
        }

        float r = hole.Radius;
        Vector3 dir = Quaternion.Euler(0, yaw, 0) * Vector3.forward;

        transform.position = hole.transform.position + dir * (r * (1f + distanceFromEdge)) + Vector3.up * height;
        transform.rotation = Quaternion.Euler(90f, yaw, 0f);
        transform.localScale = Vector3.one * r * sizeFactor;
    }
}
