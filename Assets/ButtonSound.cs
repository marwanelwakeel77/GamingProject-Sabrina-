
using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioClip clickSound;

    public void PlaySound()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager Instance is NULL!");
            return;
        }

        if (AudioManager.Instance.sfxSource == null)
        {
            Debug.LogError("SFX AudioSource is NOT assigned!");
            return;
        }

        if (clickSound == null)
        {
            Debug.LogError("Click Sound is NOT assigned!");
            return;
        }

        AudioManager.Instance.PlayMusicSFX(clickSound);
        Debug.Log("Button Click Sound Played!");
    }
}
