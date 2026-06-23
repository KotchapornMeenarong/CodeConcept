using UnityEngine;
using UnityEngine.UI;

public class SoundIconSync : MonoBehaviour
{
    public Image buttonImage;
    public Sprite soundOn;
    public Sprite soundOff;

    void Start()
    {
        UpdateIcon();
    }

    public void UpdateIcon()
    {
        AudioManager audio = FindObjectOfType<AudioManager>();

        if (audio != null)
        {
            if (audio.IsMuted())
            {
                buttonImage.sprite = soundOff;
            }
            else
            {
                buttonImage.sprite = soundOn;
            }
        }
    }
}