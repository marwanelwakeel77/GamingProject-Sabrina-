using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RoomPower : MonoBehaviour
{
    public SpriteRenderer darkness; 
    public float darkAlpha = 0.78f;
    public float litAlpha = 0.08f;
    public SpriteRenderer[] glowingThings; 
    public Color dimColor = new Color(0.45f, 0.4f, 0.45f, 1f);
    public SpriteRenderer flash; 
    public ParticleSystem[] lightEffects; 

    
    void Start()
    {
        darkness.color = new Color(0, 0, 0, darkAlpha);
        flash.color = new Color(1, 1, 1, 0);
        for (int i = 0; i < glowingThings.Length; i++)
        {
            glowingThings[i].color = dimColor;
        }
    }

    public IEnumerator PowerUp()
    {
        
        for (int i = 0; i < 5; i++)
        {
            if (i % 2 == 0)
            {
                darkness.color = new Color(0, 0, 0, 0.3f);
            }
            else
            {
                darkness.color = new Color(0, 0, 0, 0.7f);
            }
            yield return new WaitForSeconds(0.1f);
        }

        
        float t = 0f;
        while (t < 1f)
        {
            t = t + 0.02f / 1.4f;
            darkness.color = new Color(0, 0, 0, Mathf.Lerp(0.3f, litAlpha, t));
            flash.color = new Color(1f, 0.85f, 0.6f, Mathf.Lerp(0.5f, 0f, t));
            for (int i = 0; i < glowingThings.Length; i++)
            {
                glowingThings[i].color = Color.Lerp(dimColor, Color.white, t);
            }
            yield return new WaitForSeconds(0.02f);
        }

        for (int i = 0; i < lightEffects.Length; i++)
        {
            lightEffects[i].Play();
        }

        yield return new WaitForSeconds(0.4f);
        Level5Manager.Instance.OnPowerRestored();
    }
}
