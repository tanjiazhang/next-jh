using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Excalibur;
using LitJson;
using Steamworks;
using SweetPotato;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using rail;

namespace ModSpace;

public class WorksShopManager : Singleton<WorksShopManager>
{
	public List<ModelData> datas = new List<ModelData>();

	public Dictionary<ulong, ModelData> localModels = new Dictionary<ulong, ModelData>();

	private bool m_Init;

	public bool isUploading;

	public string basePath;

	protected CallResult<CreateItemResult_t> m_CreateItemResult;

	protected CallResult<SubmitItemUpdateResult_t> m_SubmitItemResult;

	protected CallResult<SteamUGCQueryCompleted_t> m_QueryItemResult;

	protected CallResult<SteamUGCQueryCompleted_t> m_QueryItemResultForLocal;

	protected CallResult<SteamUGCRequestUGCDetailsResult_t> m_SteamCallResultUGCDetails;

	protected CallResult<RemoteStoragePublishedFileSubscribed_t> m_remoteStoragePublishedFileSubscribed;

	protected CallResult<RemoteStorageUnsubscribePublishedFileResult_t> m_remoteStorageUnsubscribePublishedFileResult_t;

	protected CallResult<GetUserItemVoteResult_t> m_userItemVoteResult;

	protected CallResult<SetUserItemVoteResult_t> m_userItemVoteSetResult;

	private ModPack pack;

	private string tempPath = "";

	public IRailUserSpaceHelper helper { get; private set; }

	public new void Init()
	{
		basePath = $"{DataMgr.GetPersistentPath()}Mod";
		LocalModData();
		if (m_Init)
		{
			return;
		}
		m_Init = true;
		if (!(AppGame.Instance == null))
		{
			if (AppGame.Instance.m_IsWegame)
			{
				helper = GetRailUserSpaceHelper();
				RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult, OnRailEvent);
				RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult, OnRailEvent);
				RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventUserSpaceSyncResult, OnRailEvent);
			}
			else if (AppGame.Instance.m_IsSteamTest)
			{
				_ = SteamManager.Initialized;
			}
		}
	}

	public ModelData GetModData(ulong platformId)
	{
		localModels.TryGetValue(platformId, out var value);
		return value;
	}

	public void LocalModData()
	{
		localModels.Clear();
		string path = basePath;
		if (!Directory.Exists(path))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(path);
		foreach (string obj in directories)
		{
			Directory.GetFiles(obj, "*.json");
			string path2 = obj + "/workshop.json";
			if (!File.Exists(path2))
			{
				continue;
			}
			using FileStream input = new FileStream(path2, FileMode.Open);
			using BinaryReader binaryReader = new BinaryReader(input);
			string json = binaryReader.ReadString();
			string modelName = "";
			string modelDesc = "";
			string modelIcon = "";
			int num = 0;
			JsonData jsonData = JsonMapper.ToObject(json);
			if (jsonData.ContainsKey("title"))
			{
				modelName = jsonData["title"].ToString();
			}
			if (jsonData.ContainsKey("description"))
			{
				modelDesc = jsonData["description"].ToString();
			}
			if (jsonData.ContainsKey("modId"))
			{
				num = (int)jsonData["modId"];
			}
			if (jsonData.Keys.Contains("previewUrl"))
			{
				modelIcon = jsonData["previewUrl"].ToString();
			}
			ModelData modelData = new ModelData
			{
				id = (ulong)num,
				path = path2,
				modelName = modelName,
				modelDesc = modelDesc,
				modelIcon = modelIcon,
				isNative = true
			};
			localModels.TryAdd(modelData.id, modelData);
		}
	}

	public IRailUserSpaceHelper GetRailUserSpaceHelper()
	{
		return rail_api.RailFactory().RailUserSpaceHelper();
	}

	public void LoadModel()
	{
		for (int i = 0; i < GameSaving.Instance.useModels.Count; i++)
		{
			GameSaving.ModID modID = GameSaving.Instance.useModels[i];
			ulong platformModId = modID.platformModId;
			string text = "";
			if (!modID.isNative)
			{
				text = GetModelPath(platformModId);
			}
			else
			{
				ModelData modData = GetModData(platformModId);
				if (modData == null)
				{
					continue;
				}
				text = Path.GetDirectoryName(modData.path);
			}
			if (modID.modId == 0)
			{
				modID.modId = WorldManager.Instance.GetPlayerModID(platformModId);
			}
			Singleton<SweetPotato.DataMgr>.Instance.LoadPlayerMod(modID.modId, text);
		}
	}

	public void Load(JsonData data)
	{
		try
		{
			if (AppGame.Instance.m_IsSteamTest)
			{
				if (data.ContainsKey("SteamWorksManager") && !data["SteamWorksManager"].ContainsKey("useModels"))
				{
				}
			}
			else if (AppGame.Instance.m_IsWegame && data.ContainsKey("RailWorksManager"))
			{
				data["RailWorksManager"].ContainsKey("useModels");
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}

	public void UnsubscribeItem(ulong id)
	{
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (SteamManager.Initialized)
			{
				SteamAPICall_t hAPICall = SteamUGC.UnsubscribeItem(new PublishedFileId_t(id));
				if (m_remoteStorageUnsubscribePublishedFileResult_t == null)
				{
					m_remoteStorageUnsubscribePublishedFileResult_t = CallResult<RemoteStorageUnsubscribePublishedFileResult_t>.Create(RemoteUnsubscribeCompleted);
				}
				m_remoteStorageUnsubscribePublishedFileResult_t.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			helper.AsyncSubscribeSpaceWorks(new List<SpaceWorkID>
			{
				new SpaceWorkID(id)
			}, subscribe: false, "xx");
		}
	}

	public bool CheckItemSubscribed(ulong id)
	{
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (!SteamManager.Initialized)
			{
				return false;
			}
			return (SteamUGC.GetItemState(new PublishedFileId_t(id)) & 1) == 1;
		}
		if (AppGame.Instance.m_IsWegame)
		{
			if (!RailManager.Initialized)
			{
				return false;
			}
			return Singleton<WorksShopManager>.Instance.helper.OpenSpaceWork(new SpaceWorkID(id)).GetState() == 1;
		}
		return false;
	}

	public void Save(JsonData data)
	{
		try
		{
			JsonData jsonData = new JsonData();
			if (jsonData.Keys.Count > 0)
			{
				if (AppGame.Instance.m_IsSteamTest)
				{
					data["SteamWorksManager"] = jsonData;
				}
				else if (AppGame.Instance.m_IsSteamTest)
				{
					data["RailWorksManager"] = jsonData;
				}
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
			throw;
		}
	}

	private void UserVoteResultSetCompleted(SetUserItemVoteResult_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.VoteSetSuccess);
			e.Params.Add(param.m_nPublishedFileId.m_PublishedFileId);
			e.Params.Add(param.m_bVoteUp);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	private void UserVoteResultCompleted(GetUserItemVoteResult_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.VoteQuerySuccess);
			e.Params.Add(param.m_bVotedUp);
			e.Params.Add(param.m_bVotedDown);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	private void RemoteSubscribeCompleted(RemoteStoragePublishedFileSubscribed_t param, bool bIOFailure)
	{
		Singleton<WorksShopManager>.Instance.QueryUserItem();
	}

	private void RemoteUnsubscribeCompleted(RemoteStorageUnsubscribePublishedFileResult_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			localModels.Remove(param.m_nPublishedFileId.m_PublishedFileId);
			SweetPotato.Tools.ShowItemUsedPop(LocalString.unsubscribesuccess);
		}
	}

	public void Vote(ulong id, bool voteUp)
	{
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (SteamManager.Initialized)
			{
				SteamAPICall_t hAPICall = SteamUGC.SetUserItemVote(new PublishedFileId_t(id), voteUp);
				if (m_userItemVoteSetResult == null)
				{
					m_userItemVoteSetResult = CallResult<SetUserItemVoteResult_t>.Create(UserVoteResultSetCompleted);
				}
				m_userItemVoteSetResult.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			EnumRailSpaceWorkRateValue mark = ((!voteUp) ? EnumRailSpaceWorkRateValue.kRailSpaceWorkVoteDown : EnumRailSpaceWorkRateValue.kRailSpaceWorkVoteUp);
			helper.AsyncRateSpaceWork(new SpaceWorkID(id), mark, "xx");
		}
	}

	public void GetVoteResult(PublishedFileId_t id)
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t userItemVote = SteamUGC.GetUserItemVote(id);
			if (m_userItemVoteResult == null)
			{
				m_userItemVoteResult = CallResult<GetUserItemVoteResult_t>.Create(UserVoteResultCompleted);
			}
			m_userItemVoteResult.Set(userItemVote);
		}
	}

	public void UploadItem()
	{
		if (!m_Init)
		{
			return;
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (SteamManager.Initialized)
			{
				SteamAPICall_t hAPICall = SteamUGC.CreateItem(SteamUtils.GetAppID(), EWorkshopFileType.k_EWorkshopFileTypeFirst);
				if (m_CreateItemResult == null)
				{
					m_CreateItemResult = CallResult<CreateItemResult_t>.Create(CreateItemResult);
				}
				m_CreateItemResult.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			IRailSpaceWork railSpaceWork = helper.CreateSpaceWork(EnumRailSpaceWorkType.kRailSpaceWorkTypeMod);
			railSpaceWork.SetName(pack.title);
			railSpaceWork.SetDescription(pack.description);
			railSpaceWork.SetTags(pack.tags);
			railSpaceWork.SetPreviewImage(pack.previewUrl);
			railSpaceWork.SetContentFromFolder(pack.contentFolder);
			railSpaceWork.SetVersion(pack.changeNote);
			railSpaceWork.SetShareLevel(EnumRailSpaceWorkShareLevel.kRailSpaceWorkShareLevelPublic);
			railSpaceWork.StartSync(tempPath);
		}
	}

	public void UploadItem(string path, ModPack editPack = null)
	{
		if (!Directory.Exists(path))
		{
			return;
		}
		tempPath = path;
		path += "/workshop.json";
		pack = editPack;
		if (pack != null)
		{
			if (pack.publishedFileId == 0L)
			{
				UploadItem();
			}
			else
			{
				UpdateWorkshop(pack.publishedFileId);
			}
		}
	}

	public void CreateMod(string path, string name = "New Title", string desc = "")
	{
		desc = (string.IsNullOrEmpty(desc) ? LocalString.nodes : desc);
		if (!string.IsNullOrEmpty(path) && !path.Contains("."))
		{
			string text = basePath + "/" + path + "/workshop.json";
			if (!Directory.Exists(Path.GetDirectoryName(text)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(text));
			}
			ModPack modPack = new ModPack();
			modPack.contentFolder = path;
			modPack.title = name;
			modPack.description = desc;
			modPack.Save(text);
			LocalModData();
		}
	}

	public void UpdateWorkshop(ulong fileId)
	{
		if (!m_Init)
		{
			return;
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (!SteamManager.Initialized)
			{
				return;
			}
			PublishedFileId_t nPublishedFileID = (PublishedFileId_t)fileId;
			UGCUpdateHandle_t uGCUpdateHandle_t = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), nPublishedFileID);
			if (pack != null)
			{
				SteamUGC.SetItemTitle(uGCUpdateHandle_t, pack.title);
				SteamUGC.SetItemDescription(uGCUpdateHandle_t, pack.description);
				SteamUGC.SetItemContent(uGCUpdateHandle_t, tempPath);
				SteamUGC.SetItemPreview(uGCUpdateHandle_t, pack.previewUrl);
				SteamUGC.SetItemVisibility(uGCUpdateHandle_t, (ERemoteStoragePublishedFileVisibility)pack.visibility);
				SteamUGC.SetItemTags(uGCUpdateHandle_t, pack.tags);
				SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(uGCUpdateHandle_t, pack.changeNote);
				if (m_SubmitItemResult == null)
				{
					m_SubmitItemResult = CallResult<SubmitItemUpdateResult_t>.Create(SubmitItemUpdateResult);
				}
				m_SubmitItemResult.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			SpaceWorkID id = (SpaceWorkID)(RailComparableID)fileId;
			IRailSpaceWork railSpaceWork = helper.OpenSpaceWork(id);
			railSpaceWork.AsyncUpdateMetadata("");
			if (railSpaceWork.Editable())
			{
				railSpaceWork.SetName(pack.title);
				railSpaceWork.SetDescription(pack.description);
				railSpaceWork.SetTags(pack.tags);
				railSpaceWork.SetPreviewImage(pack.previewUrl);
				railSpaceWork.SetContentFromFolder(pack.contentFolder);
				railSpaceWork.SetVersion(pack.changeNote);
				railSpaceWork.SetShareLevel(EnumRailSpaceWorkShareLevel.kRailSpaceWorkShareLevelPublic);
				railSpaceWork.StartSync(tempPath);
			}
		}
	}

	private void QueryDetailsCompleted(SteamUGCRequestUGCDetailsResult_t param, bool bIOFailure)
	{
		ModelData modelData = new ModelData();
		modelData.id = param.m_details.m_nPublishedFileId.m_PublishedFileId;
		modelData.modelIcon = param.m_details.m_rgchURL;
		modelData.modelDesc = param.m_details.m_rgchDescription;
		if (localModels.ContainsKey(modelData.id))
		{
			localModels[modelData.id] = modelData;
		}
		else
		{
			localModels.TryAdd(modelData.id, modelData);
		}
		SteamUGCDetails_t details = param.m_details;
		modelData.id = details.m_nPublishedFileId.m_PublishedFileId;
		modelData.modelName = details.m_rgchTitle;
		modelData.modelDesc = details.m_rgchDescription;
		modelData.modelTags = details.m_rgchTags.Split(",").ToList();
		modelData.createTime = details.m_rtimeCreated;
		modelData.lastUpdateTime = details.m_rtimeUpdated;
		modelData.voteUp = details.m_unVotesUp;
		modelData.voteDown = details.m_unVotesDown;
		modelData.hotNum = modelData.subNum + modelData.voteUp;
		string text = DateTimeOffset.FromUnixTimeSeconds((long)modelData.lastUpdateTime).DateTime.ToString("yyyy年MM月dd日", CultureInfo.InvariantCulture);
		SteamFriends.GetPersonaName();
		CSteamID steamIDFriend = new CSteamID(details.m_ulSteamIDOwner);
		SteamFriends.GetFriendPersonaName(steamIDFriend);
		steamIDFriend.GetAccountID();
		SteamFriends.GetFriendSteamLevel(steamIDFriend);
		modelData.authorId = details.m_ulSteamIDOwner;
		modelData.otherDetails = string.Format(LocalString.modinfo, details.m_rgchTags, ((float)details.m_nFileSize / Mathf.Pow(2f, 20f)).ToString("f2"), text, modelData.modelDesc);
		datas.Add(modelData);
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"id={modelData.id}'\n'" + "url=" + modelData.modelIcon + "'\n'" + $"subNum={modelData.subNum}'\n'" + "title=" + modelData.modelName + "'\n'desc=" + modelData.modelDesc);
		}
	}

	public void QueryItem(uint page = 1u)
	{
		if (!m_Init || AppGame.Instance == null)
		{
			return;
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (SteamManager.Initialized)
			{
				SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(SteamUGC.CreateQueryAllUGCRequest(EUGCQuery.k_EUGCQuery_RankedByVote, EUGCMatchingUGCType.k_EUGCMatchingUGCType_All, SteamUtils.GetAppID(), SteamUtils.GetAppID(), page));
				if (m_QueryItemResult == null)
				{
					m_QueryItemResult = CallResult<SteamUGCQueryCompleted_t>.Create(QueryCompleted);
				}
				m_QueryItemResult.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			helper.AsyncQuerySpaceWorks(new RailSpaceWorkFilter(), page, 20u);
		}
	}

	public void QueryUserItem(uint page = 1u)
	{
		if (!m_Init || AppGame.Instance == null)
		{
			return;
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (SteamManager.Initialized)
			{
				UGCQueryHandle_t handle = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Subscribed, EUGCMatchingUGCType.k_EUGCMatchingUGCType_All, EUserUGCListSortOrder.k_EUserUGCListSortOrder_SubscriptionDateDesc, SteamUtils.GetAppID(), SteamUtils.GetAppID(), page);
				SteamUGC.SetReturnMetadata(handle, bReturnMetadata: true);
				SteamUGC.SetReturnKeyValueTags(handle, bReturnKeyValueTags: true);
				SteamUGC.SetReturnAdditionalPreviews(handle, bReturnAdditionalPreviews: true);
				SteamUGC.SetReturnLongDescription(handle, bReturnLongDescription: true);
				SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(handle);
				if (m_QueryItemResultForLocal == null)
				{
					m_QueryItemResultForLocal = CallResult<SteamUGCQueryCompleted_t>.Create(QueryCompletedForLocal);
				}
				m_QueryItemResultForLocal.Set(hAPICall);
			}
		}
		else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			RailResult result;
			uint mySubscribedWorksCount = helper.GetMySubscribedWorksCount(EnumRailSpaceWorkType.kRailSpaceWorkTypeGameInternal, out result);
			helper.AsyncGetMySubscribedWorks(0u, mySubscribedWorksCount, EnumRailSpaceWorkType.kRailSpaceWorkTypeGameInternal);
		}
	}

	private void QueryCompleted(SteamUGCQueryCompleted_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			datas = new List<ModelData>();
			for (uint num = 0u; num < param.m_unTotalMatchingResults; num++)
			{
				ModelData modelData = new ModelData();
				if (SteamUGC.GetQueryUGCResult(param.m_handle, num, out var pDetails))
				{
					modelData.id = pDetails.m_nPublishedFileId.m_PublishedFileId;
					modelData.modelName = pDetails.m_rgchTitle;
					modelData.modelDesc = pDetails.m_rgchDescription;
					modelData.modelTags = pDetails.m_rgchTags.Split(",").ToList();
					modelData.createTime = pDetails.m_rtimeCreated;
					modelData.lastUpdateTime = pDetails.m_rtimeUpdated;
					modelData.voteUp = pDetails.m_unVotesUp;
					modelData.voteDown = pDetails.m_unVotesDown;
					modelData.hotNum = modelData.subNum + modelData.voteUp;
					string text = DateTimeOffset.FromUnixTimeSeconds((long)modelData.lastUpdateTime).DateTime.ToString("yyyy年MM月dd日", CultureInfo.InvariantCulture);
					SteamFriends.GetPersonaName();
					CSteamID steamIDFriend = new CSteamID(pDetails.m_ulSteamIDOwner);
					SteamFriends.GetFriendPersonaName(steamIDFriend);
					steamIDFriend.GetAccountID();
					SteamFriends.GetFriendSteamLevel(steamIDFriend);
					modelData.authorId = pDetails.m_ulSteamIDOwner;
					modelData.otherDetails = string.Format(LocalString.modinfo, pDetails.m_rgchTags, ((float)pDetails.m_nFileSize / Mathf.Pow(2f, 20f)).ToString("f2"), text, modelData.modelDesc);
					datas.Add(modelData);
				}
				if (SteamUGC.GetQueryUGCPreviewURL(param.m_handle, num, out var pchURL, 1024u))
				{
					modelData.modelIcon = pchURL;
				}
				if (SteamUGC.GetQueryUGCStatistic(param.m_handle, num, EItemStatistic.k_EItemStatistic_NumSubscriptions, out var pStatValue))
				{
					modelData.subNum = pStatValue;
				}
				SteamUGC.GetQueryUGCMetadata(param.m_handle, num, out var _, 1024u);
				uint queryUGCNumAdditionalPreviews = SteamUGC.GetQueryUGCNumAdditionalPreviews(param.m_handle, num);
				SteamUGC.GetQueryUGCAdditionalPreview(param.m_handle, num, queryUGCNumAdditionalPreviews, out var _, 1024u, out var _, 1024u, out var _);
				uint queryUGCNumTags = SteamUGC.GetQueryUGCNumTags(param.m_handle, num);
				SteamUGC.GetQueryUGCKeyValueTag(param.m_handle, num, queryUGCNumTags, out var _, 1024u, out var _, 1024u);
				uint queryUGCNumKeyValueTags = SteamUGC.GetQueryUGCNumKeyValueTags(param.m_handle, num);
				Dictionary<string, string> dictionary = new Dictionary<string, string>((int)queryUGCNumKeyValueTags);
				for (uint num2 = 0u; num2 < queryUGCNumKeyValueTags; num2++)
				{
					if (SteamUGC.GetQueryUGCKeyValueTag(param.m_handle, num, num2, out var pchKey2, 32768u, out var pchValue2, 32768u))
					{
						dictionary[pchKey2] = pchValue2;
					}
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"id={modelData.id}'\n'" + "url=" + modelData.modelIcon + "'\n'" + $"subNum={modelData.subNum}'\n'" + "title=" + modelData.modelName + "'\n'desc=" + modelData.modelDesc);
				}
			}
		}
		SteamUGC.ReleaseQueryUGCRequest(param.m_handle);
		MPEventManager.Instance.AddNewEvent(MPETypes.ShopModelQuerySuccess);
	}

	public string GetModelPath(ulong modelId)
	{
		string path = "";
		if (AppGame.Instance.m_IsSteamTest)
		{
			if (!SteamManager.Initialized)
			{
				return "";
			}
			uint cchFolderSize = 300u;
			if (SteamUGC.GetItemInstallInfo(new PublishedFileId_t(modelId), out var _, out path, cchFolderSize, out var _) && Debuger.EnableLog)
			{
				Debuger.LogError("path=" + path);
			}
		}
		else if (AppGame.Instance.m_IsWegame)
		{
			if (!RailManager.Initialized)
			{
				return "";
			}
			helper.OpenSpaceWork(new SpaceWorkID(modelId)).GetWorkLocalFolder(out path);
		}
		return path;
	}

	private void QueryCompletedForLocal(SteamUGCQueryCompleted_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			for (uint num = 0u; num < param.m_unTotalMatchingResults; num++)
			{
				ModelData modelData = new ModelData();
				if (SteamUGC.GetQueryUGCResult(param.m_handle, num, out var pDetails))
				{
					modelData.id = pDetails.m_nPublishedFileId.m_PublishedFileId;
					modelData.modelName = pDetails.m_rgchTitle;
					modelData.modelDesc = pDetails.m_rgchDescription;
					modelData.modelTags = pDetails.m_rgchTags.Split("").ToList();
					modelData.voteUp = pDetails.m_unVotesUp;
					modelData.voteDown = pDetails.m_unVotesDown;
					if (localModels.ContainsKey(modelData.id))
					{
						localModels[modelData.id] = modelData;
					}
					else
					{
						localModels.TryAdd(modelData.id, modelData);
					}
				}
				if (SteamUGC.GetQueryUGCPreviewURL(param.m_handle, num, out var pchURL, 1024u))
				{
					modelData.modelIcon = pchURL;
				}
				if (SteamUGC.GetQueryUGCStatistic(param.m_handle, num, EItemStatistic.k_EItemStatistic_NumSubscriptions, out var pStatValue))
				{
					modelData.subNum = pStatValue;
				}
				SteamUGC.GetQueryUGCMetadata(param.m_handle, num, out var _, 1024u);
				if ((SteamUGC.GetItemState(pDetails.m_nPublishedFileId) & 4) == 4)
				{
					uint cchFolderSize = 300u;
					if (SteamUGC.GetItemInstallInfo(pDetails.m_nPublishedFileId, out var _, out var pchFolder, cchFolderSize, out var _))
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError("path=" + pchFolder);
						}
						modelData.path = pchFolder;
					}
					else
					{
						SteamUGC.DownloadItem(pDetails.m_nPublishedFileId, bHighPriority: false);
					}
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"id={modelData.id}'\n'" + "url=" + modelData.modelIcon + "'\n'" + $"subNum={modelData.subNum}'\n'" + "title=" + modelData.modelName + "'\n'desc=" + modelData.modelDesc + "'\n'path=" + modelData.path);
				}
			}
		}
		SteamUGC.ReleaseQueryUGCRequest(param.m_handle);
		MPEventManager.Instance.AddNewEvent(MPETypes.LocalModelQuerySuccess);
	}

	private void SubmitItemUpdateResult(SubmitItemUpdateResult_t param, bool bIOFailure)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.UploadModelResult);
		if (param.m_eResult == EResult.k_EResultOK)
		{
			SweetPotato.Tools.ShowItemUsedPop(LocalString.uploadmodelsuccess);
		}
		else if (param.m_eResult == EResult.k_EResultFileNotFound)
		{
			SweetPotato.Tools.ShowItemUsedPop(string.Format(LocalString.modelnotexist, param.m_nPublishedFileId));
		}
		else
		{
			SweetPotato.Tools.ShowItemUsedPop(LocalString.uploadmodelfail);
		}
	}

	private void CreateItemResult(CreateItemResult_t param, bool bIOFailure)
	{
		if (param.m_eResult == EResult.k_EResultOK)
		{
			ulong publishedFileId = param.m_nPublishedFileId.m_PublishedFileId;
			if (Debuger.EnableLog)
			{
				Debuger.LogError("id=" + publishedFileId);
			}
			if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
			{
				PublishedFileId_t nPublishedFileId = param.m_nPublishedFileId;
				SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + nPublishedFileId.ToString());
			}
			PublishedFileId_t nPublishedFileId2 = param.m_nPublishedFileId;
			UGCUpdateHandle_t uGCUpdateHandle_t = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), nPublishedFileId2);
			pack.publishedFileId = publishedFileId;
			pack.Save(tempPath + "/workshop.json");
			SteamUGC.SetItemTitle(uGCUpdateHandle_t, pack.title);
			SteamUGC.SetItemDescription(uGCUpdateHandle_t, pack.description);
			SteamUGC.SetItemContent(uGCUpdateHandle_t, tempPath);
			SteamUGC.SetItemPreview(uGCUpdateHandle_t, pack.previewUrl);
			SteamUGC.SetItemVisibility(uGCUpdateHandle_t, (ERemoteStoragePublishedFileVisibility)pack.visibility);
			SteamUGC.SetItemTags(uGCUpdateHandle_t, pack.tags);
			SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(uGCUpdateHandle_t, pack.changeNote);
			if (m_SubmitItemResult == null)
			{
				m_SubmitItemResult = CallResult<SubmitItemUpdateResult_t>.Create(SubmitItemUpdateResult);
			}
			m_SubmitItemResult.Set(hAPICall);
		}
	}

	public bool ValidateModPack(string path)
	{
		if (new FileInfo(path).Length >= 1048576)
		{
			return false;
		}
		return true;
	}

	private void SaveJson(string path, ulong id)
	{
		string s = JsonMapper.ToJson(new JsonData { ["publishedFileId"] = id });
		path = Application.streamingAssetsPath + "/DB/" + path + "/workshop.json";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		using FileStream fileStream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.None);
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true).GetBytes(s);
		fileStream.Write(bytes, 0, bytes.Length);
	}

	private bool CheckUpdate(string path, ulong id)
	{
		path = Application.streamingAssetsPath + "/DB/" + path + "/workshop.json";
		if (!File.Exists(path))
		{
			return false;
		}
		using (FileStream input = new FileStream(path, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			JsonData jsonData = JsonMapper.ToObject(binaryReader.ReadString());
			if (jsonData.ContainsKey("publishedFileId"))
			{
				ulong num = (ulong)(double)jsonData["publishedFileId"];
				if (id == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnRailEvent(RAILEventID event_id, EventBase data)
	{
		if (data.result != RailResult.kSuccess)
		{
			SweetPotato.Tools.ShowItemUsedPop(LocalString.opfail2);
			return;
		}
		switch (event_id)
		{
		case RAILEventID.kRailEventUserSpaceQuerySpaceWorksResult:
			datas = new List<ModelData>();
			if (data is AsyncQuerySpaceWorksResult asyncQuerySpaceWorksResult)
			{
				for (int k = 0; k < asyncQuerySpaceWorksResult.total_available_works; k++)
				{
				}
				for (int l = 0; l < asyncQuerySpaceWorksResult.spacework_descriptors.Count; l++)
				{
					RailSpaceWorkDescriptor railSpaceWorkDescriptor2 = asyncQuerySpaceWorksResult.spacework_descriptors[l];
					ModelData modelData2 = new ModelData();
					modelData2.id = railSpaceWorkDescriptor2.id.id_;
					modelData2.modelName = railSpaceWorkDescriptor2.name;
					modelData2.modelDesc = railSpaceWorkDescriptor2.description;
					modelData2.modelIcon = railSpaceWorkDescriptor2.preview_url;
					for (int m = 0; m < railSpaceWorkDescriptor2.vote_details.Count; m++)
					{
						RailSpaceWorkVoteDetail railSpaceWorkVoteDetail = railSpaceWorkDescriptor2.vote_details[m];
						if (railSpaceWorkVoteDetail.vote_value == EnumRailSpaceWorkRateValue.kRailSpaceWorkVoteUp)
						{
							modelData2.voteUp++;
						}
						if (railSpaceWorkVoteDetail.vote_value == EnumRailSpaceWorkRateValue.kRailSpaceWorkVoteDown)
						{
							modelData2.voteDown++;
						}
					}
					modelData2.createTime = railSpaceWorkDescriptor2.create_time;
					IRailSpaceWork railSpaceWork = helper.OpenSpaceWork(railSpaceWorkDescriptor2.id);
					modelData2.lastUpdateTime = railSpaceWork.GetLastUpdateTime();
					modelData2.hotNum = railSpaceWork.GetSubscribedCount() + modelData2.voteUp;
					modelData2.authorId = railSpaceWorkDescriptor2.uploader_ids[0].id_;
					string text = DateTimeOffset.FromUnixTimeSeconds((long)modelData2.lastUpdateTime).DateTime.ToString("yyyy年MM月dd日", CultureInfo.InvariantCulture);
					modelData2.otherDetails = string.Format(LocalString.modinfo, "", ((float)railSpaceWork.GetWorkFileSize() / Mathf.Pow(2f, 20f)).ToString("f2"), text, modelData2.modelDesc);
					datas.Add(modelData2);
					if (Debuger.EnableLog)
					{
						Debuger.LogError($"id={modelData2.id}'\n'" + "url=" + modelData2.modelIcon + "'\n'" + $"subNum={modelData2.subNum}'\n'" + "title=" + modelData2.modelName + "'\n'desc=" + modelData2.modelDesc);
					}
				}
			}
			MPEventManager.Instance.AddNewEvent(MPETypes.ShopModelQuerySuccess);
			break;
		case RAILEventID.kRailEventUserSpaceGetMySubscribedWorksResult:
			if (data is AsyncGetMySubscribedWorksResult asyncGetMySubscribedWorksResult)
			{
				for (int i = 0; i < asyncGetMySubscribedWorksResult.total_available_works; i++)
				{
				}
				for (int j = 0; j < asyncGetMySubscribedWorksResult.spacework_descriptors.Count; j++)
				{
					ModelData modelData = new ModelData();
					RailSpaceWorkDescriptor railSpaceWorkDescriptor = asyncGetMySubscribedWorksResult.spacework_descriptors[j];
					modelData.id = railSpaceWorkDescriptor.id.id_;
					modelData.modelName = railSpaceWorkDescriptor.name;
					modelData.modelDesc = railSpaceWorkDescriptor.description;
					modelData.modelIcon = railSpaceWorkDescriptor.preview_url;
					helper.OpenSpaceWork(railSpaceWorkDescriptor.id).GetWorkLocalFolder(out modelData.path);
					if (localModels.ContainsKey(modelData.id))
					{
						localModels[modelData.id] = modelData;
					}
					else
					{
						localModels.TryAdd(modelData.id, modelData);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogError($"id={modelData.id}'\n'" + "url=" + modelData.modelIcon + "'\n'" + $"subNum={modelData.subNum}'\n'" + "title=" + modelData.modelName + "'\n'desc=" + modelData.modelDesc);
					}
				}
			}
			MPEventManager.Instance.AddNewEvent(MPETypes.LocalModelQuerySuccess);
			break;
		case RAILEventID.kRailEventUserSpaceSyncResult:
		{
			SyncSpaceWorkResult syncSpaceWorkResult = data as SyncSpaceWorkResult;
			SweetPotato.Tools.ShowItemUsedPop(LocalString.uploadmodelsuccess);
			pack.publishedFileId = (ulong)syncSpaceWorkResult.id;
			pack.Save(tempPath + "/workshop.json");
			break;
		}
		case RAILEventID.kRailEventUserSpaceSubscribeResult:
			Singleton<WorksShopManager>.Instance.QueryUserItem();
			break;
		case RAILEventID.kRailEventUserSpaceGetMyFavoritesWorksResult:
		case RAILEventID.kRailEventUserSpaceUpdateMetadataResult:
			break;
		}
	}

	public static void SetRawImage(string textureUrl, RawImage image, int width, int height)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.StartCoroutine(LoadTexture(textureUrl, image, width, height));
		}
	}

	private static IEnumerator LoadTexture(string url, RawImage image, int width, int height)
	{
		if (image == null)
		{
			yield break;
		}
		using UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result == UnityWebRequest.Result.ConnectionError)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(webRequest.error);
			}
			yield break;
		}
		try
		{
			Texture2D content = DownloadHandlerTexture.GetContent(webRequest);
			if (content == null)
			{
				yield break;
			}
			float a = (float)content.width * 1f / (float)width;
			float b = (float)content.height * 1f / (float)height;
			a = Mathf.Max(a, b);
			image.GetComponent<RectTransform>().sizeDelta = new Vector2(content.width, content.height) / a;
			image.texture = content;
			image.transform.localPosition = Vector3.zero;
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Load Announce texture error: " + ex?.ToString() + "\n Texture url: " + url);
			}
		}
	}
}
