
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip bossMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip playerShot;
    [SerializeField] private AudioClip enemyShot;
    [SerializeField] private AudioClip explosion;
    [SerializeField] private AudioClip damage;
    [SerializeField] private AudioClip bomb;
    [SerializeField] private AudioClip powerUp;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip gameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        PlayMusic(gameplayMusic);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayBossMusic()
    {
        if (bossMusic != null)
            PlayMusic(bossMusic);
    }

    public void PlayPlayerShot()
    {
        PlaySFX(playerShot);
    }

    public void PlayEnemyShot()
    {
        PlaySFX(enemyShot);
    }

    public void PlayExplosion()
    {
        PlaySFX(explosion);
    }

    public void PlayDamage()
    {
        PlaySFX(damage);
    }

    public void PlayBomb()
    {
        PlaySFX(bomb);
    }

    public void PlayPowerUp()
    {
        PlaySFX(powerUp);
    }

    public void PlayVictory()
    {
        if (musicSource != null)
            musicSource.Stop();

        PlaySFX(victory);
    }

    public void PlayGameOver()
    {
        if (musicSource != null)
            musicSource.Stop();

        PlaySFX(gameOver);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
