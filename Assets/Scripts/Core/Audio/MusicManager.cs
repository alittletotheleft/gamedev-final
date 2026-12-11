using System.Collections;
using UnityEngine;

// if it aint broke...

public class MusicManager : MonoBehaviour
{
    private AudioSource musicDeckA;
    private AudioSource musicDeckB;
    private bool isFirstDeckActive;
    private MusicData currentMusicData = null;
    private Coroutine musicFadeRoutine = null;

    private void Awake()
    {
        InitializeDecks();
    }

    private void InitializeDecks()
    {
        musicDeckA = CreateMusicDeck("MusicDeckA");
        musicDeckB = CreateMusicDeck("MusicDeckB");
        isFirstDeckActive = true;
    }

    private AudioSource CreateMusicDeck(string deckName)
    {
        GameObject go = new(deckName);
        go.transform.SetParent(transform);
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.priority = 0;
        return source;
    }

    public void OnMusicPlay(MusicEventOption option)
    {
        if (currentMusicData == option.data && (musicDeckA.isPlaying || musicDeckB.isPlaying))
            return;
        if (option.data == null)
            return;

        currentMusicData = option.data;

        AudioSource outgoing = isFirstDeckActive ? musicDeckA : musicDeckB;
        AudioSource incoming = isFirstDeckActive ? musicDeckB : musicDeckA;
        isFirstDeckActive = !isFirstDeckActive;

        if (musicFadeRoutine != null)
            StopCoroutine(musicFadeRoutine);

        musicFadeRoutine = StartCoroutine(CrossfadeMusicRoutine(outgoing, incoming, option));
    }

    public void OnMusicStop(MusicEventOption option)
    {
        currentMusicData = null;
        if (musicFadeRoutine != null)
            StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(FadeOutAllRoutine(option.crossfadeDuration));
    }

    private IEnumerator CrossfadeMusicRoutine(AudioSource outgoing, AudioSource incoming, MusicEventOption option)
    {
        incoming.Stop();
        incoming.outputAudioMixerGroup = option.data.Group;
        incoming.volume = 0f;
        incoming.clip = option.data.Clip;
        incoming.loop = option.data.Loop;
        incoming.Play();

        float startOutgoingVol = outgoing.volume;
        float elapsed = 0f;
        bool nothingPlaying = !outgoing.isPlaying || outgoing.volume <= 0f;
        float duration = nothingPlaying ? 0f : option.crossfadeDuration;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

            outgoing.volume = Mathf.Lerp(startOutgoingVol, 0f, t);
            incoming.volume = Mathf.Lerp(0f, option.data.Volume, t);
            yield return null;
        }

        outgoing.Stop();
        outgoing.clip = null;
        incoming.volume = option.data.Volume;
    }

    private IEnumerator FadeOutAllRoutine(float duration)
    {
        float startVolA = musicDeckA.volume;
        float startVolB = musicDeckB.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

            musicDeckA.volume = Mathf.Lerp(startVolA, 0f, t);
            musicDeckB.volume = Mathf.Lerp(startVolB, 0f, t);
            yield return null;
        }

        musicDeckA.Stop();
        musicDeckA.clip = null;
        musicDeckB.Stop();
        musicDeckB.clip = null;
        musicFadeRoutine = null;
    }
}