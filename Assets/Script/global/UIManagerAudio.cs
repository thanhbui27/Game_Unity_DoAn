using UnityEngine;
using UnityEngine.UI;

// Script gắn vào bảng Setting âm thanh để liên kết 2 thanh trượt (Slider) với AudioManager
public class UIManagerAudio : MonoBehaviour
{
    public Slider musicVolume, sfxVolume; // Thanh trượt chỉnh âm lượng nhạc nền và hiệu ứng

    // Mỗi khi bật bảng Setting lên, cập nhật vị trí thanh trượt theo âm lượng hiện tại của AudioManager
    private void OnEnable()
    {
        if (AudioManager.instance == null)
        {
            return;
        }

        if (musicVolume != null && AudioManager.instance.musicSource != null)
        {
            musicVolume.value = AudioManager.instance.musicSource.volume;
        }

        if (sfxVolume != null && AudioManager.instance.sfxSource != null)
        {
            sfxVolume.value = AudioManager.instance.sfxSource.volume;
        }
    }

    // Được gọi tự động khi người chơi kéo thanh trượt nhạc nền (gắn trong OnValueChanged của Slider)
    public void ActionMusicVolume()
    {
        if (AudioManager.instance != null && musicVolume != null)
        {
            AudioManager.instance.MusicVolume(musicVolume.value);
        }
    }

    // Được gọi tự động khi người chơi kéo thanh trượt hiệu ứng (gắn trong OnValueChanged của Slider)
    public void ActionSFXVolume()
    {
        if (AudioManager.instance != null && sfxVolume != null)
        {
            AudioManager.instance.SFXVolume(sfxVolume.value);
        }
    }
}
