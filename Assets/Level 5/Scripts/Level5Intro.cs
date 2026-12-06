using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Level5Intro : MonoBehaviour
{
    public GameObject startScreen; //Level 5 Start Screen
    public TextMeshProUGUI titleText; //"THE CURSE OF SABRINA"
    public TextMeshProUGUI dialogueText; 
    public TextMeshProUGUI lastLineText; 
    public TextMeshProUGUI buttonText; //"Press Any Key to Continue" in the small frame
    public float typingSpeed = 0.02f;
    public AudioClip continueSound;

    private string title;
    private string dialogue;
    private string lastLine;
    private string button;
    private bool typing = false;
    private bool skipTyping = false;
    private bool waitingForKey = false;

    void Start()
    {
        title = titleText.text;
        dialogue = dialogueText.text;
        lastLine = lastLineText.text;
        button = buttonText.text;
        titleText.text = "";
        dialogueText.text = "";
        lastLineText.text = "";
        buttonText.text = "";
        startScreen.SetActive(false);
    }

    //called by the Level 5 Manager when alex arrives
    public void ShowIntro()
    {
        StartCoroutine(TypeIntro());
    }

    IEnumerator TypeIntro()
    {
        startScreen.SetActive(true);
        StartCoroutine(Level5Manager.Instance.FadeFromBlack());
        yield return new WaitForSeconds(0.8f);

        typing = true;
        foreach (char letter in title.ToCharArray()) 
        {
            if (skipTyping == true) break;
            titleText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        foreach (char letter in dialogue.ToCharArray())
        {
            if (skipTyping == true) break;
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        foreach (char letter in lastLine.ToCharArray())
        {
            if (skipTyping == true) break;
            lastLineText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        typing = false;

        //a key was pressed while typing: the whole message is shown at once
        titleText.text = title;
        dialogueText.text = dialogue;
        lastLineText.text = lastLine;

        yield return new WaitForSeconds(0.3f);
        buttonText.text = button; //the button appears when the message is written
        waitingForKey = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (typing == true && Input.anyKeyDown)
        {
            skipTyping = true;
        }
        else if (waitingForKey == true && Input.anyKeyDown)
        {
            waitingForKey = false;
            StartCoroutine(Continue());
        }
    }

    IEnumerator Continue()
    {
        Level5Manager.Instance.PlaySound(continueSound);
        StartCoroutine(Level5Manager.Instance.FadeToBlack());
        yield return new WaitForSeconds(0.8f);
        startScreen.SetActive(false);
        Level5Manager.introSeen = true;
        StartCoroutine(Level5Manager.Instance.FadeFromBlack());
        yield return new WaitForSeconds(0.8f);
        Level5Manager.Instance.UnfreezePlayer();
        Level5Manager.Instance.ShowHint("Explore the room. Find a way to restore the power.");
    }
}
