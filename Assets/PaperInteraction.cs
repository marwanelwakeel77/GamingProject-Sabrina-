using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class PaperInteraction : MonoBehaviour
{
    [Header("UI")]
    public GameObject messagePanel;
    public TMP_Text messageText;
    public GameObject interactionPrompt;

    [Header("Interaction")]
    public KeyCode interactionKey = KeyCode.E;

    private bool playerNearby = false;
    private bool messageOpen = false;

    [TextArea(4, 8)]
    public string paperMessage =
        "\"You cannot enter the school without the Golden Key.\"\n\n" +
        "\"It is hidden somewhere in this cursed place. " +
        "Search carefully... but beware of what you awaken.\"\n\n" +
        "\"Some things are better left undiscovered.\"";

    void Start()
    {
        messagePanel.SetActive(false);
        interactionPrompt.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            interactionPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactionPrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerNearby && !messageOpen &&
            Input.GetKeyDown(interactionKey))
        {
            OpenMessage();
        }
        else if (messageOpen &&
                 Input.GetKeyDown(interactionKey))
        {
            CloseMessage();
        }
    }

    void OpenMessage()
    {
        messageOpen = true;
        interactionPrompt.SetActive(false);
        messagePanel.SetActive(true);

        messageText.text = paperMessage;

        Time.timeScale = 0f;
    }

    void CloseMessage()
    {
        messageOpen = false;
        messagePanel.SetActive(false);

        Time.timeScale = 1f;

        if (playerNearby)
            interactionPrompt.SetActive(true);
    }
}
