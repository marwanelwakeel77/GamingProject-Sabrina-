using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class SabrinaDevice : MonoBehaviour
{
    public GameObject devicePanel; 
    public Image[] slotGlows; 
    public Image[] slotSymbols; 
    public GameObject[] choices; 
    public GameObject[] choiceHighlights; 
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI timerText;
    public Image timerBar;
    public GameObject hudTimer; 
    public TextMeshProUGUI hudTimerText;
    public float timeLimit = 20f;
    public AudioSource timerSound; 
    public AudioClip insertSound;
    public AudioClip wrongSound;
    public AudioClip timeUpSound;

    //the device in the room
    public SpriteRenderer[] symbolLights; 
    public SpriteRenderer coreGlow; 
    public ParticleSystem magicEffect; 
    public SpriteRenderer flash;
    public AudioClip activationSound;
    public SabrinaFinalMessage finalMessage;

    private string[] symbolNames = { "Sun Symbol", "Crescent Moon Symbol", "Triangle Symbol" };
    private Color[] glowColors = new Color[3];
    private bool[] filled = new bool[3];
    private bool playerNear = false;
    private bool panelOpen = false;
    private bool timerOn = false;
    private bool timerStarted = false;
    private bool solved = false;
    private float timeLeft;
    private int selected = 0;

    // Start is called before the first frame update
    void Start()
    {
        devicePanel.SetActive(false);
        hudTimer.SetActive(false);
        timeLeft = timeLimit;

        for (int i = 0; i < 3; i++)
        {
            glowColors[i] = slotGlows[i].color;
            slotSymbols[i].enabled = false;
            symbolLights[i].color = new Color(symbolLights[i].color.r, symbolLights[i].color.g, symbolLights[i].color.b, 0);
        }
        coreGlow.color = new Color(coreGlow.color.r, coreGlow.color.g, coreGlow.color.b, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNear == true && panelOpen == false && solved == false && Level5Manager.Instance.PlayerIsFree() == true)
        {
            Level5Manager.Instance.ShowPrompt("Press E to interact with Sabrina's device.");
        }

        if (playerNear == true && solved == false && Level5Manager.Instance.failing == false && Input.GetKeyDown(KeyCode.E))
        {
            if (panelOpen == false)
            {
                if (Level5Manager.Instance.PlayerIsFree() == true)
                {
                    OpenDevice();
                }
            }
            else
            {
                InsertSymbol();
            }
        }

        if (panelOpen == true && solved == false)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                MoveSelection(1);
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                MoveSelection(-1);
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseDevice();
            }
        }

        if (timerOn == true)
        {
            timeLeft = timeLeft - Time.deltaTime;
            timerText.text = "" + (int)(timeLeft + 1);
            hudTimerText.text = "DEVICE " + (int)(timeLeft + 1) + "s";
            timerBar.fillAmount = timeLeft / timeLimit;

            if (timeLeft <= 0)
            {
                TimeUp();
            }
        }
    }

    bool AllSymbolsFound()
    {
        for (int i = 0; i < 3; i++)
        {
            if (filled[i] == false && Level5Manager.Instance.HasSymbol(i) == false)
            {
                return false;
            }
        }
        return true;
    }

    void OpenDevice()
    {
        if (AllSymbolsFound() == false)
        {
            Level5Manager.Instance.ShowHint("Missing symbol. I need to find all three symbols first.");
            return;
        }

        panelOpen = true;
        devicePanel.SetActive(true);
        hudTimer.SetActive(false);
        Level5Manager.Instance.HidePrompt();
        Level5Manager.Instance.FreezePlayer(); 
        feedbackText.text = "Choose a symbol with the arrows and press E to place it in the glowing position.";
        feedbackText.color = Color.white;
        ShowChoices();

        if (timerStarted == false)
        {
            timerStarted = true;
            timerOn = true;
            timeLeft = timeLimit;
            timerSound.Play();
        }
    }

    void CloseDevice()
    {
        panelOpen = false;
        devicePanel.SetActive(false);
        Level5Manager.Instance.UnfreezePlayer();
        if (timerOn == true)
        {
            hudTimer.SetActive(true);
        }
    }

    int NextSlot()
    {
        for (int i = 0; i < 3; i++)
        {
            if (filled[i] == false)
            {
                return i;
            }
        }
        return -1;
    }

    void ShowChoices()
    {
        for (int i = 0; i < 3; i++)
        {
            choices[i].SetActive(Level5Manager.Instance.HasSymbol(i));
        }
        if (Level5Manager.Instance.HasSymbol(selected) == false)
        {
            MoveSelection(1);
        }
        ShowHighlight();
    }

    void MoveSelection(int step)
    {
        for (int tries = 0; tries < 3; tries++)
        {
            selected = selected + step;
            if (selected > 2) selected = 0;
            if (selected < 0) selected = 2;
            if (Level5Manager.Instance.HasSymbol(selected) == true)
            {
                break;
            }
        }
        ShowHighlight();
    }

    void ShowHighlight()
    {
        for (int i = 0; i < 3; i++)
        {
            choiceHighlights[i].SetActive(i == selected);
        }
    }

    void InsertSymbol()
    {
        int slot = NextSlot();
        if (slot < 0 || Level5Manager.Instance.HasSymbol(selected) == false)
        {
            return;
        }

        if (selected != slot)
        {
            Level5Manager.Instance.PlaySound(wrongSound);
            feedbackText.text = "The device rejects the " + symbolNames[selected] + ". It does not fit this position.";
            feedbackText.color = new Color(1f, 0.35f, 0.3f);
            StartCoroutine(RedFlash(slot));
            return;
        }

        filled[slot] = true;
        Level5Manager.Instance.UseSymbol(selected);
        Level5Manager.Instance.PlaySound(insertSound);
        slotSymbols[slot].enabled = true;
        slotGlows[slot].color = glowColors[slot];
        StartCoroutine(GrowSymbol(slotSymbols[slot].transform));
        feedbackText.text = "The " + symbolNames[selected] + " fits! The device hums...";
        feedbackText.color = new Color(1f, 0.82f, 0.48f);
        ShowChoices();

        if (NextSlot() == -1)
        {
            StartCoroutine(Activate());
        }
    }

    IEnumerator GrowSymbol(Transform symbol)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 0.3f;
            float size = Mathf.Lerp(1.6f, 1f, t);
            symbol.localScale = new Vector3(size, size, 1);
            yield return new WaitForSeconds(0.02f);
        }
    }

    IEnumerator RedFlash(int slot)
    {
        slotGlows[slot].color = Color.red;
        yield return new WaitForSeconds(0.4f);
        slotGlows[slot].color = glowColors[slot];
    }

    IEnumerator Activate()
    {
        solved = true;
        timerOn = false; //the timer stops
        timerSound.Stop();
        hudTimer.SetActive(false);
        feedbackText.text = "All three symbols are in place!";
        yield return new WaitForSeconds(1.3f);

        panelOpen = false;
        devicePanel.SetActive(false); 
        Level5Manager.Instance.OnDeviceActivated();
        Level5Manager.Instance.PlaySound(activationSound);

        for (int i = 0; i < 3; i++)
        {
            Color c = symbolLights[i].color;
            float t = 0f;
            while (t < 1f)
            {
                t = t + 0.02f / 0.5f;
                symbolLights[i].color = new Color(c.r, c.g, c.b, Mathf.Lerp(0f, 1f, t));
                yield return new WaitForSeconds(0.02f);
            }
        }

        magicEffect.Play();
        Color core = coreGlow.color;
        float f = 0f;
        while (f < 1f)
        {
            f = f + 0.02f / 1.2f;
            coreGlow.color = new Color(core.r, core.g, core.b, Mathf.Lerp(0f, 1f, f));
            flash.color = new Color(1f, 0.55f, 0.45f, Mathf.Lerp(0.6f, 0f, f));
            yield return new WaitForSeconds(0.02f);
        }

        Level5Manager.Instance.ShowHint("Sabrina's device is activated!");
        yield return new WaitForSeconds(3f);
        finalMessage.ShowMessage(); 
    }

    void TimeUp()
    {
        timerOn = false;
        timerSound.Stop();
        panelOpen = false;
        devicePanel.SetActive(false);
        hudTimer.SetActive(false);
        Level5Manager.Instance.PlaySound(timeUpSound);
        Level5Manager.Instance.FailLevel("Time expired! The device has rejected the symbols.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNear = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNear = false;
            Level5Manager.Instance.HidePrompt();
        }
    }
}
