using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Settings")]
    [SerializeField] bool playOnStart = true;
    [SerializeField] bool randomInitialTrack = true;

    [SerializeField, Range(0f, 1f)] float volume = 0.45f;

    [Header("Playlist")]
    [SerializeField] AudioClip[] musicTracks;
    AudioSource audioSource;
    int currentTrackIndex = -1;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        ConfigureAudioSource();
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Start()
    {
        if (playOnStart) PlayNextTrack();
    }

    void Update()
    {
        if (audioSource == null || audioSource.isPlaying) return;

        PlayNextTrack();
    }

    void OnValidate()
    {
        if (audioSource != null) audioSource.volume = Mathf.Clamp01(volume);
    }

    void ConfigureAudioSource()
    {
        if (audioSource == null) return;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = Mathf.Clamp01(volume);
    }


    public void PlayNextTrack()
    {
        if (audioSource == null || musicTracks == null || 
            musicTracks.Length == 0 || 
            !TryGetNextValidTrack(out AudioClip clip))
            return;

        audioSource.clip = clip;
        audioSource.Play();
    }

    bool TryGetNextValidTrack(out AudioClip clip)
    {
        int total = musicTracks.Length;
        for (int i = 0; i < total; i++)
        {
            if (currentTrackIndex < 0 && randomInitialTrack && total > 1)
                currentTrackIndex = Random.Range(0, total);
            else
                currentTrackIndex = (currentTrackIndex + 1) % total;

            clip = musicTracks[currentTrackIndex];
            if (clip != null)
                return true;
        }

        clip = null;
        return false;
    }
}
