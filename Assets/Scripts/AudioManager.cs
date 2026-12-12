using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Música")]
    [SerializeField] private AudioClip music;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;

    [Header("Efectos")]
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip hurt;
    [SerializeField] private AudioClip powerUp;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        //si ya existe uno, este sobra y la música no se corta
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.spatialBlend = 0f;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;

        if (music != null) musicSource.Play();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // La música se queda en pausa en EndLevel y se reanuda al cargar cualquier otra escena
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "EndLevel") musicSource.UnPause();
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    //funcionan aunque la escena no tenga AudioManager (por ejemplo al probar un nivel suelto)
    public static void PlayJump()    { if (Instance != null) Instance.PlaySfx(Instance.jump); }
    public static void PlayHurt()    { if (Instance != null) Instance.PlaySfx(Instance.hurt); }
    public static void PlayPowerUp() { if (Instance != null) Instance.PlaySfx(Instance.powerUp); }
    public static void PlayWin()     { if (Instance != null) Instance.PlaySfx(Instance.win); }
    public static void PlayLose()    { if (Instance != null) Instance.PlaySfx(Instance.lose); }

    public static void PauseMusic()  { if (Instance != null) Instance.musicSource.Pause(); }
}
