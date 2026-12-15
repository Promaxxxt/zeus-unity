using System;
using UnityEngine;

// One instance per game tab. All Unity audio calls run on the main thread.
internal sealed class ZeusVoiceAudio
{
    internal const int Rate = 8000;
    private const int MaxBytes = 48000;
    private readonly string hostName;
    private GameObject host;
    private AudioSource replay;
    private readonly AudioSource[] live = new AudioSource[6];
    private readonly double[] ends = new double[6];
    private double nextStart;

    internal ZeusVoiceAudio(string name) { hostName = name; }

    private AudioSource NewSource()
    {
        AudioSource src = host.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.ignoreListenerVolume = true;
        src.ignoreListenerPause = true;
        src.spatialBlend = 0f;
        src.priority = 16;
        src.volume = 1f;
        return src;
    }

    private static void Release(AudioSource src)
    {
        if (src == null) return;
        src.Stop();
        AudioClip old = src.clip;
        src.clip = null;
        if (old != null) UnityEngine.Object.Destroy(old);
    }

    internal void StopLive()
    {
        nextStart = 0;
        for (int i = 0; i < live.Length; i++)
        {
            Release(live[i]);
            ends[i] = 0;
        }
    }

    internal void StopAll()
    {
        Cancel();
        StopLive();
        Release(replay);
    }

    internal void Play(bool streaming, int rate, byte[] data)
    {
        if (rate < 4000 || rate > 48000 || data == null || data.Length == 0 || data.Length > MaxBytes)
            throw new ArgumentException("Invalid voice packet");
        if (host == null)
        {
            host = new GameObject(hostName);
            UnityEngine.Object.DontDestroyOnLoad(host);
        }
        if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null)
            host.AddComponent<AudioListener>();

        int slot = -1;
        AudioSource src;
        if (streaming)
        {
            // Queue using the audio clock. Keep latency bounded after a long network stall.
            double now = AudioSettings.dspTime;
            if (nextStart > now + 1.6) StopLive();
            for (int i = 0; i < live.Length; i++)
                if (ends[i] <= now) { slot = i; break; }
            if (slot < 0) { StopLive(); slot = 0; }
            if (live[slot] == null) live[slot] = NewSource();
            src = live[slot];
        }
        else
        {
            if (replay == null) replay = NewSource();
            src = replay;
        }
        Release(src);
        float[] samples = new float[data.Length];
        for (int i = 0; i < samples.Length; i++) samples[i] = (data[i] - 128) / 128f;
        AudioClip clip = AudioClip.Create("ZeusVoice", samples.Length, 1, rate, false);
        if (clip == null || !clip.SetData(samples, 0))
        {
            if (clip != null) UnityEngine.Object.Destroy(clip);
            throw new InvalidOperationException("AudioClip.SetData");
        }
        src.clip = clip;
        if (streaming)
        {
            double now = AudioSettings.dspTime;
            double start = nextStart < now + 0.015 ? now + 0.12 : nextStart;
            src.PlayScheduled(start);
            nextStart = ends[slot] = start + (double)data.Length / rate;
        }
        else src.Play();
    }

    // Average input intervals at the actual device rate (including 44.1 kHz).
    internal static byte[] Encode(float[] input, int rate)
    {
        if (input == null || rate < 4000 || input.Length == 0) return null;
        int count = (int)Math.Min(MaxBytes, (long)input.Length * Rate / rate);
        if (count < 1) return null;
        float peak = 0;
        for (int i = 0; i < input.Length; i++) peak = Math.Max(peak, Math.Abs(input[i]));
        if (peak < 0.0003f) return null;
        float gain = Math.Min(8f, 0.92f / peak);
        byte[] result = new byte[count];
        for (int i = 0; i < count; i++)
        {
            int a = (int)((long)i * rate / Rate);
            int b = Math.Max(a + 1, (int)((long)(i + 1) * rate / Rate));
            float sum = 0;
            for (int k = a; k < b; k++) sum += input[k];
            float sample = sum * gain / (b - a);
            result[i] = (byte)Math.Max(0, Math.Min(255, (int)Math.Round(128f + sample * 127f)));
        }
        return result;
    }

    internal int CaptureRate { get; private set; }
#if !UNITY_WEBGL
    private AudioClip recording;
    private string device;
    private int cursor;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
    private const string Plugin = "com.zeus.bg.ZeusMicRecorder";
    private bool native;
#endif

    internal string Start(bool loop)
    {
#if UNITY_WEBGL
        return "Bản Web chưa hỗ trợ thu mic.";
#else
        Cancel();
#if UNITY_ANDROID && !UNITY_EDITOR
        string permission = UnityEngine.Android.Permission.Microphone;
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(permission))
        {
            UnityEngine.Android.Permission.RequestUserPermission(permission);
            return "Hãy cấp quyền mic rồi bấm lại. Nếu không thấy hộp thoại, mở Cài đặt ứng dụng.";
        }
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var rec = new AndroidJavaClass(Plugin))
            {
                native = rec.CallStatic<bool>("start", activity);
                if (native)
                {
                    CaptureRate = rec.CallStatic<int>("getActiveRate");
                    return null;
                }
                string reason = rec.CallStatic<string>("getLastError");
                if (reason == "NO_PERM" || reason == "SEC_EXC") return "Android chặn quyền truy cập mic.";
                Debug.LogWarning("[ZeusVoice] AudioRecord: " + reason);
            }
        }
        catch (Exception err)
        {
            Cancel();
            Debug.LogWarning("[ZeusVoice] AudioRecord, switching to Unity: " + err);
        }
#elif UNITY_IOS && !UNITY_EDITOR
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Application.RequestUserAuthorization(UserAuthorization.Microphone);
            return "Hãy cấp quyền mic trên iOS rồi bấm lại.";
        }
#endif
        string[] devices = Microphone.devices;
        if (devices == null || devices.Length == 0) return "Không tìm thấy mic đang hoạt động.";
        device = devices[0];
        int min, max;
        Microphone.GetDeviceCaps(device, out min, out max);
        int frequency = Math.Max(min, max > 0 ? Math.Min(44100, max) : 44100);
        recording = Microphone.Start(device, loop, 7, frequency);
        if (recording == null) return "Không mở được mic. Kiểm tra quyền và ứng dụng đang dùng mic.";
        CaptureRate = recording.frequency;
        cursor = 0;
        return null;
#endif
    }

    internal void Cancel()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (native)
        {
            native = false;
            try { using (var rec = new AndroidJavaClass(Plugin)) rec.CallStatic("cancel"); }
            catch (Exception err) { Debug.LogWarning("[ZeusVoice] cancel: " + err); }
        }
#endif
#if !UNITY_WEBGL
        if (recording != null)
        {
            try { Microphone.End(device); }
            catch (Exception err) { Debug.LogWarning("[ZeusVoice] Microphone.End: " + err); }
            UnityEngine.Object.Destroy(recording);
            recording = null;
        }
#endif
    }

    internal float[] Read(bool finish)
    {
#if UNITY_WEBGL
        return null;
#else
        try
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (native)
            {
                using (var rec = new AndroidJavaClass(Plugin))
                {
                    short[] raw = rec.CallStatic<short[]>(finish ? "stopAndTakePcm16" : "pollLivePcm16");
                    if (finish) native = false;
                    string error = rec.CallStatic<string>("getLastError");
                    if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException("AudioRecord: " + error);
                    if (raw == null || raw.Length == 0) return null;
                    float[] pcm = new float[raw.Length];
                    for (int i = 0; i < raw.Length; i++) pcm[i] = raw[i] / 32768f;
                    return pcm;
                }
            }
#endif
            if (recording == null) return null;
            int pos = Microphone.GetPosition(device);
            if (pos < 0) throw new InvalidOperationException("Microphone.GetPosition");
            int frames = pos >= cursor ? pos - cursor : recording.samples - cursor + pos;
            if (frames == 0 || (!finish && frames < CaptureRate / 6)) return null;
            int channels = recording.channels;
            float[] data = new float[frames * channels];
            // AudioClip.GetData wraps to the beginning of a looping clip.
            if (!recording.GetData(data, cursor)) throw new InvalidOperationException("Microphone.GetData");
            cursor = pos;
            if (channels == 1) return data;
            float[] mono = new float[frames];
            for (int i = 0; i < frames; i++) mono[i] = data[i * channels];
            return mono;
        }
        finally { if (finish) Cancel(); }
#endif
    }
}
