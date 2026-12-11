using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

public class HttpRequestManager
{
	private ConcurrentQueue<HttpWebRequestThreadHandler> m_ConcurrentQueue = new ConcurrentQueue<HttpWebRequestThreadHandler>();

	private static HttpRequestManager mInstance;

	private List<HttpWebRequestThreadHandler> https;

	public static HttpRequestManager Instance => mInstance;

	public bool IsNetworkError { get; set; }

	public HttpRequestManager()
	{
		mInstance = this;
		https = new List<HttpWebRequestThreadHandler>();
	}

	public void Update()
	{
		for (int i = 0; i < https.Count && !https[i].IsFinished(i); i++)
		{
		}
		HttpWebRequestThreadHandler result;
		while (m_ConcurrentQueue.TryDequeue(out result))
		{
			if (result.finishCb != null)
			{
				https.Add(result);
			}
			result.Connetion();
		}
	}

	public void RemoveIndex(int index)
	{
		https.RemoveAt(index);
	}

	public void Close()
	{
		for (int i = 0; i < https.Count; i++)
		{
			https[i].request.Abort();
			https[i].request.Dispose();
		}
		https.Clear();
		mInstance = null;
	}

	public void RequestHttp(string url, Action<string, string, bool> finishCb, Action<byte[], int> rawDataCb, long startRange = 0L, long endRange = 0L)
	{
		url.Replace("\\", "/");
		HttpWebRequestThreadHandler httpWebRequestThreadHandler = new HttpWebRequestThreadHandler(url, finishCb, rawDataCb, startRange, endRange);
		if (finishCb != null)
		{
			https.Add(httpWebRequestThreadHandler);
		}
		httpWebRequestThreadHandler.Connetion();
	}

	public void RequestHttpAsync(string url, Action<string, string, bool> finishCb, Action<byte[], int> rawDataCb, long startRange = 0L, long endRange = 0L)
	{
		url.Replace("\\", "/");
		HttpWebRequestThreadHandler item = new HttpWebRequestThreadHandler(url, finishCb, rawDataCb, startRange, endRange);
		m_ConcurrentQueue.Enqueue(item);
	}
}
