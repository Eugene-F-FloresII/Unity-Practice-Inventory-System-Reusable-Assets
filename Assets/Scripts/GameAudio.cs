using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAudio : MonoBehaviour
{


    public static GameAudio Instance;

    [Header("References")]
    [SerializeField] AudioClip[] audioclips;
    [SerializeField] AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

    }

    public void PlayAudio(int audioclip)
    {
        audioSource.clip = audioclips[audioclip];
        audioSource.Play();
    }
}
