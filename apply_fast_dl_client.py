#!/usr/bin/env python3
import os
import re
import sys

def find_assets_root():
    for cand in [
        os.path.expanduser("~/zeus-unity/ZeusUnity/Assets"),
        os.path.expanduser("~/zeus-unity/Assets"),
        os.path.join(os.getcwd(), "Assets"),
    ]:
        if os.path.isdir(cand):
            return cand
    # Fallback search up to depth 3 from ~
    home = os.path.expanduser("~")
    for root, dirs, _ in os.walk(home):
        if root.count(os.sep) - home.count(os.sep) > 3:
            dirs[:] = []
            continue
        if os.path.basename(root) == "Assets" and os.path.isdir(os.path.join(root, "Scripts", "Game1")):
            return root
    return None

ASSETS = find_assets_root()
if not ASSETS:
    print("[ERR] Khong tim thay thu muc Assets/Scripts/Game1!")
    sys.exit(1)

print(f"[INFO] Assets root: {ASSETS}")

for g in ["Game1", "Game2", "Game3"]:
    gdir = os.path.join(ASSETS, "Scripts", g)
    if not os.path.isdir(gdir):
        print(f"[WARN] Bo qua {g} (khong ton tai)")
        continue

    # ---------------------------------------------------------
    # 1. Patch Rms.cs
    # ---------------------------------------------------------
    rms_path = os.path.join(gdir, "Rms.cs")
    with open(rms_path, "r", encoding="utf-8") as f:
        rms = f.read()

    if "cachedDataPath" not in rms:
        rms = re.sub(
            r'([ \t]*public static string filename;\r?\n)',
            r'\1\t\tpublic static string cachedDataPath;\n',
            rms, count=1
        )
        rms = re.sub(
            r'([ \t]*if \(Thread\.CurrentThread\.Name == Main\.mainThreadName\)\r?\n[ \t]*\{\r?\n[ \t]*__saveRMS\(filename, data\);\r?\n[ \t]*\})',
            lambda m: (
                "\t\t\tif (!string.IsNullOrEmpty(cachedDataPath) || Thread.CurrentThread.Name == Main.mainThreadName)\n"
                "\t\t\t{\n"
                "\t\t\t\t__saveRMS(filename, data);\n"
                "\t\t\t\treturn;\n"
                "\t\t\t}"
            ),
            rms, count=1
        )
        rms = re.sub(
            r'([ \t]*public static void update\(\)\r?\n[ \t]*\{\r?\n)',
            r'\1\t\t\tif (string.IsNullOrEmpty(cachedDataPath)) { cachedDataPath = Application.persistentDataPath; }\n',
            rms, count=1
        )
        rms = re.sub(
            r'([ \t]*public static string GetiPhoneDocumentsPath\(\)\r?\n[ \t]*\{\r?\n)[ \t]*return Application\.persistentDataPath;',
            r'\1\t\t\tif (string.IsNullOrEmpty(cachedDataPath) || Thread.CurrentThread.Name == Main.mainThreadName)\n\t\t\t{\n\t\t\t\tcachedDataPath = Application.persistentDataPath;\n\t\t\t}\n\t\t\treturn cachedDataPath;',
            rms, count=1
        )
        rms = re.sub(
            r'([ \t]*)Main\.setBackupIcloud\(text\);',
            r'\1try { Main.setBackupIcloud(text); } catch { }',
            rms, count=1
        )
        with open(rms_path, "w", encoding="utf-8") as f:
            f.write(rms)
        print(f"[OK] {g}/Rms.cs")
    else:
        print(f"[SKIP] {g}/Rms.cs da patch")

    # ---------------------------------------------------------
    # 2. Patch Controller.cs
    # ---------------------------------------------------------
    ctrl_path = os.path.join(gdir, "Controller.cs")
    with open(ctrl_path, "r", encoding="utf-8") as f:
        ctrl = f.read()

    if "ServerListScreen.pendingResVersion" not in ctrl:
        ctrl_new, n = re.subn(
            r'([ \t]*int num42 = msg\.reader\(\)\.readInt\(\);\r?\n)',
            r'\1                                ServerListScreen.pendingResVersion = num42;\n',
            ctrl, count=1
        )
        if n == 0:
            print(f"[ERR] {g}/Controller.cs: khong tim thay num42")
            sys.exit(1)
        with open(ctrl_path, "w", encoding="utf-8") as f:
            f.write(ctrl_new)
        print(f"[OK] {g}/Controller.cs")
    else:
        print(f"[SKIP] {g}/Controller.cs da patch")

    # ---------------------------------------------------------
    # 3. Patch ServerListScreen.cs
    # ---------------------------------------------------------
    sls_path = os.path.join(gdir, "ServerListScreen.cs")
    with open(sls_path, "r", encoding="utf-8") as f:
        sls = f.read()

    if "StartFastDownload" not in sls:
        sls = re.sub(
            r'([ \t]*public static int nBig;\r?\n)',
            r'\1\t\tpublic static int pendingResVersion = -1;\n\t\tpublic static volatile bool zipDownloadDone = false;\n\t\tprivate static volatile bool zipDownloading = false;\n',
            sls, count=1
        )
        sls = re.sub(
            r'([ \t]*public override void update\(\)\r?\n[ \t]*\{\r?\n)',
            r'\1\t\t\tif (zipDownloadDone)\n\t\t\t{\n\t\t\t\tzipDownloadDone = false;\n\t\t\t\tFinishZipDownload();\n\t\t\t}\n',
            sls, count=1
        )
        sls = re.sub(
            r'([ \t]*)Service\.gI\(\)\.getResource\(1, null\);',
            r'\1StartFastDownload();',
            sls, count=1
        )

        fast_methods = """
\t\tprivate static void FinishZipDownload()
\t\t{
\t\t\tController.isLoadingData = false;
\t\t\tGameCanvas.endDlg();
\t\t\tSplashScr.imgLogo = null;
\t\t\tSmallImage.loadBigRMS();
\t\t\tmSystem.gcc();
\t\t\tbigOk = true;
\t\t\tloadScreen = true;
\t\t\tGameScr.gI().loadGameScr();
\t\t\tif (GameCanvas.currentScreen != GameCanvas.loginScr)
\t\t\t{
\t\t\t\tGameCanvas.serverScreen.switchToMe();
\t\t\t}
\t\t}

\t\tprivate static void StartFastDownload()
\t\t{
#if UNITY_WEBGL
\t\t\tService.gI().getResource(1, null);
\t\t\treturn;
#else
\t\t\tif (zipDownloading) return;
\t\t\tif (pendingResVersion <= 0 || string.IsNullOrEmpty(Rms.cachedDataPath))
\t\t\t{
\t\t\t\tService.gI().getResource(1, null);
\t\t\t\treturn;
\t\t\t}
\t\t\tzipDownloading = true;
\t\t\tstrWait = mResources.downloading_data;
\t\t\tpercent = 1;
\t\t\tfinalStepStart();
#endif
\t\t}

#if !UNITY_WEBGL
\t\tprivate static void finalStepStart()
\t\t{
\t\t\tint targetZoom = mGraphics.zoomLevel;
\t\t\tint targetVer = pendingResVersion;
\t\t\tstring basePath = Rms.cachedDataPath;
\t\t\tSystem.Threading.Thread t = new System.Threading.Thread(() =>
\t\t\t{
\t\t\t\tstring tmpZip = System.IO.Path.Combine(basePath, "_tmp_res.zip");
\t\t\t\ttry
\t\t\t\t{
\t\t\t\t\tstring verUrl = "https://github.com/Promaxxxt/nronats-server/releases/download/res-latest/version.txt?t=" + System.DateTime.UtcNow.Ticks;
\t\t\t\t\tSystem.Net.HttpWebRequest vreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(verUrl);
\t\t\t\t\tvreq.Timeout = 5000;
\t\t\t\t\tvreq.ReadWriteTimeout = 5000;
\t\t\t\t\tvreq.AllowAutoRedirect = true;
\t\t\t\t\tbool matched = false;
\t\t\t\t\tusing (System.Net.HttpWebResponse vresp = (System.Net.HttpWebResponse)vreq.GetResponse())
\t\t\t\t\tusing (System.IO.StreamReader vsr = new System.IO.StreamReader(vresp.GetResponseStream()))
\t\t\t\t\t{
\t\t\t\t\t\tstring vbody = vsr.ReadToEnd();
\t\t\t\t\t\tstring expected = targetZoom + "=" + targetVer;
\t\t\t\t\t\tstring[] lines = vbody.Split(new char[] { '\\r', '\\n' }, System.StringSplitOptions.RemoveEmptyEntries);
\t\t\t\t\t\tfor (int i = 0; i < lines.Length; i++)
\t\t\t\t\t\t{
\t\t\t\t\t\t\tif (lines[i].Trim() == expected) { matched = true; break; }
\t\t\t\t\t\t}
\t\t\t\t\t}
\t\t\t\t\tif (!matched || stopDownload)
\t\t\t\t\t{
\t\t\t\t\t\tzipDownloading = false;
\t\t\t\t\t\tif (!stopDownload) Service.gI().getResource(1, null);
\t\t\t\t\t\treturn;
\t\t\t\t\t}

\t\t\t\t\tstring zipUrl = "https://github.com/Promaxxxt/nronats-server/releases/download/res-latest/data_x" + targetZoom + ".zip?t=" + targetVer;
\t\t\t\t\tSystem.Net.HttpWebRequest zreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(zipUrl);
\t\t\t\t\tzreq.Timeout = 15000;
\t\t\t\t\tzreq.ReadWriteTimeout = 15000;
\t\t\t\t\tzreq.AllowAutoRedirect = true;
\t\t\t\t\tusing (System.Net.HttpWebResponse zresp = (System.Net.HttpWebResponse)zreq.GetResponse())
\t\t\t\t\tusing (System.IO.Stream zs = zresp.GetResponseStream())
\t\t\t\t\tusing (System.IO.FileStream fs = new System.IO.FileStream(tmpZip, System.IO.FileMode.Create, System.IO.FileAccess.Write))
\t\t\t\t\t{
\t\t\t\t\t\tlong totalLen = zresp.ContentLength;
\t\t\t\t\t\tlong downloaded = 0;
\t\t\t\t\t\tbyte[] buf = new byte[65536];
\t\t\t\t\t\tint read;
\t\t\t\t\t\twhile ((read = zs.Read(buf, 0, buf.Length)) > 0)
\t\t\t\t\t\t{
\t\t\t\t\t\t\tif (stopDownload) break;
\t\t\t\t\t\t\tfs.Write(buf, 0, read);
\t\t\t\t\t\t\tdownloaded += read;
\t\t\t\t\t\t\tif (totalLen > 0)
\t\t\t\t\t\t\t{
\t\t\t\t\t\t\t\tpercent = (int)System.Math.Min(75, (downloaded * 75L) / totalLen);
\t\t\t\t\t\t\t}
\t\t\t\t\t\t}
\t\t\t\t\t}
\t\t\t\t\tif (stopDownload)
\t\t\t\t\t{
\t\t\t\t\t\ttry { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
\t\t\t\t\t\tzipDownloading = false;
\t\t\t\t\t\treturn;
\t\t\t\t\t}

\t\t\t\t\tusing (System.IO.FileStream zfs = new System.IO.FileStream(tmpZip, System.IO.FileMode.Open, System.IO.FileAccess.Read))
\t\t\t\t\tusing (System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zfs, System.IO.Compression.ZipArchiveMode.Read))
\t\t\t\t\t{
\t\t\t\t\t\tint totalEntries = archive.Entries.Count;
\t\t\t\t\t\tint done = 0;
\t\t\t\t\t\tbyte[] ebuf = new byte[65536];
\t\t\t\t\t\tforeach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
\t\t\t\t\t\t{
\t\t\t\t\t\t\tif (stopDownload) break;
\t\t\t\t\t\t\tif (string.IsNullOrEmpty(entry.Name)) { done++; continue; }
\t\t\t\t\t\t\tstring dest = System.IO.Path.Combine(basePath, entry.Name);
\t\t\t\t\t\t\tusing (System.IO.Stream es = entry.Open())
\t\t\t\t\t\t\tusing (System.IO.FileStream outFs = new System.IO.FileStream(dest, System.IO.FileMode.Create, System.IO.FileAccess.Write))
\t\t\t\t\t\t\t{
\t\t\t\t\t\t\t\tint r;
\t\t\t\t\t\t\t\twhile ((r = es.Read(ebuf, 0, ebuf.Length)) > 0)
\t\t\t\t\t\t\t\t{
\t\t\t\t\t\t\t\t\toutFs.Write(ebuf, 0, r);
\t\t\t\t\t\t\t\t}
\t\t\t\t\t\t\t}
\t\t\t\t\t\t\tdone++;
\t\t\t\t\t\t\tif (totalEntries > 0)
\t\t\t\t\t\t\t{
\t\t\t\t\t\t\t\tpercent = 75 + (int)((done * 24L) / totalEntries);
\t\t\t\t\t\t\t}
\t\t\t\t\t\t}
\t\t\t\t\t}
\t\t\t\t\ttry { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
\t\t\t\t\tif (stopDownload)
\t\t\t\t\t{
\t\t\t\t\t\tzipDownloading = false;
\t\t\t\t\t\treturn;
\t\t\t\t\t}

\t\t\t\t\tRms.saveRMSString("ResVersion", targetVer.ToString());
\t\t\t\t\tpercent = 100;
\t\t\t\t\tService.gI().getResource(3, null);
\t\t\t\t\tzipDownloading = false;
\t\t\t\t\tzipDownloadDone = true;
\t\t\t\t}
\t\t\t\tcatch (System.Exception)
\t\t\t\t{
\t\t\t\t\ttry { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
\t\t\t\t\tzipDownloading = false;
\t\t\t\t\tif (!stopDownload)
\t\t\t\t\t{
\t\t\t\t\t\tpercent = 0;
\t\t\t\t\t\tdemPercent = 0;
\t\t\t\t\t\tService.gI().getResource(1, null);
\t\t\t\t\t}
\t\t\t\t}
\t\t\t});
\t\t\tt.IsBackground = true;
\t\t\tt.Start();
\t\t}
#endif
"""
        sls = sls.replace("        private static void FetchRemoteServerList()", fast_methods + "\n\t\tprivate static void FetchRemoteServerList()", 1)
        if "finalStepStart()" not in sls:
            sls = sls.replace("\t\tprivate static void FetchRemoteServerList()", fast_methods + "\n\t\tprivate static void FetchRemoteServerList()", 1)

        if "finalStepStart()" not in sls:
            print(f"[ERR] {g}/ServerListScreen.cs: khong chen duoc finalStepStart")
            sys.exit(1)

        with open(sls_path, "w", encoding="utf-8") as f:
            f.write(sls)
        print(f"[OK] {g}/ServerListScreen.cs")
    else:
        print(f"[SKIP] {g}/ServerListScreen.cs da patch")

print("\n[DONE] Da patch xong Rms, Controller, ServerListScreen cho Game1/Game2/Game3!")
