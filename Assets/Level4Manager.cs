using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level4Manager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    public void RespawnPlayer()
    {
        if (CurrentCheckpoint != null)
        {
            FindObjectOfType<PlayerController>().transform.position =
                CurrentCheckpoint.transform.position;
        }
        else
        {
            Debug.LogWarning("No Checkpoint assigned!");
        }
    }
    public void LoseAllHealth()
{
    Debug.Log("Level 4: Player lost all health.");
    RespawnPlayer();
}
}
