using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put it on Lab_Steam_Base. It needs a Box Collider 2D (Is Trigger checked)
public class SteamHazard : MonoBehaviour
{
    public ParticleSystem steamParticles;

    public float activeTime = 3f;
    public float inactiveTime = 2f;
    public int damage = 3;   // 3 = kills Alex instantly, lower it if you want

    private Collider2D steamCollider;

    private void Start()
    {
        steamCollider = GetComponent<Collider2D>();
        StartCoroutine(SteamCycle());
    }

    private IEnumerator SteamCycle()
    {
        while (true)
        {
            steamParticles.Play();
            steamCollider.enabled = true;     // steam is dangerous
            yield return new WaitForSeconds(activeTime);

            steamParticles.Stop();
            steamCollider.enabled = false;    // steam is safe
            yield return new WaitForSeconds(inactiveTime);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
    }
}
