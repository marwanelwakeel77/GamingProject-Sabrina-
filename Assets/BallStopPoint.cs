using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BallStopPoint : MonoBehaviour
{
    public GameObject ball; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && ball != null)
        {
            Destroy(ball); //alex jumped over the broken floor, so the ball stops chasing him
        }
    }
}
