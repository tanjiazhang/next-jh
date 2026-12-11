using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SweetPotato;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DownloadView : Form
{
	public Slider slider;

	public Text progersstext;

	public Text tips;

	private string DLCfloder = "/DLC/";

	private string Version = "version.txt";

	private string webURL = "http://114.116.214.141/XYZJH_DLC/";

	private List<string> localversion;

	private List<string> serverVersion;

	private UnityWebRequest lodingrequest;

	private ulong downloadallbytes;

	private ulong serverallbytes;

	private ulong lastUpdateDownloadBytes;

	private const int timeoutlimit = 1000;

	private int timeout = 1000;

	protected override void OnOpen()
	{
		serverallbytes = 0uL;
		downloadallbytes = 0uL;
		base.OnOpen();
	}

	public void DownloadDLC(string dlcname)
	{
		Version = dlcname + ".txt";
		localversion = new List<string>();
		serverVersion = new List<string>();
		if (!Directory.Exists(Application.persistentDataPath + DLCfloder + "/G"))
		{
			Directory.CreateDirectory(Application.persistentDataPath + DLCfloder + "/G");
		}
		FileStream fileStream = new FileStream(Application.persistentDataPath + DLCfloder + Version, FileMode.OpenOrCreate);
		StreamReader streamReader = new StreamReader(fileStream);
		streamReader.BaseStream.Seek(0L, SeekOrigin.Begin);
		int result = 0;
		if (int.TryParse(streamReader.ReadLine(), out result))
		{
			localversion.Add(result.ToString());
			for (int i = 0; i < result; i++)
			{
				localversion.Add(streamReader.ReadLine());
			}
		}
		fileStream.Close();
		fileStream.Dispose();
		streamReader.Close();
		streamReader.Dispose();
		StartCoroutine(DownVersion(webURL + Version, DLCfloder + Version));
		Automat.m_FileAutomatData.Clear();
	}

	private void GetServerAllbytes()
	{
		foreach (string item in serverVersion)
		{
			string[] array = item.Split('|');
			if (array.Length >= 2)
			{
				serverallbytes += ulong.Parse(array[2]);
			}
		}
	}

	private IEnumerator DownVersion(string downloadingUrl, string path)
	{
		UnityWebRequest webRequest = UnityWebRequest.Get(downloadingUrl);
		webRequest.timeout = 30;
		yield return webRequest.SendWebRequest();
		if (webRequest.isNetworkError)
		{
			massageitemslot.ShowTips(LocalString.netfail, base.transform, delegate
			{
				DownloadDLC(Version);
				if (Debuger.EnableLog)
				{
					Debuger.Log("81");
				}
			}, typeisconfirm: true);
			yield break;
		}
		byte[] data = webRequest.downloadHandler.data;
		string[] array = Encoding.UTF8.GetString(data).Split('\n');
		foreach (string text in array)
		{
			serverVersion.Add(text.Trim('\r'));
		}
		GetServerAllbytes();
		StartCoroutine(Down());
	}

	protected override void Update()
	{
		base.Update();
		CheckWebLink();
	}

	private void CheckWebLink()
	{
		if (lodingrequest == null)
		{
			return;
		}
		if (lodingrequest.downloadedBytes > lastUpdateDownloadBytes)
		{
			timeout = 1000;
			refreshUI();
		}
		else
		{
			timeout--;
			if (timeout < 0)
			{
				StopAllCoroutines();
				lodingrequest = null;
				timeout = 1000;
				massageitemslot.ShowTips(LocalString.netfail, base.transform, delegate
				{
					DownloadDLC(Version);
				}, typeisconfirm: true);
			}
		}
		lastUpdateDownloadBytes = lodingrequest.downloadedBytes;
	}

	private IEnumerator Down()
	{
		string text = "";
		string path = "";
		int localfilecount = 0;
		bool isreloadfile = false;
		if (localversion.Count > 0)
		{
			for (localfilecount = 1; localfilecount < localversion.Count && localfilecount < serverVersion.Count - 1 && localfilecount < localversion.Count - 1; localfilecount++)
			{
				if (localversion[localfilecount] != serverVersion[localfilecount])
				{
					localversion[localfilecount] = serverVersion[localfilecount];
					string[] array = serverVersion[localfilecount].Split('|');
					string text2 = array[0];
					_ = array[1];
					text = webURL + text2;
					path = DLCfloder + "G/" + text2;
					isreloadfile = true;
					break;
				}
			}
		}
		else
		{
			localversion.Add(localfilecount.ToString());
		}
		if (localfilecount == int.Parse(serverVersion[0]))
		{
			SafeClose();
			yield break;
		}
		if (localfilecount == int.Parse(localversion[0]))
		{
			string text3 = serverVersion[localfilecount + 1].Split('|')[0];
			text = webURL + text3;
			path = DLCfloder + "G/" + text3;
		}
		if (text.Length < 1 || path.Length < 1)
		{
			lodingrequest = null;
			massageitemslot.ShowTips(LocalString.loadfail, base.transform, delegate
			{
				DownloadDLC(Version);
				if (Debuger.EnableLog)
				{
					Debuger.Log("176");
				}
			}, typeisconfirm: true);
			yield break;
		}
		UnityWebRequest webRequest = (lodingrequest = UnityWebRequest.Get(text));
		yield return webRequest.SendWebRequest();
		if (webRequest.isNetworkError)
		{
			lodingrequest = null;
			massageitemslot.ShowTips(LocalString.netfail, base.transform, delegate
			{
				DownloadDLC(Version);
				if (Debuger.EnableLog)
				{
					Debuger.Log("189");
				}
			}, typeisconfirm: true);
			yield break;
		}
		byte[] data = webRequest.downloadHandler.data;
		FileStream fileStream = new FileStream(Application.persistentDataPath + path, FileMode.OpenOrCreate);
		fileStream.Write(data, 0, data.Length);
		fileStream.Close();
		if (localfilecount < localversion.Count && isreloadfile)
		{
			localversion[localfilecount] = serverVersion[localfilecount];
		}
		else
		{
			localfilecount++;
			localversion.Add(serverVersion[localfilecount]);
		}
		localversion[0] = localfilecount.ToString();
		lodingrequest = null;
		FileStream fileStream2 = new FileStream(Application.persistentDataPath + DLCfloder + Version, FileMode.OpenOrCreate);
		StreamWriter streamWriter = new StreamWriter(fileStream2);
		streamWriter.WriteLine(localversion[0]);
		for (int num = 1; num < localversion.Count; num++)
		{
			streamWriter.WriteLine(localversion[num]);
		}
		streamWriter.Close();
		fileStream2.Close();
		if (localversion[0] != serverVersion[0])
		{
			StartCoroutine(Down());
			yield break;
		}
		massageitemslot.ShowTips(LocalString.downloadsuccess, base.transform, delegate
		{
			SafeClose();
		}, typeisconfirm: true);
	}

	private void refreshUI()
	{
		downloadallbytes = 0uL;
		foreach (string item in localversion)
		{
			string[] array = item.Split('|');
			if (array.Length >= 2)
			{
				downloadallbytes += ulong.Parse(array[2]);
			}
		}
		downloadallbytes += lodingrequest.downloadedBytes;
		slider.value = (float)downloadallbytes / (float)serverallbytes;
		progersstext.text = (slider.value * 100f).ToString("0.0") + "%";
		tips.text = LocalString.downloadfile + localversion[0] + "/" + serverVersion[0];
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_DownloadView;
	}
}
