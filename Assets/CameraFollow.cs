using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float Cameraspeed = 6f;

    public float minX = -10.62f;
    public float maxX = 42.25917f;
    public float minY = -3.03f;
    public float maxY = 2.75f;

    public bool clampToLevelBounds = false;

    public Vector2 levelBoundsMin;
    public Vector2 levelBoundsMax;

    //underground levels: the camera keeps its starting height until alex goes underground
    //(SetUnderground switches this on, or tick it in the Inspector)
    public bool useUndergroundMode = false;
    public float undergroundOffset = -8f;

    private float startingY;
    private bool inUnderground = false;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        startingY = transform.position.y;
    }

    public void SetUnderground(bool value)
    {
        useUndergroundMode = true;
        inUnderground = value;
    }

    void LateUpdate()
    {
        if (Target == null)
            return;

        float targetY = Target.position.y;

        if (useUndergroundMode)
        {
            targetY = inUnderground
                ? Target.position.y + undergroundOffset
                : startingY;
        }

        Vector3 targetPosition = new Vector3(
            Target.position.x,
            targetY,
            -10f
        );

        Vector3 newPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            Cameraspeed * Time.deltaTime
        );

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        if (clampToLevelBounds)
        {
            float lowerX = levelBoundsMin.x + halfWidth;
            float upperX = levelBoundsMax.x - halfWidth;

            float lowerY = levelBoundsMin.y + halfHeight;
            float upperY = levelBoundsMax.y - halfHeight;

            newPosition.x = ClampToBounds(newPosition.x, lowerX, upperX);
            newPosition.y = ClampToBounds(newPosition.y, lowerY, upperY);
        }
        else
        {
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);
        }

        newPosition.z = -10f;
        transform.position = newPosition;
    }

    float ClampToBounds(float value, float low, float high)
    {
        if (low > high)
            return (low + high) * 0.5f;

        return Mathf.Clamp(value, low, high);
    }
}
