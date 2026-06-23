using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioSource bgm;

    public Image buttonImage;
    public Sprite soundOn;
    public Sprite soundOff;

    private bool isMuted;

    private static AudioManager instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        if (bgm == null)
        {
            bgm = GetComponent<AudioSource>();
        }
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("Muted"))
        {
            isMuted = false;
        }
        else
        {
            isMuted = PlayerPrefs.GetInt("Muted") == 1;
        }

        ApplySound();
    }

    void OnEnable()
    {
        if (bgm != null && !bgm.isPlaying)
        {
            bgm.Play();
        }
    }

    public void ToggleSound()
    {
        isMuted = !isMuted;

        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplySound();
    }

    void ApplySound()
    {
        if (bgm == null) return;

        if (isMuted)
        {
            bgm.volume = 0;
            if (buttonImage != null) buttonImage.sprite = soundOff;
        }
        else
        {
            bgm.volume = 1;
            if (buttonImage != null) buttonImage.sprite = soundOn;
        }
    }

    public bool IsMuted()
    {
        return isMuted;
    }
}