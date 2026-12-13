using System.Collections.Generic;
using UnityEngine;

// 音效管理：背景音樂與各種音效
// 音效檔都放在 Assets/Resources/Audio，用檔名就能播放
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public static bool PlayMusic = false;   // 背景音樂先關掉（2026-12-13 使用者要求）；要恢復改成 true
    public float musicVolume = 0.22f;
    public float sfxVolume = 0.9f;

    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    AudioSource music, sfx, loop;

    // 遊戲開始時自動建立，不需要在場景裡設定
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance == null) new GameObject("AudioManager").AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // 「再逛一次」會重新載入場景，音效管理器要留著，不然就沒聲音了
        DontDestroyOnLoad(gameObject);
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
        {
            DuckMusic(false);   // 結算時調小的音樂恢復原本音量
            StopLoop();
        };
        foreach (var clip in Resources.LoadAll<AudioClip>("Audio")) clips[clip.name] = clip;

        music = NewSource(true, musicVolume);
        sfx = NewSource(false, sfxVolume);
        loop = NewSource(true, sfxVolume * 0.6f);

        if (PlayMusic) PlayOn(music, "bgm");
    }

    AudioSource NewSource(bool looping, float volume)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.loop = looping;
        s.volume = volume;
        s.playOnAwake = false;
        return s;
    }

    void PlayOn(AudioSource source, string name)
    {
        if (clips.TryGetValue(name, out var clip))
        {
            source.clip = clip;
            source.Play();
        }
    }

    public AudioClip Get(string name) => clips.TryGetValue(name, out var c) ? c : null;

    // 播放一次音效
    public static void Play(string name, float volume = 1f, float pitch = 1f)
    {
        if (Instance == null) return;
        var clip = Instance.Get(name);
        if (clip == null) return;
        Instance.sfx.pitch = pitch;
        Instance.sfx.PlayOneShot(clip, volume);
    }

    // 隨機音高，讓重複的聲音（腳步、點擊）不會太單調
    public static void PlayVaried(string name, float volume = 1f) => Play(name, volume, Random.Range(0.9f, 1.1f));

    // 持續播放的音效（油炸、炭烤、馬達），同時只會有一個
    public static void StartLoop(string name, float volume = 1f)
    {
        if (Instance == null) return;
        var clip = Instance.Get(name);
        if (clip == null) return;
        Instance.loop.clip = clip;
        Instance.loop.volume = Instance.sfxVolume * 0.6f * volume;
        Instance.loop.Play();
    }

    public static void StopLoop()
    {
        if (Instance != null) Instance.loop.Stop();
    }

    // 結算時音樂變小聲
    public static void DuckMusic(bool duck)
    {
        if (Instance == null) return;
        Instance.music.volume = Instance.musicVolume * (duck ? 0.4f : 1f);
    }
}
