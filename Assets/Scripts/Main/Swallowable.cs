using UnityEngine;
using System;
[RequireComponent(typeof(Collider))]
public class Swallowable : MonoBehaviour
{
    [SerializeField] private float xpValue = 1f;
    [SerializeField] float pullStrength = 12f;
    Rigidbody rb;
    Collider col;
    Hole _hole;
    public PropCataGory Category { get; set; } = PropCataGory.OTHER;
    public static Action<Swallowable, Hole> OnAnySwallowed;
    public bool IsSwallowed { get; private set; } = false;
    public float size
    {
        get
        {
            var b = GetComponent<Collider>().bounds.size;
            return Mathf.Max(b.x, b.z);
        }
    }
  
    private void Awake()
    {
       // rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        //rb.isKinematic = true;
    }
    public void Swallow(Hole hole)
    {
        IsSwallowed = true;
        rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        //rb.linearVelocity = Vector3.down * 10f;
        rb.angularVelocity = Vector3.zero;
        _hole = hole;
        OnAnySwallowed?.Invoke(this, hole);
        //hole.AddXP(xpValue);
        Destroy(gameObject, 3f);
    }
    private void FixedUpdate()
    {
        if (!IsSwallowed || _hole == null) return;
        if (col.bounds.max.y < -0.1f)
            return;
        Vector3 toHole = (_hole.transform.position - transform.position);
        toHole.y = 0f;
        Vector3 v = rb.linearVelocity;
        v.x = toHole.x * pullStrength;
        v.z = toHole.z * pullStrength;
        rb.linearVelocity = v;
    }
}
