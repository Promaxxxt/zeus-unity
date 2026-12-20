namespace Game2
{
	using System;
	using System.IO;
	using System.Threading;
	using UnityEngine;

	public class Rms
	{
		public static int status;
#if UNITY_WEBGL && !UNITY_EDITOR
		private static bool webDirty = false;
		private static float webLastSync = 0f;
		private static int webSyncSeq = 0;
		[System.Runtime.InteropServices.DllImport("__Internal")]
		private static extern void ZeusSyncFS();
		private static void WebFlushStorage()
		{
			try
			{
				webSyncSeq++;
				PlayerPrefs.SetInt("_zeus_rms_sync", webSyncSeq);
				PlayerPrefs.Save();
				ZeusSyncFS();
			}
			catch { }
		}
#endif


		public static sbyte[] data;

		public static string filename;
		public static string cachedDataPath;

		private const int INTERVAL = 5;

		private const int MAXTIME = 500;

		public static void saveRMS(string filename, sbyte[] data)
		{
			#if UNITY_WEBGL
			__saveRMS(filename, data);
			return;
#endif
			if (!string.IsNullOrEmpty(cachedDataPath) || Thread.CurrentThread.Name == Main.mainThreadName)
			{
				__saveRMS(filename, data);
				return;
			}
			else
			{
				_saveRMS(filename, data);
			}
		}

		public static sbyte[] loadRMS(string filename)
		{
			#if UNITY_WEBGL
			return __loadRMS(filename);
#endif
			if (Thread.CurrentThread.Name == Main.mainThreadName)
			{
				return __loadRMS(filename);
			}
			return _loadRMS(filename);
		}

		public static string loadRMSString(string fileName)
		{
			sbyte[] array = loadRMS(fileName);
			if (array == null)
			{
				return null;
			}
			DataInputStream dataInputStream = new DataInputStream(array);
			try
			{
				string result = dataInputStream.readUTF();
				dataInputStream.close();
				return result;
			}
			catch (Exception ex)
			{
				Cout.println(ex.StackTrace);
			}
			return null;
		}

		public static byte[] convertSbyteToByte(sbyte[] var)
		{
			byte[] array = new byte[var.Length];
			for (int i = 0; i < var.Length; i++)
			{
				if (var[i] > 0)
				{
					array[i] = (byte)var[i];
				}
				else
				{
					array[i] = (byte)(var[i] + 256);
				}
			}
			return array;
		}

		public static void saveRMSString(string filename, string data)
		{
			DataOutputStream dataOutputStream = new DataOutputStream();
			try
			{
				dataOutputStream.writeUTF(data);
				saveRMS(filename, dataOutputStream.toByteArray());
				dataOutputStream.close();
			}
			catch (Exception ex)
			{
				Cout.println(ex.StackTrace);
			}
		}

		private static void _saveRMS(string filename, sbyte[] data)
		{
			if (status != 0)
			{
				Debug.LogError("Cannot save RMS " + filename + " because current is saving " + Rms.filename);
				return;
			}
			Rms.filename = filename;
			Rms.data = data;
			status = 2;
			int i;
			for (i = 0; i < 500; i++)
			{
				Thread.Sleep(5);
				if (status == 0)
				{
					break;
				}
			}
			if (i == 500)
			{
				Debug.LogError("TOO LONG TO SAVE RMS " + filename);
			}
		}

		private static sbyte[] _loadRMS(string filename)
		{
			if (status != 0)
			{
				Debug.LogError("Cannot load RMS " + filename + " because current is loading " + Rms.filename);
				return null;
			}
			Rms.filename = filename;
			data = null;
			status = 3;
			int i;
			for (i = 0; i < 500; i++)
			{
				Thread.Sleep(5);
				if (status == 0)
				{
					break;
				}
			}
			if (i == 500)
			{
				Debug.LogError("TOO LONG TO LOAD RMS " + filename);
			}
			return data;
		}

		public static void update()
		{
			if (string.IsNullOrEmpty(cachedDataPath)) { cachedDataPath = Application.persistentDataPath; }
			if (status == 2)
			{
				status = 1;
				__saveRMS(filename, data);
				status = 0;
			}
			else if (status == 3)
			{
				status = 1;
				data = __loadRMS(filename);
				status = 0;
			}
#if UNITY_WEBGL && !UNITY_EDITOR
			if (webDirty && Time.realtimeSinceStartup - webLastSync >= 1.5f)
			{
				webDirty = false;
				webLastSync = Time.realtimeSinceStartup;
				WebFlushStorage();
			}
#endif

		}

		public static int loadRMSInt(string file)
		{
			sbyte[] array = loadRMS(file);
			return (array != null) ? array[0] : (-1);
		}

		public static void saveRMSInt(string file, int x)
		{
			try
			{
				saveRMS(file, new sbyte[1] { (sbyte)x });
			}
			catch (Exception)
			{
			}
		}

		public static string GetiPhoneDocumentsPath()
		{
			if (string.IsNullOrEmpty(cachedDataPath) || Thread.CurrentThread.Name == Main.mainThreadName)
			{
				cachedDataPath = Application.persistentDataPath;
			}
			return cachedDataPath;
		}

		private static void __saveRMS(string filename, sbyte[] data)
		{
			string text = GetiPhoneDocumentsPath() + "/" + filename;
			FileStream fileStream = new FileStream(text, FileMode.Create);
			fileStream.Write(ArrayCast.cast(data), 0, data.Length);
			fileStream.Flush();
			fileStream.Close();
			try { Main.setBackupIcloud(text);
#if UNITY_WEBGL && !UNITY_EDITOR
			if (filename == "acc" || filename == "pass" || filename == "check" || filename == "svselect" || filename == "NRlink2")
			{
				webDirty = false;
				webLastSync = Time.realtimeSinceStartup;
				WebFlushStorage();
			}
			else
			{
				webDirty = true;
			}
#endif
 } catch { }
		}

		private static sbyte[] __loadRMS(string filename)
		{
			try
			{
				FileStream fileStream = new FileStream(GetiPhoneDocumentsPath() + "/" + filename, FileMode.Open);
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				fileStream.Close();
				sbyte[] array2 = ArrayCast.cast(array);
				return ArrayCast.cast(array);
			}
			catch (Exception)
			{
				return null;
			}
		}

		public static void clearAll()
		{
			try
			{
				Cout.LogError3("clean rms");
				FileInfo[] files = new DirectoryInfo(GetiPhoneDocumentsPath() + "/").GetFiles();
				foreach (FileInfo fileInfo in files)
				{
					fileInfo.Delete();
				}
			}
			catch { }
		}

		public static void DeleteStorage(string path)
		{
			try
			{
				File.Delete(GetiPhoneDocumentsPath() + "/" + path);
			}
			catch (Exception)
			{
			}
		}

		public static string ByteArrayToString(byte[] ba)
		{
			string text = BitConverter.ToString(ba);
			return text.Replace("-", string.Empty);
		}

		public static byte[] StringToByteArray(string hex)
		{
			int length = hex.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
			}
			return array;
		}

		public static void deleteRecord(string name)
		{
			try
			{
				PlayerPrefs.DeleteKey(name);
			}
			catch (Exception ex)
			{
				Cout.println("loi xoa RMS --------------------------" + ex.ToString());
			}
		}

		public static void clearRMS()
		{
			deleteRecord("data");
			deleteRecord("dataVersion");
			deleteRecord("map");
			deleteRecord("mapVersion");
			deleteRecord("skill");
			deleteRecord("killVersion");
			deleteRecord("item");
			deleteRecord("itemVersion");
		}

		public static void saveIP(string strID)
		{
			saveRMSString("NRIPlink", strID);
		}

		public static string loadIP()
		{
			string text = loadRMSString("NRIPlink");
			if (text == null)
			{
				return null;
			}
			return text;
		}
	}
}