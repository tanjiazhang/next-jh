using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LitJson;
using UnityEngine;

public class DownloadResManager
{
	public enum State
	{
		UpdateNone,
		UpdateCheckHasCheckPoint,
		UpdateCheckPause
	}

	private const string RemotePatchList = "patchlist.json";

	private const string CdnConfig = "config_android.json";

	private string patchRootDir_;

	private string resourceRootDir_;

	private PatchManager patchMgr_;

	private bool hasCoreResFinish_;

	private State state_;

	public Dictionary<string, FDownloadPackInfo> downloadPackInfo_;

	private string patchRootUrl_;

	private JsonData remotePatchConfig_;

	private localDownloadInfo pLocalInfo_;

	public ResUpdate pNotifyWidget_;

	public DownloadResManager()
	{
		new HttpRequestManager();
		patchMgr_ = new PatchManager();
		patchMgr_.patchFinish_ = delegate(string str, bool success)
		{
			onDownloadFinish(str, success);
		};
		patchMgr_.startDownload_ = delegate(string str)
		{
			onStartDownload(str);
		};
		patchMgr_.onDownloadProgress_ = delegate(string checkpont, int allFileCnt, int curFileIdx, long sumFileSize, long downloadFileSize, string downFileName, double speed, long curDownSize, long curFileSize, int retryCnt)
		{
			onPatchDownloadProgress(checkpont, allFileCnt, curFileIdx, sumFileSize, downloadFileSize, downFileName, speed, curDownSize, curFileSize, retryCnt);
		};
		patchMgr_.onUpdateTips_ = delegate(string info, bool apply, float progress)
		{
			onPatchDownloadInfo(info, apply, progress);
		};
		state_ = State.UpdateNone;
		hasCoreResFinish_ = false;
		downloadPackInfo_ = new Dictionary<string, FDownloadPackInfo>();
	}

	public void Close()
	{
		if (PatchManager.Instance != null)
		{
			PatchManager.Instance.Close();
		}
		if (HttpRequestManager.Instance != null)
		{
			HttpRequestManager.Instance.Close();
		}
	}

	private void onPatchDownloadInfo(string info, bool apply = false, float progress = 0f)
	{
	}

	private void ShowMessage()
	{
	}

	private void onStartDownload(string checkpoint)
	{
		if (downloadPackInfo_.TryGetValue(checkpoint, out var value))
		{
			value.downloadState_ = DownloadPackState.DownloadPackStateDownload;
		}
	}

	private void onPatchDownloadProgress(string checkpont, int allFileCnt, int curFileIdx, long sumFileSize, long downloadFileSize, string downFileName, double speed, long curDownSize, long curFileSize, int retryCnt)
	{
		if (downloadPackInfo_.TryGetValue(checkpont, out var value))
		{
			value.totalCnt_ = sumFileSize;
			value.downCnt_ = downloadFileSize + curDownSize;
		}
	}

	private string GetPlatformPatchUrl(string url)
	{
		return url + "/PC";
	}

	public void init(string localtext)
	{
		patchRootDir_ = Application.persistentDataPath + "/StreamingAssets/Patch/";
		resourceRootDir_ = Application.persistentDataPath + "/StreamingAssets/";
		patchMgr_.ParseLocal(localtext);
	}

	public void update()
	{
		HttpRequestManager.Instance.Update();
		patchMgr_.Update();
	}

	private string getRemoteConfigUrl()
	{
		return "http://192.168.1.245/updateConfig_mobile.txt";
	}

	public void start()
	{
	}

	private bool isAllFinish()
	{
		bool result = true;
		if (pLocalInfo_ != null)
		{
			foreach (KeyValuePair<string, FDownloadPackInfo> item in downloadPackInfo_)
			{
				if (!pLocalInfo_.inHasCheckpoints(item.Key))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void loadPackInfo(JsonData patchListObj, JsonData checkpointObj)
	{
		downloadPackInfo_.Clear();
		foreach (object item in (IEnumerable)checkpointObj["checkpoints"])
		{
			FDownloadPackInfo fDownloadPackInfo = new FDownloadPackInfo();
			JsonData jsonData = item as JsonData;
			fDownloadPackInfo.name_ = (string)jsonData["name"];
			fDownloadPackInfo.descid_ = (int)jsonData["descid"];
			fDownloadPackInfo.desc_ = (string)jsonData["desc"];
			fDownloadPackInfo.defaultPri_ = (int)jsonData["Priority"];
			fDownloadPackInfo.downloadGroup = (int)jsonData["Group"];
			downloadPackInfo_.Add(fDownloadPackInfo.name_, fDownloadPackInfo);
		}
		List<KeyValuePair<string, FDownloadPackInfo>> list = new List<KeyValuePair<string, FDownloadPackInfo>>(downloadPackInfo_);
		list.Sort(delegate(KeyValuePair<string, FDownloadPackInfo> a, KeyValuePair<string, FDownloadPackInfo> b)
		{
			if (a.Value.downloadGroup < b.Value.downloadGroup)
			{
				return 1;
			}
			return (a.Value.downloadGroup == b.Value.downloadGroup && a.Value.defaultPri_ <= b.Value.defaultPri_) ? 1 : 0;
		});
		downloadPackInfo_.Clear();
		foreach (KeyValuePair<string, FDownloadPackInfo> item2 in list)
		{
			downloadPackInfo_.Add(item2.Key, item2.Value);
		}
		foreach (object item3 in (IEnumerable)patchListObj["filelist"])
		{
			JsonData obj = item3 as JsonData;
			string text = (string)obj["name"];
			int num = (int)obj["size"];
			foreach (KeyValuePair<string, FDownloadPackInfo> item4 in downloadPackInfo_)
			{
				if (text.Contains(item4.Key))
				{
					FDownloadPackInfo fDownloadPackInfo2 = downloadPackInfo_[item4.Key];
					fDownloadPackInfo2.packSize += num;
					downloadPackInfo_[item4.Key] = fDownloadPackInfo2;
					break;
				}
			}
		}
		List<FDownloadPackInfo> list2 = downloadPackInfo_.Values.ToList();
		list2.Sort((FDownloadPackInfo x, FDownloadPackInfo y) => x.defaultPri_.CompareTo(y.defaultPri_));
		pLocalInfo_ = new localDownloadInfo();
		foreach (FDownloadPackInfo item5 in list2)
		{
			pLocalInfo_.addHasCheckpoints(item5.name_);
		}
	}

	private void moveToNextCheckPoint(string checkpoint)
	{
		if (state_ != State.UpdateCheckHasCheckPoint || pLocalInfo_.hasCheckpoints_.Count <= 0)
		{
			return;
		}
		if (checkpoint == null)
		{
			patchMgr_.updatePath(pLocalInfo_.hasCheckpoints_[0], remotePatchConfig_, patchRootUrl_, patchRootDir_, resourceRootDir_);
			return;
		}
		int num = pLocalInfo_.hasCheckpoints_.IndexOf(checkpoint);
		if (num != -1)
		{
			num++;
			if (num < pLocalInfo_.hasCheckpoints_.Count)
			{
				patchMgr_.updatePath(pLocalInfo_.hasCheckpoints_[num], remotePatchConfig_, patchRootUrl_, patchRootDir_, resourceRootDir_);
				Debug.Log("onDownloadFinish UpdateCheckHasCheckPoint -> " + pLocalInfo_.hasCheckpoints_[num]);
			}
			else
			{
				Debug.Log("onDownloadFinish UpdateCheckHasCheckPoint Finish " + checkpoint);
				state_ = State.UpdateNone;
				onCoreResFinish();
			}
		}
		else
		{
			Debug.Log("onDownloadFinish UpdateCheckHasCheckPoint error " + checkpoint);
		}
	}

	private void onCoreResFinish()
	{
		if (pNotifyWidget_ != null)
		{
			pNotifyWidget_.patchFinish();
		}
		foreach (string item in pLocalInfo_.hasCheckpoints_)
		{
			if (downloadPackInfo_.TryGetValue(item, out var value))
			{
				value.downCnt_ = (value.totalCnt_ = value.packSize);
				value.downloadState_ = DownloadPackState.DownloadPackStateFinish;
			}
		}
		hasCoreResFinish_ = true;
	}

	public static void OpenAppStore()
	{
	}

	private void loadRemoteInfo()
	{
		string url = patchRootUrl_ + "/patchlist.json";
		Action<string, string, bool> finishCb = delegate(string text2, string data, bool bSucceeded)
		{
			if (!bSucceeded || string.IsNullOrEmpty(data))
			{
				Debug.Log("Error Wifi Error");
			}
			else
			{
				Debug.Log("loadRemoteInfo : " + data);
				string text = (string)(remotePatchConfig_ = JsonMapper.ToObject(data))["fullversion"]["path"];
				if (text.Length != 0)
				{
					string url2 = $"{patchRootUrl_}/{text}/patchfiles.json";
					string checkpointUrl = $"{patchRootUrl_}/{text}/checkpoint.json";
					JsonData loadPatchJson = null;
					JsonData checkPointJson = null;
					Action<string, string, bool> CheckPointAction = delegate(string text4, string text3, bool flag)
					{
						if (!flag || string.IsNullOrEmpty(text3))
						{
							checkPointJson = new JsonData();
							checkPointJson["checkpoints"] = new JsonData();
							JsonData value = new JsonData
							{
								["name"] = "",
								["descid"] = 0,
								["desc"] = "",
								["Priority"] = 1,
								["Group"] = 0
							};
							checkPointJson["checkpoints"].Add(value);
						}
						else
						{
							checkPointJson = JsonMapper.ToObject(text3);
						}
						loadPackInfo(loadPatchJson, checkPointJson);
						moveToNextCheckPoint(null);
					};
					Action<string, string, bool> finishCb2 = delegate(string text3, string json, bool flag)
					{
						if (flag)
						{
							loadPatchJson = JsonMapper.ToObject(json);
							HttpRequestManager.Instance.RequestHttp(checkpointUrl, CheckPointAction, null, 0L, 0L);
						}
					};
					HttpRequestManager.Instance.RequestHttp(url2, finishCb2, null, 0L, 0L);
				}
			}
		};
		HttpRequestManager.Instance.RequestHttp(url, finishCb, null, 0L, 0L);
	}

	private void onDownloadFinish(string checkpoint, bool isCancel)
	{
		Debug.Log($"onDownloadFinish {checkpoint} {state_}");
		if (isCancel)
		{
			if (downloadPackInfo_.TryGetValue(checkpoint, out var value))
			{
				value.downloadState_ = DownloadPackState.DownloadPackStateNone;
			}
			moveToNextCheckPoint(null);
			return;
		}
		if (downloadPackInfo_.TryGetValue(checkpoint, out var value2))
		{
			value2.downCnt_ = (value2.totalCnt_ = value2.packSize);
			value2.downloadState_ = DownloadPackState.DownloadPackStateFinish;
		}
		moveToNextCheckPoint(checkpoint);
		saveLocalInfo();
	}

	private void saveLocalInfo()
	{
		string text = resourceRootDir_ + "patchinfo.txt";
		string content = pLocalInfo_.toJsonObj().ToJson();
		string directoryName = Path.GetDirectoryName(text);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		PatchManager.writeFile(text, content);
	}

	public bool IsFinished()
	{
		return patchMgr_.IsFinished();
	}
}
