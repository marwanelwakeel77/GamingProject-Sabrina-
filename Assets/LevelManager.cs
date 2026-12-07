
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;
    public AudioClip respawnSound;
    public bool restartLevel = false;
    public string levelName = "level 0";
    public bool clearLevel2Items = true;

    public static bool justRespawned = false;

    // Level 3 cipher pages
    public GameObject[] cipherPages;

    void Awake()
    {
        // Level 3 starts with no pages and no moon
        if (cipherPages != null && cipherPages.Length > 0)
        {
            PlayerStats.cipherPagesCollected = 0;
            PlayerStats.hasMoon = false;
        }

        // Music after respawn
        if (justRespawned == true)
        {
            justRespawned = false;
            StartCoroutine(MusicAfterRespawn());
        }
    }

    IEnumerator MusicAfterRespawn()
    {
        yield return new WaitForSeconds(4.2f);
        AudioManager.Instance.musicSource.enabled = true;
        AudioManager.Instance.PlayMusic(AudioManager.Instance.overworldMusic);
    }

    void Update()
    {
    }

    public void LoseAllHealth()
    {
        if (restartLevel == true && Level5Manager.Instance == null)
        {
            if (clearLevel2Items == true)
            {
                PlayerStats.hasTriangle = false;
                PlayerStats.hasLibraryPermit = false;
            }

            PlayerStats.lastLevel = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene("GameOver");
            return;
        }

        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        // Level 5 has its own restart system
        if (Level5Manager.Instance != null)
        {
            Level5Manager.Instance.FailLevel("Alex has lost all his health...");
            return;
        }

        if (respawnSound != null)
        {
            AudioManager.Instance.musicSource.enabled = false;
            AudioManager.Instance.PlayMusicSFX(respawnSound);
        }

        if (restartLevel == true)
        {
            // Clear Level 2 items
            if (clearLevel2Items == true)
            {
                PlayerStats.hasTriangle = false;
                PlayerStats.hasLibraryPermit = false;
            }

            // Save the current scene index for the Retry button
            PlayerStats.lastLevel = SceneManager.GetActiveScene().buildIndex;

            justRespawned = true;
            SceneManager.LoadScene("GameOver");
            return;
        }

        if (CurrentCheckpoint != null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();

            player.transform.position = CurrentCheckpoint.transform.position;
            player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }

    // Level 3: reset cipher pages
    public void ResetCipherPages()
    {
        PlayerStats.cipherPagesCollected = 0;

        InventoryManager inventory = FindObjectOfType<InventoryManager>();

        for (int i = 0; i < cipherPages.Length; i++)
        {
            cipherPages[i].SetActive(true);

            CipherPage page = cipherPages[i].GetComponent<CipherPage>();

            if (inventory != null && page != null && page.inventoryIcon != null)
                inventory.RemoveItem(page.inventoryIcon);
        }
    }
}
