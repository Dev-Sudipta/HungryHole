using UnityEngine;
using UnityEngine.EventSystems;
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private float radius = 100f;       
    [SerializeField] private float deadZone = 0.1f;
    [SerializeField] private bool floating = true;      
    [SerializeField] private bool hideWhenIdle = true;

    RectTransform area;
    Vector2 homePos;
    Vector2 center;
    int activePointer = int.MinValue;
    const int None = int.MinValue;

    public Vector2 Direction { get; private set; }
    private void Awake()
    {
        area = GetComponent<RectTransform>();
        homePos = background.anchoredPosition;
        activePointer=None;
        ResetVisual();
    }
    void OnDisable()
    {
        activePointer = None;
        Direction = Vector2.zero;
        if (background != null) ResetVisual();
    }
    public void OnDrag(PointerEventData eventData)
    {
      

        if (eventData.pointerId != activePointer) return;
       
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out Vector2 local);

        Vector2 offset = Vector2.ClampMagnitude((local - center) / radius, 1f);
        handle.anchoredPosition = offset * radius;
        Direction = offset.magnitude < deadZone ? Vector2.zero : offset;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        

        if (activePointer != None) return;
     
        activePointer = eventData.pointerId;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out Vector2 local);

        center = floating ? local : homePos;
        background.anchoredPosition = center;
        background.gameObject.SetActive(true);

        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
        if (eventData.pointerId != activePointer) return;
        
        activePointer = None;
        Direction = Vector2.zero;
        ResetVisual();
    }
    void ResetVisual()
    {
        background.anchoredPosition = homePos;
        handle.anchoredPosition = Vector2.zero;
        background.gameObject.SetActive(!hideWhenIdle);
    }
}
