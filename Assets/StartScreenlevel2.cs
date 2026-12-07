
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Put this on the Level Manager.
// The Explore button calls StartLevel().
public class StartScreenlevel2 : MonoBehaviour
{
    public GameObject startScreen;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI storyText;
    public GameObject exploreButton;
    public TextMeshProUGUI buttonText;

    public float typingSpeed = 0.08f;

    public GameObject ball;
    public Animator entranceDoor;

    // Typing sound
    public AudioClip typingSound;

    // Prevent the start screen from appearing again after death
    public static bool levelStarted = false;

    private PlayerController player;
    private Rigidbody2D playerRB;

    private string title;
    private string story;
    private string button;

    private bool musicStopped = false;

    private SpriteRenderer playerSR;
    private Animator playerAnim;

    private float spawnX;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        playerRB = player.GetComponent<Rigidbody2D>();
        playerSR = player.GetComponent<SpriteRenderer>();
        playerAnim = player.GetComponent<Animator>();

        if (levelStarted == true)
        {
            startScreen.SetActive(false);
        }
        else
        {
            startScreen.SetActive(false);

            // Freeze the player
            playerRB.constraints =
                RigidbodyConstraints2D.FreezePositionX |
                RigidbodyConstraints2D.FreezePositionY;

            player.enabled = false;
            ball.SetActive(false);

            // Save the original text
            title = titleText.text;
            story = storyText.text;
            button = buttonText.text;

            // Clear the text
            titleText.text = "";
            storyText.text = "";
            buttonText.text = "";

            exploreButton.SetActive(false);

            // Alex starts inside the door
            spawnX = player.transform.position.x;

            player.transform.position = new Vector3(
                entranceDoor.transform.position.x + 1.2f,
                player.transform.position.y,
                0
            );

            playerSR.enabled = false;

            StartCoroutine(EnterFromDoor());
        }
    }

    void Update()
    {
        // Stop background music while start screen is displayed
        if (levelStarted == false && musicStopped == false)
        {
            AudioManager.Instance.musicSource.enabled = false;
            musicStopped = true;
        }
    }

    // Alex enters through the classroom door
    IEnumerator EnterFromDoor()
    {
        yield return new WaitForSeconds(0.5f);

        entranceDoor.SetBool("isOpen", true);

        yield return new WaitForSeconds(0.4f);

        playerSR.enabled = true;

        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;

        playerAnim.SetFloat("Speed", player.moveSpeed);

        while (player.transform.position.x < spawnX)
        {
            playerRB.velocity = new Vector2(
                player.moveSpeed / 2,
                playerRB.velocity.y
            );

            yield return new WaitForSeconds(0.02f);
        }

        playerRB.velocity = Vector2.zero;

        playerAnim.SetFloat("Speed", 0);

        playerRB.constraints =
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezePositionY;

        yield return new WaitForSeconds(0.3f);

        entranceDoor.SetBool("isOpen", false);

        yield return new WaitForSeconds(0.6f);

        startScreen.SetActive(true);

        StartCoroutine(TypeStartScreen());
    }

    // Type the start screen with sound effects
    IEnumerator TypeStartScreen()
    {
        int soundCounter = 0;

        // Type title
        foreach (char letter in title.ToCharArray())
        {
            titleText.text += letter;

            if (!char.IsWhiteSpace(letter))
            {
                soundCounter++;

                if (soundCounter % 3 == 0)
                {
                    AudioManager.Instance.sfxSource.PlayOneShot(typingSound);
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        // Type story
        foreach (char letter in story.ToCharArray())
        {
            storyText.text += letter;

            if (!char.IsWhiteSpace(letter))
            {
                soundCounter++;

                if (soundCounter % 3 == 0)
                {
                    AudioManager.Instance.sfxSource.PlayOneShot(typingSound);
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        // Show Explore button
        exploreButton.SetActive(true);

        // Type button text
        foreach (char letter in button.ToCharArray())
        {
            buttonText.text += letter;

            if (!char.IsWhiteSpace(letter))
            {
                soundCounter++;

                if (soundCounter % 3 == 0)
                {
                    AudioManager.Instance.sfxSource.PlayOneShot(typingSound);
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }
    }

    // Called by Explore button
    public void StartLevel()
    {
        levelStarted = true;

        startScreen.SetActive(false);

        // Unfreeze player
        playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;

        player.enabled = true;

        // Activate the ball
        ball.SetActive(true);

        // Start background music
        AudioManager.Instance.musicSource.enabled = true;

        AudioManager.Instance.PlayMusic(
            AudioManager.Instance.overworldMusic
        );
    }
}
