using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BreakablePlatform : MonoBehaviour
{
    public float breakDelay = 0.1f;
    public float destroyDelay = 0.2f;
    public float shakeAmount = 0.05f;

    private Rigidbody2D rb;
    private bool isBreaking = false;
    private Vector3 originalPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalPosition = transform.position;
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

        // Shake platform before falling
        while (timer < breakDelay)
        {
            transform.position = originalPosition +
                (Vector3)Random.insideUnitCircle * shakeAmount;

            timer += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;

        // Make platform fall
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Destroy after falling
        Destroy(gameObject, destroyDelay);
    }
}
