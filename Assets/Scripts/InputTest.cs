
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InputTest : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Debug.Log("MOUSE CLICKED");

        if (EventSystem.current == null)
        {
            Debug.LogError("EVENT SYSTEM NOT FOUND");
            return;
        }

        PointerEventData data =
            new PointerEventData(EventSystem.current);

        data.position = Mouse.current.position.ReadValue();

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(data, results);

        Debug.Log("RAYCAST COUNT: " + results.Count);

        foreach (var result in results)
        {
            Debug.Log("RAYCAST HIT: " + result.gameObject.name);
        }
    }
}
