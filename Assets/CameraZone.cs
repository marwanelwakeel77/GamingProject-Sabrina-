using System.Collections;
using System.Collections.Generic;

using UnityEngine;




public class CameraZone : MonoBehaviour
{
    public CameraFollow cameraFollow;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cameraFollow.SetUnderground(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cameraFollow.SetUnderground(false);
        }
    }
}
