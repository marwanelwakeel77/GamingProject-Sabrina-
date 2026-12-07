using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
   
    public static AudioManager Instance;

    public AudioSource musicSource; // background music
    public AudioSource sfxSource; // sound effects

    // background music 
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
            //a new level was loaded 
            //the Audio Manager we already have stays, but it plays this level's music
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
        if (clip == null) return; //nothing assigned in the Inspector yet

        sfxSource.PlayOneShot(clip); //PlayOneShot so two sounds can play at the same time (steps + trap)
    }

    //Public in case another object needs to call for a specific soundtrack to begin playing
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

    //Function takes a bunch of sound clips as parameters
    public void PlayRandomSFX(params AudioClip[] clips)
    {
        //assign the incoming array of items to our local arraylist variable called 'variousSFX'
        variousSFX = clips;

        //randomly select a sound clip from the arraylist, then play that clip
        int index = Random.Range(0, variousSFX.Length);
        if (variousSFX[index] != null)
            sfxSource.PlayOneShot(variousSFX[index]);
    }
}
