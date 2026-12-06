using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;
    public AudioClip respawnSound; //only set in level 2, which has the Audio Manager
    public bool restartLevel = false; //checked in level 2: when alex dies the whole level starts again
    public string levelName = "level 0"; //the scene that is loaded again when restartLevel is checked
    public bool clearLevel2Items = true; //level 2 loses its items when it restarts. Level 5 keeps the symbols

    public static bool justRespawned = false; //static so it is still true after the level is loaded again (like the statics in lab 7)

    // Level 3: the three cipher pages, so they can be put back when the guard catches Alex
    public GameObject[] cipherPages;

    // Awake runs before every Start, so the inventory already sees these values when it fills its slots
    void Awake()
    {
        // Level 3 starts with no pages and no moon
        if (cipherPages != null && cipherPages.Length > 0)
        {
            PlayerStats.cipherPagesCollected = 0;
            PlayerStats.hasMoon = false;
        }

        //alex just died, so the background music waits for the respawn sound to finish
        if (justRespawned == true)
        {
            justRespawned = false;
            StartCoroutine(MusicAfterRespawn());
        }
    }

    //the respawn sound is about 4 seconds, then the background music starts again
    IEnumerator MusicAfterRespawn()
    {
        yield return new WaitForSeconds(4.2f);
        AudioManager.Instance.musicSource.enabled = true;
        AudioManager.Instance.PlayMusic(AudioManager.Instance.overworldMusic); //like lab 7
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //alex lost all his health. Level 2 (restartLevel checked) and level 3 show the Game Over screen,
    //and its Retry button loads the level again, with alex back at the checkpoint
public void LoseAllHealth()
    {
        //level 5 (it has a Level5Manager): the Game Over screen too, and Retry puts alex back at the level 5 checkpoint
        if (Level5Manager.Instance != null)
        {
            if (Level5Manager.Instance.failing == true || Level5Manager.Instance.levelComplete == true)
                return; //alex already failed (spikes...) or is leaving through the door

            PlayerStats.lastLevel = SceneManager.GetActiveScene().buildIndex; //the level that Retry loads
            SceneManager.LoadScene("GameOver");
            return;
        }

        bool isLevel3 = cipherPages != null && cipherPages.Length > 0; //only level 3 has cipher pages

        if (restartLevel == true || isLevel3 == true)
        {
            if (restartLevel == true && clearLevel2Items == true) //level 3 keeps the level 2 items
            {
                PlayerStats.hasTriangle = false;
                PlayerStats.hasLibraryPermit = false;
            }
            PlayerStats.lastLevel = SceneManager.GetActiveScene().buildIndex; //the level that Retry loads
            SceneManager.LoadScene("GameOver");
            return;
        }

        RespawnPlayer(); //the other levels work like before
    }

    public void RespawnPlayer()
    {
        //Level 5 has its own restart (death screen, then the whole level from the beginning)
        if (Level5Manager.Instance != null)
        {
            Level5Manager.Instance.FailLevel("Alex has lost all his health...");
            return;
        }

        if (respawnSound != null)
        {
            AudioManager.Instance.musicSource.enabled = false; //the background music is turned off so the respawn sound is heard (like sr.enabled in lab 6)
            AudioManager.Instance.PlayMusicSFX(respawnSound);
        }

        if (restartLevel == true)
        {
            //the items of this level are lost, and the calendar and the safe are not solved any more
            if (clearLevel2Items == true)
            {
                PlayerStats.hasTriangle = false;
                PlayerStats.hasLibraryPermit = false;
            }
            justRespawned = true; //the new level starts the music after the respawn sound
            SceneManager.LoadScene(levelName); //load the level again from the beginning
            return;
        }

        if (CurrentCheckpoint != null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            player.transform.position=CurrentCheckpoint.transform.position;
            player.GetComponent<Rigidbody2D>().velocity = Vector2.zero; //don't keep falling or running after respawning
        }
    }

    // Level 3 rule: when the guard catches Alex, he loses every cipher page he collected
    public void ResetCipherPages()
    {
        PlayerStats.cipherPagesCollected = 0;
        InventoryManager inventory = FindObjectOfType<InventoryManager>();

        for (int i = 0; i < cipherPages.Length; i++)
        {
            cipherPages[i].SetActive(true); //the page appears again in its hiding place

            //and it is taken out of the inventory
            CipherPage page = cipherPages[i].GetComponent<CipherPage>();
            if (inventory != null && page != null && page.inventoryIcon != null)
                inventory.RemoveItem(page.inventoryIcon);
        }
    }
}
