using UnityEngine;
using TMPro;

// The decoder book on the stand: bring Sabrina's three cipher pages here
// and it shows which title to look for on the shelf beneath the statue
public class CipherDecoderBook : MonoBehaviour
{
    public GameObject decoderPanel;
    public TextMeshProUGUI bodyText;
    public TextMeshProUGUI footerText;
    public RectTransform titleHolder; // the cipher letters appear here
    public BookShelfInspectionUI shelfUI;
    public string bookTitle = "The Forbidden Research";

    public GameObject inspectPrompt;
    public TextMeshProUGUI promptText;

    public AudioClip openSound;
    public AudioClip decodeSound;

    private bool playerNearby = false;
    private GameObject cipherTitle;

    void Start()
    {
        decoderPanel.SetActive(false);
    }

    void Update()
    {
        if (decoderPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
                CloseBook();
        }
        else if (playerNearby && Time.timeScale > 0 && Input.GetKeyDown(KeyCode.E))
        {
            OpenBook();
        }
    }

    public void OpenBook()
    {
        inspectPrompt.SetActive(false);
        decoderPanel.SetActive(true);
        Time.timeScale = 0f;

        if (PlayerStats.cipherPagesCollected >= 3)
        {
            bodyText.text = "The title you seek is\n<size=125%><color=#6B2A0F>"
                + bookTitle.ToUpper() + "</color></size>\n<b><color=#8A1A10>Choose the middle one.</color></b>\nIn Sabrina's cipher:";

            // copy the cipher letters of the correct book from the shelf
            if (cipherTitle == null)
            {
                cipherTitle = Instantiate(shelfUI.bookTitles[shelfUI.correctBook], titleHolder, false);
                RectTransform rect = cipherTitle.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.localScale = Vector3.one * 0.75f;

                // dark ink so the letters can be read on the parchment pages
                foreach (UnityEngine.UI.Image glyph in cipherTitle.GetComponentsInChildren<UnityEngine.UI.Image>())
                    glyph.color = new Color(0.22f, 0.11f, 0.05f, 1f);
            }
            cipherTitle.SetActive(true);

            footerText.text = "Find it on the shelf beneath the statue        E to close";
            PlaySound(decodeSound);
        }
        else
        {
            bodyText.text = "The pages of this book are blank.\n\nOnly one faded line remains:\n\"Bring me Sabrina's three cipher pages, and I will speak.\"";

            if (cipherTitle != null)
                cipherTitle.SetActive(false);

            footerText.text = "Cipher pages found: " + PlayerStats.cipherPagesCollected + " / 3        E to close";
            PlaySound(openSound);
        }
    }

    public void CloseBook()
    {
        decoderPanel.SetActive(false);
        Time.timeScale = 1f;

        if (playerNearby)
            ShowPrompt();
    }

    void ShowPrompt()
    {
        promptText.text = "Press E to Read the Book";
        inspectPrompt.SetActive(true);
    }

    void PlaySound(AudioClip clip)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicSFX(clip);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNearby = true;
            ShowPrompt();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNearby = false;
            inspectPrompt.SetActive(false);
        }
    }
}
