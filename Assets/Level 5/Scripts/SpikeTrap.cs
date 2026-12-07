
using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    public SpriteRenderer sr;
    public Sprite hiddenSprite;
    public Sprite sharpSprite;

    public Collider2D spikeCollider;

    public float startDelay = 0f;
    public float hiddenTime = 1.8f;
    public float sharpTime = 1.4f;

    public AudioClip spikeSound;

    private LevelManager levelManager;
    private bool trapStarted = false;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();

        // Start with hidden spikes
        sr.sprite = hiddenSprite;
        spikeCollider.enabled = false;

        // Start automatically without waiting for another script
        StartTrap();
    }

    public void StartTrap()
    {
        if (trapStarted)
            return;

        trapStarted = true;
        StartCoroutine(SpikesUpAndDown());
    }

    IEnumerator SpikesUpAndDown()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Hidden spikes
            sr.sprite = hiddenSprite;
            spikeCollider.enabled = false;

            yield return new WaitForSeconds(hiddenTime);

            // Sharp spikes
            sr.sprite = sharpSprite;
            spikeCollider.enabled = true;

            if (spikeSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    spikeSound,
                    transform.position
                );
            }

            yield return new WaitForSeconds(sharpTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (levelManager != null)
            {
                levelManager.RespawnPlayer();
            }
            else
            {
                Debug.LogError("LevelManager not found in this scene!");
            }
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        trapStarted = false;
    }
}
