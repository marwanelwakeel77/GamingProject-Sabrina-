using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BreakablePlatform : MonoBehaviour
{
    public float breakDelay = 0.1f;
    public float destroyDelay = 0.2f;    // how long it falls before hiding
    public float respawnDelay = 3f;      // how long it stays gone
    public float shakeAmount = 0.05f;

    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private SpriteRenderer[] renderers;
    private bool isBreaking = false;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private RigidbodyType2D originalBodyType;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colliders = GetComponentsInChildren<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalBodyType = rb.bodyType;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isBreaking) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(BreakPlatform());
        }
    }

    IEnumerator BreakPlatform()
    {
        isBreaking = true;
        float timer = 0f;

        // Shake before falling
        while (timer < breakDelay)
        {
            transform.position = originalPosition +
                (Vector3)Random.insideUnitCircle * shakeAmount;
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;

        // Fall
        rb.bodyType = RigidbodyType2D.Dynamic;
        yield return new WaitForSeconds(destroyDelay);

        // Disappear
        SetVisible(false);
        rb.bodyType = originalBodyType;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetPositionAndRotation(originalPosition, originalRotation);

        yield return new WaitForSeconds(respawnDelay);

        // Appear again
        SetVisible(true);
        isBreaking = false;
    }

    void SetVisible(bool visible)
    {
        foreach (SpriteRenderer r in renderers) r.enabled = visible;
        foreach (Collider2D c in colliders) c.enabled = visible;
    }
}