namespace Game3
{
	using QLTKSERVER;
	using System;
	using UnityEngine;

	public class ServerListScreen : mScreen, IActionListener
	{
		public static string[] nameServer;

		public static string[] address;

		public static sbyte serverPriority;

		public static bool[] hasConnected;

		public static int[] port;

		public static int selected;

		public static bool isWait;

		public static Command cmdUpdateServer;

		public static sbyte[] language;

		private Command[] cmd;

		private Command cmdCallHotline;

		private int nCmdPlay;

		public static Command cmdDeleteRMS;

		private int lY;

		public static string smartPhoneVN;

		public static string javaVN;

		public static string smartPhoneIn;

		public static string javaIn;

		public static string smartPhoneE;

		public static string javaE;

		public static string linkGetHost;

		public static string linkDefault;

		public const sbyte languageVersion = 2;

		public new int keyTouch = -1;

		private int tam;

		public static bool stopDownload;

		public static string linkweb;

		public static bool waitToLogin;

		public static int tWaitToLogin;

		public static int[] lengthServer;

		public static int ipSelect;

		public static int flagServer;

		public static bool bigOk;

		public static int percent;

		public static string strWait;

		public static int nBig;
		public static int pendingResVersion = -1;
		public static volatile bool zipDownloadDone = false;
		private static volatile bool zipDownloading = false;

		public static int nBg;

		public static int demPercent;

		public static int maxBg;

		public static bool isGetData;

		public static Command cmdDownload;

		private Command cmdStart;

		public string dataSize;

		public static int p;

		public static int testConnect;

		public static bool loadScreen;

		public ServerListScreen()
		{
			int num = 4;
			int num2 = num * 32 + 23 + 33;
			if (num2 >= GameCanvas.w)
			{
				num--;
				num2 = num * 32 + 23 + 33;
			}
			initCommand();
			if (!GameCanvas.isTouch)
			{
				selected = 0;
				processInput();
			}
			GameScr.loadCamera(true, -1, -1);
			GameScr.cmx = 100;
			GameScr.cmy = 200;
			if (cmdCallHotline == null)
			{
				cmdCallHotline = new Command("Gọi hotline", this, 13, null);
				cmdCallHotline.x = GameCanvas.w - 75;
				if (mSystem.clientType == 1 && !GameCanvas.isTouch)
				{
					cmdCallHotline.y = GameCanvas.h - 20;
				}
				else
				{
					int num3 = 2;
					cmdCallHotline.y = num3 + 6;
				}
			}
			cmdUpdateServer = new Command();
			cmdUpdateServer.actionChat = delegate (string str)
			{
				string text = str;
				string text2 = str;
				if (text == null)
				{
					text = linkDefault;
				}
				else
				{
					if (text == null && text2 != null)
					{
						if (text2.Equals(string.Empty) || text2.Length < 20)
						{
							text2 = linkDefault;
						}
						getServerList(text2);
					}
					if (text != null && text2 == null)
					{
						if (text.Equals(string.Empty) || text.Length < 20)
						{
							text = linkDefault;
						}
						getServerList(text);
					}
					if (text != null && text2 != null)
					{
						if (text.Length > text2.Length)
						{
							getServerList(text);
						}
						else
						{
							getServerList(text2);
						}
					}
				}
			};
			setLinkDefault(mSystem.LANGUAGE);
		}

		public static void createDeleteRMS()
		{
			if (cmdDeleteRMS == null)
			{
				if (GameCanvas.serverScreen == null)
				{
					GameCanvas.serverScreen = new ServerListScreen();
				}
				cmdDeleteRMS = new Command(string.Empty, GameCanvas.serverScreen, 14, null);
				cmdDeleteRMS.x = GameCanvas.w - 78;
				cmdDeleteRMS.y = GameCanvas.h - 26;
			}
		}

		public void initCommand()
		{
			nCmdPlay = 0;
			string text = Rms.loadRMSString("acc3");
			if (text == null)
			{
				if (Rms.loadRMS("userAo3" + ipSelect) != null)
				{
					nCmdPlay = 1;
				}
			}
			else if (text.Equals(string.Empty))
			{
				if (Rms.loadRMS("userAo3" + ipSelect) != null)
				{
					nCmdPlay = 1;
				}
			}
			else
			{
				nCmdPlay = 1;
			}
			cmd = new Command[(Main.isAndroid || mGraphics.zoomLevel <= 1) ? (4 + nCmdPlay) : (3 + nCmdPlay)];
			int num = GameCanvas.hh - 15 * cmd.Length + 28;
			for (int i = 0; i < cmd.Length; i++)
			{
				switch (i)
				{
					case 0:
						cmd[0] = new Command(string.Empty, this, 3, null);
						if (text == null)
						{
							cmd[0].caption = mResources.playNew;
							if (Rms.loadRMS("userAo3" + ipSelect) != null)
							{
								cmd[0].caption = mResources.choitiep;
							}
							break;
						}
						if (text.Equals(string.Empty))
						{
							cmd[0].caption = mResources.playNew;
							if (Rms.loadRMS("userAo3" + ipSelect) != null)
							{
								cmd[0].caption = mResources.choitiep;
							}
							break;
						}
						cmd[0].caption = mResources.playAcc + ": " + text;
						if (cmd[0].caption.Length > 23)
						{
							cmd[0].caption = cmd[0].caption.Substring(0, 23);
							cmd[0].caption += "...";
						}
						break;
					case 1:
						if (nCmdPlay == 1)
						{
							cmd[1] = new Command(string.Empty, this, 10100, null);
							cmd[1].caption = mResources.playNew;
						}
						else
						{
							cmd[1] = new Command(mResources.change_account, this, 7, null);
						}
						break;
					case 2:
						if (nCmdPlay == 1)
						{
							cmd[2] = new Command(mResources.change_account, this, 7, null);
						}
						else
						{
							cmd[2] = new Command(string.Empty, this, 17, null);
						}
						break;
					case 3:
						if (nCmdPlay == 1)
						{

							cmd[3] = new Command(string.Empty, this, 17, null);
						}
						else
						{
							cmd[3] = new Command(mResources.option, this, 8, null);
						}
						break;
					case 4:
						cmd[4] = new Command(mResources.option, this, 8, null);
						break;
				}
				cmd[i].y = num;
				cmd[i].setType();
				cmd[i].x = (GameCanvas.w - cmd[i].w) / 2;
				num += 30;
			}
		}

		public static void doUpdateServer()
		{
			if (cmdUpdateServer == null && GameCanvas.serverScreen == null)
			{
				GameCanvas.serverScreen = new ServerListScreen();
			}
			Net.connectHTTP2(linkDefault, cmdUpdateServer);
		}

		public static void getServerList(string str)
		{
			if (!string.IsNullOrEmpty(str) && !str.Contains("127.0.0.1:14445") && IsLocalDevRunning())
			{
				str = "LOCAL DEV:127.0.0.1:14445:0," + str.Trim();
			}
			lengthServer = new int[3];
			string[] array = Res.split(str.Trim(), ",", 0);
			Res.outz("tem leng= " + array.Length);
			mResources.loadLanguague(sbyte.Parse(array[array.Length - 2]));
			nameServer = new string[array.Length - 2];
			address = new string[array.Length - 2];
			port = new int[array.Length - 2];
			language = new sbyte[array.Length - 2];
			hasConnected = new bool[array.Length - 2];
			for (int i = 0; i < array.Length - 2; i++)
			{
				string[] array2 = Res.split(array[i].Trim(), ":", 0);
				nameServer[i] = array2[0];
				address[i] = array2[1];
				port[i] = int.Parse(array2[2].Trim());
				language[i] = sbyte.Parse(array2[3].Trim());
				lengthServer[language[i]]++;
			}
			serverPriority = sbyte.Parse(array[array.Length - 1]);
			saveIP();
			GameCanvas.endDlg();
		}

		public override void paint(mGraphics g)
		{
			int num = 105;
			if (!loadScreen)
			{
				g.setColor(0);
				g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
				if (bigOk)
				{
				}
			}
			else
			{
				if (!ZeusLoginBg.Paint(g)) GameCanvas.paintBGGameScr(g);
			}
			int num2 = 2;
			mFont.tahoma_7_white.drawString(g, "v" + GameMidlet.VERSION + "(" + mGraphics.zoomLevel + ")", GameCanvas.w - 2, num2 + 15, 1, mFont.tahoma_7_grey);
			if (!isGetData || loadScreen)
			{
				if (mSystem.clientType == 1 && !GameCanvas.isTouch)
				{
					mFont.tahoma_7_white.drawString(g, linkweb, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
				}
				else
				{
					mFont.tahoma_7_white.drawString(g, linkweb, GameCanvas.w - 2, num2, 1, mFont.tahoma_7_grey);
				}
			}
			else
			{
				mFont.tahoma_7_white.drawString(g, linkweb, GameCanvas.w - 2, num2, 1, mFont.tahoma_7_grey);
			}
			int num3 = ((GameCanvas.w < 200) ? 160 : 180);
			if (cmdDeleteRMS != null)
			{
				mFont.tahoma_7_white.drawString(g, mResources.xoadulieu, GameCanvas.w - 2, GameCanvas.h - 15, 1, mFont.tahoma_7_grey);
			}
			if (GameCanvas.currentDialog == null)
			{
				if (!loadScreen)
				{
					if (!bigOk)
					{
						if (!ZeusAnimatedLogo.Paint(g, GameCanvas.hw, GameCanvas.hh - 32)) g.drawImage(LoginScr.imgTitle, GameCanvas.hw, GameCanvas.hh - 32, 3);
						if (!isGetData)
						{
							mFont.tahoma_7b_white.drawString(g, mResources.taidulieudechoi, GameCanvas.hw, GameCanvas.hh + 24, 2);
							if (cmdDownload != null)
							{
								cmdDownload.paint(g);
							}
						}
						else
						{
							if (cmdDownload != null)
							{
								cmdDownload.paint(g);
							}
							mFont.tahoma_7b_white.drawString(g, mResources.downloading_data + percent + "%", GameCanvas.w / 2, GameCanvas.hh + 24, 2);
							GameScr.paintOngMauPercent(GameScr.frBarPow20, GameScr.frBarPow21, GameScr.frBarPow22, GameCanvas.w / 2 - 50, GameCanvas.hh + 45, 100, 100f, g);
							GameScr.paintOngMauPercent(GameScr.frBarPow0, GameScr.frBarPow1, GameScr.frBarPow2, GameCanvas.w / 2 - 50, GameCanvas.hh + 45, 100, percent, g);
						}
					}
				}
				else
				{
					int num4 = GameCanvas.hh - 15 * cmd.Length - 15;
					if (num4 < 25)
					{
						num4 = 25;
					}
					if (LoginScr.imgTitle != null)
					{
						if (!ZeusAnimatedLogo.Paint(g, GameCanvas.hw, num4)) g.drawImage(LoginScr.imgTitle, GameCanvas.hw, num4, 3);
					}
					for (int i = 0; i < cmd.Length; i++)
					{
						cmd[i].paint(g);
					}
					g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
					if (testConnect == -1)
					{
						if (GameCanvas.gameTick % 20 > 10)
						{
							g.drawRegion(GameScr.imgRoomStat, 0, 14, 7, 7, 0, (GameCanvas.w - mFont.tahoma_7b_dark.getWidth(cmd[2 + nCmdPlay].caption) >> 1) - 10, cmd[2 + nCmdPlay].y + 10, 0);
						}
					}
					else
					{
						g.drawRegion(GameScr.imgRoomStat, 0, testConnect * 7, 7, 7, 0, (GameCanvas.w - mFont.tahoma_7b_dark.getWidth(cmd[2 + nCmdPlay].caption) >> 1) - 10, cmd[2 + nCmdPlay].y + 9, 0);
					}
					QLTKPanel.qltkCmd.paint(g);
				}
			}
			base.paint(g);
		}

		public void selectServer()
		{
			flagServer = 30;
			GameCanvas.startWaitDlg(mResources.PLEASEWAIT);
			if (Session_ME.gI().isConnected())
			{
				Session_ME.gI().close();
			}
			if (address != null && (ipSelect < 0 || ipSelect >= address.Length)) ipSelect = 0;
			GameMidlet.IP = address[ipSelect];
			GameMidlet.PORT = port[ipSelect];
			if (language[ipSelect] != mResources.language)
			{
				mResources.loadLanguague(language[ipSelect]);
			}
			LoginScr.serverName = nameServer[ipSelect];
			initCommand();
			GameCanvas.connect();
		}

		public override void update()
		{
			if (zipDownloadDone)
			{
				zipDownloadDone = false;
				FinishZipDownload();
			}
			if (waitToLogin)
			{
				tWaitToLogin++;
				if (tWaitToLogin == 50)
				{
					GameCanvas.serverScreen.selectServer();
				}
				if (tWaitToLogin == 100)
				{
					if (GameCanvas.loginScr == null)
					{
						GameCanvas.loginScr = new LoginScr();
					}
					GameCanvas.loginScr.doLogin();
					Service.gI().finishUpdate();
					waitToLogin = false;
				}
			}
			if (flagServer > 0)
			{
				flagServer--;
				if (flagServer == 0)
				{
					GameCanvas.endDlg();
				}
			}
			for (int i = 0; i < cmd.Length; i++)
			{
				if (i == selected)
				{
					cmd[i].isFocus = true;
				}
				else
				{
					cmd[i].isFocus = false;
				}
			}
			GameScr.cmx++;
			if (!loadScreen && (bigOk || percent == 100))
			{
				cmdDownload = null;
			}
			base.update();
		}

		private void processInput()
		{
			if (loadScreen)
			{
				center = new Command(string.Empty, this, cmd[selected].idAction, null);
			}
			else
			{
				center = cmdDownload;
			}
		}

		public static void updateDeleteData()
		{
			if (cmdDeleteRMS != null && cmdDeleteRMS.isPointerPressInside())
			{
				cmdDeleteRMS.performAction();
			}
		}

		public override void updateKey()
		{
			if (GameCanvas.isTouch)
			{
				updateDeleteData();
				if (cmdCallHotline != null && cmdCallHotline.isPointerPressInside())
				{
					cmdCallHotline.performAction();
				}
				if (!loadScreen)
				{
					if (cmdDownload != null && cmdDownload.isPointerPressInside())
					{
						cmdDownload.performAction();
					}
					base.updateKey();
					return;
				}
				for (int i = 0; i < cmd.Length; i++)
				{
					if (cmd[i] != null && cmd[i].isPointerPressInside())
					{
						cmd[i].performAction();
					}
				}
				if (QLTKPanel.qltkCmd.isPointerPressInside())
				{
					QLTKPanel.qltkCmd.performAction();
				}
			}
			else if (loadScreen)
			{
				if (GameCanvas.keyPressed[8])
				{
					int num = ((mGraphics.zoomLevel <= 1) ? 4 : 2);
					GameCanvas.keyPressed[8] = false;
					selected++;
					if (selected > num)
					{
						selected = 0;
					}
					processInput();
				}
				if (GameCanvas.keyPressed[2])
				{
					int num2 = ((mGraphics.zoomLevel <= 1) ? 4 : 2);
					GameCanvas.keyPressed[2] = false;
					selected--;
					if (selected < 0)
					{
						selected = num2;
					}
					processInput();
				}
			}
			if (!isWait)
			{
				base.updateKey();
			}
		}

		public static void saveIP()
		{
			DataOutputStream dataOutputStream = new DataOutputStream();
			try
			{
				dataOutputStream.writeByte(mResources.language);
				dataOutputStream.writeByte((sbyte)nameServer.Length);
				for (int i = 0; i < nameServer.Length; i++)
				{
					dataOutputStream.writeUTF(nameServer[i]);
					dataOutputStream.writeUTF(address[i]);
					dataOutputStream.writeShort((short)port[i]);
					dataOutputStream.writeByte(language[i]);
				}
				dataOutputStream.writeByte(serverPriority);
				Rms.saveRMS("NRlink2", dataOutputStream.toByteArray());
				dataOutputStream.close();
				SplashScr.loadIP();
			}
			catch (Exception)
			{
			}
		}

		public static bool allServerConnected()
		{
			for (int i = 0; i < 2; i++)
			{
				if (!hasConnected[i])
				{
					return false;
				}
			}
			return true;
		}

		public static void loadIP()
		{
			sbyte[] array = null;
			if (array == null)
			{
				getServerList(linkDefault);
				return;
			}
			DataInputStream dataInputStream = new DataInputStream(array);
			if (dataInputStream == null)
			{
				return;
			}
			try
			{
				lengthServer = new int[3];
				mResources.loadLanguague(dataInputStream.readByte());
				sbyte b = dataInputStream.readByte();
				nameServer = new string[b];
				address = new string[b];
				port = new int[b];
				language = new sbyte[b];
				for (int i = 0; i < b; i++)
				{
					nameServer[i] = dataInputStream.readUTF();
					address[i] = dataInputStream.readUTF();
					port[i] = (ushort)dataInputStream.readShort();
					language[i] = dataInputStream.readByte();
					lengthServer[language[i]]++;
				}
				serverPriority = dataInputStream.readByte();
				dataInputStream.close();
				SplashScr.loadIP();
			}
			catch (Exception)
			{
			}
		}

		public override void switchToMe()
		{
			EffectManager.remove();
			GameCanvas.connect();
			GameScr.cmy = 0;
			GameScr.cmx = 0;
			initCommand();
			isWait = false;
			GameCanvas.loginScr = null;
			string text = Rms.loadRMSString("ResVersion");
			int num = ((text == null || !(text != string.Empty)) ? (-1) : int.Parse(text));
			if (num > 0)
			{
				loadScreen = true;
				GameCanvas.loadBG(0);
			}
			bigOk = true;
			cmd[2 + nCmdPlay].caption = mResources.server + ": " + nameServer[ipSelect];
			center = new Command(string.Empty, this, cmd[selected].idAction, null);
			cmd[1 + nCmdPlay].caption = mResources.change_account;
			if (cmd.Length == 4 + nCmdPlay)
			{
				cmd[3 + nCmdPlay].caption = mResources.option;
			}
			mSystem.resetCurInapp();
			base.switchToMe();
		}

		public void switchToMe2()
		{
			GameScr.cmy = 0;
			GameScr.cmx = 0;
			initCommand();
			isWait = false;
			GameCanvas.loginScr = null;
			string text = Rms.loadRMSString("ResVersion");
			int num = ((text == null || !(text != string.Empty)) ? (-1) : int.Parse(text));
			if (num > 0)
			{
				loadScreen = true;
				GameCanvas.loadBG(0);
			}
			bigOk = true;
			cmd[2 + nCmdPlay].caption = mResources.server + ": " + nameServer[ipSelect];
			center = new Command(string.Empty, this, cmd[selected].idAction, null);
			cmd[1 + nCmdPlay].caption = mResources.change_account;
			if (cmd.Length == 4 + nCmdPlay)
			{
				cmd[3 + nCmdPlay].caption = mResources.option;
			}
			mSystem.resetCurInapp();
			base.switchToMe();
		}

		public void connectOk()
		{
		}

		public void cancel()
		{
			if (GameCanvas.serverScreen == null)
			{
				GameCanvas.serverScreen = new ServerListScreen();
			}
			demPercent = 0;
			percent = 0;
			stopDownload = true;
			GameCanvas.serverScreen.show2();
			isGetData = false;
			cmdDownload.isFocus = true;
			center = new Command(string.Empty, this, 2, null);
		}

		public void perform(int idAction, object p)
		{
			Res.outz("perform " + idAction);
			if (idAction == 1000)
			{
				GameCanvas.connect();
			}
			if (idAction == 1 || idAction == 4)
			{
				cancel();
			}
			if (idAction == 2)
			{
				stopDownload = false;
				cmdDownload = new Command(mResources.huy, this, 4, null);
				cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
				cmdDownload.y = GameCanvas.hh + 65;
				right = null;
				if (!GameCanvas.isTouch)
				{
					cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
					cmdDownload.y = GameCanvas.h - mScreen.cmdH - 1;
				}
				center = new Command(string.Empty, this, 4, null);
				if (!isGetData)
				{
					StartFastDownload();
					if (!GameCanvas.isTouch)
					{
						cmdDownload.isFocus = true;
						center = new Command(string.Empty, this, 4, null);
					}
					isGetData = true;
				}
			}
			if (idAction == 3)
			{
				Res.outz("toi day");
				if (GameCanvas.loginScr == null)
				{
					GameCanvas.loginScr = new LoginScr();
				}
				GameCanvas.loginScr.switchToMe();
				bool flag = Rms.loadRMSString("acc3") != null && ((!Rms.loadRMSString("acc3").Equals(string.Empty)) ? true : false);
				bool flag2 = Rms.loadRMSString("userAo3" + ipSelect) != null && ((!Rms.loadRMSString("userAo3" + ipSelect).Equals(string.Empty)) ? true : false);
				if (!flag && !flag2)
				{
					GameCanvas.connect();
					string text = Rms.loadRMSString("userAo3" + ipSelect);
					if (text == null || text.Equals(string.Empty))
					{
						Service.gI().login2(string.Empty);
					}
					else
					{
						GameCanvas.loginScr.isLogin2 = true;
						GameCanvas.connect();
						Service.gI().setClientType();
						Service.gI().login(text, string.Empty, GameMidlet.VERSION, 1);
					}
					if (Session_ME.connected)
					{
						GameCanvas.startWaitDlg();
					}
					else
					{
						GameCanvas.startOKDlg(mResources.maychutathoacmatsong);
					}
				}
				else
				{
					GameCanvas.loginScr.doLogin();
				}
				LoginScr.serverName = nameServer[ipSelect];
			}
			if (idAction == 10100)
			{
				Debug.Log("runnnnnnnnnnnnnnn");
				if (GameCanvas.loginScr == null)
				{
					GameCanvas.loginScr = new LoginScr();
				}
				GameCanvas.loginScr.switchToMe();
				GameCanvas.connect();
				Service.gI().login2(string.Empty);
				Res.outz("tao user ao");
				GameCanvas.startWaitDlg();
				LoginScr.serverName = nameServer[ipSelect];
			}
			if (idAction == 5)
			{
				doUpdateServer();
				if (nameServer.Length == 1)
				{
					return;
				}
				MyVector myVector = new MyVector(string.Empty);
				for (int i = 0; i < nameServer.Length; i++)
				{
					myVector.addElement(new Command(nameServer[i], this, 6, null));
				}
				GameCanvas.menu.startAt(myVector, 0);
				if (!GameCanvas.isTouch)
				{
					GameCanvas.menu.menuSelectedItem = ipSelect;
				}
			}
			if (idAction == 6)
			{
				ipSelect = GameCanvas.menu.menuSelectedItem;
				selectServer();
			}
			if (idAction == 7)
			{
				if (GameCanvas.loginScr == null)
				{
					GameCanvas.loginScr = new LoginScr();
				}
				GameCanvas.loginScr.switchToMe();
			}
			if (idAction == 8)
			{
				bool flag3 = Rms.loadRMSInt("lowGraphic") == 1;
				MyVector myVector2 = new MyVector("cau hinh");
				myVector2.addElement(new Command(mResources.cauhinhthap, this, 9, null));
				myVector2.addElement(new Command(mResources.cauhinhcao, this, 10, null));
				myVector2.addElement(new Command("Auto Manager", this, 999, null));
				GameCanvas.menu.startAt(myVector2, 0);
				if (flag3)
				{
					GameCanvas.menu.menuSelectedItem = 0;
				}
				else
				{
					GameCanvas.menu.menuSelectedItem = 1;
				}
			}
			if (idAction == 9)
			{
				Rms.saveRMSInt("lowGraphic", 1);
				GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
			}
			if (idAction == 10)
			{
				Rms.saveRMSInt("lowGraphic", 0);
				GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
			}
			if (idAction == 11)
			{
				if (GameCanvas.loginScr == null)
				{
					GameCanvas.loginScr = new LoginScr();
				}
				GameCanvas.loginScr.switchToMe();
				string text2 = Rms.loadRMSString("userAo3" + ipSelect);
				if (text2 == null || text2.Equals(string.Empty))
				{
					Service.gI().login2(string.Empty);
				}
				else
				{
					GameCanvas.loginScr.isLogin2 = true;
					GameCanvas.connect();
					Service.gI().setClientType();
					Service.gI().login(text2, string.Empty, GameMidlet.VERSION, 1);
				}
				GameCanvas.startWaitDlg(mResources.PLEASEWAIT);
				Res.outz("tao user ao");
			}
			if (idAction == 12)
			{
				GameMidlet.instance.exit();
			}
			if (idAction == 13 && (!isGetData || loadScreen))
			{
				switch (mSystem.clientType)
				{
					case 1:
						mSystem.callHotlineJava();
						break;
					case 3:
					case 5:
						mSystem.callHotlineIphone();
						break;
					case 6:
						mSystem.callHotlineWindowsPhone();
						break;
					case 4:
						mSystem.callHotlinePC();
						break;
				}
			}
			if (idAction == 14)
			{
				Command cmdYes = new Command(mResources.YES, GameCanvas.serverScreen, 15, null);
				Command cmdNo = new Command(mResources.NO, GameCanvas.serverScreen, 16, null);
				GameCanvas.startYesNoDlg(mResources.deletaDataNote, cmdYes, cmdNo);
			}
			if (idAction == 15)
			{
				Rms.clearAll();
				GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
			}
			if (idAction == 16)
			{
				InfoDlg.hide();
				GameCanvas.currentDialog = null;
			}
			if (idAction == 17)
			{
				if (GameCanvas.serverScr == null)
				{
					GameCanvas.serverScr = new ServerScr();
				}
				GameCanvas.serverScr.switchToMe();
			}
			if (idAction == 999)
				QLTKPanel.gI().switchToMe();
		}

		public void init()
		{
			if (!loadScreen)
			{
				cmdDownload = new Command(mResources.taidulieu, this, 2, null);
				cmdDownload.isFocus = true;
				cmdDownload.x = GameCanvas.w / 2 - mScreen.cmdW / 2;
				cmdDownload.y = GameCanvas.hh + 45;
				if (cmdDownload.y > GameCanvas.h - 26)
				{
					cmdDownload.y = GameCanvas.h - 26;
				}
			}
			if (!GameCanvas.isTouch)
			{
				selected = 0;
				processInput();
			}
		}

		public void show2()
		{
			GameScr.cmx = 0;
			GameScr.cmy = 0;
			initCommand();
			loadScreen = false;
			percent = 0;
			bigOk = false;
			isGetData = false;
			p = 0;
			demPercent = 0;
			strWait = mResources.PLEASEWAIT;
			init();
			base.switchToMe();
		}

		public void setLinkDefault(sbyte language)
		{
			if (language == 2)
			{
				if (mSystem.clientType == 1)
				{
					linkDefault = javaIn;
				}
				else
				{
					linkDefault = smartPhoneIn;
				}
			}
			else if (language == 1)
			{
				linkDefault = javaE;
				if (mSystem.clientType == 1)
				{
					linkDefault = javaE;
				}
				else
				{
					linkDefault = smartPhoneE;
				}
			}
			else
			{
				linkDefault = javaVN;
			FetchRemoteServerList();
				if (mSystem.clientType == 1)
				{
					linkDefault = javaVN;
				}
				else
				{
					linkDefault = smartPhoneVN;
				}
			}
		}



		private static void FinishZipDownload()
		{
			if (pendingResVersion > 0)
			{
				Rms.saveRMSString("ResVersion", pendingResVersion.ToString());
			}
			try { if (Session_ME.gI().isConnected()) Service.gI().getResource(3, null); } catch (Exception) { }
			Controller.isLoadingData = false;
			isWait = false;
			stopDownload = false;
			GameCanvas.endDlg();
			SplashScr.imgLogo = null;
			SmallImage.loadBigRMS();
			mSystem.gcc();
			bigOk = true;
			loadScreen = true;
			GameScr.gI().loadGameScr();
			if (GameCanvas.serverScreen != null)
			{
				GameCanvas.serverScreen.initCommand();
			}
			try { if (Session_ME.gI().isConnected()) Session_ME.gI().close(); } catch (Exception) { }
			testConnect = -1;
			if (GameCanvas.currentScreen != GameCanvas.loginScr && GameCanvas.serverScreen != null)
			{
				GameCanvas.serverScreen.switchToMe();
			}
			GameCanvas.connect();
		}

		private static void StartFastDownload()
		{
#if UNITY_WEBGL
			Service.gI().getResource(1, null);
			return;
#else
			if (zipDownloading) return;
			if (pendingResVersion <= 0 || string.IsNullOrEmpty(Rms.cachedDataPath))
			{
				Service.gI().getResource(1, null);
				return;
			}
			zipDownloading = true;
			strWait = mResources.downloading_data;
			percent = 1;
			finalStepStart();
#endif
		}

#if !UNITY_WEBGL
		private static void finalStepStart()
		{
			int targetZoom = mGraphics.zoomLevel;
			int targetVer = pendingResVersion;
			string basePath = Rms.cachedDataPath;
			System.Threading.Thread t = new System.Threading.Thread(() =>
			{
				string tmpZip = System.IO.Path.Combine(basePath, "_tmp_res.zip");
				try
				{
					string verUrl = "https://github.com/Promaxxxt/nronats-server/releases/download/res-latest/version.txt?t=" + System.DateTime.UtcNow.Ticks;
					System.Net.HttpWebRequest vreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(verUrl);
					vreq.Timeout = 5000;
					vreq.ReadWriteTimeout = 5000;
					vreq.AllowAutoRedirect = true;
					bool matched = false;
					using (System.Net.HttpWebResponse vresp = (System.Net.HttpWebResponse)vreq.GetResponse())
					using (System.IO.StreamReader vsr = new System.IO.StreamReader(vresp.GetResponseStream()))
					{
						string vbody = vsr.ReadToEnd();
						string expected = targetZoom + "=" + targetVer;
						string[] lines = vbody.Split(new char[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
						for (int i = 0; i < lines.Length; i++)
						{
							if (lines[i].Trim() == expected) { matched = true; break; }
						}
					}
					if (!matched || stopDownload)
					{
						zipDownloading = false;
						if (!stopDownload) Service.gI().getResource(1, null);
						return;
					}

					string zipUrl = "https://github.com/Promaxxxt/nronats-server/releases/download/res-latest/data_x" + targetZoom + ".zip?t=" + targetVer;
					System.Net.HttpWebRequest zreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(zipUrl);
					zreq.Timeout = 15000;
					zreq.ReadWriteTimeout = 15000;
					zreq.AllowAutoRedirect = true;
					using (System.Net.HttpWebResponse zresp = (System.Net.HttpWebResponse)zreq.GetResponse())
					using (System.IO.Stream zs = zresp.GetResponseStream())
					using (System.IO.FileStream fs = new System.IO.FileStream(tmpZip, System.IO.FileMode.Create, System.IO.FileAccess.Write))
					{
						long totalLen = zresp.ContentLength;
						long downloaded = 0;
						byte[] buf = new byte[65536];
						int read;
						while ((read = zs.Read(buf, 0, buf.Length)) > 0)
						{
							if (stopDownload) break;
							fs.Write(buf, 0, read);
							downloaded += read;
							if (totalLen > 0)
							{
								percent = (int)System.Math.Min(75, (downloaded * 75L) / totalLen);
							}
						}
					}
					if (stopDownload)
					{
						try { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
						zipDownloading = false;
						return;
					}

					using (System.IO.FileStream zfs = new System.IO.FileStream(tmpZip, System.IO.FileMode.Open, System.IO.FileAccess.Read))
					using (System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zfs, System.IO.Compression.ZipArchiveMode.Read))
					{
						int totalEntries = archive.Entries.Count;
						int done = 0;
						byte[] ebuf = new byte[65536];
						foreach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
						{
							if (stopDownload) break;
							if (string.IsNullOrEmpty(entry.Name)) { done++; continue; }
							string dest = System.IO.Path.Combine(basePath, entry.Name);
							using (System.IO.Stream es = entry.Open())
							using (System.IO.FileStream outFs = new System.IO.FileStream(dest, System.IO.FileMode.Create, System.IO.FileAccess.Write))
							{
								int r;
								while ((r = es.Read(ebuf, 0, ebuf.Length)) > 0)
								{
									outFs.Write(ebuf, 0, r);
								}
							}
							done++;
							if (totalEntries > 0)
							{
								percent = 75 + (int)((done * 24L) / totalEntries);
							}
						}
					}
					try { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
					if (stopDownload)
					{
						zipDownloading = false;
						return;
					}

					percent = 100;
					zipDownloading = false;
					zipDownloadDone = true;
				}
				catch (System.Exception)
				{
					try { if (System.IO.File.Exists(tmpZip)) System.IO.File.Delete(tmpZip); } catch { }
					zipDownloading = false;
					if (!stopDownload)
					{
						percent = 0;
						demPercent = 0;
						Service.gI().getResource(1, null);
					}
				}
			});
			t.IsBackground = true;
			t.Start();
		}
#endif

		private static readonly byte[] SV_K = new byte[] { 0x5A, 0x3C, 0x71, 0xA9, 0x2F, 0x84, 0xD6, 0x1B };
		private static readonly byte[] ENC_SV = new byte[] { 0x14, 0x6E, 0x3E, 0xE7, 0x6E, 0xD0, 0x85, 0x21, 0x6B, 0x0C, 0x42, 0x87, 0x1C, 0xBC, 0xF8, 0x29, 0x69, 0x0A, 0x5F, 0x9B, 0x1F, 0xB6, 0xEC, 0x2A, 0x6E, 0x08, 0x45, 0x9C, 0x15, 0xB4, 0xFA, 0x2B, 0x76, 0x0C };
		private static readonly byte[] ENC_IP = new byte[] { 0x6B, 0x0C, 0x42, 0x87, 0x1C, 0xBC, 0xF8, 0x29, 0x69, 0x0A, 0x5F, 0x9B, 0x1F, 0xB6 };

		private static string DecodeSvBytes(byte[] raw)
		{
			byte[] dec = new byte[raw.Length];
			for (int i = 0; i < raw.Length; i++) dec[i] = (byte)(raw[i] ^ SV_K[i % SV_K.Length]);
			return System.Text.Encoding.UTF8.GetString(dec);
		}

		public static string GetDefaultIp() { return DecodeSvBytes(ENC_IP); }

		private static string DecodeSvPayload(string body)
		{
			if (string.IsNullOrEmpty(body)) return null;
			body = body.Trim();
			if (body.StartsWith("ENC:"))
			{
				try { return DecodeSvBytes(System.Convert.FromBase64String(body.Substring(4).Trim())).Trim(); }
				catch (Exception) { return null; }
			}
			return body;
		}

		private static void FetchRemoteServerList()
		{
#if UNITY_WEBGL
			return;
#endif
			try
			{
				System.Net.HttpWebRequest req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create("https://daunatsnro.pro/api/sv.txt?t=" + System.DateTime.UtcNow.Ticks);
				req.Timeout = 2500;
				req.ReadWriteTimeout = 2500;
				using (System.Net.HttpWebResponse resp = (System.Net.HttpWebResponse)req.GetResponse())
				using (System.IO.StreamReader sr = new System.IO.StreamReader(resp.GetResponseStream()))
				{
					string body = DecodeSvPayload(sr.ReadToEnd());
					if (!string.IsNullOrEmpty(body) && body.Contains(":") && body.Contains(","))
					{
						smartPhoneVN = javaVN = smartPhoneIn = javaIn = smartPhoneE = javaE = linkDefault = body;
					}
				}
			}
			catch (Exception) { }
		}


		private static bool IsLocalDevRunning()
		{
#if UNITY_WEBGL
			return false;
#else
			try
			{
				using (System.Net.Sockets.TcpClient tc = new System.Net.Sockets.TcpClient())
				{
					System.IAsyncResult ar = tc.BeginConnect("127.0.0.1", 14445, null, null);
					if (ar.AsyncWaitHandle.WaitOne(150, false))
					{
						tc.EndConnect(ar);
						return tc.Connected;
					}
				}
			}
			catch (Exception) { }
			return false;
#endif
		}

		static ServerListScreen()
		{
			string defSv = DecodeSvBytes(ENC_SV);
			smartPhoneVN = javaVN = smartPhoneIn = javaIn = smartPhoneE = javaE = linkDefault = defSv;
			linkGetHost = "https://daunatsnro.pro";
			linkweb = "https://daunatsnro.pro";
			lengthServer = new int[3];
			isGetData = false;
			testConnect = -1;
		}
	}
}