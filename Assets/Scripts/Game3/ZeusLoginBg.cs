using UnityEngine;
using UnityEngine.Video;

namespace Game3
{
    public class ZeusLoginBgRunner : MonoBehaviour
    {
        public VideoPlayer vp;
        public float lastPaintTime;

        private void Update()
        {
            if (vp != null && vp.isPlaying && (Time.realtimeSinceStartup - lastPaintTime) > 1.2f)
            {
                vp.Pause();
            }
        }

        private void OnDestroy()
        {
            ZeusLoginBg.Cleanup();
        }
    }

    public static class ZeusLoginBg
    {
        private static Texture2D _fallbackTex;
        private static bool _triedTex;
        private static VideoPlayer _vp;
        private static RenderTexture _rt;
        private static ZeusLoginBgRunner _runner;
        private static bool _triedVideo;

        public static void Cleanup()
        {
            if (_vp != null)
            {
                try { _vp.Stop(); } catch { }
                _vp = null;
            }
            if (_rt != null)
            {
                try { _rt.Release(); UnityEngine.Object.Destroy(_rt); } catch { }
                _rt = null;
            }
            _runner = null;
        }

        private static void EnsureVideo()
        {
            if (_triedVideo) return;
            _triedVideo = true;
            try
            {
                VideoClip clip = Resources.Load<VideoClip>("zeus_login_bg_vid");
                if (clip == null) return;

                GameObject go = new GameObject("ZeusLoginBgVideo_Game3");
                UnityEngine.Object.DontDestroyOnLoad(go);

                _rt = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
                _rt.Create();

                _vp = go.AddComponent<VideoPlayer>();
                _vp.playOnAwake = false;
                _vp.isLooping = true;
                _vp.audioOutputMode = VideoAudioOutputMode.None;
                _vp.renderMode = VideoRenderMode.RenderTexture;
                _vp.targetTexture = _rt;
                _vp.clip = clip;
                _vp.skipOnDrop = true;
                _vp.Prepare();

                _runner = go.AddComponent<ZeusLoginBgRunner>();
                _runner.vp = _vp;
                _runner.lastPaintTime = Time.realtimeSinceStartup;
            }
            catch
            {
                Cleanup();
            }
        }

        public static bool Paint(mGraphics g)
        {
            if (!_triedTex)
            {
                _triedTex = true;
                _fallbackTex = Resources.Load<Texture2D>("zeus_login_bg");
            }

            EnsureVideo();

            if (_runner != null)
            {
                _runner.lastPaintTime = Time.realtimeSinceStartup;
            }

            if (_vp != null && _rt != null)
            {
                if (_vp.isPrepared && !_vp.isPlaying)
                {
                    _vp.Play();
                }
                if (_vp.isPrepared && _vp.frame > 0)
                {
                    GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _rt, ScaleMode.ScaleAndCrop);
                    return true;
                }
            }

            if (_fallbackTex == null) return false;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _fallbackTex, ScaleMode.ScaleAndCrop);
            return true;
        }
    }
}
