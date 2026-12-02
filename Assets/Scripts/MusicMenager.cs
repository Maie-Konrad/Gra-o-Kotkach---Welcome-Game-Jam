using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using static MusicMenager;

public class MusicMenager : MonoBehaviour
{
    // Posiadanie listy utworów które mo¿na :
    // - Play,stop / - Przechodziæ pomiedzy utworami, aktywowaæ w ka¿dym kodzie.
  [SerializeField] AudioResource[] AudioResources;
   public AudioSource MusicSourse;
    public AudioSource SecondMusicSouse;
    public  enum Music 
    {
    KillerFishTheme,KillerFishSilent
    
    }

    Dictionary<Music, AudioResource> ListofMusic = new Dictionary<Music, AudioResource>();


    public static MusicMenager Instance { get; private set; }

    
    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;


        ListofMusic.Add(Music.KillerFishTheme, AudioResources[0]);
        ListofMusic.Add(Music.KillerFishSilent, AudioResources[1]);
    }
    private void Start()
    {
        MusicSourse.resource = ListofMusic[Music.KillerFishTheme];
       
        MusicSourse.Play();
    }
    public void MusicChange(Music music)
    {
        MusicSourse.resource = ListofMusic[music];


      
            MusicSourse.Play();


    }
    public void MusicPauseToOtherMusic(Music musicToChange)
    {
        if (MusicSourse.isPlaying)
        {
            MusicSourse.Pause();
            
            if(SecondMusicSouse.resource == ListofMusic[musicToChange])
            {
                SecondMusicSouse.UnPause();
            }
            else
            {
                SecondMusicSouse.resource = ListofMusic[musicToChange];
                SecondMusicSouse.Play();
            }
          
        }
        else
        {
            SecondMusicSouse.Pause();
            MusicSourse.UnPause();
        }
      
    }


}

