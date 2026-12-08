using UnityEngine;

public class VirusAI : EnemyController
{
    public Transform pointA;
    public Transform pointB;

    public float lungeRange = 3f;
    public float lungeSpeed = 6f;

    private Rigidbody2D rb;
    private Animator anim;
    private Transform player;
    private bool lunging = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        PlayerController playerController = FindObjectOfType<PlayerController>();

        if (playerController != null)
            player = playerController.transform;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null)
            return;

        float leftX = Mathf.Min(pointA.position.x, pointB.position.x);
        float rightX = Mathf.Max(pointA.position.x, pointB.position.x);

        bool playerDetected = player != null &&
            player.position.x >= leftX &&
            player.position.x <= rightX;

        float speed = maxSpeed;

        if (playerDetected)
        {
            // Follow Alex while he is between the two patrol points.
            float direction = Mathf.Sign(player.position.x - transform.position.x);

            if (direction != 0)
                sr.flipX = direction < 0;

            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= lungeRange)
            {
                speed = lungeSpeed;

                if (!lunging)
                {
                    anim.SetTrigger("Lunge");
                    lunging = true;
                }
            }
            else
            {
                lunging = false;
            }

            rb.velocity = new Vector2(direction * speed, rb.velocity.y);
        }
        else
        {
            // Return to patrol when Alex leaves the detection area.
            lunging = false;

            if (sr.flipX && transform.position.x <= leftX)
                sr.flipX = false;
            else if (!sr.flipX && transform.position.x >= rightX)
                sr.flipX = true;

            float direction = sr.flipX ? -1f : 1f;
            rb.velocity = new Vector2(direction * maxSpeed, rb.velocity.y);
        }
    }
}