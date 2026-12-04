using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{
    public static class ZeusSfx
    {
        private static AudioSource src;
        private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private static long lastClickMs = 0;
        private static long lastTickMs = 0;

        private static void EnsureSource()
        {
            if (src != null) return;
            try
            {
                GameObject go = GameObject.Find("ZeusSfxHost");
                if (go == null)
                {
                    go = new GameObject("ZeusSfxHost");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                }
                src = go.GetComponent<AudioSource>();
                if (src == null) src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = false;
                src.spatialBlend = 0f;
            }
            catch (System.Exception) { }
        }

        private static void Play(string name, float volume)
        {
            try
            {
                if (SoundMn.gI() != null && !SoundMn.gI().isSound) return;
            }
            catch (System.Exception) { }
            try
            {
                EnsureSource();
                if (src == null) return;
                AudioClip clip;
                if (!clips.TryGetValue(name, out clip))
                {
                    clip = Resources.Load<AudioClip>("ZeusSfx/" + name);
                    clips[name] = clip;
                }
                if (clip != null)
                {
                    src.PlayOneShot(clip, volume);
                }
            }
            catch (System.Exception) { }
        }

        public static void PlayClick()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastClickMs < 45) return;
            lastClickMs = now;
            Play("ui_click", 0.72f);
        }

        public static void PlayOpen()
        {
            Play("ui_open", 0.75f);
        }

        public static void PlayClose()
        {
            Play("ui_close", 0.70f);
        }

        public static void PlayTick()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastTickMs < 35) return;
            lastTickMs = now;
            Play("wheel_tick", 0.65f);
        }

        public static void PlayWin()
        {
            Play("wheel_win", 0.85f);
        }

        public static void PlayUpgrade()
        {
            Play("upgrade_ok", 0.85f);
        }
    }
}
