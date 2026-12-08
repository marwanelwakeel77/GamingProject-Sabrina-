using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SecretPassage : MonoBehaviour
{
    public Animator animator;
    public ParticleSystem dust;
    public GameObject revealLight;
    public BoxCollider2D entryTrigger;

    public GameObject interactionPrompt;
    public TextMeshProUGUI promptText;

    public CameraFollow cameraFollow;
    public Transform cameraFocus;

    public GameObject levelCompletePanel; //old end panel, it stays hidden now

    public string nextScene = "level 4"; //must be in File > Build Settings
    public float fadeTime = 1f;

    public AudioClip openSound;
    public AudioClip discoverySound;

    public EscapeSequence escape;

    private bool isOpen = false;
    private bool playerNearby = false;
    private bool entered = false;

void Start()
    {
        entryTrigger.enabled = false;
        revealLight.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    public void OpenPassage()
    {
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        Rigidbody2D playerRB = FindObjectOfType<PlayerController>().GetComponent<Rigidbody2D>();
        playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

        Transform alex = cameraFollow.Target;
        cameraFollow.Target = cameraFocus;
        yield return new WaitForSeconds(1f);

        animator.SetBool("IsOpen", true);
        dust.Play();
        revealLight.SetActive(true);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicSFX(openSound);

        yield return new WaitForSeconds(1f);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicSFX(discoverySound);

        isOpen = true;
        entryTrigger.enabled = true;

        yield return new WaitForSeconds(1.5f);

        cameraFollow.Target = alex;
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (escape != null)
            escape.StartEscape();
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    public void ClosePassage()
    {
        StopAllCoroutines();

        isOpen = false;
        playerNearby = false;
        entryTrigger.enabled = false;
        revealLight.SetActive(false);

        animator.SetBool("IsOpen", false);

        PlayerController alex = FindObjectOfType<PlayerController>();
        cameraFollow.Target = alex.transform;
        alex.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
    }

void Update()
    {
        if (!entered && isOpen && playerNearby && Time.timeScale > 0 && Input.GetKeyDown(KeyCode.E))
            StartCoroutine(EnterPassage());
    }

    public bool HasEntered()
    {
        return entered;
    }

    // fade to black, then load the next level
    IEnumerator EnterPassage()
    {
        entered = true;
        interactionPrompt.SetActive(false);
        Time.timeScale = 0f; // nothing can hurt Alex during the fade

        // a black screen made in code, drawn above all other UI
        GameObject fadeCanvas = new GameObject("PassageFade");
        Canvas canvas = fadeCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        Image black = new GameObject("Black", typeof(Image)).GetComponent<Image>();
        black.transform.SetParent(fadeCanvas.transform, false);
        black.rectTransform.anchorMin = Vector2.zero;
        black.rectTransform.anchorMax = Vector2.one;
        black.rectTransform.offsetMin = Vector2.zero;
        black.rectTransform.offsetMax = Vector2.zero;
        black.color = new Color(0f, 0f, 0f, 0f);

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime; // still counts while the game is paused
            black.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / fadeTime));
            yield return null;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNearby = true;
            promptText.text = "Press E to Enter the Passage";
            interactionPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerNearby = false;
            interactionPrompt.SetActive(false);
        }
    }
}
