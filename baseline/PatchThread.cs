using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using AOT;
using LitJson;
using UnityEngine;

public class PatchThread
{
	public struct PatchHeader
	{
		public int magicNum;

		public byte[] srcMd5;

		public byte[] destMd5;
	}

	public List<PatchInfo> toApplyPatchChain_;

	private string patchRootDir_;

	private string resourceRootDir_;

	private long downSize_;

	private DownloadFileInfo curMissFullInfo_;

	private PatchManager pMgr_;

	public Action allDone;

	public Action<DownloadFileInfo> doneOnePatch;

	public Action<DownloadFileInfo> startPatch;

	public Action<DownloadFileInfo, int> onError;

	public Action<float> patchProgress_;

	public Action<DownloadFileInfo, bool> startDownFullPak;

	private bool bCheckSource_;

	private Task updateTask;

	private bool isCancel;

	public long curDownBytes()
	{
		return downSize_;
	}

	public PatchThread(List<PatchInfo> patchChain, string patchRootDir, string resourceRootDir, bool bCheckSource, PatchManager mgr)
	{
		toApplyPatchChain_ = patchChain;
		patchRootDir_ = patchRootDir;
		resourceRootDir_ = resourceRootDir;
		bCheckSource_ = bCheckSource;
		downSize_ = 0L;
		pMgr_ = mgr;
	}

	private void Run()
	{
		int num = 0;
		for (int num2 = toApplyPatchChain_.Count - 1; num2 >= 0; num2--)
		{
			PatchInfo patch = toApplyPatchChain_[num2];
			if ((num = applyPatchInfo(patch)) != 0 || isCancel)
			{
				Debug.Log("applyPatchInfo error " + num);
				break;
			}
		}
		if (num == 0 && allDone != null)
		{
			allDone();
		}
	}

	public void startThread()
	{
		updateTask = Task.Run(delegate
		{
			Run();
		});
	}

	public void Close()
	{
		if (updateTask != null)
		{
			isCancel = true;
			updateTask.Wait();
		}
		allDone = null;
		doneOnePatch = null;
		startPatch = null;
		onError = null;
		patchProgress_ = null;
		startDownFullPak = null;
	}

	private void downloadFullPak(string svPath, DownloadFileInfo fullinfo, Action<bool, bool> cb)
	{
		long num = 0L;
		if (File.Exists(svPath))
		{
			num = new FileInfo(svPath).Length;
			if (num == fullinfo.size_)
			{
				if (pMgr_.getFileMd5(svPath) == fullinfo.md5_)
				{
					cb(arg1: true, arg2: false);
					return;
				}
			}
			else if (num > fullinfo.size_)
			{
				File.Delete(svPath);
				num = 0L;
			}
		}
		MD5 pHash = pMgr_.GetFileMd5(svPath, isFinal: false);
		FileStream pWriteFile = new FileStream(svPath, FileMode.Append, FileAccess.Write);
		if (pWriteFile == null)
		{
			Debug.Log("open file error " + svPath);
			cb(arg1: false, arg2: false);
			return;
		}
		Action<string, string, bool> finishCb = delegate(string url, string content, bool bSucceeded)
		{
			pWriteFile.Flush(flushToDisk: true);
			pWriteFile.Close();
			pWriteFile.Dispose();
			if (!HttpRequestManager.Instance.IsNetworkError)
			{
				if (!bSucceeded)
				{
					Debug.Log($"download:{svPath} error");
					cb(arg1: false, arg2: true);
				}
				else
				{
					string text = svPath;
					byte[] inputBuffer = new byte[4096];
					pHash.TransformFinalBlock(inputBuffer, 0, 0);
					string text2 = BitConverter.ToString(pHash.Hash).Replace("-", "").ToLowerInvariant();
					if (text2.ToLower() != fullinfo.md5_.ToLower())
					{
						Debug.Log($"download file {text} retry. md5 error {text2} -> {fullinfo.md5_}");
						File.Delete(text);
						cb(arg1: false, arg2: true);
					}
					else
					{
						cb(arg1: true, arg2: false);
					}
				}
			}
		};
		Action<byte[], int> rawDataCb = delegate(byte[] data, int size)
		{
			downSize_ += size;
			pWriteFile.Write(data, 0, size);
			pWriteFile.Flush(flushToDisk: true);
			pHash.TransformBlock(data, 0, size, null, 0);
		};
		HttpRequestManager.Instance.RequestHttp(pMgr_.patchRootUrl_ + "/" + fullinfo.path_ + "/" + fullinfo.name_, finishCb, rawDataCb, num, 0L);
	}

	private bool SyncDownloadFullPak(DownloadFileInfo fileInfo, bool isFullRequest, string localFilePatch)
	{
		ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);
		downSize_ = 0L;
		curMissFullInfo_ = fileInfo;
		if (isFullRequest)
		{
			curMissFullInfo_ = new DownloadFileInfo();
			curMissFullInfo_.name_ = fileInfo.name_;
			DownloadFileInfo fullInfo = new DownloadFileInfo();
			Action<string, string, bool> finishCb = delegate(string url, string data, bool bsuccess)
			{
				try
				{
					foreach (object item in (IEnumerable)JsonMapper.ToObject(data)["filelist"])
					{
						DownloadFileInfo downloadFileInfo = new DownloadFileInfo();
						JsonData jsonData = item as JsonData;
						downloadFileInfo.name_ = (string)jsonData["name"];
						if (downloadFileInfo.name_ == fileInfo.name_)
						{
							fullInfo.fromJsonObj(jsonData);
							break;
						}
					}
				}
				catch (Exception)
				{
				}
				manualResetEvent.Set();
			};
			HttpRequestManager.Instance.RequestHttpAsync(pMgr_.patchRootUrl_ + "/" + fileInfo.path_ + "_full/patchfiles.json", finishCb, null, 0L, 0L);
			manualResetEvent.WaitOne();
			if (fullInfo.name_.Length == 0)
			{
				return false;
			}
			fullInfo.path_ = fileInfo.path_ + "_full";
			curMissFullInfo_ = fullInfo;
		}
		if (startDownFullPak != null)
		{
			startDownFullPak(curMissFullInfo_, arg2: true);
		}
		bool isSuccess = false;
		for (int num = 0; num < 3; num++)
		{
			downSize_ = 0L;
			manualResetEvent.Reset();
			Action<bool> callBack = delegate(bool bSucceeded)
			{
				isSuccess = bSucceeded;
				manualResetEvent.Set();
			};
			Action<long, long> downProgress = delegate(long startRange, long size)
			{
				downSize_ = size;
			};
			PatchManager.RequestDownLoadPatch(localFilePatch, curMissFullInfo_, downProgress, callBack);
			manualResetEvent.WaitOne();
			if (isSuccess)
			{
				break;
			}
		}
		if (startDownFullPak != null)
		{
			startDownFullPak(curMissFullInfo_, arg2: false);
		}
		return isSuccess;
	}

	[MonoPInvokeCallback(typeof(PatchManager.PercentCallback))]
	private static void onPercentCallback(float percent, string info)
	{
		PatchManager.Instance.SetPercent(percent);
		Debug.Log("onPercentCallback");
		if (!string.IsNullOrEmpty(info))
		{
			Debug.Log(info);
		}
	}

	private int applyPatchInfo(PatchInfo patch)
	{
		Debug.Log($"apply patch:{patch.version_} {patch.preVersion_} {patch.path_}");
		Func<DownloadFileInfo, bool> func = delegate(DownloadFileInfo patchInfo)
		{
			if (!patchInfo.hadPatch_)
			{
				patchInfo.hadPatch_ = true;
				if (!pMgr_.savePatchChain(toApplyPatchChain_))
				{
					Debug.Log(string.Format("{0} 写入失败", "patchchain.json"));
					return false;
				}
				if (doneOnePatch != null)
				{
					doneOnePatch(patchInfo);
				}
			}
			return true;
		};
		Func<DownloadFileInfo, string, bool, int> func2 = delegate(DownloadFileInfo it, string targetFile, bool bFull)
		{
			string sourceFileName = targetFile + "_bak";
			if (!SyncDownloadFullPak(it, bFull, targetFile + "_bak"))
			{
				if (onError != null)
				{
					onError(it, -1000);
				}
				return -1000;
			}
			try
			{
				File.Move(sourceFileName, targetFile);
			}
			catch (IOException)
			{
				if (onError != null)
				{
					onError(it, -1001);
				}
				return -1001;
			}
			return 0;
		};
		_ = new string("_patch").Length;
		foreach (DownloadFileInfo item in patch.files_)
		{
			string text = patchRootDir_ + patch.path_ + "/" + item.name_;
			string name_ = item.name_;
			name_ = name_.Replace("_patch", "");
			string text2 = resourceRootDir_ + name_;
			string text3 = text2 + "_bak";
			Debug.Log($"apply patch:{patch.version_} {text} -> {text2}");
			if (startPatch != null)
			{
				startPatch(item);
			}
			if (item.hadPatch_ || item.skip_)
			{
				Debug.Log($"apply patch: skip {patch.version_} {text} -> {text2}");
				func(item);
			}
			else if (item.type_ == "diff")
			{
				if (bCheckSource_ && File.Exists(text2) && pMgr_.getFileMd5(text2).ToLower() == item.destMd5_.ToLower())
				{
					if (func(item))
					{
						continue;
					}
					return -2;
				}
				if (PatchManager.Instance.isApkAssetBundle(item.name_, item.destMd5_))
				{
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
					func(item);
					continue;
				}
				string pSrcUTF = text2;
				int num = 0;
				bool flag = true;
				if (!File.Exists(text2))
				{
					if (pMgr_.isApkAssetBundle(item))
					{
						text2 = Application.streamingAssetsPath + "/" + item.name_;
					}
					else
					{
						num = func2(item, text3, arg3: true);
						flag = false;
					}
				}
				if (flag)
				{
					try
					{
						IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate<PatchManager.PercentCallback>(onPercentCallback);
						num = PatchManager.applyPatch(pSrcUTF, "", text, text3, functionPointerForDelegate);
					}
					catch (Exception ex)
					{
						Debug.LogError("Patch Error " + ex.ToString());
						num = -1;
					}
					if (num != 0)
					{
						num = func2(item, text3, arg3: true);
					}
				}
				if (num != 0)
				{
					if (onError != null)
					{
						onError(item, num);
					}
					return num;
				}
				File.Delete(text2);
				string directoryName = Path.GetDirectoryName(text2);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				try
				{
					File.Move(text3, text2);
				}
				catch (IOException ex2)
				{
					Debug.Log(ex2.ToString());
					if (onError != null)
					{
						onError(item, -3);
					}
					return -4;
				}
				func(item);
			}
			else if (item.type_ == "add")
			{
				if (!File.Exists(text))
				{
					if (pMgr_.isApkAssetBundle(item))
					{
						if (!func(item))
						{
							return -8;
						}
						continue;
					}
					func2(item, text, arg3: false);
				}
				if (File.Exists(text2))
				{
					if (bCheckSource_ && pMgr_.getFileMd5(text2) == item.destMd5_)
					{
						if (!func(item))
						{
							return -5;
						}
						continue;
					}
					File.Delete(text2);
				}
				string directoryName2 = Path.GetDirectoryName(text2);
				if (!Directory.Exists(directoryName2))
				{
					Directory.CreateDirectory(directoryName2);
				}
				try
				{
					File.Move(text, text2);
				}
				catch (IOException)
				{
					Debug.Log($"move {text} -> {text2} error");
					if (onError != null)
					{
						onError(item, -6);
					}
					return -7;
				}
				if (!func(item))
				{
					return -8;
				}
			}
			else if (item.type_ == "del")
			{
				File.Delete(text2);
				if (!func(item))
				{
					return -9;
				}
			}
		}
		return 0;
	}
}
