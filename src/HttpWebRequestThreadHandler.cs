using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class HttpWebRequestThreadHandler
{
	public float networkErrorTime;

	public UnityWebRequest request;

	private UnityWebRequestAsyncOperation asyncOperation;

	private string url;

	private MemoryStream data;

	public Action<string, string, bool> finishCb;

	private Action<byte[], int> rawDataCb;

	private long startRange;

	private long endRange;

	private DownloadHandlerFile m_DownloadHandlerFile;

	private int tryCount;

	public HttpWebRequestThreadHandler(string url, Action<string, string, bool> finishCb, Action<byte[], int> rawDataCb, long startRange = 0L, long endRange = 0L)
	{
		this.url = url;
		this.finishCb = finishCb;
		this.rawDataCb = rawDataCb;
		request = null;
		if (rawDataCb == null && data == null)
		{
			data = new MemoryStream();
		}
		this.startRange = startRange;
		this.endRange = endRange;
	}

	public void Connetion()
	{
		request = new UnityWebRequest(url, "GET");
		request.timeout = 30000;
		if (endRange != 0L)
		{
			request.SetRequestHeader("Range", $"bytes={startRange}-{endRange}");
		}
		else if (startRange != 0L)
		{
			Debug.Log("XXX Start Range : " + startRange);
			request.SetRequestHeader("Range", $"bytes={startRange}-");
		}
		request.downloadHandler = new DownloadHandlerFile(rawDataCb, data);
		asyncOperation = request.SendWebRequest();
	}

	public bool IsFinished(int Index)
	{
		if (networkErrorTime > 0f)
		{
			Debug.Log("XXXX networkErrorTime " + networkErrorTime + " " + Time.realtimeSinceStartup);
			if (networkErrorTime < Time.realtimeSinceStartup)
			{
				if (tryCount >= 5)
				{
					Debug.Log("XXXX Over Time");
					HttpRequestManager.Instance.IsNetworkError = true;
					HttpRequestManager.Instance.RemoveIndex(Index);
					if (finishCb != null)
					{
						finishCb(url, null, arg3: false);
					}
					return true;
				}
				Debug.Log("XXX TryReconnetion");
				tryCount++;
				if (request != null)
				{
					startRange += ((request.downloadHandler is DownloadHandlerFile downloadHandlerFile) ? downloadHandlerFile.receiveLength : 0);
					request.Abort();
					request.Dispose();
				}
				Connetion();
				networkErrorTime = 0f;
			}
			return false;
		}
		if (request.result == UnityWebRequest.Result.ConnectionError)
		{
			Debug.Log("XXXX ConnectionError");
			networkErrorTime = Time.realtimeSinceStartup + 5f;
			return false;
		}
		if (asyncOperation.isDone)
		{
			HttpRequestManager.Instance.RemoveIndex(Index);
			if (finishCb != null)
			{
				string arg = null;
				if (data != null)
				{
					arg = Encoding.Default.GetString(data.ToArray());
				}
				finishCb(url, arg, request.result == UnityWebRequest.Result.Success);
			}
			return true;
		}
		return false;
	}
}
