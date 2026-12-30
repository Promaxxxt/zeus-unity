namespace Game1
{
    using System.Net.NetworkInformation;
    using System.Threading;
    using AssemblyCSharp.Mod.Xmap;
    using UnityEngine;

    public class Main : MonoBehaviour
    {
        private static int _zeusLastScreenW = -1;
        private static int _zeusLastScreenH = -1;

        private static void ZeusEnforceFullscreen()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Screen.fullScreen = true;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
#endif
        }

        private static void ZeusSyncViewportIfChanged()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            if (_zeusLastScreenW == Screen.width && _zeusLastScreenH == Screen.height) return;
            _zeusLastScreenW = Screen.width;
            _zeusLastScreenH = Screen.height;
            ZeusEnforceFullscreen();
            ScaleGUI.WIDTH = Screen.width;
            ScaleGUI.HEIGHT = Screen.height;
            if (mGraphics.zoomLevel > 0)
            {
                GameCanvas.w = (Screen.width + mGraphics.zoomLevel - 1) / mGraphics.zoomLevel;
                GameCanvas.h = (Screen.height + mGraphics.zoomLevel - 1) / mGraphics.zoomLevel;
                GameCanvas.hw = GameCanvas.w / 2;
                GameCanvas.hh = GameCanvas.h / 2;
                GameScr.gW = GameCanvas.w;
                GameScr.gH = GameCanvas.h;
                GameScr.gW2 = GameScr.gW / 2;
                GameScr.gH2 = GameScr.gH / 2;
            }
            mGraphics.addYWhenOpenKeyBoard = 0;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                ZeusEnforceFullscreen();
                _zeusLastScreenW = -1;
            }
        }


        public static Main main;

        public static mGraphics g;

        public static GameMidlet midlet;

        public static string res = "res";

        public static string mainThreadName;

        public static bool started;

        public static bool isIpod;

        public static bool isIphone4;

        public static bool isPC;

        public static bool isWindowsPhone;

        public static bool isIPhone;

        public static bool IphoneVersionApp;

        public static string IMEI;

        public static int versionIp;

        public static bool isAndroid;

        public static int numberQuit = 1;

        public static int typeClient = 2;

        public const sbyte PC_VERSION = 4;

        public const sbyte IP_APPSTORE = 5;

        public const sbyte WINDOWSPHONE = 6;

        private int level;

        public const sbyte IP_JB = 3;

        private int updateCount;

        private int paintCount;

        private int count;

        private int fps;

        private int max;

        private int up;

        private int upmax;

        private long timefps;

        private long timeup;

        private bool isRun;

        public static int waitTick;

        public static int f;

        public static bool isResume;

        public static bool isMiniApp = true;

        public static bool isQuitApp;

        private Vector2 lastMousePos = default(Vector2);

        public static int a = 1;

        public static bool isCompactDevice = true;

        private void Awake()
        {
            if (main != null)
            {
                TabManagement.tab = TabType.Tab1;
                Destroy(this.gameObject);
                SoundMn.gI().loadSound(TileMap.mapID);
                return;
            }
            DontDestroyOnLoad(this.gameObject);
        }

        private void Start()
        {
            if (GameObject.Find("ZeusWebBridge") == null) { GameObject wb = new GameObject("ZeusWebBridge"); wb.AddComponent<ZeusWebBridgeBehaviour>(); DontDestroyOnLoad(wb); }
            VuDang.LoadGame();
            Time.timeScale = 1f;
            if (started)
            {
                return;
            }
#if UNITY_WEBGL
            mainThreadName = "Main";
#else
            if (Thread.CurrentThread.Name != "Main")
            {
                Thread.CurrentThread.Name = "Main";
            }
            mainThreadName = Thread.CurrentThread.Name;
#endif
            isPC = true;
            started = true;
            if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.WebGLPlayer)
            {
                isAndroid = true;
            }
            if (isAndroid)
            {
                GameCanvas.isTouch = true;
            }

            if (isPC && !isAndroid)
            {
                level = Rms.loadRMSInt("levelScreenKN");
                if (level == 1)
                {
                    Screen.SetResolution(720, 320, false);
                }
                else
                {
                    Screen.SetResolution(1024, 600, false);
                }
            }
        }

        private void SetInit()
        {
            base.enabled = true;
        }

        private void OnHideUnity(bool isGameShown)
        {
            if (!isGameShown)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        private void OnGUI()
        {
            if (count >= 10)
            {
                if (fps == 0)
                {
                    timefps = mSystem.currentTimeMillis();
                }
                else if (mSystem.currentTimeMillis() - timefps > 1000)
                {
                    max = fps;
                    fps = 0;
                    timefps = mSystem.currentTimeMillis();

                }
                fps++;

                checkInput();
                Session_ME.update();
                Session_ME2.update();
                if (TabManagement.tab == TabType.Tab1 && Event.current.type.Equals(EventType.Repaint))
                {
                    GameMidlet.gameCanvas.paint(g);
                    paintCount++;
                    g.reset();
                }
            }

        }

        public void setsizeChange()
        {
            if (!isRun)
            {
                Screen.orientation = ScreenOrientation.LandscapeLeft;
                Application.runInBackground = true;
                #if UNITY_WEBGL && !UNITY_EDITOR
                Application.targetFrameRate = 30;
#else
                Application.targetFrameRate = (Rms.loadRMSInt("fps") == 1) ? 35 : 60;
#endif
                base.useGUILayout = false;

                isCompactDevice = detectCompactDevice();
                if (main == null)
                {
                    main = this;
                }
                isRun = true;
                ZeusEnforceFullscreen();
                ScaleGUI.initScaleGUI();
                _zeusLastScreenW = Screen.width;
                _zeusLastScreenH = Screen.height;
                if (isPC)
                {
                    IMEI = SystemInfo.deviceUniqueIdentifier;
                }
                else
                {
                    IMEI = GetMacAddress();
                }
                isPC = true;/*
			if (isPC)
			{
				Screen.fullScreen = false;
			}
			if (isWindowsPhone)
			{
				typeClient = 6;
			}
			if (isPC)
			{
				typeClient = 4;
			}
			if (IphoneVersionApp)
			{
				typeClient = 5;
			}*/
                if (iPhoneSettings.generation == iPhoneGeneration.iPodTouch4Gen)
                {
                    isIpod = true;
                }
                if (iPhoneSettings.generation == iPhoneGeneration.iPhone4)
                {
                    isIphone4 = true;
                }
                g = new mGraphics();
                midlet = new GameMidlet();
                TileMap.loadBg();
                Paint.loadbg();
                PopUp.loadBg();
                GameScr.loadBg();
                InfoMe.gI().loadCharId();
                Panel.loadBg();
                Menu.loadBg();
                TabCommand.loadBG();
                Key.mapKeyPC();
                SoundMn.gI().loadSound(TileMap.mapID);
                g.CreateLineMaterial();
            }
        }

        public static void setBackupIcloud(string path)
        {
        }

        public string GetMacAddress()
        {
            string empty = string.Empty;
            NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
            for (int i = 0; i < allNetworkInterfaces.Length; i++)
            {
                PhysicalAddress physicalAddress = allNetworkInterfaces[i].GetPhysicalAddress();
                if (physicalAddress.ToString() != string.Empty)
                {
                    return physicalAddress.ToString();
                }
            }
            return string.Empty;
        }

        public void doClearRMS()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#endif

            if (isPC)
            {
                int num = Rms.loadRMSInt("lastZoomlevel");
                if (num != mGraphics.zoomLevel)
                {
                    Rms.clearAll();
                    Rms.saveRMSInt("lastZoomlevel", mGraphics.zoomLevel);
                    Rms.saveRMSInt("levelScreenKN", level);
                }
            }
        }

        public static void closeKeyBoard()
        {
            if (TouchScreenKeyboard.visible)
            {
                TField.kb.active = false;
                TField.kb = null;
            }
        }

        private void FixedUpdate()
        {
            Rms.update();
            count++;
            if (count >= 10)
            {
                if (up == 0)
                {
                    timeup = mSystem.currentTimeMillis();
                }
                else if (mSystem.currentTimeMillis() - timeup > 1000)
                {
                    upmax = up;
                    up = 0;
                    timeup = mSystem.currentTimeMillis();
                }
                up++;
                setsizeChange();
                updateCount++;
                ipKeyboard.update();
                ZeusVoiceHud.CheckCapture();
                GameMidlet.gameCanvas.update();
                Image.update();
                DataInputStream.update();

                Net.update();
                Pk9rXmap.Update();
                f++;
                if (f > 8)
                {
                    f = 0;
                }
                if (!isPC)
                {
                    int num = 1 / a;
                }
            }
        }

        private void Update()
        {
            ZeusSyncViewportIfChanged();

        }

        private void checkInput()
        {
            if (TabManagement.tab != TabType.Tab1) return;
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePosition = Input.mousePosition;
                GameMidlet.gameCanvas.pointerPressed((int)(mousePosition.x / (float)mGraphics.zoomLevel), (int)(((float)Screen.height - mousePosition.y) / (float)mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
                lastMousePos.x = mousePosition.x / (float)mGraphics.zoomLevel;
                lastMousePos.y = mousePosition.y / (float)mGraphics.zoomLevel + (float)mGraphics.addYWhenOpenKeyBoard;
            }
            if (Input.GetMouseButton(0))
            {
                Vector3 mousePosition2 = Input.mousePosition;
                GameMidlet.gameCanvas.pointerDragged((int)(mousePosition2.x / (float)mGraphics.zoomLevel), (int)(((float)Screen.height - mousePosition2.y) / (float)mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
                lastMousePos.x = mousePosition2.x / (float)mGraphics.zoomLevel;
                lastMousePos.y = mousePosition2.y / (float)mGraphics.zoomLevel + (float)mGraphics.addYWhenOpenKeyBoard;
            }
            if (Input.GetMouseButtonUp(0))
            {
                Vector3 mousePosition3 = Input.mousePosition;
                lastMousePos.x = mousePosition3.x / (float)mGraphics.zoomLevel;
                lastMousePos.y = mousePosition3.y / (float)mGraphics.zoomLevel + (float)mGraphics.addYWhenOpenKeyBoard;
                GameMidlet.gameCanvas.pointerReleased((int)(mousePosition3.x / (float)mGraphics.zoomLevel), (int)(((float)Screen.height - mousePosition3.y) / (float)mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard);
            }
            if (Input.anyKeyDown && Event.current.type == EventType.KeyDown)
            {
                int num = MyKeyMap.map(Event.current.keyCode);
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    switch (Event.current.keyCode)
                    {
                        case KeyCode.Alpha2:
                            num = 64;
                            break;
                        case KeyCode.Minus:
                            num = 95;
                            break;
                    }
                }
                if (num != 0)
                {
                    GameMidlet.gameCanvas.keyPressedz(num);
                }
            }
            if (Event.current.type == EventType.KeyUp)
            {
                int num2 = MyKeyMap.map(Event.current.keyCode);
                if (num2 != 0)
                {
                    GameMidlet.gameCanvas.keyReleasedz(num2);
                }
            }
            if (isPC && !isAndroid && Event.current.type == EventType.Repaint)
            {
                if (!ChatTextField.gI().isShow)
                {
                    if (Input.GetKey(KeyCode.UpArrow)) GameCanvas.keyHold[21] = true;
                    if (Input.GetKey(KeyCode.DownArrow)) GameCanvas.keyHold[22] = true;
                    if (Input.GetKey(KeyCode.LeftArrow)) GameCanvas.keyHold[23] = true;
                    if (Input.GetKey(KeyCode.RightArrow)) GameCanvas.keyHold[24] = true;
                }
            }
            if (isPC)
            {
                GameMidlet.gameCanvas.scrollMouse((int)(Input.GetAxis("Mouse ScrollWheel") * 10f));
                float x = Input.mousePosition.x;
                float y = Input.mousePosition.y;
                int x2 = (int)x / mGraphics.zoomLevel;
                int y2 = (Screen.height - (int)y) / mGraphics.zoomLevel;
                GameMidlet.gameCanvas.pointerMouse(x2, y2);
            }
        }

        private void OnApplicationQuit()
        {
            ZeusVoiceHud.StopAllOnTabSwitch();
            Debug.LogWarning("APP QUIT");
            GameCanvas.bRun = false;
            Session_ME.gI().close();
            Session_ME2.gI().close();
            if (isPC)
            {
                Application.Quit();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            isResume = false;
            if (paused)
            {
                ZeusVoiceHud.StopAllOnTabSwitch();
                // Giu app song khi thu nho cua so noi / PiP
            }
            else
            {
                isResume = true;
            }
            if (TouchScreenKeyboard.visible)
            {
                TField.kb.active = false;
                TField.kb = null;
            }
            if (isQuitApp)
            {
                Application.Quit();
            }
        }

        public static void exit()
        {
            if (isPC)
            {
                main.OnApplicationQuit();
            }
            else
            {
                a = 0;
            }
        }

        public static bool detectCompactDevice()
        {
            if (iPhoneSettings.generation == iPhoneGeneration.iPhone || iPhoneSettings.generation == iPhoneGeneration.iPhone3G || iPhoneSettings.generation == iPhoneGeneration.iPodTouch1Gen || iPhoneSettings.generation == iPhoneGeneration.iPodTouch2Gen)
            {
                return false;
            }
            return true;
        }

        public static bool checkCanSendSMS()
        {
            if (iPhoneSettings.generation == iPhoneGeneration.iPhone3GS || iPhoneSettings.generation == iPhoneGeneration.iPhone4 || iPhoneSettings.generation > iPhoneGeneration.iPodTouch4Gen)
            {
                return true;
            }
            return false;
        }
    }

    public class ZeusWebBridgeBehaviour : MonoBehaviour
    {
        public void OnWebKeyInput(string payload)
        {
            if (string.IsNullOrEmpty(payload) || GameMidlet.gameCanvas == null) return;
            try
            {
                if (ChatTextField.gI().isShow && ChatTextField.gI().tfChat != null)
                {
                    if (payload == "__BKSP__")
                    {
                        ChatTextField.gI().keyPressed(-8);
                    }
                    else if (payload == "__ENTER__")
                    {
                        if (ChatTextField.gI().left != null) ChatTextField.gI().left.performAction();
                    }
                    else
                    {
                        ChatTextField.gI().tfChat.setText(ChatTextField.gI().tfChat.getText() + payload);
                        if (ChatTextField.gI().right != null) ChatTextField.gI().right.caption = mResources.DELETE;
                    }
                    return;
                }
                if (GameCanvas.currentDialog == null && GameCanvas.currentScreen is LoginScr)
                {
                    LoginScr ls = (LoginScr)GameCanvas.currentScreen;
                    TField tf = (ls.tfPass != null && ls.tfPass.isFocus) ? ls.tfPass : ls.tfUser;
                    if (tf != null)
                    {
                        if (payload == "__BKSP__") tf.keyPressed(-8);
                        else if (payload != "__ENTER__") tf.setText(tf.getText() + payload);
                        return;
                    }
                }
                if (payload == "__BKSP__")
                {
                    GameMidlet.gameCanvas.keyPressedz(-8);
                    GameMidlet.gameCanvas.keyReleasedz(-8);
                    return;
                }
                if (payload == "__ENTER__")
                {
                    GameMidlet.gameCanvas.keyPressedz(-5);
                    GameMidlet.gameCanvas.keyReleasedz(-5);
                    return;
                }
                for (int i = 0; i < payload.Length; i++)
                {
                    int code = (int)payload[i];
                    GameMidlet.gameCanvas.keyPressedz(code);
                    GameMidlet.gameCanvas.keyReleasedz(code);
                }
            }
            catch (System.Exception) {}
        }
    }
}