using UnityEngine;

public static class AudioHelper
{
    public static AudioSource PlayClip2D(AudioClip clip, float volume = 1f, float pitchVariance = 0.05f)
    {
        if (clip == null) return null;

        GameObject soundObject = new GameObject("SFX_" + clip.name);
        Object.DontDestroyOnLoad(soundObject);

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        source.ignoreListenerPause = true;
        source.Play();

        Object.Destroy(soundObject, clip.length / source.pitch + 0.1f);
        return source;
    }
}