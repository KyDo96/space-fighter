using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ViewportBounds
{
    public float top, bottom, left, right;

    public void Set(float top, float bottom, float left, float right)
    {
        this.top = top;
        this.bottom = bottom;
        this.left = left;
        this.right = right;
    }
}

public class PlayerBoundary : MonoBehaviour
{
    private const float EDGE_MARGIN_X = 3f;
    private const float EDGE_MARGIN_Y = 5f;

    [SerializeField] public Camera mainCamera;
    public ViewportBounds currentViewportBounds;

    public void UpdateBounds()
    {
        Vector3 leftBottom = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0f, -mainCamera.transform.position.z)
        );

        Vector3 rightTop = mainCamera.ViewportToWorldPoint(
            new Vector3(1f, 1f, -mainCamera.transform.position.z)
        );

        currentViewportBounds.Set(
            rightTop.y,
            leftBottom.y,
            leftBottom.x,
            rightTop.x
        );
    }

    public bool IsAtEdge(bool isVertical, bool isPositive)
    {
        if (isVertical)
        {
            return isPositive
                ? transform.position.y >= currentViewportBounds.top - EDGE_MARGIN_Y
                : transform.position.y <= currentViewportBounds.bottom + EDGE_MARGIN_Y;
        }
        else
        {
            return isPositive
                ? transform.position.x >= currentViewportBounds.right - EDGE_MARGIN_X
                : transform.position.x <= currentViewportBounds.left + EDGE_MARGIN_X;
        }
    }
}
