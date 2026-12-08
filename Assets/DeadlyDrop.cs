using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    public AudioClip deathSound; //only set in level 2, which has the Audio Manager
    public int damage = 0; //0 = a deadly drop (alex respawns). 1 or more = a trap that only takes that much health

    private bool isDying = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        //a trap that only hurts alex
        if (damage > 0)
        {
            PlayerStats player = other.GetComponentInParent<PlayerStats>();

            if (player != null)
            {
                Debug.Log("TRAP HIT PLAYER!");
                player.TakeDamage(damage);
            }
            return;
        }

        //when the player falls, the level manager respawns him 
        if (other.tag == "Player" && isDying == false)
        {
            //level 2: the health bar empties, the death sound plays, then alex respawns
            if (deathSound != null)
            {
                isDying = true;
                FindObjectOfType<PlayerStats>().healthBar.fillAmount = 0; 
                AudioManager.Instance.musicSource.enabled = false; 
                AudioManager.Instance.PlayMusicSFX(deathSound); 
                StartCoroutine(RespawnAfterDeath());
            }
            else
            {
                LoseHealthViaManager();
            }
        }
    }

    //wait until the death sound is heard, then respawn (the respawn sound plays in the level manager)
IEnumerator RespawnAfterDeath()
    {
        yield return new WaitForSeconds(2.5f);
        isDying = false;
        LoseHealthViaManager();
    }


void LoseHealthViaManager()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.LoseAllHealth();
            return;
        }

        Level4Manager level4Manager = FindObjectOfType<Level4Manager>();
        if (level4Manager != null)
            level4Manager.LoseAllHealth();
        else
            Debug.LogError("DeadlyDrop: no LevelManager or Level4Manager in this scene");
    }
}
