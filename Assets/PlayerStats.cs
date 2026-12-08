using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public int health=3;
    public int lives=3;
    public Image healthBar; //level 2 red bar (levels without one leave it empty)
    private float flickerTime=0f;
    private float flickerDuration=0.1f;
    private SpriteRenderer sr;
    public bool isImmune=false;
    public float immunityTime=0f;
    public float immunityDuration=1.5f;
    public TextMeshProUGUI InventoryText;

    public static bool hasTriangle = false; //Triangle Symbol from level 2, needed in level 5
    public static bool hasLibraryPermit = false; //needed to enter the library (level 3)
    public static bool hasMoon = false; //Crescent Moon Symbol from level 3, needed in level 5
    public static bool hasSun = false; //Sun Symbol from level 4, needed in level 5

    // Level 3 collectibles. STATIC so their values stay with us 
    public static int cipherPagesCollected = 0;

    public static int lastLevel = 1;

    // Level 3 HUD: drag the PageCount text and the MoonIcon image here
    public TextMeshProUGUI pageCounter;
    public Image moonIcon;

    // Start is called before the first frame update
    void Start()
    {
        sr=GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isImmune==true)
        {
            SpriteFlicker();
            immunityTime=immunityTime+Time.deltaTime;
            if(immunityTime>=immunityDuration)
            {
                isImmune=false;
                sr.enabled=true;
            }
        }

        // keep the HUD up to date (only in levels that have one)
        if (pageCounter != null)
        {
            pageCounter.text = cipherPagesCollected + " / 3";
        }
        if (moonIcon != null)
        {
            if (hasMoon == true)
                moonIcon.color = Color.white; //collected: full color
            else
                moonIcon.color = new Color(0.3f, 0.35f, 0.5f, 0.35f); //not collected yet: dark and faded
        }
    }
    void SpriteFlicker()
    {
        if(flickerTime<flickerDuration)
        {
            flickerTime=flickerTime+Time.deltaTime;
        }
        else if(flickerTime>=flickerDuration)
        {
            flickerTime=0;
            sr.enabled=!(sr.enabled);
        }
    }
    // gives health back (heart pickup) and fills the health bar again 
    public void Heal(int amount)
    {
        health = health + amount;
        if (health > 3)
            health = 3;

        if (healthBar != null)
            healthBar.fillAmount = this.health/3f;
    }

    public void TakeDamage(int damage)
    {
        if (isImmune == false)
        {
            health = health - damage;
            if (healthBar != null)
                healthBar.fillAmount = this.health/3f; //reflect health points on the red bar. When player loses health points, the red bar shrinks

            if (health < 0)
                health = 0;

            if (lives > 0 && health == 0)
            {
                LevelManager levelManager = FindObjectOfType<LevelManager>();
                if (levelManager != null)
                    levelManager.LoseAllHealth();
                else
                {
                    //level 4 has its own manager
                    Level4Manager level4Manager = FindObjectOfType<Level4Manager>();
                    if (level4Manager != null)
                        level4Manager.LoseAllHealth();
                }
                health = 3;
                if (healthBar != null)
                    healthBar.fillAmount = this.health/3f; //replenish the health bar so it's full again
                lives--;
            }
            else if (lives == 0 && health == 0)
            {
        
                lastLevel = SceneManager.GetActiveScene().buildIndex;

Debug.Log("PLAYER DIED IN: " + SceneManager.GetActiveScene().name);
Debug.Log("SAVED LAST LEVEL INDEX: " + lastLevel);

SceneManager.LoadScene("GameOver");
                Destroy(this.gameObject);
            }

            Debug.Log("Player Health: " + health.ToString());
            Debug.Log("Player Lives: " + lives.ToString());

            isImmune = true;
            immunityTime = 0f;
        }
    }
}