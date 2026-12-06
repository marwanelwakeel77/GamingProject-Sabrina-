using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerBullet : MonoBehaviour
{
    public float speed = 16;
    public PlayerShooting player; 
    public int damage = 1;
    public GameObject impactEffect; 
    public AudioClip impactSound;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float timer = 0;
    private float lifeTime = 2;

    
    void Start()
    {
       
        player = FindObjectOfType<PlayerShooting>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        
        sr.flipX = player.sr.flipX;
    }

    
    void Update()
    {
        if (sr.flipX)
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
        }

        
        if ((timer += Time.deltaTime) >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    //damage to the enemy
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<GhostController>().EnemyTakeDamage(damage);
            Hit();
        }

        if (other.tag == "Wall")
        {
            Hit();
        }
    }

    void Hit()
    {
        GameObject effect = Instantiate(impactEffect, transform.position, transform.rotation);
        Destroy(effect, 1f);
        Level5Manager.Instance.PlaySound(impactSound);
        Destroy(gameObject);
    }
}
