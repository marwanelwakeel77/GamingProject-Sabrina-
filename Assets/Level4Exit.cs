using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Put it on Lab_Final_Door_0 (needs a Box Collider 2D with Is Trigger checked)
public class Level4Exit : MonoBehaviour
{
    // static, like PlayerStats.score: Level 5 can read them too
    public static int runes = 0;
    public static bool hasSun = false;

    public int nextSceneIndex = 4;          // Level 5 number in Build Settings
    public TextMeshProUGUI infoText;        // optional HUD text

    void Start()
    {
        runes = 0;
        hasSun = false;
    }

    void Update()
    {
        if (infoText != null)
        {
            infoText.text = "Runes: " + runes + "/3   Sun: " + (hasSun ? 1 : 0) + "/1";
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (runes >= 3 && hasSun == true)
            {
                SceneManager.LoadScene(nextSceneIndex); // Load Level 5
            }
            else
            {
                Debug.Log("Door is locked: collect 3 rune stones and the sun symbol");
            }
        }
    }
}
