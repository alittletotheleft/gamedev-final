using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectManager : MonoBehaviour
{
    [SerializeField] private int initialPoolSize = 16;
    private Queue<AudioSource> pool = new();

    private void Awake()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            pool.Enqueue(CreateSource());
        }
    }

    private AudioSource CreateSource()
    {
        GameObject go = new("PooledAudioSource");
        go.transform.SetParent(transform);
        AudioSource newSource = go.AddComponent<AudioSource>();
        newSource.playOnAwake = false;
        go.SetActive(false);
        return newSource;
    }

    public void OnSoundEffectPlay(SoundEffectEventOption option)
    {
        AudioSource newSource;
        SoundEffectData data;
        if (pool.Count == 0)
            newSource = pool.Dequeue();
        else
            newSource = CreateSource();
        newSource.gameObject.SetActive(true);
        data = option.data;
        newSource.transform.position = option.position;

        newSource.clip = data.Clip;
        newSource.outputAudioMixerGroup = data.Group;
        newSource.volume = data.Volume;
        newSource.pitch = data.Pitch;
        newSource.spatialBlend = data.SpatialBlend;
        newSource.minDistance = data.SpatialMinDistance;
        newSource.maxDistance = data.SpatialMaxDistance;
        newSource.loop = data.Loop;
        
        newSource.Play();
        StartCoroutine(OnFinished(newSource, option));
    }

    private IEnumerator OnFinished(AudioSource source, SoundEffectEventOption option)
    {
        yield return null;
        while (source != null && source.isPlaying) { yield return null; }
        // yield return new WaitWhile(() => source != null && source.isPlaying);

        if (source != null)
        {
            source.clip = null;
            source.gameObject.SetActive(false);
            pool.Enqueue(source);
        }
    }
}