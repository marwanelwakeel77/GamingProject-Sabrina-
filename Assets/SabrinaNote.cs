using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//a note from Sabrina on the wall. When alex walks next to it, the message is typed on the screen
//(like the NPC dialogue in lab 9, triggered with OnTriggerEnter2D)
public class SabrinaNote : MonoBehaviour
{
    public string message = "A note from Sabrina: Nobody leaves my classroom.";

    private bool wasRead = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        //the message is shown only the first time, so it does not trigger again
        if (other.tag == "Player" && wasRead == false)
        {
            wasRead = true;
            FindObjectOfType<HintText>().ShowHint(message);
        }
    }
}
