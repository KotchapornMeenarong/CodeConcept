using UnityEngine;

public class SoundButton : MonoBehaviour
{
    public SoundIconSync iconSync;

    public void ToggleSound()
    {
        AudioManager audio = FindObjectOfType<AudioManager>();

        if (audio != null)
        {
            audio.ToggleSound();
        }

        if (iconSync != null)
        {
            iconSync.UpdateIcon();
        }
    }
}