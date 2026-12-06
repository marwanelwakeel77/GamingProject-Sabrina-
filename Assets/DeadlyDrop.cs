using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    public AudioClip deathSound; //only set in level 2, which has the Audio Manager

    private bool isDying = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //when the player falls, the level manager respawns him 
    void OnTriggerEnter2D(Collider2D other)
    {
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
                FindObjectOfType<LevelManager>().LoseAllHealth();
            }
        }
    }

    //wait until the death sound is heard, then respawn (the respawn sound plays in the level manager)
    IEnumerator RespawnAfterDeath()
    {
        yield return new WaitForSeconds(2.5f);
        isDying = false;
        FindObjectOfType<LevelManager>().LoseAllHealth();
    }
}