using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;

public class RenderUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    public Transform target;   // Nhân vật để xoay
    public float rotationSpeed = 5f;

    private Vector2 lastDragPos;

    public void OnBeginDrag(PointerEventData eventData)
    {
        lastDragPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (target == null) return;

        Vector2 delta = eventData.position - lastDragPos;
        lastDragPos = eventData.position;

        // Xoay quanh trục Y (ngang)
        target.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);

        // Nếu muốn xoay cả trục X (nghiêng lên xuống):
        // target.Rotate(Vector3.right, delta.y * rotationSpeed, Space.World);
    }
}

