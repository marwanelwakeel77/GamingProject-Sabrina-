using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GhostController : EnemyController
{
    public Animator anim; 
    public Transform player;
    public Transform aimPoint; 
    public GhostHealthBar healthBar;
    public int health = 10;
    public int maxHealth = 10;
    public float attackTime = 3f; 
    public float minX = -21.5f; 
    public float maxX = -2f;

    public AudioClip appearSound;
    public AudioClip whisperSound;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public AudioClip hurtSound; 
    public ParticleSystem appearEffect;
    public ParticleSystem deathEffect;

    private bool active = false;
    private bool dead = false;
    private bool touchingPlayer = false;
    private float attackTimer = 0f;
    private float whisperTimer = 5f;

    public void Appear()
    {
        gameObject.SetActive(true);
        StartCoroutine(AppearSlowly());
    }

    IEnumerator AppearSlowly()
    {
        Level5Manager.Instance.PlaySound(appearSound);
        appearEffect.Play();

        
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 1.2f;
            sr.color = new Color(1, 1, 1, Mathf.Lerp(0f, 1f, t));
            yield return new WaitForSeconds(0.02f);
        }

        gameObject.tag = "Enemy"; 
        healthBar.ShowBar();
        Level5Manager.Instance.ShowHint("Sabrina's ghost! Press F to shoot it.");
        active = true;
    }

    void FixedUpdate()
    {
        if (active == false || dead == true || Level5Manager.Instance.failing == true)
        {
            return;
        }

       
        float targetX = Mathf.Clamp(player.position.x, minX, maxX); 
        Vector3 target = new Vector3(targetX, aimPoint.position.y, 0);
        transform.position = Vector3.MoveTowards(transform.position, target, maxSpeed * Time.deltaTime);

        
        if (player.position.x < transform.position.x)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }

        anim.SetBool("Moving", touchingPlayer == false);

        //a damage timer, so alex is hurt once every 3 seconds and not every frame
        if (touchingPlayer == true)
        {
            attackTimer = attackTimer - Time.deltaTime;
            if (attackTimer <= 0)
            {
                attackTimer = attackTime;
                StartCoroutine(Attack());
            }
        }

        whisperTimer = whisperTimer - Time.deltaTime;
        if (whisperTimer <= 0)
        {
            Level5Manager.Instance.PlaySound(whisperSound);
            whisperTimer = Random.Range(5f, 9f); 
        }
    }

    IEnumerator Attack()
    {
        anim.SetBool("Attacking", true);
        yield return new WaitForSeconds(0.35f); //the hand reaches out

        if (touchingPlayer == true && dead == false)
        {
            PlayerStats stats = FindObjectOfType<PlayerStats>();
            if (stats.isImmune == false)
            {
                Level5Manager.Instance.PlaySound(hurtSound);
            }
            stats.TakeDamage(damage); 
        }

        yield return new WaitForSeconds(0.45f);
        anim.SetBool("Attacking", false);
    }

   
    public void EnemyTakeDamage(int damage)
    {
        if (active == false || dead == true)
        {
            return;
        }

        health -= damage;
        if (health <= 0)
        {
            health = 0;
        }
        healthBar.SetHealth((float)health / maxHealth);
        Level5Manager.Instance.PlaySound(hitSound);

        
        if (health == 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Hurt());
        }
    }

    IEnumerator Hurt()
    {
        anim.SetBool("Hurt", true);
        sr.color = new Color(1f, 0.55f, 0.55f, 1f); 
        yield return new WaitForSeconds(0.15f);
        anim.SetBool("Hurt", false);
        if (dead == false)
        {
            sr.color = Color.white;
        }
    }

    void Die()
    {
        dead = true;
        active = false;
        gameObject.tag = "Untagged";
        GetComponent<Collider2D>().enabled = false; //no more bullets and no more attacks
        anim.SetBool("Attacking", false);
        anim.SetBool("Hurt", false);
        anim.SetBool("Dead", true);
        Level5Manager.Instance.PlaySound(deathSound);
        deathEffect.Play();
        healthBar.HideBar();
        StartCoroutine(Disappear());
    }

    IEnumerator Disappear()
    {
        yield return new WaitForSeconds(1.4f); //the death animation

        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 0.8f;
            sr.color = new Color(1, 1, 1, Mathf.Lerp(1f, 0f, t));
            yield return new WaitForSeconds(0.02f);
        }

        Level5Manager.Instance.OnGhostDefeated();
        gameObject.SetActive(false);
    }

    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            touchingPlayer = true;
            if (attackTimer <= 0)
            {
                attackTimer = 0.8f; //a short moment before the first attack
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            touchingPlayer = false;
        }
    }
}
