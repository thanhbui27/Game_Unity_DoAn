using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Script quản lý âm thanh trong game: phát nhạc nền (Music), hiệu ứng (SFX) và lưu mức âm lượng bằng PlayerPrefs
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] musicSound, sfxSound;      // Danh sách nhạc nền và âm thanh hiệu ứng gắn trong Inspector
    public AudioSource musicSource, sfxSource; // Loa phát nhạc nền và loa phát hiệu ứng

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void Start()
    {
        // Tải lại mức âm lượng người chơi đã chỉnh ở màn trước (mặc định là 1.0 nếu chưa chỉnh bao giờ)
        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        MusicVolume(savedMusicVol);
        SFXVolume(savedSfxVol);

        // Phát nhạc nền tương ứng với màn hình hiện tại
        Scene m_Scene = SceneManager.GetActiveScene();
        if (m_Scene.name.Equals("Start Scenes"))
        {
            PlayMusic("start");
        }
        else
        {
            PlayMusic("map");
        }
    }

    // Tìm và phát nhạc nền theo tên
    public void PlayMusic(string name)
    {
        if (musicSound == null || musicSource == null)
        {
            return;
        }

        Sound s = Array.Find(musicSound, m => m != null && m.name == name);
        if (s != null && s.clip != null)
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
        else
        {
            Debug.Log("sound not found: " + name);
        }
    }

    // Tìm và phát âm thanh hiệu ứng (chém, trúng đòn, lên cấp, nhặt đồ...) theo tên
    public void PlaySFX(string name)
    {
        if (sfxSound == null || sfxSource == null)
        {
            return;
        }

        Sound s = Array.Find(sfxSound, m => m != null && m.name == name);
        if (s != null && s.clip != null)
        {
            sfxSource.PlayOneShot(s.clip);
        }
        else
        {
            Debug.Log("sfx sound not found: " + name);
        }
    }

    // Thay đổi âm lượng nhạc nền và lưu lại để giữ nguyên khi chuyển màn
    public void MusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    // Thay đổi âm lượng hiệu ứng và lưu lại để giữ nguyên khi chuyển màn
    public void SFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = volume;
        }
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }
}

// Lớp gom cặp tên âm thanh và file AudioClip tương ứng để hiển thị trong Inspector
[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
}
