using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game1
{
    public static class ZeusSfx
    {
        private static AudioSource src;
        private static AudioSource skillSrc;
        private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private static long lastClickMs = 0;
        private static long lastTickMs = 0;
        private static int tickStep = 0;

        private static void EnsureSource()
        {
            if (src != null && skillSrc != null) return;
            try
            {
                GameObject go = GameObject.Find("Audio Player 1");
                if (go == null) go = GameObject.Find("ZeusSfxHost");
                if (go == null)
                {
                    go = new GameObject("ZeusSfxHost");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                }
                if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null)
                {
                    go.AddComponent<AudioListener>();
                }
                if (src == null)
                {
                    src = go.AddComponent<AudioSource>();
                    src.playOnAwake = false;
                    src.loop = false;
                    src.spatialBlend = 0f;
                    src.volume = 1f;
                    src.mute = false;
                    src.bypassEffects = true;
                    src.bypassListenerEffects = true;
                    src.bypassReverbZones = true;
                }
                if (skillSrc == null)
                {
                    skillSrc = go.AddComponent<AudioSource>();
                    skillSrc.playOnAwake = false;
                    skillSrc.loop = false;
                    skillSrc.spatialBlend = 0f;
                    skillSrc.volume = 1f;
                    skillSrc.mute = false;
                    skillSrc.bypassEffects = true;
                    skillSrc.bypassListenerEffects = true;
                    skillSrc.bypassReverbZones = true;
                }
            }
            catch (System.Exception) { }
        }

        private static AudioClip LoadClip(string name)
        {
            AudioClip clip;
            if (clips.TryGetValue(name, out clip) && clip != null) return clip;
            clip = Resources.Load<AudioClip>("ZeusSfx/" + name);
            if (clip != null)
            {
                if (clip.loadState != AudioDataLoadState.Loaded)
                {
                    clip.LoadAudioData();
                }
                clips[name] = clip;
            }
            return clip;
        }

        private static void Play(string name, float volume, float pitch)
        {
            if (TabManagement.tab != TabType.Tab1) return;
            if (!GameCanvas.isPlaySound) return;
            try
            {
                EnsureSource();
                UnityEngine.AudioListener.pause = false;
                if (UnityEngine.AudioListener.volume <= 0.01f) UnityEngine.AudioListener.volume = 1f;
                if (src == null) return;
                AudioClip clip = LoadClip(name);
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

        public static void PlayOpen() { Play("ui_open", 0.75f, 1.0f); }
        public static void PlayClose() { Play("ui_close", 0.68f, 1.0f); }
        public static void PlayError() { Play("ui_error", 0.75f, 1.0f); }

        public static void PlayTick()
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastTickMs < 28) return;
            lastTickMs = now;
            tickStep = (tickStep + 1) % 3;
            float p = (tickStep == 0) ? 0.98f : (tickStep == 1 ? 1.03f : 1.0f);
            Play("wheel_tick", 0.65f, p);
        }

        public static void PlayWin() { Play("wheel_win", 0.85f, 1.0f); }
        public static void PlayJackpot() { Play("wheel_jackpot", 0.92f, 1.0f); }
        public static void PlayUpgrade() { Play("upgrade_ok", 0.85f, 1.0f); }

        public static void PlayHonHoanLock(int orderIdx)
        {
            Play("hh_lock", 0.78f, 0.92f + orderIdx * 0.03f);
        }

        public static void PlayHonHoanBurst() { Play("hh_burst", 0.75f, 1.0f); }

        public static void PlayHonHoanSkill(int slot)
        {
            if (slot == 3) Play("hh_hk3", 0.90f, 1.0f);
            else if (slot == 6) Play("hh_hk6", 0.90f, 1.0f);
            else Play("hh_hk9", 0.95f, slot == 10 ? 0.92f : 1.0f);
        }

        private static void PlaySkillClip(string name, float volume, float pitch)
        {
            if (TabManagement.tab != TabType.Tab1) return;
            if (!GameCanvas.isPlaySound) return;
            try
            {
                EnsureSource();
                UnityEngine.AudioListener.pause = false;
                if (UnityEngine.AudioListener.volume <= 0.01f) UnityEngine.AudioListener.volume = 1f;
                AudioSource target = (skillSrc != null) ? skillSrc : src;
                if (target == null) return;
                AudioClip clip = LoadClip(name);
                if (clip != null)
                {
                    target.pitch = pitch;
                    target.PlayOneShot(clip, volume);
                }
            }
            catch (System.Exception) { }
        }

        public static void PlayThanKhiCinema(int tkId, bool isOwner)
        {
            if (tkId < 2103 || tkId > 2107) return;
            float vol = isOwner ? 1.0f : 0.70f;
            PlaySkillClip("tk_cinema_" + tkId, vol, 1.0f);
        }

        public static void PlayVoHonSkill(int vhId, int evoTier, bool isOwner)
        {
            float vol = isOwner ? 1.0f : 0.55f;
            string clipName = null;
            float pitch = 1.0f;
            if (vhId == 1)
            {
                if (evoTier == 4) { clipName = "vh1_s4_dragon"; pitch = 1.0f; }
                else if (evoTier == 3) { clipName = "vh_sfx_6_cuubao_angel"; pitch = 1.0f; }
                else { clipName = "vh_sfx_5_shadow_sword"; pitch = (evoTier == 1) ? 1.12f : 1.04f; }
            }
            else if (vhId == 2)
            {
                if (evoTier == 1) { clipName = "vh_sfx_1_vankiem"; pitch = 1.12f; }
                else if (evoTier == 2) { clipName = "vh_sfx_1_vankiem"; pitch = 1.0f; }
                else if (evoTier == 3) { clipName = "vh_sfx_2_heavy_slam"; pitch = 1.04f; }
                else { clipName = "vh_sfx_5_shadow_sword"; pitch = 1.0f; }
            }
            else if (vhId == 3)
            {
                if (evoTier <= 2) { clipName = "vh_sfx_2_heavy_slam"; pitch = (evoTier == 1) ? 1.0f : 1.08f; }
                else { clipName = "vh_sfx_3_hammer_combo"; pitch = (evoTier == 4) ? 0.96f : 1.0f; }
            }
            else if (vhId == 4)
            {
                if (evoTier == 1) { clipName = "vh_sfx_5_shadow_sword"; pitch = 1.15f; }
                else if (evoTier <= 3) { clipName = "vh_sfx_4_rabbit_claw"; pitch = 1.0f; }
                else { clipName = "vh_sfx_7_beast_roar"; pitch = 0.92f; }
            }
            else if (vhId == 5)
            {
                if (evoTier == 3) { clipName = "vh_sfx_4_rabbit_claw"; pitch = 0.92f; }
                else { clipName = "vh_sfx_7_beast_roar"; pitch = (evoTier == 4) ? 0.95f : 1.02f; }
            }
            if (clipName != null) PlaySkillClip(clipName, vol, pitch);
        }
    }
}
