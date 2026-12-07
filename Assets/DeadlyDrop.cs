using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerStats player = other.GetComponentInParent<PlayerStats>();

        if (player != null)
        {
            Debug.Log("TRAP HIT PLAYER!");

            player.TakeDamage(damage);
        }
    }
}
