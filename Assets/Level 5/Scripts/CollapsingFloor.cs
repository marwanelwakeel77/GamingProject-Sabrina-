using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class CollapsingFloor : MonoBehaviour
{
    public SpriteRenderer[] parts; 
    public Sprite[] stages; 
    public Collider2D floorCollider; 
    public float collapseTime = 7f;
    public float startX; 
    public Transform safePoint; 
    public PlayerController player;
    public GameObject countdownBox;
    public TextMeshProUGUI countdownText;
    public AudioClip crackSound;
    public ParticleSystem dust; 

    private bool started = false;
    private bool finished = false;
    private bool playerOnFloor = false;

 
    void Start()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].sprite = stages[0];
        }
        countdownBox.SetActive(false);
    }

    
    void Update()
    {
        if (playerOnFloor == true && finished == false)
        {
            player.canJump = false; 

            
            if (started == false && player.transform.position.x >= startX)
            {
                started = true;
                StartCoroutine(Collapse());
            }
        }

      
        if (started == true && finished == false && player.transform.position.x >= safePoint.position.x)
        {
            finished = true; 
            countdownBox.SetActive(false);
            player.canJump = true;
            Level5Manager.Instance.OnFloorCrossed();
            Level5Manager.Instance.ShowHint("You made it! Go through the door.");
        }
    }

    IEnumerator Collapse()
    {
        Level5Manager.Instance.PlaySound(crackSound);
        countdownBox.SetActive(true);
        dust.Play();

        float t = 0f;
        int stage = 0;
        while (t < collapseTime && finished == false)
        {
            t = t + 0.02f;
            countdownText.text = "" + (int)(collapseTime - t + 1);

            
            int newStage = (int)(t / collapseTime * (stages.Length - 1));
            if (newStage != stage && newStage < stages.Length - 1)
            {
                stage = newStage;
                for (int i = 0; i < parts.Length; i++)
                {
                    parts[i].sprite = stages[stage];
                }
                Level5Manager.Instance.PlaySound(crackSound);
            }
            yield return new WaitForSeconds(0.02f);
        }

        
        if (finished == false)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].sprite = stages[stages.Length - 1];
            }
            floorCollider.enabled = false;
            countdownText.text = "0";
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerOnFloor = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerOnFloor = false;
            if (started == false || finished == true)
            {
                player.canJump = true; 
            }
        }
    }
}
