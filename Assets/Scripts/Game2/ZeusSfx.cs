using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
{
    public static class ZeusSfx
    {
        private static AudioSource src;
        private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private static long lastClickMs = 0;
        private static long lastTickMs = 0;
        private static int tickStep = 0;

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

        private static void Play(string name, float volume, float pitch)
        {
            if (TabManagement.tab != TabType.Tab2) return;
            try
            {
                if (UnityEngine.AudioListener.volume <= 0.01f) return;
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
                    src.pitch = pitch;
                    src.PlayOneShot(clip, volume);
                }
            }
            catch (System.Exception) { }
        }

        public static void PlayClick()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastClickMs < 40) return;
            lastClickMs = now;
            Play("ui_click", 0.72f, 1.0f);
        }

        public static void PlayTab()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastClickMs < 35) return;
            lastClickMs = now;
            Play("ui_tab", 0.68f, 1.0f);
        }

        public static void PlayOpen()
        {
            Play("ui_open", 0.75f, 1.0f);
        }

        public static void PlayClose()
        {
            Play("ui_close", 0.68f, 1.0f);
        }

        public static void PlayError()
        {
            Play("ui_error", 0.75f, 1.0f);
        }

        public static void PlayTick()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastTickMs < 28) return;
            lastTickMs = now;
            tickStep = (tickStep + 1) % 3;
            float p = (tickStep == 0) ? 0.98f : (tickStep == 1 ? 1.03f : 1.0f);
            Play("wheel_tick", 0.65f, p);
        }

        public static void PlayWin()
        {
            Play("wheel_win", 0.85f, 1.0f);
        }

        public static void PlayJackpot()
        {
            Play("wheel_jackpot", 0.92f, 1.0f);
        }

        public static void PlayUpgrade()
        {
            Play("upgrade_ok", 0.85f, 1.0f);
        }

        public static void PlayHonHoanLock(int orderIdx)
        {
            float p = 0.92f + orderIdx * 0.03f;
            Play("hh_lock", 0.78f, p);
        }

        public static void PlayHonHoanBurst()
        {
            Play("hh_burst", 0.75f, 1.0f);
        }

        public static void PlayHonHoanSkill(int slot)
        {
            if (slot == 3) Play("hh_hk3", 0.90f, 1.0f);
            else if (slot == 6) Play("hh_hk6", 0.90f, 1.0f);
            else Play("hh_hk9", 0.95f, slot == 10 ? 0.92f : 1.0f);
        }
    }
}
