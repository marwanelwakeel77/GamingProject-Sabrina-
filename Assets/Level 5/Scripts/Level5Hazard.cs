using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Level5Hazard : MonoBehaviour
{
    public string message = "Alex fell into the fire!";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Level5Manager.Instance.FailLevel(message);
        }
    }
}
