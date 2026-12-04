using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//the heart in the last part of the classroom. Alex jumps to touch it and gets 1 health back
//(collected like the coins in lab 7, the red bar grows like in lab 8)
public class HealthPickup : MonoBehaviour
{
    public AudioClip pickupSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();

            if (stats.health < 3)
            {
                stats.health = stats.health + 1;
                stats.healthBar.fillAmount = stats.health / 3f; //the red bar grows again
                AudioManager.Instance.PlayRandomSFX(pickupSound);
                FindObjectOfType<HintText>().ShowHint("You got 1 health back!");
                Destroy(gameObject);
            }
            else
            {
                //the heart stays, so alex can come back for it later
                FindObjectOfType<HintText>().ShowHint("Your health is already full.");
            }
        }
    }
}
