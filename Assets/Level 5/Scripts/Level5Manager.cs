using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

//put this on the Level 5 Manage the order of Level 5 and starts the level again when alex fails:
//start screen -> switch -> ghost -> spikes -> device -> Sabrina's message -> door -> collapsing floor -> end screen
public class Level5Manager : MonoBehaviour
{
    public static Level5Manager Instance; 

    
    public static bool introSeen = false;

    public string levelName = "level 5"; 

    public PlayerController player;
    public PlayerShooting playerShooting;
    public Transform startPoint; //the Level 5 checkpoint, where alex comes in from Level 4

    public InventoryManager inventory; //the inventory of level 2
    public GameObject triangleIcon; 
    public GameObject moonIcon; //the Crescent Moon Symbol icon
    public GameObject sunIcon; //the Sun Symbol icon
    public bool giveAllSymbolsForTesting = true; 

    public Level5Intro intro;
    public GhostController ghost;
    public SpikeTrap[] spikeTraps;
    public GameObject ghostBarrier; 
    public string endScene = "End Screen"; 

    public HintText hint; 
    public GameObject promptBox; 
    public TextMeshProUGUI promptText;
    public Image fader; 
    public TextMeshProUGUI faderText; 

    public AudioClip levelMusic;
    public AudioClip deathSound;
    public AudioClip checkpointSound;

    //the progress of the level
    public bool powerOn = false;
    public bool ghostDefeated = false;
    public bool deviceActivated = false;
    public bool messageDone = false;
    public bool floorCrossed = false;
    public bool levelComplete = false;
    public bool failing = false;

    //the symbols that are in the inventory now (0 = Sun, 1 = Moon, 2 = Triangle)
    private bool[] symbolInInventory = new bool[3];

    private Rigidbody2D playerRB;
    private Animator playerAnim;
    private SpriteRenderer playerSR;

    void Awake()
    {
        Instance = this;
    }

    
    void Start()
    {
        playerRB = player.GetComponent<Rigidbody2D>();
        playerAnim = player.GetComponent<Animator>();
        playerSR = player.GetComponent<SpriteRenderer>();

        player.transform.position = startPoint.position; 
        promptBox.SetActive(false);
        ghostBarrier.SetActive(true);
        fader.gameObject.SetActive(true);
        fader.color = new Color(0, 0, 0, 1); 
        faderText.text = "";

        StartCoroutine(StartLevel());
    }

    IEnumerator StartLevel()
    {
        
        yield return new WaitForSeconds(0.1f);
        FreezePlayer();

        if (giveAllSymbolsForTesting == true)
        {
            PlayerStats.hasTriangle = true;
            PlayerStats.hasMoon = true;
            PlayerStats.hasSun = true;
        }

       
        if (PlayerStats.hasSun == true)
        {
            inventory.AddItem(sunIcon);
            symbolInInventory[0] = true;
        }
        if (PlayerStats.hasMoon == true)
        {
            inventory.AddItem(moonIcon);
            symbolInInventory[1] = true;
        }
        if (PlayerStats.hasTriangle == true)
        {
            inventory.AddItem(triangleIcon);
            symbolInInventory[2] = true;
        }

        AudioManager.Instance.musicSource.enabled = true;
        AudioManager.Instance.PlayMusic(levelMusic); 

        if (introSeen == false)
        {
            intro.ShowIntro(); 
        }
        else
        {
            //alex died before, so he goes straight back to the checkpoint
            StartCoroutine(FadeFromBlack());
            yield return new WaitForSeconds(0.8f);
            PlaySound(checkpointSound);
            UnfreezePlayer();
            ShowHint("Back at the checkpoint. Find a way to restore the power.");
        }
    }

    
    public void OnPowerRestored()
    {
        powerOn = true;
        ghost.Appear(); 
    }

    
    public void OnGhostDefeated()
    {
        ghostDefeated = true;
        ghostBarrier.SetActive(false);
        ShowHint("The spirit has weakened... The path ahead is clear.");

        for (int i = 0; i < spikeTraps.Length; i++)
        {
            spikeTraps[i].StartTrap(); 
        }
    }

    public void OnDeviceActivated()
    {
        deviceActivated = true;
    }

    public void OnFinalMessageDone()
    {
        messageDone = true;
    }

    public void OnFloorCrossed()
    {
        floorCrossed = true;
    }

    
    public void CompleteLevel(Transform doorway)
    {
        if (levelComplete == true || failing == true)
        {
            return;
        }
        levelComplete = true;
        StartCoroutine(ExitThroughDoor(doorway));
    }

    IEnumerator ExitThroughDoor(Transform doorway)
    {
        HidePrompt();
        FreezePlayer();

        
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerSR.flipX = false;
        playerAnim.SetFloat("Speed", player.moveSpeed); 
        float walkTime = 0f;
        while (player.transform.position.x < doorway.position.x && walkTime < 2f)
        {
            playerRB.velocity = new Vector2(player.moveSpeed / 2, playerRB.velocity.y); 
            walkTime = walkTime + 0.02f;
            yield return new WaitForSeconds(0.02f);
        }
        playerRB.velocity = new Vector2(0, 0);
        playerAnim.SetFloat("Speed", 0);
        playerRB.constraints = RigidbodyConstraints2D.FreezeAll;
        yield return new WaitForSeconds(0.3f);
        playerSR.enabled = false; 

        StartCoroutine(FadeToBlack());

        yield return new WaitForSeconds(0.8f);
        SceneManager.LoadScene(endScene); 
    }

    
    public void FailLevel(string reason)
    {
        if (failing == true || levelComplete == true)
        {
            return; //only one restart at a time
        }
        failing = true;
        StartCoroutine(Fail(reason));
    }

    IEnumerator Fail(string reason)
    {
        FreezePlayer();
        HidePrompt();
        PlaySound(deathSound);
        playerSR.color = new Color(1f, 0.35f, 0.35f, 1f); 

        faderText.text = reason + "\n\nBack to the Level 5 checkpoint...";
        StartCoroutine(FadeToBlack());
        yield return new WaitForSeconds(0.8f);
        yield return new WaitForSeconds(1.8f);

        
        SceneManager.LoadScene(levelName);
    }

    
    public void RetryLevel()
    {
        introSeen = false;
        SceneManager.LoadScene(levelName);
    }

    
    public void FreezePlayer()
    {
        player.enabled = false;
        playerShooting.enabled = false;
        inventory.CloseInventory();
        inventory.enabled = false; 
        playerRB.velocity = new Vector2(0, playerRB.velocity.y);
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        playerAnim.SetFloat("Speed", 0);
    }

    public void UnfreezePlayer()
    {
        if (failing == true || levelComplete == true)
        {
            return;
        }
        player.enabled = true;
        playerShooting.enabled = true;
        inventory.enabled = true;
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public bool PlayerIsFree()
    {
        return player.enabled == true && failing == false && levelComplete == false;
    }

    public bool HasSymbol(int symbol)
    {
        return symbolInInventory[symbol];
    }

    
    public void UseSymbol(int symbol)
    {
        symbolInInventory[symbol] = false;
        if (symbol == 0) inventory.RemoveItem(sunIcon);
        if (symbol == 1) inventory.RemoveItem(moonIcon);
        if (symbol == 2) inventory.RemoveItem(triangleIcon);
    }

    public void ShowHint(string message)
    {
        hint.ShowHint(message);
    }

    public void ShowPrompt(string message)
    {
        promptText.text = message;
        promptBox.SetActive(true);
    }

    public void HidePrompt()
    {
        promptBox.SetActive(false);
    }

    
    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            AudioManager.Instance.PlayRandomSFX(clip);
        }
    }

    
    public IEnumerator FadeToBlack()
    {
        fader.gameObject.SetActive(true);
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 0.8f;
            fader.color = new Color(0, 0, 0, Mathf.Lerp(0f, 1f, t));
            yield return new WaitForSeconds(0.02f);
        }
    }

    
    public IEnumerator FadeFromBlack()
    {
        faderText.text = "";
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 0.8f;
            fader.color = new Color(0, 0, 0, Mathf.Lerp(1f, 0f, t));
            yield return new WaitForSeconds(0.02f);
        }
        fader.gameObject.SetActive(false);
    }
}
