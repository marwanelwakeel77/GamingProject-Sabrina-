using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SafeKeypad : MonoBehaviour
{
    public GameObject keypadPanel; //the safe panel with the number buttons
    public TMP_InputField[] numberSlots; //the 7 boxes where the numbers are written, from left to right
    public TextMeshProUGUI wrongText; //red text: "Wrong passcode entered, try again"
    public GameObject permitIcon; //the Library Permit icon in the inventory
    public string password = "5152529"; //the 4 hidden dates: 5, 15, 25, 29
    public GameObject interactText; //"Press E To Interact" in the Canvas
    public GameObject collectText; //"Press E To Collect" in the Canvas
    public CalendarPuzzle requiredPuzzle; //the calendar must be solved first, because the passcode is the 4 dates
    public GameObject solvePuzzleHint; //"Solve The Puzzle To Collect The Passcode." in the Canvas

    public AudioClip keypadSound; //when a button is pressed
    public AudioClip wrongSound; //wrong passcode
    public AudioClip correctSound; //the safe opens
    public AudioClip pickupSound; //taking the Library Permit

    public Sprite emptySlot; //the dark box (entered slot)
    public Sprite selectedSlot; //the orange box, shows which box the next number goes in (number slot)

    //the number keys on top of the keyboard and on the number pad, from 0 to 9
    private KeyCode[] topKeys = { KeyCode.Alpha0, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9 };
    private KeyCode[] padKeys = { KeyCode.Keypad0, KeyCode.Keypad1, KeyCode.Keypad2, KeyCode.Keypad3, KeyCode.Keypad4, KeyCode.Keypad5, KeyCode.Keypad6, KeyCode.Keypad7, KeyCode.Keypad8, KeyCode.Keypad9 };

    private int selected = 0; //the box the next number is written in
    private bool playerNear = false;
    private bool keypadOpen = false;
    private bool safeOpen = false;
    private bool permitTaken = false;
    private bool permitReady = false; //the permit can be collected a little after the safe opens
    private Animator anim;
    private Rigidbody2D playerRB;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        playerRB = FindObjectOfType<PlayerController>().GetComponent<Rigidbody2D>();
        keypadPanel.SetActive(false);
        interactText.SetActive(false);
        collectText.SetActive(false);
        solvePuzzleHint.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerNear == true && keypadOpen == false && Input.GetKeyDown(KeyCode.E))
        {
            if (safeOpen == false)
            {
                //the player does not know the passcode before solving the calendar
                if (requiredPuzzle.isSolved == false)
                {
                    interactText.SetActive(false);
                    solvePuzzleHint.SetActive(true);
                }
                else
                {
                    OpenKeypad();
                }
            }
            else if (permitTaken == false && permitReady == true)
            {
                TakePermit();
            }
        }

        if (keypadOpen == true)
        {
            //typing the passcode with the keyboard
            for (int i = 0; i < 10; i++)
            {
                if (Input.GetKeyDown(topKeys[i]) || Input.GetKeyDown(padKeys[i]))
                {
                    PressNumber(i);
                }
            }

            //the arrows move between the boxes
            if (Input.GetKeyDown(KeyCode.RightArrow) && selected < numberSlots.Length - 1)
            {
                selected++;
                ShowSelectedSlot();
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow) && selected > 0)
            {
                selected--;
                ShowSelectedSlot();
            }

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                RemoveLastNumber();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CheckCode();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKeypad();
            }
        }
    }

    void OpenKeypad()
    {
        keypadOpen = true;
        ClearCode();
        wrongText.gameObject.SetActive(false);
        keypadPanel.SetActive(true);
        interactText.SetActive(false);
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY; //freezing the player in place while typing
    }

    //linked to the X at the top right: closes the keypad
    public void CloseKeypad()
    {
        keypadOpen = false;
        keypadPanel.SetActive(false);
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        ShowPressE();
    }

    //shows "Press E To Interact" when the safe is closed, and "Press E To Collect" when the permit is inside the open safe
    void ShowPressE()
    {
        if (playerNear == true)
        {
            if (safeOpen == false)
            {
                interactText.SetActive(true);
            }
            else if (permitTaken == false && permitReady == true)
            {
                collectText.SetActive(true);
            }
        }
    }

    //linked to the number buttons (0-9), and called by the number keys: writes the number in the selected box
    public void PressNumber(int number)
    {
        AudioManager.Instance.PlayMusicSFX(keypadSound);
        numberSlots[selected].text = "" + number;
        wrongText.gameObject.SetActive(false);

        //then the next box is selected
        if (selected < numberSlots.Length - 1)
        {
            selected++;
        }
        ShowSelectedSlot();
    }

    //linked to the X at the bottom, and called by Backspace: removes a number
    public void RemoveLastNumber()
    {
        AudioManager.Instance.PlayMusicSFX(keypadSound);

        //if the selected box is empty, go back to the box before it
        if (numberSlots[selected].text == "" && selected > 0)
        {
            selected--;
        }
        numberSlots[selected].text = "";
        ShowSelectedSlot();
    }

    //the selected box is orange, the others are dark (changing the sprite like the brick in lab 5)
    void ShowSelectedSlot()
    {
        for (int i = 0; i < numberSlots.Length; i++)
        {
            if (i == selected)
            {
                numberSlots[i].GetComponent<Image>().sprite = selectedSlot;
            }
            else
            {
                numberSlots[i].GetComponent<Image>().sprite = emptySlot;
            }
        }
    }

    //empties all the boxes
    void ClearCode()
    {
        selected = 0;
        for (int i = 0; i < numberSlots.Length; i++)
        {
            numberSlots[i].text = "";
        }
        ShowSelectedSlot();
    }

    //linked to the correct sign: checks the passcode
    public void CheckCode()
    {
        //put the written numbers together, from left to right
        string code = "";
        for (int i = 0; i < numberSlots.Length; i++)
        {
            code = code + numberSlots[i].text;
        }

        if (code == password)
        {
            safeOpen = true;
            AudioManager.Instance.PlayMusicSFX(correctSound);
            anim.SetBool("IsOpen", true); //plays the open animation of the safe

            //close the keypad without showing "Press E To Collect" yet
            keypadOpen = false;
            keypadPanel.SetActive(false);
            playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
            FindObjectOfType<HintText>().ShowHint("Safe opened");
            StartCoroutine(PermitAfterDelay());
        }
        else
        {
            ClearCode();
            AudioManager.Instance.PlayMusicSFX(wrongSound);
            wrongText.gameObject.SetActive(true); //the red text appears
        }
    }

    //waits until the "Safe opened" message is read, then the player can collect the permit (like the delays in lab 9)
    IEnumerator PermitAfterDelay()
    {
        //wait until the "Safe opened" message is gone from the screen
        HintText hint = FindObjectOfType<HintText>();
        yield return new WaitForSeconds(0.5f);
        while (hint.hintBox.activeSelf == true)
        {
            yield return new WaitForSeconds(0.1f);
        }

        //then a short pause before "Press E To Collect"
        yield return new WaitForSeconds(0.7f);
        permitReady = true;
        ShowPressE();
    }

    void TakePermit()
    {
        permitTaken = true;
        collectText.SetActive(false);
        AudioManager.Instance.PlayRandomSFX(pickupSound); //like the coin pickup in lab 7
        PlayerStats.hasLibraryPermit = true;
        FindObjectOfType<InventoryManager>().AddItem(permitIcon);
        FindObjectOfType<HintText>().ShowHint("You took the Library Permit.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNear = true;
            ShowPressE();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNear = false;
            interactText.SetActive(false);
            collectText.SetActive(false);
            solvePuzzleHint.SetActive(false);
        }
    }
}
