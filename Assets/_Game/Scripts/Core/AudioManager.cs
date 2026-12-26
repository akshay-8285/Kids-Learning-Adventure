using UnityEngine;

namespace MathMonsterAdventure.Core
{
    /// <summary>
    /// Simple audio manager that plays cheerful sound effects and looping meadow music,
    /// and remembers the player's sound on/off choice.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip correctClip;
        [SerializeField] private AudioClip wrongClip;
        [SerializeField] private AudioClip starClip;
        [SerializeField] private AudioClip hintClip;
        [SerializeField] private AudioClip levelCompleteClip;

        [Header("Music")]
        [SerializeField] private AudioClip backgroundMusicClip;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.25f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;

        private bool isMuted;

        public bool IsMuted => isMuted;

        private void Awake()
        {
            isMuted = GameProgress.IsSoundMuted();
            ApplyMuteState();
        }

        private void Start()
        {
            if (musicSource != null && backgroundMusicClip != null)
            {
                musicSource.clip = backgroundMusicClip;
                musicSource.loop = true;
                musicSource.volume = musicVolume;
                if (!isMuted && !musicSource.isPlaying)
                {
                    musicSource.Play();
                }
            }
        }

        public void ToggleSound()
        {
            isMuted = !isMuted;
            GameProgress.SetSoundMuted(isMuted);
            ApplyMuteState();

            if (!isMuted)
            {
                PlayClick();
            }
        }

        private void ApplyMuteState()
        {
            if (sfxSource != null)
            {
                sfxSource.mute = isMuted;
            }

            if (musicSource != null)
            {
                musicSource.mute = isMuted;
                if (!isMuted && musicSource.clip != null && !musicSource.isPlaying)
                {
                    musicSource.Play();
                }
            }
        }

        public void PlayClick() => PlaySfx(clickClip, 0.7f);
        public void PlayCorrect() => PlaySfx(correctClip, 1f);
        public void PlayWrong() => PlaySfx(wrongClip, 0.75f);
        public void PlayStar() => PlaySfx(starClip, 0.9f);
        public void PlayHint() => PlaySfx(hintClip, 0.85f);
        public void PlayLevelComplete() => PlaySfx(levelCompleteClip, 1f);

        private void PlaySfx(AudioClip clip, float volumeScale)
        {
            if (isMuted || sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }
    }
}
