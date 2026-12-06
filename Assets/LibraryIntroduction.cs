using System.Collections;
using UnityEngine;
using TMPro;

public class LibraryIntroduction : MonoBehaviour
{
    public GameObject introPanel;
    public TextMeshProUGUI introText;
    public GameObject startButton;

    public float typingSpeed = 0.04f;

    private string fullText;

    // static so the introduction does not appear again after Game Over -> Retry
    public static bool introSeen = false;

    void Start()
    {
        if (introSeen == true)
        {
            introPanel.SetActive(false);
            Time.timeScale = 1f;
            return;
        }

        Time.timeScale = 0f;

        introPanel.SetActive(true);

        fullText = introText.text;
        introText.text = "";

        startButton.SetActive(false);

        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        foreach (char letter in fullText)
        {
            introText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        startButton.SetActive(true);
    }

    public void CloseIntroduction()
    {
        StopAllCoroutines();
        introSeen = true;

        introPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
