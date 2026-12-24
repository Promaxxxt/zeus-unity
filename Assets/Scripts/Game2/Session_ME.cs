namespace Game2
{
	using System;
	using System.Collections.Generic;
	using System.IO;
	using System.Net.Sockets;
	using System.Text;
	using System.Threading;
	using UnityEngine;

	public class Session_ME : ISession
	{
		public class Sender
		{
			public List<Message> sendingMessage;

			public Sender()
			{
				sendingMessage = new List<Message>();
			}

			public void AddMessage(Message message)
			{
				lock (sendingMessage) sendingMessage.Add(message);
			}

			private Message TakeNext()
			{
				lock (sendingMessage)
				{
					if (sendingMessage.Count == 0) return null;
					Message next = sendingMessage[0];
					sendingMessage.RemoveAt(0);
					return next;
				}
			}

			public void run()
			{
				while (connected)
				{
					try
					{
						if (getKeyComplete)
						{
							Message m;
							while (connected && (m = TakeNext()) != null)
								doSendMessage(m);
						}
						try
						{
							Thread.Sleep(5);
						}
						catch (Exception ex)
						{
							Cout.LogError(ex.ToString());
						}
					}
					catch (Exception)
					{
						Res.outz("error send message! ");
					}
				}
			}
		}

		private class MessageCollector
		{
			public void run()
			{
				try
				{
					while (connected)
					{
						Message message = readMessage();
						if (message == null)
						{
							break;
						}
						try
						{
							if (message.command == -27)
							{
								getKey(message);
							}
							else
							{
								onRecieveMsg(message);
							}
						}
						catch (Exception)
						{
							Cout.println("LOI NHAN  MESS THU 1");
						}
						try
						{
							// [ZEUS_FIX_PC] removed sleep per packet
						}
						catch (Exception)
						{
							Cout.println("LOI NHAN  MESS THU 2");
						}
					}
				}
				catch (Exception ex3)
				{
					Debug.Log("error read message!");
					Debug.Log(ex3.Message.ToString());
				}
				if (!connected)
				{
					return;
				}
				if (messageHandler != null)
				{
					if (currentTimeMillis() - timeConnected > 500)
					{
						messageHandler.onDisconnected(isMainSession);
					}
					else
					{
						messageHandler.onConnectionFail(isMainSession);
					}
				}
				if (sc != null)
				{
					cleanNetwork();
				}
			}

			private void getKey(Message message)
			{
				try
				{
					sbyte b = message.reader().readSByte();
					key = new sbyte[b];
					for (int i = 0; i < b; i++)
					{
						key[i] = message.reader().readSByte();
					}
					for (int j = 0; j < key.Length - 1; j++)
					{
						ref sbyte reference = ref key[j + 1];
						reference = (sbyte)(reference ^ key[j]);
					}
					getKeyComplete = true;
					GameMidlet.IP2 = message.reader().readUTF();
					GameMidlet.PORT2 = message.reader().readInt();
					GameMidlet.isConnect2 = ((message.reader().readByte() != 0) ? true : false);
					if (isMainSession && GameMidlet.isConnect2)
					{
						GameCanvas.connect2();
					}
				}
				catch (Exception)
				{
				}
			}

			private Message readMessage2(sbyte cmd)
			{
				int num = readKey(dis.ReadSByte()) + 128;
				int num2 = readKey(dis.ReadSByte()) + 128;
				int num3 = readKey(dis.ReadSByte()) + 128;
				int num4 = (num3 * 256 + num2) * 256 + num;
				sbyte[] array = new sbyte[num4];
				int num5 = 0;
				byte[] src = dis.ReadBytes(num4);
				if (src.Length < num4) throw new System.IO.IOException("Truncated packet");
				Buffer.BlockCopy(src, 0, array, 0, num4);
				recvByteCount += 5 + num4;
				int num6 = recvByteCount + sendByteCount;
				strRecvByteCount = num6 / 1024 + "." + num6 % 1024 / 102 + "Kb";
				if (getKeyComplete)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = readKey(array[i]);
					}
				}
				return new Message(cmd, array);
			}

			private Message readMessage()
			{
				try
				{
					sbyte b = dis.ReadSByte();
					if (getKeyComplete)
					{
						b = readKey(b);
					}
					if (b == -32 || b == -66 || b == 11 || b == -67 || b == -74 || b == -87 || b == 66 || b == -28)
					{
						return readMessage2(b);
					}
					int num;
					if (getKeyComplete)
					{
						sbyte b2 = dis.ReadSByte();
						sbyte b3 = dis.ReadSByte();
						num = ((readKey(b2) & 0xFF) << 8) | (readKey(b3) & 0xFF);
					}
					else
					{
						sbyte b4 = dis.ReadSByte();
						sbyte b5 = dis.ReadSByte();
						num = ((b4 & 0xFF) << 8) | (b5 & 0xFF);
					}
					sbyte[] array = new sbyte[num];
					int num2 = 0;
					int num3 = 0;
					byte[] src = dis.ReadBytes(num);
					if (src.Length < num) throw new System.IO.IOException("Truncated packet");
					Buffer.BlockCopy(src, 0, array, 0, num);
					recvByteCount += 5 + num;
					int num4 = recvByteCount + sendByteCount;
					strRecvByteCount = num4 / 1024 + "." + num4 % 1024 / 102 + "Kb";
					if (getKeyComplete)
					{
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = readKey(array[i]);
						}
					}
					return new Message(b, array);
				}
				catch (Exception ex)
				{
					Debug.Log(ex.StackTrace.ToString());
				}
				return null;
			}
		}

		protected static Session_ME instance = new Session_ME();

		private static NetworkStream dataStream;

		private static BinaryReader dis;

		private static BinaryWriter dos;

		public static IMessageHandler messageHandler;

		public static bool isMainSession = true;

		private static TcpClient sc;

		public static bool connected;

		public static bool connecting;

		private static Sender sender = new Sender();

		public static Thread initThread;

		public static Thread collectorThread;

		public static Thread sendThread;

		public static int sendByteCount;

		public static int recvByteCount;

		private static bool getKeyComplete;

		public static sbyte[] key = null;

		private static sbyte curR;

		private static sbyte curW;

		private static int timeConnected;

		private long lastTimeConn;

		public static string strRecvByteCount = string.Empty;

		public static bool isCancel;

		private string host;

		private int port;

		public static int count;

		public static MyVector recieveMsg = new MyVector();

#if UNITY_WEBGL
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern void ZeusWS_Connect(int id);
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern int ZeusWS_GetState(int id);
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern void ZeusWS_Send(int id, byte[] data, int len);
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern int ZeusWS_PopRecvLen(int id);
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern void ZeusWS_CopyRecv(int id, byte[] buf, int len);
		[System.Runtime.InteropServices.DllImport("__Internal")] private static extern void ZeusWS_Close(int id);
		private static List<byte> wsRx = new List<byte>();
		private static int wsPos = 0;
		private static bool wsCmdDecrypted = false;
		private static sbyte wsPendingCmd = 0;
		private const int WS_ID = 0;

		private static void wsCompact()
		{
			if (wsPos > 0)
			{
				wsRx.RemoveRange(0, wsPos);
				wsPos = 0;
			}
		}

		private static void wsTryParsePackets()
		{
			while (connected)
			{
				int avail = wsRx.Count - wsPos;
				if (avail < 1) break;
				if (!wsCmdDecrypted)
				{
					sbyte rawCmd = (sbyte)wsRx[wsPos++];
					wsPendingCmd = getKeyComplete ? readKey(rawCmd) : rawCmd;
					wsCmdDecrypted = true;
					avail = wsRx.Count - wsPos;
				}
				sbyte cmd = wsPendingCmd;
				bool isExt = (cmd == -32 || cmd == -66 || cmd == 11 || cmd == -67 || cmd == -74 || cmd == -87 || cmd == 66 || cmd == -28);
				int hdrLen = isExt ? 3 : 2;
				if (avail < hdrLen) break;

				int peekIdx = wsPos;
				int payloadLen = 0;
				if (isExt)
				{
					sbyte savedR = curR;
					int n1 = readKey((sbyte)wsRx[peekIdx]) + 128;
					int n2 = readKey((sbyte)wsRx[peekIdx + 1]) + 128;
					int n3 = readKey((sbyte)wsRx[peekIdx + 2]) + 128;
					payloadLen = (n3 * 256 + n2) * 256 + n1;
					if (avail < hdrLen + payloadLen) { curR = savedR; break; }
					wsPos += 3;
				}
				else if (getKeyComplete)
				{
					sbyte savedR = curR;
					sbyte b2 = (sbyte)wsRx[peekIdx];
					sbyte b3 = (sbyte)wsRx[peekIdx + 1];
					payloadLen = ((readKey(b2) & 0xFF) << 8) | (readKey(b3) & 0xFF);
					if (avail < hdrLen + payloadLen) { curR = savedR; break; }
					wsPos += 2;
				}
				else
				{
					sbyte b4 = (sbyte)wsRx[peekIdx];
					sbyte b5 = (sbyte)wsRx[peekIdx + 1];
					payloadLen = ((b4 & 0xFF) << 8) | (b5 & 0xFF);
					if (avail < hdrLen + payloadLen) break;
					wsPos += 2;
				}

				sbyte[] arr = new sbyte[payloadLen];
				for (int i = 0; i < payloadLen; i++)
				{
					sbyte b = (sbyte)wsRx[wsPos++];
					arr[i] = getKeyComplete ? readKey(b) : b;
				}
				wsCmdDecrypted = false;
				recvByteCount += 5 + payloadLen;
				int tot = recvByteCount + sendByteCount;
				strRecvByteCount = tot / 1024 + "." + tot % 1024 / 102 + "Kb";

				Message msg = new Message(cmd, arr);
				if (msg.command == -27)
				{
					try
					{
						sbyte klen = msg.reader().readSByte();
						key = new sbyte[klen];
						for (int i = 0; i < klen; i++) key[i] = msg.reader().readSByte();
						for (int j = 0; j < key.Length - 1; j++) key[j + 1] = (sbyte)(key[j + 1] ^ key[j]);
						getKeyComplete = true;
						GameMidlet.IP2 = msg.reader().readUTF();
						GameMidlet.PORT2 = msg.reader().readInt();
						GameMidlet.isConnect2 = (msg.reader().readByte() != 0);
					}
					catch (Exception) {}
				}
				else
				{
					recieveMsg.addElement(msg);
				}
			}
			if (wsPos > 4096) wsCompact();
		}

		private static void wsSendMessage(Message m)
		{
			try
			{
				using (MemoryStream ms = new MemoryStream())
				using (BinaryWriter bw = new BinaryWriter(ms))
				{
					sbyte[] data = m.getData();
					bw.Write(getKeyComplete ? writeKey(m.command) : m.command);
					if (data != null)
					{
						int num = data.Length;
						if (getKeyComplete)
						{
							bw.Write((sbyte)writeKey((sbyte)(num >> 8)));
							bw.Write((sbyte)writeKey((sbyte)(num & 0xFF)));
							for (int i = 0; i < data.Length; i++) bw.Write(writeKey(data[i]));
						}
						else
						{
							bw.Write((ushort)num);
						}
						sendByteCount += 5 + data.Length;
					}
					else
					{
						if (getKeyComplete)
						{
							bw.Write((sbyte)writeKey(0));
							bw.Write((sbyte)writeKey(0));
						}
						else
						{
							bw.Write((ushort)0);
						}
						sendByteCount += 5;
					}
					byte[] raw = ms.ToArray();
					ZeusWS_Send(WS_ID, raw, raw.Length);
				}
			}
			catch (Exception ex) { Debug.Log(ex.ToString()); }
		}
#endif


		public Session_ME()
		{
			Debug.Log("init Session_ME");
		}

		public void clearSendingMessage()
		{
			lock (sender.sendingMessage) sender.sendingMessage.Clear();
		}

		public static Session_ME gI()
		{
			if (instance == null)
			{
				instance = new Session_ME();
			}
			return instance;
		}

		public bool isConnected()
		{
			return connected;
		}

		public void setHandler(IMessageHandler msgHandler)
		{
			messageHandler = msgHandler;
		}

		public void connect(string host, int port)
		{
			if (!connected && !connecting)
			{
				if (isMainSession)
				{
					ServerListScreen.testConnect = -1;
				}
				this.host = host;
				this.port = port;
				getKeyComplete = false;
				sc = null;
				Debug.Log("connecting...!");
				Debug.Log("host: " + host);
				Debug.Log("port: " + port);
				#if UNITY_WEBGL
				isCancel = false;
				connecting = true;
				connected = false;
				curR = 0;
				curW = 0;
				wsRx.Clear();
				wsPos = 0;
				wsCmdDecrypted = false;
				ZeusWS_Connect(WS_ID);
#else
				initThread = new Thread(NetworkInit);
				initThread.Start();
#endif
			}
		}

		private void NetworkInit()
		{
			isCancel = false;
			connecting = true;
			Thread.CurrentThread.Priority = System.Threading.ThreadPriority.Highest;
			connected = true;
			try
			{
				doConnect(host, port);
				messageHandler.onConnectOK(isMainSession);
			}
			catch (Exception)
			{
				if (messageHandler != null)
				{
					close();
					messageHandler.onConnectionFail(isMainSession);
				}
			}
		}

		public void doConnect(string host, int port)
		{
			sc = new TcpClient();
			sc.NoDelay = true;
			sc.Connect(host, port);
			dataStream = sc.GetStream();
			dis = new BinaryReader(dataStream, new UTF8Encoding());
			dos = new BinaryWriter(dataStream, new UTF8Encoding());
			new Thread(sender.run).Start();
			MessageCollector @object = new MessageCollector();
			Cout.LogError("new -----");
			collectorThread = new Thread(@object.run);
			collectorThread.Start();
			timeConnected = currentTimeMillis();
			connecting = false;
			doSendMessage(new Message(-27));
		}

		public void sendMessage(Message message)
		{
			count++;
			Res.outz("SEND MSG: " + message.command);
			sender.AddMessage(message);
		}

		private static void doSendMessage(Message m)
		{
			sbyte[] data = m.getData();
			try
			{
				if (getKeyComplete)
				{
					sbyte value = writeKey(m.command);
					dos.Write(value);
				}
				else
				{
					dos.Write(m.command);
				}
				if (data != null)
				{
					int num = data.Length;
					if (getKeyComplete)
					{
						int num2 = writeKey((sbyte)(num >> 8));
						dos.Write((sbyte)num2);
						int num3 = writeKey((sbyte)(num & 0xFF));
						dos.Write((sbyte)num3);
					}
					else
					{
						dos.Write((ushort)num);
					}
					if (getKeyComplete)
					{
						// One socket write for a voice payload, keeping the original key order.
						if (m.command == 119)
						{
							byte[] payload = new byte[num];
							for (int i = 0; i < num; i++) payload[i] = unchecked((byte)writeKey(data[i]));
							dos.Write(payload, 0, num);
						}
						else
						{
							for (int i = 0; i < num; i++) dos.Write(writeKey(data[i]));
						}
					}
					sendByteCount += 5 + data.Length;
				}
				else
				{
					if (getKeyComplete)
					{
						int num4 = 0;
						int num5 = writeKey((sbyte)(num4 >> 8));
						dos.Write((sbyte)num5);
						int num6 = writeKey((sbyte)(num4 & 0xFF));
						dos.Write((sbyte)num6);
					}
					else
					{
						dos.Write((ushort)0);
					}
					sendByteCount += 5;
				}
				dos.Flush();
			}
			catch (Exception ex)
			{
				Debug.Log(ex.StackTrace);
			}
		}

		public static sbyte readKey(sbyte b)
		{
			sbyte[] array = key;
			sbyte num = curR;
			curR = (sbyte)(num + 1);
			sbyte result = (sbyte)((array[num] & 0xFF) ^ (b & 0xFF));
			if (curR >= key.Length)
			{
				curR = (sbyte)(curR % (sbyte)key.Length);
			}
			return result;
		}

		public static sbyte writeKey(sbyte b)
		{
			sbyte[] array = key;
			sbyte num = curW;
			curW = (sbyte)(num + 1);
			sbyte result = (sbyte)((array[num] & 0xFF) ^ (b & 0xFF));
			if (curW >= key.Length)
			{
				curW = (sbyte)(curW % (sbyte)key.Length);
			}
			return result;
		}

		public static void onRecieveMsg(Message msg)
		{
			if (Thread.CurrentThread.Name == Main.mainThreadName)
			{
				messageHandler.onMessage(msg);
			}
			else
			{
				recieveMsg.addElement(msg);
			}
		}

		public static void update()
		{
#if UNITY_WEBGL
			if (connecting)
			{
				int st = ZeusWS_GetState(WS_ID);
				if (st == 1)
				{
					connecting = false;
					connected = true;
					timeConnected = currentTimeMillis();
					if (messageHandler != null) messageHandler.onConnectOK(isMainSession);
					wsSendMessage(new Message(-27));
				}
				else if (st == 3)
				{
					connecting = false;
					connected = false;
					if (messageHandler != null) messageHandler.onConnectionFail(isMainSession);
					cleanNetwork();
					return;
				}
			}
			if (connected)
			{
				int st = ZeusWS_GetState(WS_ID);
				if (getKeyComplete && sender.sendingMessage.Count > 0)
				{
					while (sender.sendingMessage.Count > 0)
					{
						Message m = sender.sendingMessage[0];
						sender.sendingMessage.RemoveAt(0);
						wsSendMessage(m);
					}
				}
				int chunkLen;
				while ((chunkLen = ZeusWS_PopRecvLen(WS_ID)) > 0)
				{
					byte[] tmp = new byte[chunkLen];
					ZeusWS_CopyRecv(WS_ID, tmp, chunkLen);
					wsRx.AddRange(tmp);
				}
				if (wsRx.Count > wsPos) wsTryParsePackets();
				if (st == 3)
				{
					if (messageHandler != null)
					{
						if (currentTimeMillis() - timeConnected > 500) messageHandler.onDisconnected(isMainSession);
						else messageHandler.onConnectionFail(isMainSession);
					}
					cleanNetwork();
					return;
				}
			}
#endif
			while (recieveMsg.size() > 0)
			{
				Message message = (Message)recieveMsg.elementAt(0);
				if (Controller.isStopReadMessage)
				{
					break;
				}
				if (message == null)
				{
					recieveMsg.removeElementAt(0);
					break;
				}
				messageHandler.onMessage(message);
				recieveMsg.removeElementAt(0);
			}
		}

		public void close()
		{
			cleanNetwork();
		}

		private static void cleanNetwork()
		{
			key = null;
			curR = 0;
			curW = 0;
			try
			{
				connected = false;
				connecting = false;
#if UNITY_WEBGL
				ZeusWS_Close(WS_ID);
				wsRx.Clear();
				wsPos = 0;
				wsCmdDecrypted = false;
#endif
				if (sc != null)
				{
					sc.Close();
					sc = null;
				}
				if (dataStream != null)
				{
					dataStream.Close();
					dataStream = null;
				}
				if (dos != null)
				{
					dos.Close();
					dos = null;
				}
				if (dis != null)
				{
					dis.Close();
					dis = null;
				}
				sendThread = null;
				collectorThread = null;
				if (isMainSession)
				{
					ServerListScreen.testConnect = 0;
				}
			}
			catch (Exception)
			{
			}
		}

		public static int currentTimeMillis()
		{
			return Environment.TickCount;
		}

		public static byte convertSbyteToByte(sbyte var)
		{
			if (var > 0)
			{
				return (byte)var;
			}
			return (byte)(var + 256);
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
	}
}