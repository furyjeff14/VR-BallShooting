using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    AudioSource audioSource;
    [SerializeField] AudioClip reward;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayReward()
    {
        if(audioSource.clip != reward)
        {
            audioSource.clip = reward;
        }
        audioSource.Play();
    }
}
