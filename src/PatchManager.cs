using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using LitJson;
using UnityEngine;

public class PatchManager
{
	private struct LocalMd5
	{
		public bool isInApk;

		public string md5;
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void PercentCallback(float percent, string info);

	public string patchRootDir_;

	public string resourceRootDir_;

	public string patchRootUrl_;

	public string localPath_;

	public JsonData remoteConfig_;

	private int curPatchIdx_;

	private int curDownloadIdx_;

	private int remoteVersion_;

	private float downloadTime_;

	private long curByteReceive_;

	private long allDownSize_;

	private long perCurByteReceive_ = -1L;

	private long curByteTotal_;

	private double perSpeed;

	private long allBytes_;

	private float startPatchTime_;

	private float lastTick_;

	private string errInfo_;

	private List<DownloadFileInfo> toDownloadList_;

	private List<SplitDownLoader> splitDownLoaders_ = new List<SplitDownLoader>();

	private List<PatchInfo> toApplyPatchChain_;

	private LocalPathVersion pathVersion_;

	private PatchErrorCode errCode_;

	private DownloadFileInfo curApplyPatch_;

	private DownloadFileInfo curMissFullInfo_;

	private float curPatchPercent_;

	private PatchState state_;

	private HttpWebRequestThreadHandler currHttpWebRequestThreadHandler_;

	private Dictionary<string, LocalMd5> localDownloadMd5_;

	private string lastCheckLocalFileMd5_;

	private bool gotoCancel_;

	private int localDownloadFileCnt;

	public Action<string> startDownload_;

	public Action<string, bool> patchFinish_;

	public Action<string, int, int, long, long, string, double, long, long, int> onDownloadProgress_;

	public Action<string, bool, float> onUpdateTips_;

	private Task md5TaskCalc_;

	private int curRetryCnt_;

	private PatchThread pPatchThread_;

	private static PatchManager mInstance = new PatchManager();

	public static readonly object locker = new object();

	private bool isClose_;

	public static PatchManager Instance => mInstance;

	public PatchManager()
	{
		mInstance = this;
		toApplyPatchChain_ = new List<PatchInfo>();
		toDownloadList_ = new List<DownloadFileInfo>();
		localDownloadMd5_ = new Dictionary<string, LocalMd5>();
		curRetryCnt_ = 0;
	}

	public void Close()
	{
		mInstance = null;
		isClose_ = true;
		if (md5TaskCalc_ != null)
		{
			md5TaskCalc_.Wait();
		}
		pPatchThread_?.Close();
		startDownload_ = null;
		onDownloadProgress_ = null;
		onUpdateTips_ = null;
		patchFinish_ = null;
		Debug.Log("PatchManager Close");
	}

	public void AddDownLoader(SplitDownLoader downloader)
	{
		splitDownLoaders_.Add(downloader);
	}

	public void reset()
	{
		state_ = PatchState.PatchStateNone;
		curPatchIdx_ = 0;
		curDownloadIdx_ = 0;
		errCode_ = PatchErrorCode.PatchErrorSuccess;
		remoteVersion_ = 0;
		downloadTime_ = 0f;
		curByteReceive_ = 0L;
		perCurByteReceive_ = -1L;
		perSpeed = 0.0;
		curByteTotal_ = 0L;
		allBytes_ = 0L;
		curApplyPatch_ = new DownloadFileInfo();
		lastTick_ = 0f;
		startPatchTime_ = 0f;
		pathVersion_.reset();
		errInfo_ = "";
		toApplyPatchChain_.Clear();
		toDownloadList_.Clear();
		splitDownLoaders_.Clear();
	}

	public bool isApkAssetBundle(DownloadFileInfo downloadFileInfo)
	{
		if (localDownloadMd5_.TryGetValue(downloadFileInfo.name_, out var value))
		{
			return value.md5.ToLower() == downloadFileInfo.md5_.ToLower();
		}
		return false;
	}

	public bool isApkAssetBundle(string fileName, string destMd5)
	{
		if (localDownloadMd5_.TryGetValue(fileName, out var value))
		{
			return value.md5.ToLower() == destMd5.ToLower();
		}
		return false;
	}

	public string GetLocalFileMd5(string filePath)
	{
		if (localDownloadMd5_.TryGetValue(filePath, out var value))
		{
			return value.md5;
		}
		return getFileMd5(filePath);
	}

	public string getFileMd5(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return "";
		}
		using MD5 mD = MD5.Create();
		using FileStream fileStream = File.OpenRead(filePath);
		byte[] array = new byte[4096];
		int inputCount;
		while ((inputCount = fileStream.Read(array, 0, array.Length)) > 0)
		{
			mD.TransformBlock(array, 0, inputCount, null, 0);
		}
		mD.TransformFinalBlock(array, 0, 0);
		return BitConverter.ToString(mD.Hash).Replace("-", "").ToLowerInvariant();
	}

	public MD5 GetFileMd5(string filePath, bool isFinal = true)
	{
		MD5 mD = MD5.Create();
		if (File.Exists(filePath))
		{
			using FileStream fileStream = File.OpenRead(filePath);
			byte[] array = new byte[4096];
			int inputCount;
			while ((inputCount = fileStream.Read(array, 0, array.Length)) > 0)
			{
				mD.TransformBlock(array, 0, inputCount, null, 0);
			}
			if (isFinal)
			{
				mD.TransformFinalBlock(array, 0, 0);
			}
		}
		return mD;
	}

	public void ParseLocal(string localVersionText)
	{
		Debug.Log("Parse Local : " + localVersionText);
		localDownloadMd5_.Clear();
		string[] array = localVersionText.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(' ');
			if (array2 != null && array2.Length >= 2)
			{
				string text = array2[0].Trim();
				string srcmd = array2[1].Trim();
				addLocalDownloadFileMd5(text, text, srcmd, isApk: true);
			}
		}
	}

	public void Update()
	{
		foreach (SplitDownLoader item in splitDownLoaders_)
		{
			if (item.Update())
			{
				splitDownLoaders_.Remove(item);
				break;
			}
		}
		updateState();
		if (md5TaskCalc_ != null && md5TaskCalc_.IsCompleted)
		{
			md5TaskCalc_ = null;
			Debug.Log($"find had down file count: {localDownloadMd5_.Count}");
			curDownloadIdx_ = -1;
			SwitchState(PatchState.PatchStateDownloadFileList);
			MoveNextDownloadFile(lastSuccess: true);
		}
	}

	private void OnDownloadProgress(int allFileCnt, int curFileIdx, long sumFileSize, long downloadFileSize, string downFileName, double speed, long curDownSize, long curFileSize)
	{
		if (onDownloadProgress_ != null)
		{
			onDownloadProgress_(localPath_, allFileCnt, curFileIdx, sumFileSize, downloadFileSize, downFileName, speed, curDownSize, curFileSize, curRetryCnt_);
		}
	}

	private void MoveNextDownloadFile(bool lastSuccess)
	{
		if (gotoCancel_)
		{
			onError(PatchErrorCode.PatchErrorCancel, "已暂停");
			return;
		}
		if (lastSuccess)
		{
			curRetryCnt_ = 0;
		}
		else
		{
			curRetryCnt_++;
		}
		curByteTotal_ = 0L;
		curByteReceive_ = 0L;
		curDownloadIdx_++;
		if (curDownloadIdx_ >= toDownloadList_.Count)
		{
			OnDownloadProgress(toDownloadList_.Count, curDownloadIdx_, allBytes_, allDownSize_, "", 0.0, curByteReceive_, curByteTotal_);
			Debug.Log("finish download all patch file list");
			applyPatchList(bCheckSource: false, remoteVersion_);
			return;
		}
		Debug.Log("MoveNextDownloadFile " + toDownloadList_[curDownloadIdx_].name_);
		if (toDownloadList_[curDownloadIdx_].type_ == "del" || toDownloadList_[curDownloadIdx_].skip_)
		{
			MoveNextDownloadFile(lastSuccess: true);
			return;
		}
		string svPath = getPatchHome() + "/" + toDownloadList_[curDownloadIdx_].path_ + "/" + toDownloadList_[curDownloadIdx_].name_;
		curByteTotal_ = toDownloadList_[curDownloadIdx_].size_;
		Action<bool> callBack = delegate(bool bSucceeded)
		{
			if (bSucceeded)
			{
				string item = toDownloadList_[curDownloadIdx_].path_ + "/" + toDownloadList_[curDownloadIdx_].name_;
				if (!pathVersion_.downfileList_.Contains(item))
				{
					pathVersion_.downfileList_.Add(item);
					pathVersion_.downSize_ += toDownloadList_[curDownloadIdx_].size_;
					writeVersion();
				}
				allDownSize_ += curByteTotal_;
				perCurByteReceive_ = -1L;
				curRetryCnt_ = 0;
				MoveNextDownloadFile(lastSuccess: true);
			}
			else
			{
				curDownloadIdx_--;
				perCurByteReceive_ = -1L;
				MoveNextDownloadFile(lastSuccess: false);
			}
		};
		Action<long, long> downProgress = delegate(long startRange, long size)
		{
			if (perCurByteReceive_ == -1)
			{
				perCurByteReceive_ = startRange;
			}
			curByteReceive_ = size;
		};
		downloadTime_ = Time.realtimeSinceStartup;
		RequestDownLoadPatch(svPath, toDownloadList_[curDownloadIdx_], downProgress, callBack);
	}

	public static void RequestDownLoadPatch(string svPath, DownloadFileInfo fullinfo, Action<long, long> downProgress, Action<bool> callBack)
	{
		long startRange = 0L;
		if (Instance.isApkAssetBundle(fullinfo))
		{
			Debug.Log($"download file size same,  md5 is same: {svPath}, skip it,in APK");
			callBack(obj: true);
			return;
		}
		string oldSvrPath = svPath;
		string url = Instance.patchRootUrl_ + "/" + fullinfo.path_ + "/" + fullinfo.name_;
		bool isRequestAPKResource = false;
		string targetMd5 = fullinfo.md5_;
		if (fullinfo.type_ == "diff")
		{
			string text = Instance.resourceRootDir_ + "/" + fullinfo.name_;
			if (Instance.isApkAssetBundle(fullinfo.name_, fullinfo.destMd5_))
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				Debug.Log($"download file size same,  md5 is same: {svPath}, skip it,in APK");
				callBack(obj: true);
				return;
			}
			if (Instance.isApkAssetBundle(fullinfo.name_, fullinfo.srcMd5_))
			{
				if (File.Exists(text) && Instance.GetLocalFileMd5(text) != fullinfo.srcMd5_)
				{
					File.Delete(text);
				}
				if (!File.Exists(text))
				{
					url = Path.Combine(Application.streamingAssetsPath, fullinfo.name_);
					isRequestAPKResource = true;
					svPath = text;
					targetMd5 = fullinfo.srcMd5_;
				}
			}
		}
		if (File.Exists(svPath))
		{
			FileInfo fileInfo = new FileInfo(svPath);
			startRange = fileInfo.Length;
			if (startRange == fullinfo.size_)
			{
				if (Instance.GetLocalFileMd5(svPath) == fullinfo.md5_)
				{
					Debug.Log($"download file size same,  md5 is same: {svPath}, skip it");
					callBack(obj: true);
					return;
				}
				Debug.Log($"download file size same, but md5 is different: {svPath}, delete it");
				File.Delete(svPath);
				startRange = 0L;
			}
			else if (startRange > fullinfo.size_)
			{
				Debug.Log($"download file size larger than local file size: {svPath}, delete it");
				File.Delete(svPath);
				startRange = 0L;
			}
		}
		string directoryName = Path.GetDirectoryName(svPath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (0 == 0)
		{
			long downSize = startRange;
			MD5 pHash = Instance.GetFileMd5(svPath, isFinal: false);
			FileStream pWriteFile = new FileStream(svPath, FileMode.Append, FileAccess.Write);
			if (pWriteFile == null)
			{
				Debug.Log("open file error " + svPath);
				callBack(obj: false);
				return;
			}
			Action<string, string, bool> finishCb = delegate(string text4, string content, bool bSucceeded)
			{
				Debug.Log("XXX Close File " + svPath);
				pWriteFile.Flush(flushToDisk: true);
				pWriteFile.Close();
				pWriteFile.Dispose();
				if (!HttpRequestManager.Instance.IsNetworkError)
				{
					if (!bSucceeded)
					{
						Debug.Log($"download:{svPath} error");
						callBack(obj: false);
					}
					else
					{
						string text2 = svPath;
						byte[] inputBuffer = new byte[4096];
						pHash.TransformFinalBlock(inputBuffer, 0, 0);
						string text3 = BitConverter.ToString(pHash.Hash).Replace("-", "").ToLowerInvariant();
						if (text3 != targetMd5)
						{
							Debug.Log($"download file {text2} retry. md5 error {text3} -> {targetMd5}");
							File.Delete(text2);
							callBack(obj: false);
						}
						else if (isRequestAPKResource)
						{
							Instance.addLocalDownloadFileMd5(svPath, svPath, text3, isApk: true);
							RequestDownLoadPatch(oldSvrPath, fullinfo, downProgress, callBack);
						}
						else
						{
							callBack(obj: true);
						}
					}
				}
			};
			Action<byte[], int> rawDataCb = delegate(byte[] data, int size)
			{
				long num = downSize / 8388608;
				downSize += size;
				pWriteFile.Write(data, 0, size);
				downProgress(startRange, downSize);
				long num2 = downSize / 8388608;
				if (num != num2)
				{
					pWriteFile.Flush(flushToDisk: true);
				}
				pHash.TransformBlock(data, 0, size, null, 0);
			};
			if (ResUpdate.IsMainThread)
			{
				HttpRequestManager.Instance.RequestHttp(url, finishCb, rawDataCb, startRange, 0L);
			}
			else
			{
				HttpRequestManager.Instance.RequestHttpAsync(url, finishCb, rawDataCb, startRange, 0L);
			}
		}
		else
		{
			_003C_003Ec__DisplayClass56_0 _003C_003Ec__DisplayClass56_;
			SplitDownLoader splitDownLoader = new SplitDownLoader(_003C_003Ec__DisplayClass56_.svPath, _003C_003Ec__DisplayClass56_.fullinfo, _003C_003Ec__DisplayClass56_.downProgress, _003C_003Ec__DisplayClass56_.callBack);
			splitDownLoader.Begin();
			Instance.AddDownLoader(splitDownLoader);
		}
	}

	private void SetConfig(string patchUrl, string patchRootDir, string resourceRootDir)
	{
		patchRootUrl_ = patchUrl;
		patchRootDir_ = patchRootDir;
		resourceRootDir_ = resourceRootDir;
	}

	public void updatePath(string path, JsonData remoteConfig, string rootUrl, string rootPatch, string rootRes)
	{
		reset();
		localPath_ = path;
		remoteConfig_ = remoteConfig;
		patchRootUrl_ = rootUrl;
		patchRootDir_ = rootPatch;
		resourceRootDir_ = rootRes;
		if (startDownload_ != null)
		{
			startDownload_(path);
		}
		Start();
	}

	private void Start()
	{
		startPatchTime_ = Time.realtimeSinceStartup;
		SwitchState(PatchState.PatchStateInit);
	}

	private void SwitchState(PatchState state)
	{
		PatchState patchState = state_;
		if (gotoCancel_)
		{
			state_ = PatchState.PatchStateError;
		}
		else
		{
			state_ = state;
		}
		Debug.Log($"switch state {patchState} to {state}");
	}

	private void Clean()
	{
		Directory.Delete(getPatchHome(), recursive: true);
		toApplyPatchChain_.Clear();
		toDownloadList_.Clear();
		remoteVersion_ = 0;
		curByteReceive_ = 0L;
		curByteTotal_ = 0L;
		allBytes_ = 0L;
		allDownSize_ = 0L;
		SwitchState(PatchState.PatchStateFinish);
	}

	private void SetUpdateInfo(string info, bool apply = false, float progress = 0f)
	{
		if (onUpdateTips_ != null)
		{
			onUpdateTips_(info, apply, progress);
		}
	}

	private string getLastLocalDownloadFileMd5()
	{
		return lastCheckLocalFileMd5_;
	}

	public static string formatBytes(double bytes)
	{
		string text;
		if (bytes < 1024.0)
		{
			text = "B";
		}
		else if (bytes < 1048576.0)
		{
			bytes /= 1024.0;
			text = "KB";
		}
		else if (bytes < 1073741824.0)
		{
			bytes /= 1048576.0;
			text = "MB";
		}
		else
		{
			bytes /= 1073741824.0;
			text = "GB";
		}
		return $"{bytes:N2}" + text;
	}

	public bool IsFinished()
	{
		return state_ == PatchState.PatchStateDone;
	}

	private void updateState()
	{
		switch (state_)
		{
		case PatchState.PatchStateInit:
			initLocalVersion();
			SetUpdateInfo($"检测更新:本地版本号:{pathVersion_.version_}");
			break;
		case PatchState.PatchStateCheckPatchInfo:
			SetUpdateInfo($"检测更新:本地版本号:{pathVersion_.version_}");
			break;
		case PatchState.PatchStateLoadPatchList:
		{
			string text = "";
			for (int i = 0; i < toApplyPatchChain_.Count; i++)
			{
				if (i != 0)
				{
					text += ",";
				}
				text += toApplyPatchChain_[i].version_;
			}
			SetUpdateInfo($"获取补丁文件列表:{text}");
			break;
		}
		case PatchState.PatchStateCheckLocalDownloadFile:
			SetUpdateInfo($"本地文件校验[{localDownloadFileCnt}]... {getLastLocalDownloadFileMd5()}");
			break;
		case PatchState.PatchStateDownloadFileList:
		{
			int count = toDownloadList_.Count;
			string fileName = Path.GetFileName(toDownloadList_[curDownloadIdx_].name_);
			string downFileName = toDownloadList_[curDownloadIdx_].path_ + " ... " + fileName;
			double speed = perSpeed;
			float num2 = Time.realtimeSinceStartup - downloadTime_;
			if (num2 > 1f && perCurByteReceive_ != -1)
			{
				speed = (float)(curByteReceive_ - perCurByteReceive_) / num2;
				perCurByteReceive_ = curByteReceive_;
				downloadTime_ = Time.realtimeSinceStartup;
				perSpeed = speed;
			}
			OnDownloadProgress(count, curDownloadIdx_, allBytes_, allDownSize_, downFileName, speed, curByteReceive_, curByteTotal_);
			SetUpdateInfo($"本地版本:{pathVersion_.version_} 最新版本:{remoteVersion_}");
			break;
		}
		case PatchState.PatchStateClean:
			Clean();
			SetUpdateInfo("清理本地缓存...");
			break;
		case PatchState.PatchStateApplyPatch:
		{
			long num = 0L;
			DownloadFileInfo downloadFileInfo = curApplyPatch_;
			DownloadFileInfo downloadFileInfo2 = curMissFullInfo_;
			if (pPatchThread_ != null)
			{
				num = pPatchThread_.curDownBytes();
			}
			if (downloadFileInfo2 == null || downloadFileInfo2.name_ == null || downloadFileInfo2.name_.Length == 0)
			{
				SetUpdateInfo($"安装补丁文件:{downloadFileInfo.name_} {downloadFileInfo.type_} [{curPatchPercent_ * 100f}%]", apply: true, curPatchPercent_);
			}
			else
			{
				SetUpdateInfo($"下载缺失文件:{curMissFullInfo_.name_} {formatBytes(num)}/{formatBytes(curMissFullInfo_.size_)}");
			}
			break;
		}
		case PatchState.PatchStateFinish:
			SetUpdateInfo("更新完成.");
			SwitchState(PatchState.PatchStateDone);
			if (patchFinish_ != null)
			{
				patchFinish_(localPath_, arg2: false);
			}
			break;
		case PatchState.PatchStateError:
			SetUpdateInfo($"更新出错:{errInfo_}");
			if (gotoCancel_)
			{
				gotoCancel_ = false;
				SwitchState(PatchState.PatchStateDone);
				if (patchFinish_ != null)
				{
					patchFinish_(localPath_, arg2: true);
				}
			}
			break;
		case PatchState.PatchStateNone:
		case PatchState.PatchStateDone:
			break;
		}
	}

	private string getLocalHome()
	{
		return resourceRootDir_ + localPath_;
	}

	private string getPatchHome()
	{
		return patchRootDir_ + localPath_;
	}

	public static string LoadFileToString(string path)
	{
		string result = null;
		if (!File.Exists(path))
		{
			return null;
		}
		using (FileStream fileStream = new FileStream(path, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			if (fileStream != null)
			{
				try
				{
					result = binaryReader.ReadString();
					binaryReader.Close();
					fileStream.Close();
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		return result;
	}

	private void loadVersion()
	{
		string text = LoadFileToString(getLocalHome() + "/localversion.json");
		if (text != null && text.Length != 0)
		{
			JsonData jsonData = JsonMapper.ToObject(text);
			if (jsonData != null)
			{
				pathVersion_.fromJsonObj(jsonData);
			}
		}
	}

	private string GetPatchChainPath()
	{
		return getPatchHome() + "/patchchain.json";
	}

	private void loadPatchChain()
	{
		string text = LoadFileToString(GetPatchChainPath());
		JsonData jsonData = null;
		if (text != null && text.Length != 0)
		{
			JsonData jsonData2 = JsonMapper.ToObject(text);
			if (jsonData2 != null)
			{
				jsonData = jsonData2["chain_list"];
			}
		}
		toApplyPatchChain_.Clear();
		if (jsonData == null || !jsonData.IsArray)
		{
			return;
		}
		try
		{
			foreach (object item in (IEnumerable)jsonData)
			{
				JsonData jsonData3 = item as JsonData;
				PatchInfo patchInfo = new PatchInfo();
				patchInfo.preVersion_ = (int)jsonData3["preVersion"];
				patchInfo.path_ = (string)jsonData3["path"];
				if (jsonData3.ContainsKey("size"))
				{
					patchInfo.size_ = (long)jsonData3["size"];
				}
				patchInfo.version_ = (int)jsonData3["version"];
				foreach (object item2 in (IEnumerable)jsonData3["files"])
				{
					DownloadFileInfo downloadFileInfo = new DownloadFileInfo();
					downloadFileInfo.fromJsonObj(item2 as JsonData);
					patchInfo.files_.Add(downloadFileInfo);
				}
				toApplyPatchChain_.Add(patchInfo);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			toApplyPatchChain_.Clear();
			pathVersion_.isStartPatch_ = false;
		}
	}

	private Dictionary<int, PatchInfo> toPatchInfoMap(JsonData jsonObj, bool isFull)
	{
		Dictionary<int, PatchInfo> dictionary = new Dictionary<int, PatchInfo>();
		if (isFull && jsonObj.ContainsKey("fullversion"))
		{
			JsonData jsonData = jsonObj["fullversion"];
			PatchInfo patchInfo = new PatchInfo();
			if (jsonData.ContainsKey("version"))
			{
				patchInfo.version_ = (int)jsonData["version"];
			}
			if (jsonData.ContainsKey("preversion"))
			{
				patchInfo.preVersion_ = (int)jsonData["preversion"];
			}
			if (jsonData.ContainsKey("path"))
			{
				patchInfo.path_ = (string)jsonData["path"];
			}
			if (jsonData.ContainsKey("size"))
			{
				patchInfo.size_ = (long)jsonData["size"];
			}
			dictionary[patchInfo.version_] = patchInfo;
			return dictionary;
		}
		if (jsonObj.ContainsKey("patchversion"))
		{
			JsonData jsonData2 = jsonObj["patchversion"];
			if (jsonData2 != null)
			{
				foreach (string key in jsonData2.Keys)
				{
					PatchInfo patchInfo2 = new PatchInfo();
					JsonData jsonData3 = jsonData2[key];
					patchInfo2.version_ = (int)jsonData3["version"];
					patchInfo2.preVersion_ = (int)jsonData3["preversion"];
					patchInfo2.path_ = (string)jsonData3["path"];
					if (jsonData3.ContainsKey("size"))
					{
						patchInfo2.size_ = (long)jsonData3["size"];
					}
					dictionary[patchInfo2.version_] = patchInfo2;
				}
			}
		}
		return dictionary;
	}

	private List<PatchInfo> findPatchChain(JsonData patchConfig, int versionNum, bool bFindFull, ref int nRet)
	{
		List<PatchInfo> list = new List<PatchInfo>();
		Dictionary<int, PatchInfo> dictionary = toPatchInfoMap(patchConfig, bFindFull);
		nRet = 0;
		if (dictionary.Count == 0)
		{
			Debug.Log("patchList = 0, exit");
			if (bFindFull)
			{
				nRet = 1;
			}
			else
			{
				nRet = 0;
			}
			return list;
		}
		PatchInfo patchInfo = dictionary.First().Value;
		remoteVersion_ = patchInfo.version_;
		bool flag = true;
		if (versionNum < patchInfo.version_)
		{
			Debug.Log($"start find patch chain {pathVersion_.version_} to {remoteVersion_}");
			while (true)
			{
				if (patchInfo.version_ <= versionNum)
				{
					flag = false;
					Debug.Log($"cant version error {patchInfo.version_} -> {versionNum}");
					break;
				}
				list.Add(patchInfo);
				if (patchInfo.preVersion_ == versionNum)
				{
					break;
				}
				if (patchInfo.preVersion_ == 0)
				{
					flag = true;
					Debug.Log($"get patch chain from {pathVersion_.version_} -> {remoteVersion_}");
					break;
				}
				if (!dictionary.ContainsKey(patchInfo.preVersion_))
				{
					flag = false;
					Debug.Log($"cant get patch version {patchInfo.preVersion_}");
					break;
				}
				patchInfo = dictionary[patchInfo.preVersion_];
			}
		}
		else
		{
			Debug.Log($"skip patch chain {pathVersion_.version_} -> {remoteVersion_}");
		}
		if (flag)
		{
			foreach (PatchInfo item in list)
			{
				Debug.Log($"patch chain: {item.version_} {item.preVersion_} {item.path_}");
			}
		}
		else
		{
			if (!bFindFull)
			{
				return findPatchChain(patchConfig, 0, bFindFull: true, ref nRet);
			}
			nRet = 2;
		}
		return list;
	}

	private void OptimizeApplyPatchChain()
	{
		for (int i = 0; i < toApplyPatchChain_.Count; i++)
		{
			foreach (DownloadFileInfo item in toApplyPatchChain_[i].files_)
			{
				if (!(item.type_ == "add") && !(item.type_ == "diff"))
				{
					continue;
				}
				for (int j = i + 1; j < toApplyPatchChain_.Count; j++)
				{
					bool flag = false;
					foreach (DownloadFileInfo item2 in toApplyPatchChain_[j].files_)
					{
						if (!(item2.type_ != "del") && item.name_ == item2.name_)
						{
							item.hadPatch_ = true;
							item.skip_ = true;
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
	}

	private void onUpdateRemotePatchConfig(JsonData patchConfig)
	{
		string arg = patchConfig.ToJson();
		Debug.Log($"onUpdateRemotePatchConfig: {arg}");
		int version_ = pathVersion_.version_;
		int nRet = 0;
		toApplyPatchChain_ = findPatchChain(patchConfig, version_, version_ == 0, ref nRet);
		if (nRet != 0)
		{
			onError(PatchErrorCode.PatchErrorChain, "补丁链校验失败");
			return;
		}
		if (toApplyPatchChain_.Count == 0)
		{
			SwitchState(PatchState.PatchStateFinish);
			return;
		}
		SwitchState(PatchState.PatchStateLoadPatchList);
		if (toApplyPatchChain_.Count == 1 && toApplyPatchChain_[0].preVersion_ == 0)
		{
			pathVersion_.version_ = 0;
			writeVersion();
		}
		if (version_ == 0 && toApplyPatchChain_.Count == 1)
		{
			List<PatchInfo> list = findPatchChain(patchConfig, toApplyPatchChain_[0].version_, bFindFull: false, ref nRet);
			if (list != null && list.Count > 0)
			{
				list.Add(toApplyPatchChain_[0]);
				toApplyPatchChain_ = list;
			}
		}
		allBytes_ = 0L;
		foreach (PatchInfo item in toApplyPatchChain_)
		{
			allBytes_ += item.size_;
		}
		long num = allBytes_ - pathVersion_.downSize_;
		string message = $"资源更新{formatBytes(num)}，是否下载?";
		if (version_ != 0 && toApplyPatchChain_.Count > 0)
		{
			ResUpdate.Instance.ShowMessageBox(message, "确定", delegate
			{
				RequireAllDownloadFileList();
			}, "跳过更新", delegate
			{
				ResUpdate.Instance.patchFinish();
			});
		}
		else
		{
			ResUpdate.Instance.ShowMessageBox(message, "确定", delegate
			{
				RequireAllDownloadFileList();
			}, "取消", delegate
			{
				Application.Quit();
			});
		}
	}

	private void RequireAllDownloadFileList()
	{
		curPatchIdx_ = -1;
		MoveNextLoadFileList();
	}

	private void addLocalDownloadFileMd5(string filename, string shortfileName, string srcmd5, bool isApk = false)
	{
		localDownloadMd5_[filename] = new LocalMd5
		{
			isInApk = isApk,
			md5 = srcmd5
		};
		Debug.Log($"addLocalDownloadFileMd5: {filename} {srcmd5}");
		localDownloadFileCnt = localDownloadMd5_.Count;
		lock (locker)
		{
			lastCheckLocalFileMd5_ = shortfileName;
		}
	}

	private void CheckLocalDownloadFile()
	{
		SwitchState(PatchState.PatchStateCheckLocalDownloadFile);
		lastCheckLocalFileMd5_ = null;
		localDownloadFileCnt = 0;
		Debug.Log($"CheckLocalDownloadFile {toDownloadList_.Count}");
		md5TaskCalc_ = Task.Run(delegate
		{
			foreach (DownloadFileInfo item in toDownloadList_)
			{
				if (isClose_)
				{
					break;
				}
				if (!(item.type_ == "del"))
				{
					string text = getPatchHome() + "/" + item.path_ + "/" + item.name_;
					if (File.Exists(text) && new FileInfo(text).Length == item.size_)
					{
						string fileMd = getFileMd5(text);
						string shortfileName = item.path_ + "/" + item.name_;
						addLocalDownloadFileMd5(text, shortfileName, fileMd);
					}
				}
			}
		});
	}

	private bool FilterPath(string path)
	{
		return path.Contains(localPath_);
	}

	private void addDownloadList(JsonData jsonObj, string parentUrl, string path)
	{
		foreach (object item in (IEnumerable)jsonObj["filelist"])
		{
			JsonData jsonObj2 = item as JsonData;
			DownloadFileInfo downloadFileInfo = new DownloadFileInfo();
			downloadFileInfo.fromJsonObj(jsonObj2);
			downloadFileInfo.path_ = path;
			if (!FilterPath(downloadFileInfo.name_))
			{
				Debug.Log(string.Format("filter path: {0} fail, skip", path + "/" + downloadFileInfo.name_));
				continue;
			}
			_ = downloadFileInfo.name_;
			toDownloadList_.Add(downloadFileInfo);
			toApplyPatchChain_[curPatchIdx_].files_.Add(downloadFileInfo);
		}
	}

	private void MoveNextLoadFileList()
	{
		if (gotoCancel_)
		{
			onError(PatchErrorCode.PatchErrorCancel, "已暂停");
			return;
		}
		curPatchIdx_++;
		if (curPatchIdx_ >= toApplyPatchChain_.Count)
		{
			Debug.Log("finish get patch file list");
			CheckLocalDownloadFile();
			return;
		}
		Action<string, string, bool> finishCb = delegate(string url, string content, bool bSucceeded)
		{
			if (!bSucceeded)
			{
				Debug.Log($"download {url} error");
				onError(PatchErrorCode.PatchErrorDownload, $"{url} 下载失败");
			}
			else
			{
				JsonData jsonData = JsonMapper.ToObject(content);
				if (jsonData == null)
				{
					onError(PatchErrorCode.PatchErrorJson, $"{url} 配置解析失败");
				}
				else
				{
					addDownloadList(jsonData, patchRootUrl_, toApplyPatchChain_[curPatchIdx_].path_);
					MoveNextLoadFileList();
				}
			}
		};
		HttpRequestManager.Instance.RequestHttp(patchRootUrl_ + "/" + toApplyPatchChain_[curPatchIdx_].path_ + "/patchfiles.json", finishCb, null, 0L, 0L);
	}

	private void CheckPatchInfo()
	{
		SwitchState(PatchState.PatchStateCheckPatchInfo);
		onUpdateRemotePatchConfig(remoteConfig_);
	}

	private void initLocalVersion()
	{
		loadVersion();
		loadPatchChain();
		if (pathVersion_.isStartPatch_)
		{
			remoteVersion_ = pathVersion_.remoteVersion_;
			applyPatchList(bCheckSource: true, remoteVersion_);
		}
		else
		{
			CheckPatchInfo();
		}
	}

	public static bool writeFile(string fileName, string content)
	{
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		string directoryName = Path.GetDirectoryName(fileName);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			if (fileStream != null)
			{
				binaryWriter.Write(content);
				binaryWriter.Flush();
				fileStream.Flush(flushToDisk: true);
				binaryWriter.Close();
				fileStream.Close();
				return true;
			}
		}
		return false;
	}

	private void writeVersion()
	{
		string text = getLocalHome() + "/localversion.json";
		string content = pathVersion_.toJsonObj().ToJson();
		if (!writeFile(text, content))
		{
			onError(PatchErrorCode.PatchErrorWriteFile, $"{text} 写入失败");
		}
	}

	public bool savePatchChain(List<PatchInfo> patchChain)
	{
		JsonData jsonData = new JsonData();
		foreach (PatchInfo item in patchChain)
		{
			JsonData jsonData2 = new JsonData();
			jsonData2["preVersion"] = item.preVersion_;
			jsonData2["path"] = item.path_;
			jsonData2["version"] = item.version_;
			JsonData jsonData3 = new JsonData();
			foreach (DownloadFileInfo item2 in item.files_)
			{
				jsonData3.Add(item2.toJsonObj());
			}
			jsonData2["files"] = jsonData3;
			jsonData.Add(jsonData2);
		}
		JsonData jsonData4 = new JsonData();
		jsonData4["chain_list"] = jsonData;
		string patchChainPath = GetPatchChainPath();
		string content = jsonData4.ToJson();
		if (!writeFile(patchChainPath, content))
		{
			return false;
		}
		return true;
	}

	public void SetPercent(float percent)
	{
		curPatchPercent_ = percent;
	}

	private void applyPatchList(bool bCheckSource, int remoteVersion)
	{
		_ = Time.realtimeSinceStartup;
		SwitchState(PatchState.PatchStateApplyPatch);
		pathVersion_.isStartPatch_ = true;
		pathVersion_.remoteVersion_ = remoteVersion_;
		pathVersion_.downSize_ = 0L;
		pathVersion_.downfileList_.Clear();
		writeVersion();
		if (pPatchThread_ != null)
		{
			pPatchThread_ = null;
		}
		if (!savePatchChain(toApplyPatchChain_))
		{
			onError(PatchErrorCode.PatchErrorWriteFile, string.Format("{0} 写入失败", "patchchain.json"));
			return;
		}
		pPatchThread_ = new PatchThread(toApplyPatchChain_, getPatchHome(), resourceRootDir_, bCheckSource, this);
		pPatchThread_.onError = delegate(DownloadFileInfo info, int errCode)
		{
			onError(PatchErrorCode.PatchErrorApplyPatch, $"补丁{info.name_} {info.type_}失败 {errCode}");
		};
		pPatchThread_.startPatch = delegate(DownloadFileInfo info)
		{
			curApplyPatch_ = info;
			curPatchPercent_ = 0f;
		};
		pPatchThread_.patchProgress_ = delegate(float percent)
		{
			SetPercent(percent);
		};
		pPatchThread_.startDownFullPak = delegate(DownloadFileInfo info, bool bStart)
		{
			curMissFullInfo_ = info;
			if (!bStart)
			{
				curMissFullInfo_ = new DownloadFileInfo();
			}
		};
		pPatchThread_.doneOnePatch = delegate(DownloadFileInfo info)
		{
			string name_ = info.name_;
			name_ = name_.Replace("_patch", "");
			if (info.type_ == "del")
			{
				pathVersion_.removeFileName(name_);
			}
			else
			{
				new JsonData
				{
					["name"] = name_,
					["md5"] = info.md5_
				};
				pathVersion_.addFileName(name_, info.md5_);
			}
		};
		pPatchThread_.allDone = delegate
		{
			pathVersion_.isStartPatch_ = false;
			pathVersion_.version_ = pathVersion_.remoteVersion_;
			pathVersion_.remoteVersion_ = 0;
			pathVersion_.downSize_ = 0L;
			writeVersion();
			if (errCode_ == PatchErrorCode.PatchErrorSuccess)
			{
				SwitchState(PatchState.PatchStateClean);
			}
		};
		pPatchThread_.startThread();
	}

	private void onError(PatchErrorCode errCode, string errInfo)
	{
		errCode_ = errCode;
		errInfo_ = errInfo;
		SwitchState(PatchState.PatchStateError);
	}

	public void patchDirectory(string srcDir, string patchDir, string dstDir, Action<float, string> cbProgress)
	{
		try
		{
			if (!Directory.Exists(patchDir))
			{
				cbProgress(1f, "补丁应用成功");
				Directory.Delete(dstDir, recursive: true);
				return;
			}
			if (!Directory.Exists(dstDir))
			{
				Directory.CreateDirectory(dstDir);
			}
			if (!File.Exists(patchDir + "/patchfiles.json"))
			{
				cbProgress(1f, "补丁应用成功");
				Directory.Delete(dstDir, recursive: true);
				return;
			}
			JsonData jsonData = JsonMapper.ToObject(File.ReadAllText(patchDir + "/patchfiles.json"));
			JsonData jsonData2 = new JsonData();
			if (File.Exists(dstDir + "/filelist.json"))
			{
				jsonData2 = JsonMapper.ToObject(File.ReadAllText(dstDir + "/filelist.json"));
				Debug.Log("read json" + dstDir + "/filelist.json");
			}
			if (!jsonData2.ContainsKey("filelist"))
			{
				jsonData2["filelist"] = new JsonData();
			}
			jsonData2["version"] = jsonData["version"];
			int nCount = jsonData["filelist"].Count;
			int nDone = 0;
			bool flag = iscanAccess(srcDir);
			string text = srcDir;
			if (!flag)
			{
				text = Path.GetPathRoot(srcDir);
				if (!iscanAccess(text))
				{
					text += "PATH_TEMP";
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					if (!iscanAccess(text))
					{
						Debug.Log("Not Find Can Access Directory !!!!!!!!!!!!!!!!!!");
					}
				}
			}
			Debug.Log("workDir : " + text);
			foreach (JsonData item in (IEnumerable)jsonData["filelist"])
			{
				nDone++;
				Debug.Log("patch file" + item["name"].ToString() + " " + item["type"].ToString());
				string text2 = item["name"].ToString();
				string text3 = text2.Replace("_patch", "");
				string text4 = patchDir + "/" + text2;
				string text5 = srcDir + text3;
				string text6 = dstDir + "/" + text3;
				string text7 = "";
				if (jsonData2["filelist"].ContainsKey(text3))
				{
					text7 = jsonData2["filelist"][text3].ToString();
				}
				if (text7 == "")
				{
					text7 = getFileMd5(text6);
					Debug.Log("getFileMd5 " + text6 + " " + text7);
					if (text7 != "")
					{
						jsonData2["filelist"][text3] = text7.ToLower();
						saveJson(dstDir + "/filelist.json", jsonData2);
					}
				}
				if (item["type"].ToString() != "del" && text7 == item["destmd5"].ToString())
				{
					cbProgress((float)nDone * 1f / (float)nCount, "");
					continue;
				}
				string fileMd = getFileMd5(text4);
				string fileMd2 = getFileMd5(text5);
				text7 = text7.ToLower();
				fileMd = fileMd.ToLower();
				fileMd2 = fileMd2.ToLower();
				Debug.Log("patchFile md5 " + text4 + " " + fileMd);
				Debug.Log("srcFile md5 " + text5 + " " + fileMd2);
				Debug.Log("dstFile md5 " + text6 + " " + text7);
				if (item["type"].ToString() != "del")
				{
					if (fileMd != item["md5"].ToString())
					{
						Debug.Log("patch md5 error " + text3 + " " + fileMd + " " + item["md5"].ToString());
						cbProgress(0f, "补丁" + Path.GetFileNameWithoutExtension(text4) + "损坏，请检查完整性");
						return;
					}
					if (text7 == item["destmd5"].ToString())
					{
						Debug.Log("Patch file " + text6 + " sucess");
						cbProgress((float)nDone * 1f / (float)nCount, "");
						continue;
					}
					if (File.Exists(text6))
					{
						Debug.Log("del file " + text3 + " because md5 not match:" + text7);
						File.Delete(text6);
					}
				}
				string directoryName = Path.GetDirectoryName(text6);
				if (!Directory.Exists(directoryName))
				{
					Debug.Log("create dir " + directoryName);
					Directory.CreateDirectory(directoryName);
				}
				switch (item["type"].ToString())
				{
				case "add":
					File.Copy(text4, text6);
					jsonData2["filelist"][text3] = item["destmd5"];
					break;
				case "del":
					if (File.Exists(text6))
					{
						File.Delete(text6);
					}
					jsonData2["filelist"][text3] = item["destmd5"];
					break;
				case "diff":
				{
					if (fileMd2 != item["srcmd5"].ToString())
					{
						Debug.Log("File : " + text3 + " srcFileMd5 " + fileMd2 + " " + item["srcmd5"].ToString());
						cbProgress(0f, "源文件" + Path.GetFileNameWithoutExtension(text4) + "损坏，请检查完整性");
						return;
					}
					Debug.Log("applyPatch " + text3);
					IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate<PercentCallback>(delegate(float percent, string info)
					{
						cbProgress((float)nDone * 1f / (float)nCount, info);
						if (!string.IsNullOrEmpty(info))
						{
							Debug.LogError("applyPatch xxx :  " + info);
						}
					});
					if (flag)
					{
						Debug.Log("Begin Can Access");
						int num = applyPatch(text5, fileMd2, text4, text6, functionPointerForDelegate);
						if (num != 0)
						{
							Debug.LogError("applyPatch error " + num);
							return;
						}
					}
					else
					{
						Debug.Log("Begin Not Can Access");
						string text8 = text + "/Src" + Path.GetExtension(text4);
						string text9 = text + "/PatchSrc" + Path.GetExtension(text4);
						File.Copy(text5, text8, overwrite: true);
						File.Copy(text4, text9, overwrite: true);
						string text10 = text + "/Patch" + Path.GetExtension(text4);
						int num2 = applyPatch(text8, fileMd2, text9, text10, functionPointerForDelegate);
						new FileInfo(text9).IsReadOnly = false;
						new FileInfo(text8).IsReadOnly = false;
						File.Delete(text9);
						File.Delete(text8);
						if (num2 != 0)
						{
							File.Delete(text10);
							Debug.LogError("applyPatch error " + num2);
							return;
						}
						File.Move(text10, text6);
						new FileInfo(text6).IsReadOnly = false;
					}
					jsonData2["filelist"][text3] = item["destmd5"];
					break;
				}
				default:
					Debug.LogError("unknown type " + item["type"].ToString());
					break;
				}
				saveJson(dstDir + "/filelist.json", jsonData2);
				cbProgress((float)nDone * 1f / (float)nCount, "");
			}
			saveJson(dstDir + "/filelist.json", jsonData2);
			if (text.Contains("PATH_TEMP") && Directory.Exists(text))
			{
				Directory.Delete(text);
			}
		}
		catch (Exception ex)
		{
			Debug.Log("patchDirectory error " + ex.ToString());
		}
	}

	private void saveJson(string fileName, JsonData jsonData)
	{
		StringWriter stringWriter = new StringWriter();
		JsonWriter writer = new JsonWriter(stringWriter);
		jsonData.ToJson(writer);
		File.WriteAllText(fileName, stringWriter.ToString());
	}

	[DllImport("xdelta")]
	public static extern int applyPatch(string pSrcUTF8, string srcMd5, string localFilePatch, string tempFile, IntPtr patchProgress);

	[DllImport("xdelta")]
	public static extern bool iscanAccess(string pSrcUTF8);

	[DllImport("xdelta")]
	public static extern int Add(int a, int b);
}
