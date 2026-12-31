using System;
using System.Collections.Generic;
using UnityEngine;

// He thong Auto Login & Khoi Phuc Treo May sau Bao Tri (100% Unity Main Thread):
// - Tu luu Map, Khu, danh sach quai Tan Sat & Auto Nhat moi 1.5s khi dang dung trong game
// - Khi mat ket noi / bao tri: tu dong dong hop thoai loi, thu ket noi & dang nhap lai moi 6s
// - Vao lai game: tu chay Xmap ve dung Map cu -> vao lai dung Khu cu (toi da 6 lan, 2.5s/lan) -> bat lai Tan Sat + Quai + Auto Nhat!

namespace Game3
{
    public static class ZeusAutoReconnect
    {
        // 0 = IDLE (in game, saving snapshot)
        // 1 = WAIT_RELOGIN (disconnected / on server or login screen)
        // 2 = WAIT_SETTLE (just entered GameScr, waiting 2s for map/zone sync)
        // 3 = RECOVER_MAP (running Xmap back to savedMapId)
        // 4 = RECOVER_ZONE (changing zone back to savedZoneId, 2.5s/attempt)
        // 5 = RESTORE_FARM (restoring Tan Sat + mob list + Auto Pick)
        private static int _phase = 0;

        private static bool _hasSnapshot = false;
        private static int _savedMapId = -1;
        private static int _savedZoneId = -1;
        private static bool _savedWasTanSat = false;
        private static bool _savedWasAutoPick = false;
        private static bool _savedWasANhat = false;
        private static bool _savedWasAK = false;
        private static readonly List<int> _savedMobTypes = new List<int>();
        private static readonly List<int> _savedMobIds = new List<int>();

        private static long _lastSnapshotMs = 0;
        private static long _nextLoginTryMs = 0;
        private static bool _waitingConnect = false;
        private static long _connectDeadlineMs = 0;
        private static long _connectedSinceMs = 0;
        private static long _phaseStartMs = 0;
        private static long _lastZoneTryMs = 0;
        private static int _zoneAttempts = 0;
        private static long _lastXmapKickMs = 0;
        private static int _loginAttempts = 0;
            _waitingConnect = false;
        private static string _statusBanner = "";

        public static void OnDisconnected()
        {
            if (!VuDang.isAutoLogin) return;
            if (_phase != 1)
            {
                _phase = 1;
                _loginAttempts = 0;
            _waitingConnect = false;
                _nextLoginTryMs = mSystem.currentTimeMillis() + 3500;
                _statusBanner = "Auto Login: Mat ket noi! Dang thu ket noi lai...";
            }
        }

        private static bool IsCsbdMap(int mapId)
        {
            return mapId >= 219 && mapId <= 226;
        }

        public static void CaptureSnapshotNow()
        {
            try
            {
                if (GameCanvas.currentScreen != GameScr.gI() || Char.myCharz() == null) return;
                if (TileMap.mapID < 0) return;

                if (IsCsbdMap(TileMap.mapID))
                {
                    _hasSnapshot = false;
                    _savedMapId = -1;
                    return;
                }
                _savedMapId = TileMap.mapID;
                _savedZoneId = TileMap.zoneID;
                _savedWasTanSat = AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IsTanSat;
                _savedWasAutoPick = AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IsAutoPickItems;
                _savedWasANhat = GameScr.aNhat;
                _savedWasAK = VuDang.isAK;

                _savedMobTypes.Clear();
                if (AssemblyCSharp.Mod.PickMob.Pk9rPickMob.TypeMobsTanSat != null)
                {
                    for (int i = 0; i < AssemblyCSharp.Mod.PickMob.Pk9rPickMob.TypeMobsTanSat.Count; i++)
                        _savedMobTypes.Add(AssemblyCSharp.Mod.PickMob.Pk9rPickMob.TypeMobsTanSat[i]);
                }
                _savedMobIds.Clear();
                if (AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IdMobsTanSat != null)
                {
                    for (int i = 0; i < AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IdMobsTanSat.Count; i++)
                        _savedMobIds.Add(AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IdMobsTanSat[i]);
                }
                _hasSnapshot = true;
            }
            catch { }
        }

        public static void Update()
        {
            if (!VuDang.isAutoLogin)
            {
                if (_phase != 0)
                {
                    _phase = 0;
                    _statusBanner = "";
                }
                return;
            }

            long now = mSystem.currentTimeMillis();
            bool inGame = (GameCanvas.currentScreen == GameScr.gI() && Session_ME.gI().isConnected() && Char.myCharz() != null);

            // If disconnected at ANY phase (even during recovery), jump straight to WAIT_RELOGIN
            if (!inGame)
            {
                if (_phase != 1)
                {
                    _phase = 1;
                    _loginAttempts = 0;
            _waitingConnect = false;
                    _nextLoginTryMs = now + 4000;
                }
                StepWaitRelogin(now);
                return;
            }

            // We are IN GAME!
            if (_phase == 0)
            {
                _statusBanner = "";
                if (now - _lastSnapshotMs >= 1500)
                {
                    _lastSnapshotMs = now;
                    CaptureSnapshotNow();
                }
                return;
            }

            if (_phase == 1)
            {
                // Just re-entered GameScr after maintenance / disconnect!
                if (!_hasSnapshot || IsCsbdMap(_savedMapId))
                {
                    _phase = 0;
                    _statusBanner = "";
                    return;
                }
                _phase = 2; // WAIT_SETTLE
                _phaseStartMs = now;
                // Pause combat while travelling back to saved map/zone
                if (TileMap.mapID != _savedMapId || TileMap.zoneID != _savedZoneId)
                {
                    AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IsTanSat = false;
                    VuDang.isAK = false;
                }
                _statusBanner = "Auto Login: Da vao game! Chuan bi ve Map " + _savedMapId + " - Khu " + _savedZoneId + "...";
                return;
            }

            if (_phase == 2)
            {
                if (now - _phaseStartMs < 2000) return;
                if (_savedMapId >= 0 && TileMap.mapID != _savedMapId)
                {
                    _phase = 3; // RECOVER_MAP
                    _phaseStartMs = now;
                    _lastXmapKickMs = 0;
                    _statusBanner = "Auto Login: Dang chay Xmap ve Map " + _savedMapId + "...";
                }
                else
                {
                    _phase = 4; // RECOVER_ZONE
                    _phaseStartMs = now;
                    _lastZoneTryMs = 0;
                    _zoneAttempts = 0;
                }
                return;
            }

            if (_phase == 3)
            {
                // If dead during recovery, revive back to town first so Xmap can run!
                if (Char.myCharz() != null && (Char.myCharz().statusMe == 14 || Char.myCharz().cHP <= 0))
                {
                    if (now - _lastXmapKickMs >= 3000)
                    {
                        _lastXmapKickMs = now;
                        Service.gI().returnTownFromDead();
                    }
                    _statusBanner = "Auto Login: Dang hoi sinh de quay ve Map " + _savedMapId + "...";
                    return;
                }
                // RECOVER_MAP via XmapController
                if (TileMap.mapID == _savedMapId)
                {
                    if (AssemblyCSharp.Mod.Xmap.Pk9rXmap.IsXmapRunning)
                    {
                        AssemblyCSharp.Mod.Xmap.XmapController.FinishXmap();
                    }
                    _phase = 4;
                    _phaseStartMs = now;
                    _lastZoneTryMs = 0;
                    _zoneAttempts = 0;
                    return;
                }
                // Safety timeout 90s if map is temporarily unreachable
                if (now - _phaseStartMs > 90000)
                {
                    if (AssemblyCSharp.Mod.Xmap.Pk9rXmap.IsXmapRunning)
                    {
                        AssemblyCSharp.Mod.Xmap.XmapController.FinishXmap();
                    }
                    _phase = 5;
                    return;
                }
                if (!AssemblyCSharp.Mod.Xmap.Pk9rXmap.IsXmapRunning && now - _lastXmapKickMs >= 3000)
                {
                    _lastXmapKickMs = now;
                    AssemblyCSharp.Mod.Xmap.XmapController.StartRunToMapId(_savedMapId);
                }
                _statusBanner = "Auto Login: Dang ve Map " + _savedMapId + " (Hien tai: " + TileMap.mapID + ")";
                return;
            }

            if (_phase == 4)
            {
                // RECOVER_ZONE (safe 2.5s interval, max 6 attempts)
                if (_savedZoneId < 0 || TileMap.zoneID == _savedZoneId || _zoneAttempts >= 6)
                {
                    _phase = 5; // RESTORE_FARM
                    return;
                }
                if (now - _lastZoneTryMs >= 2500)
                {
                    _lastZoneTryMs = now;
                    _zoneAttempts++;
                    Service.gI().requestChangeZone(_savedZoneId, -1);
                    _statusBanner = "Auto Login: Dang vao Khu " + _savedZoneId + " (" + _zoneAttempts + "/6)...";
                }
                return;
            }

            if (_phase == 5)
            {
                // RESTORE_FARM: restore mob lists + Tan Sat + Auto Pick!
                try
                {
                    if (_savedMobTypes.Count > 0)
                    {
                        AssemblyCSharp.Mod.PickMob.Pk9rPickMob.TypeMobsTanSat.Clear();
                        for (int i = 0; i < _savedMobTypes.Count; i++)
                            AssemblyCSharp.Mod.PickMob.Pk9rPickMob.TypeMobsTanSat.Add(_savedMobTypes[i]);
                    }
                    if (_savedMobIds.Count > 0)
                    {
                        AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IdMobsTanSat.Clear();
                        for (int i = 0; i < _savedMobIds.Count; i++)
                            AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IdMobsTanSat.Add(_savedMobIds[i]);
                    }
                    AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IsTanSat = _savedWasTanSat;
                    AssemblyCSharp.Mod.PickMob.Pk9rPickMob.IsAutoPickItems = _savedWasAutoPick;
                    GameScr.aNhat = _savedWasANhat;
                    VuDang.isAK = _savedWasAK;

                    string msg = "Auto Login: Đã về Map " + TileMap.mapID + " - Khu " + TileMap.zoneID
                        + (_savedWasTanSat ? " & tiếp tục Tàn Sát!" : "!");
                    GameScr.info1.addInfo(msg, 0);
                }
                catch { }
                _phase = 0;
                _statusBanner = "";
                _lastSnapshotMs = now;
            }
        }

        private static void StepWaitRelogin(long now)
        {
            // Phase B: Waiting for TCP socket handshake (Session_ME.connected == true) BEFORE calling doLogin()
            if (_waitingConnect)
            {
                if (GameCanvas.currentDialog != null)
                {
                    GameCanvas.currentDialog = null;
                }
                if (Session_ME.gI().isConnected() && Session_ME.connected)
                {
                    if (_connectedSinceMs == 0)
                    {
                        _connectedSinceMs = now;
                        _statusBanner = "Auto Login (#" + _loginAttempts + "): Da ket noi! Dang dang nhap...";
                        return;
                    }
                    if (now - _connectedSinceMs < 350)
                    {
                        return;
                    }
                    _waitingConnect = false;
                    _nextLoginTryMs = now + 6000;
                    try
                    {
                        GameCanvas.currentDialog = null;
                        InfoDlg.hide();
                        if (GameCanvas.loginScr == null)
                        {
                            GameCanvas.loginScr = new LoginScr();
                        }
                        string curAcc = Rms.loadRMSString("acc");
                        if (string.IsNullOrEmpty(curAcc))
                        {
                            string fbAcc = !string.IsNullOrEmpty(QLTKSERVER.AutoLogin.acc) ? QLTKSERVER.AutoLogin.acc : GameCanvas.loginScr.tfUser.getText();
                            string fbPass = !string.IsNullOrEmpty(QLTKSERVER.AutoLogin.pass) ? QLTKSERVER.AutoLogin.pass : GameCanvas.loginScr.tfPass.getText();
                            if (!string.IsNullOrEmpty(fbAcc) && !string.IsNullOrEmpty(fbPass))
                            {
                                Rms.saveRMSString("acc", fbAcc);
                                Rms.saveRMSString("pass", fbPass);
                            }
                        }
                        if (GameCanvas.currentScreen != GameCanvas.loginScr)
                        {
                            GameCanvas.loginScr.switchToMe();
                        }
                        GameCanvas.loginScr.doLogin();
                    }
                    catch { }
                    return;
                }

                if (now >= _connectDeadlineMs)
                {
                    _waitingConnect = false;
                    try
                    {
                        Session_ME.gI().close();
                    }
                    catch { }
                    _nextLoginTryMs = now + 5000;
                    _statusBanner = "Auto Login (#" + _loginAttempts + "): Server chua mo, thu lai sau 5s...";
                }
                return;
            }

            // Phase A: Countdown then open TCP connection via GameCanvas.connect()
            if (GameCanvas.currentDialog != null && now >= _nextLoginTryMs - 1500)
            {
                GameCanvas.currentDialog = null;
            }

            long remainMs = _nextLoginTryMs - now;
            if (remainMs > 0)
            {
                int sec = (int)System.Math.Ceiling(remainMs / 1000.0);
                string target = _hasSnapshot ? (" -> Map " + _savedMapId + " Khu " + _savedZoneId) : "";
                _statusBanner = "Auto Login (#" + (_loginAttempts + 1) + "): Thu lai sau " + sec + "s" + target;
                return;
            }

            _loginAttempts++;
            _waitingConnect = true;
            _connectedSinceMs = 0;
            _connectDeadlineMs = now + 4500;
            _statusBanner = "Auto Login (#" + _loginAttempts + "): Dang mo ket noi toi Server...";

            try
            {
                GameCanvas.currentDialog = null;
                InfoDlg.hide();
                if (!Session_ME.gI().isConnected() || !Session_ME.connected)
                {
                    GameCanvas.connect();
                }
            }
            catch
            {
                _waitingConnect = false;
                _nextLoginTryMs = now + 5000;
            }
        }

        public static void Paint(mGraphics g)
        {
            if (!VuDang.isAutoLogin || string.IsNullOrEmpty(_statusBanner)) return;
            int w = 270;
            int h = 18;
            int x = (GameCanvas.w - w) / 2;
            int y = 4;
            g.setColor(0, 0.72f);
            g.fillRect(x, y, w, h);
            g.setColor(0xF5C542);
            g.drawRect(x, y, w, h);
            mFont.tahoma_7b_yellow.drawString(g, _statusBanner, x + w / 2, y + 3, mFont.CENTER);
        }
    }
}
