using UnityEngine;


public class LevelMusic : MonoBehaviour
{
    [Tooltip("This scene's music. Leave empty for silence.")]
    [SerializeField] private AudioClip _track;

    [Range(0f, 1f)]
    [Tooltip("The brief suggests about 30%")]
    [SerializeField] private float _volume = 0.3f;

    private static AudioSource s_player;

    private void Start()
    {
        if (s_player == null)
        {
            GameObject playerObject = new GameObject("MusicPlayer");
            DontDestroyOnLoad(playerObject);

            s_player = playerObject.AddComponent<AudioSource>();
            s_player.loop = true;
            s_player.spatialBlend = 0f;
            s_player.playOnAwake = false;
        }

        s_player.volume = _volume;
        s_player.loop = true;

        if (s_player.clip == _track && s_player.isPlaying)
            return;

        s_player.clip = _track;
        if (_track != null) s_player.Play();
        else s_player.Stop();
    }

    public static void PlayTrack(AudioClip clip, float volume = 0.4f, bool loop = false)
    {
        if (s_player == null || clip == null) return;

        s_player.clip = clip;
        s_player.volume = volume;
        s_player.loop = loop;
        s_player.Play();
    }
}