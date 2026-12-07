using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

//the End Screen scene of the game. Level 5 loads this scene after alex goes through the door (SceneManager.LoadScene like lab 7).
//First the ending story, then THE END with the MAIN MENU button (like the buttons in lab 9)
public class Level5EndScreen : MonoBehaviour
{
    public GameObject storyPanel; //dark panel with "THE CURSE IS BROKEN" and the story
    public TextMeshProUGUI storyTitle;
    public TextMeshProUGUI storyText;
    public GameObject buttons; //the MAIN MENU button
    public TextMeshProUGUI messageText; //small message under the buttons
    public Image fader; //black image on top of everything
    public float typingSpeed = 0.03f;
    public string mainMenuScene = ""; //the name of the Main Menu scene in File > Build Settings (not made yet)
    public AudioClip endingMusic;
    public AudioClip clickSound;

    private string title;
    private string story;
    private bool leaving = false;

    // Start is called before the first frame update
    void Start()
    {
        title = storyTitle.text;
        story = storyText.text;
        storyTitle.text = "";
        storyText.text = "";
        messageText.text = "";
        fader.color = new Color(0, 0, 0, 1);
        StartCoroutine(TypeStory());
    }

    IEnumerator TypeStory()
    {
        storyPanel.SetActive(true);
        buttons.SetActive(false);
        AudioManager.Instance.musicSource.enabled = true;
        AudioManager.Instance.PlayMusic(endingMusic); //like lab 7
        StartCoroutine(Fade(1f, 0f));
        yield return new WaitForSeconds(0.8f);

        foreach (char letter in title.ToCharArray()) //like TypeDialogue() in lab 9
        {
            storyTitle.text += letter;
            yield return new WaitForSeconds(typingSpeed * 2);
        }
        yield return new WaitForSeconds(0.4f);
        foreach (char letter in story.ToCharArray())
        {
            storyText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        yield return new WaitForSeconds(3f); //time to read

        //the story goes away and THE END appears with the MAIN MENU button
        StartCoroutine(Fade(0f, 1f));
        yield return new WaitForSeconds(0.8f);
        storyPanel.SetActive(false);
        buttons.SetActive(true);
        StartCoroutine(Fade(1f, 0f));
        yield return new WaitForSeconds(0.8f);
    }

    //the black fader goes from one alpha to another in 0.8 seconds (Mathf.Lerp like lab 4)
    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 0.8f;
            fader.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t));
            yield return new WaitForSeconds(0.02f);
        }
        fader.color = new Color(0, 0, 0, to);
    }

    //linked to the OnClick() of the MAIN MENU button
    public void MainMenu()
    {
        if (leaving == true)
        {
            return;
        }
        AudioManager.Instance.PlayRandomSFX(clickSound);

        if (mainMenuScene == "")
        {
            messageText.text = "The Main Menu scene is not in the game yet.";
            return;
        }

        leaving = true;
        StartCoroutine(LeaveTo(mainMenuScene));
    }

    IEnumerator LeaveTo(string scene)
    {
        StartCoroutine(Fade(0f, 1f));
        yield return new WaitForSeconds(0.8f);
        Level5Manager.introSeen = false; //next time Level 5 is played, the start screen appears again
        SceneManager.LoadScene(scene);
    }
}
