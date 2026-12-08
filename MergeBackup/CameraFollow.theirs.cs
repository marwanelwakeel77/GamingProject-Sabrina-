using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float Cameraspeed = 6f;

    public float minX = -7f;
    public float maxX = 34.8f;
    public float minY = -15f;
    public float maxY = 4.8f;

    public float undergroundOffset = -8f;

    private float startingY;
    private bool inUnderground = false;

    void Start()
    {
        startingY = transform.position.y;
    }

    public void SetUnderground(bool value)
    {
        inUnderground = value;
    }

    void FixedUpdate()
    {
        if (Target == null) return;

        float targetY = inUnderground
            ? Target.position.y + undergroundOffset
            : startingY;

        Vector2 targetPosition = new Vector2(
            Target.position.x,
            targetY
        );

        Vector2 newPosition = Vector2.Lerp(
            transform.position,
            targetPosition,
            Cameraspeed * Time.fixedDeltaTime
        );

        float clampX = Mathf.Clamp(newPosition.x, minX, maxX);
        float clampY = Mathf.Clamp(newPosition.y, minY, maxY);

        transform.position = new Vector3(
            clampX,
            clampY,
            -10f
        );
    }
}
