using UnityEngine;

public class Backgroundsound : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundMusic;

    public AudioClip musicClips;

    private void Start()
    {
        if (backgroundMusic == null)
        {
            backgroundMusic = GetComponent<AudioSource>();
        }

        if (backgroundMusic == null)
        {
            Debug.LogError("Backgroundsound requires an AudioSource.", this);
            return;
        }

        if (musicClips == null)
        {
            Debug.LogError("Backgroundsound requires a music clip.", this);
            return;
        }

        backgroundMusic.clip = musicClips;
        backgroundMusic.loop = true;
        backgroundMusic.time = 0f;
        backgroundMusic.Play();
    }
}
