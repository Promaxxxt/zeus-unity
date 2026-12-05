namespace Game2
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Video;



    public class videonitro : MonoBehaviour
    {
        public GameObject canvasObject;
        public VideoPlayer videoPlayer;
        public static int maxVideoLength;
        public static int maxVideoLength2;
        public SplashScr splashScript;
        public bool IsVideoPlaying
        {
            get { return videoPlayer.isPlaying; }
        }



        void Start()
        {
#if UNITY_STANDALONE
            if (canvasObject != null) if (canvasObject != null) canvasObject.SetActive(false);
            SplashScr.SetIsVideoPlaying(false);
            return;
#else
            if (videoPlayer == null)
            {
                if (canvasObject != null) if (canvasObject != null) canvasObject.SetActive(false);
                SplashScr.SetIsVideoPlaying(false);
                return;
            }
            videoPlayer.errorReceived += (vp, msg) => StopVideo();
            videoPlayer.loopPointReached += OnEndVideo;
            videoPlayer.Play();
            SplashScr.SetIsVideoPlaying(true);
            Invoke("StopVideo", 6f);
#endif
        }

        void OnEndVideo(VideoPlayer vp)
        {
            // This method is called when the video ends
            if (canvasObject != null) canvasObject.SetActive(false);
            SplashScr.SetIsVideoPlaying(false);
            // Debug.Log("Video đang phát: " + IsVideoPlaying); 
        }

        public void StopVideo()
        {
            if (videoPlayer != null) videoPlayer.Stop();
            if (canvasObject != null) canvasObject.SetActive(false);
            SplashScr.SetIsVideoPlaying(false);
        }
    }
}