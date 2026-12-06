using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioClip clickSound; //the X sound

    //linked to the OnClick() of the button
    public void PlaySound()
    {
        AudioManager.Instance.PlayMusicSFX(clickSound); 
    }
}
