using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    public void RespawnPlayer()
    {
        if (CurrentCheckpoint == null) return;
        FindObjectOfType<PlayerController>().transform.position = CurrentCheckpoint.transform.position;
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}