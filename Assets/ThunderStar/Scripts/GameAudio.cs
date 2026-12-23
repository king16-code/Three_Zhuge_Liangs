using System.Collections.Generic;
using UnityEngine;

namespace ThunderStar
{
    /// <summary>Original synthesized music bed plus the CC0 Kenney sound effects.</summary>
    public class GameAudio : MonoBehaviour
    {
        private GameManager manager;
        private AudioSource musicSource;
        private AudioSource sfxSource;
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private AudioClip explosionClip;
        private int laserIndex;
        private bool muted;

        public bool Muted { get { return muted; } }

        public void Init(GameManager game)
        {
            manager = game;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.volume = 0.30f;
            musicSource.priority = 0;
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.volume = 0.62f;
            sfxSource.priority = 10;

            string[] names = { "sfx_laser1", "sfx_laser2", "sfx_lose", "sfx_shieldDown", "sfx_shieldUp", "sfx_twoTone", "sfx_zap" };
            for (int i = 0; i < names.Length; i++)
            {
                AudioClip clip = Resources.Load<AudioClip>("Audio/" + names[i]);
                if (clip != null) clips[names[i]] = clip;
            }
            explosionClip = BuildExplosionClip();
            musicSource.clip = BuildMusicClip();
            if (musicSource.clip != null) musicSource.Play();
        }

        public void SetState(GameState state)
        {
            if (musicSource == null) return;
            if (state == GameState.Paused)
            {
                musicSource.Pause();
                return;
            }
            if (!musicSource.isPlaying) musicSource.UnPause();
            if (state == GameState.Title) musicSource.volume = 0.22f;
            else if (state == GameState.Playing) musicSource.volume = 0.34f;
            else if (state == GameState.Victory) musicSource.volume = 0.28f;
            else musicSource.volume = 0.16f;
        }

        public bool ToggleMute()
        {
            muted = !muted;
            if (musicSource != null) musicSource.mute = muted;
            if (sfxSource != null) sfxSource.mute = muted;
            return muted;
        }

        private void Play(string name, float volume)
        {
            if (sfxSource == null) return;
            AudioClip clip;
            if (clips.TryGetValue(name, out clip) && clip != null) sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayLaser()
        {
            laserIndex++;
            Play(laserIndex % 2 == 0 ? "sfx_laser1" : "sfx_laser2", 0.115f);
        }

        public void PlayEnemyShot() { Play("sfx_laser2", 0.035f); }
        public void PlayHit() { Play("sfx_zap", 0.09f); }
        public void PlayShieldBreak() { Play("sfx_shieldDown", 0.46f); }
        public void PlayShieldUp() { Play("sfx_shieldUp", 0.40f); }
        public void PlayPickup() { Play("sfx_twoTone", 0.32f); }
        public void PlayPlayerDown() { Play("sfx_lose", 0.55f); }
        public void PlayZap() { Play("sfx_zap", 0.35f); }

        public void PlayExplosion(float size)
        {
            if (sfxSource == null || explosionClip == null) return;
            sfxSource.PlayOneShot(explosionClip, Mathf.Lerp(0.20f, 0.52f, Mathf.Clamp01(size / 2.2f)));
        }

        private AudioClip BuildExplosionClip()
        {
            const int sampleRate = 44100;
            int length = Mathf.RoundToInt(sampleRate * 0.48f);
            float[] data = new float[length];
            uint state = 0x6D2B79F5u;
            for (int i = 0; i < length; i++)
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                float noise = ((state & 0xFFFFFF) / (float)0xFFFFFF) * 2f - 1f;
                float t = i / (float)sampleRate;
                float env = Mathf.Exp(-8.5f * t);
                float frequency = 118f - t * 150f;
                float body = Mathf.Sin(2f * Mathf.PI * frequency * t) * Mathf.Exp(-12f * t);
                data[i] = Mathf.Clamp(noise * env * 0.46f + body * 0.42f, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create("Synth Explosion", length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildMusicClip()
        {
            const int sampleRate = 44100;
            const float step = 0.25f;
            const int stepCount = 64;
            int length = Mathf.RoundToInt(sampleRate * step * stepCount);
            float[] data = new float[length];
            float[] roots = { 55.0f, 43.654f, 65.406f, 48.999f };
            int[,] arps =
            {
                { 0, 7, 12, 7, 3, 7, 12, 7 },
                { 0, 7, 12, 7, 4, 7, 12, 7 },
                { 0, 7, 12, 7, 4, 7, 12, 7 },
                { 0, 7, 12, 7, 4, 7, 12, 7 }
            };

            for (int i = 0; i < length; i++)
            {
                float t = i / (float)sampleRate;
                int stepIndex = Mathf.FloorToInt(t / step);
                float stepPos = t - stepIndex * step;
                float p = stepPos / step;
                int chord = (stepIndex / 8) % 4;
                float root = roots[chord];
                float env = Mathf.Sin(p * Mathf.PI);

                float bassPhase = 2f * Mathf.PI * root * t;
                float bass = (Mathf.Sin(bassPhase) + 0.32f * Mathf.Sin(bassPhase * 2f)) * env * 0.19f;

                float semitone = arps[chord, stepIndex % 8];
                float arpFrequency = root * 4f * Mathf.Pow(2f, semitone / 12f);
                float arpPhase = 2f * Mathf.PI * arpFrequency * t;
                float arp = (Mathf.Sin(arpPhase) + 0.24f * Mathf.Sin(arpPhase * 2f)) * env * 0.095f;

                float kick = 0f;
                if ((stepIndex & 1) == 0 && stepPos < 0.17f)
                {
                    kick = Mathf.Sin(2f * Mathf.PI * (78f * stepPos)) * Mathf.Exp(-20f * stepPos) * 0.31f;
                }

                float hat = 0f;
                if ((stepIndex & 1) == 1 && stepPos < 0.055f)
                {
                    float n = Mathf.Sin(i * 12.9898f) * 43758.5453f;
                    n = n - Mathf.Floor(n);
                    hat = (n * 2f - 1f) * Mathf.Exp(-62f * stepPos) * 0.042f;
                }

                float shimmer = Mathf.Sin(2f * Mathf.PI * root * 2f * t) * 0.022f * (0.6f + 0.4f * Mathf.Sin(t * Mathf.PI * 2f));
                data[i] = Mathf.Clamp((bass + arp + kick + hat + shimmer) * 0.98f, -0.94f, 0.94f);
            }
            AudioClip clip = AudioClip.Create("Thunder Star — Synth Run", length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
