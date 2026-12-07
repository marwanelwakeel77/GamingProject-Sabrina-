using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Electric bar turns ON and OFF every few seconds.
// Put it on Lab_Electric_Bar (it has a triggered collider)
public class ElectricHazard : MonoBehaviour
{
    public float onTime = 2f;     // how long the electricity is dangerous
    public float offTime = 2.5f;  // how long it is safe
    public int damage = 3;        // 3 = kills Alex instantly (he returns to checkpoint)

    private float timer = 0f;
    private bool isOn = true;
    private Collider2D col;
    private SpriteRenderer sr;

    void Start()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer = timer + Time.deltaTime;

        if (isOn == true && timer >= onTime)
        {
            isOn = false;
            timer = 0f;
        }
        else if (isOn == false && timer >= offTime)
        {
            isOn = true;
            timer = 0f;
        }

        col.enabled = isOn;   // no collider = no damage
        sr.enabled = isOn;    // no sprite = player sees it's safe
    }

    // Stay (not Enter) so Alex is also hurt if the electricity turns on while he is inside
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
    }
}
