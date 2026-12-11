using System;
using System.IO;
using UnityEngine.Networking;

public class DownloadHandlerFile : DownloadHandlerScript
{
	private Action<byte[], int> rawDataCb;

	public MemoryStream memoryStream;

	public long receiveLength;

	public DownloadHandlerFile(Action<byte[], int> rawDataCb, MemoryStream memoryStream)
		: base(new byte[8388608])
	{
		this.rawDataCb = rawDataCb;
		this.memoryStream = memoryStream;
	}

	protected override bool ReceiveData(byte[] data, int dataLength)
	{
		if (data == null || data.Length < 1)
		{
			return false;
		}
		receiveLength += dataLength;
		if (rawDataCb != null)
		{
			rawDataCb(data, dataLength);
		}
		else
		{
			memoryStream.Write(data, 0, dataLength);
		}
		return true;
	}
}
