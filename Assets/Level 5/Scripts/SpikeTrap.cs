using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SpikeTrap : MonoBehaviour
{
    public SpriteRenderer sr;
    public Sprite hiddenSprite;
    public Sprite sharpSprite;
    public Collider2D spikeCollider; 
    public float startDelay = 0f; 
    public float hiddenTime = 1.8f;
    public float sharpTime = 1.4f;
    public AudioClip spikeSound;

    
    void Start()
    {
        //both traps start hidden
        sr.sprite = hiddenSprite;
        spikeCollider.enabled = false;
    }

    
    public void StartTrap()
    {
        StartCoroutine(SpikesUpAndDown());
    }

    IEnumerator SpikesUpAndDown()
    {
        yield return new WaitForSeconds(startDelay);

        while (Level5Manager.Instance.levelComplete == false)
        {
            
            sr.sprite = hiddenSprite;
            spikeCollider.enabled = false; 
            yield return new WaitForSeconds(hiddenTime);

            
            sr.sprite = sharpSprite;
            spikeCollider.enabled = true;
            Level5Manager.Instance.PlaySound(spikeSound);
            yield return new WaitForSeconds(sharpTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Level5Manager.Instance.FailLevel("The spikes pierced Alex!");
        }
    }
}
