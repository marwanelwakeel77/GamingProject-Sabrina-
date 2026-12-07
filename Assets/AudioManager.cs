using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class AudioManager : MonoBehaviour
{
   
    public static AudioManager Instance;

    public AudioSource musicSource; 
    public AudioSource sfxSource; 

  
    public AudioClip overworldMusic;

    public AudioClip[] variousSFX; 

    void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
          
            if (overworldMusic != null && Instance.overworldMusic != overworldMusic)
            {
                Instance.overworldMusic = overworldMusic;
                Instance.musicSource.volume = musicSource.volume;
                Instance.PlayMusic(overworldMusic);
            }
            Destroy(gameObject);
        }
    }

    void Start()
    {
        musicSource.clip = overworldMusic;

        musicSource.Play();
    }

  
    public void PlayMusicSFX(AudioClip clip)
    {
        if (clip == null) return; 

        sfxSource.PlayOneShot(clip); 
    }

  
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

   
    public void PlayRandomSFX(params AudioClip[] clips)
    {
      
        variousSFX = clips;

       
        int index = Random.Range(0, variousSFX.Length);
        if (variousSFX[index] != null)
            sfxSource.PlayOneShot(variousSFX[index]);
    }
}