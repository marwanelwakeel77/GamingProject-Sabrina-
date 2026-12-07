using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FakeKeyInteraction : MonoBehaviour
{
    [Header("Effects")]
    public ParticleSystem smokeEffect;
    public AudioSource fakeKeySound;

    [Header("UI")]
    public GameObject messagePanel;

    private bool messageShown = false;

    void Start()
    {
        messagePanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (messageShown) return;

        if (other.CompareTag("Player"))
        {
            messageShown = true;

            // Play smoke effect
            if (smokeEffect != null)
            {
                smokeEffect.transform.SetParent(null);
                smokeEffect.Play();
            }

            // Play horror sound
            if (fakeKeySound != null)
            {
                fakeKeySound.Play();
            }

            // Hide fake key
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // Show message
            messagePanel.SetActive(true);

            // Pause game
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (messageShown && Input.GetKeyDown(KeyCode.E))
        {
            messagePanel.SetActive(false);

            Time.timeScale = 1f;

            // Destroy fake key object
            Destroy(gameObject);
        }
    }
}
