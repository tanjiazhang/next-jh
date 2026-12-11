using System;
using System.IO;
using UnityEngine;

public class SplitDownLoader
{
	private struct SplitResult
	{
		public bool finished;

		public bool result;
	}

	private DownloadFileInfo targetFileInfo;

	private Action<long, long> downProgress;

	private Action<bool> callBack;

	private string svnPath;

	private string targetFile;

	private string targetDir;

	private string requestURL;

	private long fileSize;

	private long allStartRange;

	private long allDownSize;

	public static long SPLIT_FILE_SIZE = 268435456L;

	private int requestCount;

	private SplitResult[] requestResults;

	public SplitDownLoader(string svnPath, DownloadFileInfo info, Action<long, long> progress, Action<bool> callBack)
	{
		this.svnPath = svnPath;
		targetFileInfo = info;
		downProgress = progress;
		this.callBack = callBack;
		requestURL = PatchManager.Instance.patchRootUrl_ + "/" + targetFileInfo.path_ + "/" + targetFileInfo.name_;
	}

	public void Begin()
	{
		targetFile = Path.GetFileNameWithoutExtension(svnPath);
		targetDir = Path.GetDirectoryName(svnPath);
		if (!Directory.Exists(targetDir))
		{
			Directory.CreateDirectory(targetDir);
		}
		requestCount = (int)(targetFileInfo.size_ / SPLIT_FILE_SIZE + ((targetFileInfo.size_ % SPLIT_FILE_SIZE != 0L) ? 1 : 0));
		requestResults = new SplitResult[requestCount];
		long perSize = targetFileInfo.size_ / requestCount;
		for (int i = 0; i < requestCount; i++)
		{
			RequestHttp(i, perSize);
		}
	}

	public bool Update()
	{
		bool flag = true;
		SplitResult[] array = requestResults;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].finished)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		MergeFiles();
		string fileMd = PatchManager.Instance.getFileMd5(svnPath);
		if (fileMd != targetFileInfo.md5_)
		{
			Debug.Log($"download file {svnPath} retry. md5 error {fileMd} -> {targetFileInfo.md5_}");
			File.Delete(svnPath);
			callBack(obj: false);
			return true;
		}
		callBack(obj: true);
		return true;
	}

	public void MergeFiles()
	{
		using (FileStream destination = new FileStream(svnPath, FileMode.Create))
		{
			for (int i = 0; i < requestCount; i++)
			{
				string text = Path.Combine(targetDir, $"{targetFile}_{i}.part");
				if (File.Exists(text))
				{
					using (FileStream fileStream = new FileStream(text, FileMode.Open))
					{
						fileStream.CopyTo(destination);
					}
					File.Delete(text);
					continue;
				}
				Debug.LogError("分片文件不存在: " + text);
				throw new FileNotFoundException("分片文件不存在: " + text);
			}
		}
		Debug.Log("文件合并完成: " + svnPath);
	}

	private void RequestHttp(int index, long perSize)
	{
		long fileSize = 0L;
		string text = targetDir + "/" + targetFile + "_" + index + ".part";
		long num = index * perSize;
		long num2 = ((index == requestCount - 1) ? (targetFileInfo.size_ - 1) : (index * perSize + perSize - 1));
		long num3 = num2 - num + 1;
		if (File.Exists(text))
		{
			FileInfo fileInfo = new FileInfo(text);
			fileSize = fileInfo.Length;
			if (fileSize == num3)
			{
				requestResults[index].finished = true;
				requestResults[index].result = true;
				allDownSize += fileSize;
				allStartRange = allDownSize;
				return;
			}
			if (fileSize > num3)
			{
				fileSize = 0L;
				File.Delete(text);
			}
		}
		allDownSize += fileSize;
		allStartRange = allDownSize;
		num += fileSize;
		FileStream pWriteFile = new FileStream(text, FileMode.Append, FileAccess.Write);
		Action<byte[], int> rawDataCb = delegate(byte[] data, int size)
		{
			long num4 = fileSize / 8388608;
			fileSize += size;
			pWriteFile.Write(data, 0, size);
			allDownSize += size;
			downProgress(allStartRange, allDownSize);
			long num5 = fileSize / 8388608;
			if (num4 != num5)
			{
				pWriteFile.Flush(flushToDisk: true);
			}
		};
		Action<string, string, bool> finishCb = delegate(string url, string content, bool bSucceeded)
		{
			requestResults[index].finished = true;
			requestResults[index].result = bSucceeded;
			pWriteFile.Flush(flushToDisk: true);
			pWriteFile.Close();
			pWriteFile.Dispose();
		};
		HttpRequestManager.Instance.RequestHttp(requestURL, finishCb, rawDataCb, num, num2);
	}
}
