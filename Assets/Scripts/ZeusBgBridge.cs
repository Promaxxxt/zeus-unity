using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

public class ZeusBgBridge : MonoBehaviour
{
    private static ZeusBgBridge instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        Application.runInBackground = true;
        if (instance != null) return;
        GameObject go = new GameObject("ZeusBgBridge");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ZeusBgBridge>();
    }

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
        }
        catch { }
        StartAndroidBgService();
#endif
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            StartAndroidBgService();
        }
    }

    private void StartAndroidBgService()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaClass bgService = new AndroidJavaClass("com.zeus.bg.ZeusBgService"))
            {
                if (activity != null)
                {
                    bgService.CallStatic("startBg", activity);
                }
            }
        }
        catch { }
#endif
    }
}
