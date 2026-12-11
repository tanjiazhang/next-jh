using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Excalibur;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;

namespace SweetPotato;

public class HuaShanLunJianManager : Singleton<HuaShanLunJianManager>
{
	public enum StateType
	{
		Init,
		Ready,
		Wait,
		Start,
		Combat,
		End,
		None
	}

	public int TIMEOUT_TIME = 10000;

	public string url = "http://jh.inmotiongame.com/portal/pipei/";

	public string account = "";

	public ZrData enermyBattleZr;

	public ZrData myBattleZr;

	public PVE_Data selectedSect;

	public int score;

	public int selectedMoshi;

	public static int m_TeamIndex = 20000;

	public bool isJieSuaning;

	public List<NpcEntity> npcs1 = new List<NpcEntity>();

	public List<NpcEntity> npcs2 = new List<NpcEntity>();

	public Vector3 targetPos;

	public Vector3 myPos;

	public Vector3 enermyPos;

	private StateType m_StateType = StateType.None;

	private BlackScreenView blackScreenView;

	private float waitTime = 3f;

	private bool win;

	private float timer = 15f;

	private bool firstState = true;

	public List<int> m_CreateNpcList = new List<int>();

	public bool IsBattle { get; set; }

	public new void Init()
	{
		account = UploadFile.username;
	}

	public string GetTitle(int score, out int index)
	{
		int num = 0;
		string result = "";
		index = 0;
		foreach (KeyValuePair<int, string> huanshantitle in LocalStringArray.huanshantitles)
		{
			if (score < huanshantitle.Key)
			{
				index = num;
				result = huanshantitle.Value;
				break;
			}
			num++;
		}
		if (index > 0 && index < 3)
		{
			index = 1;
		}
		else if (index >= 3 && index < 6)
		{
			index = 2;
		}
		else if (index >= 6 && index < 9)
		{
			index = 3;
		}
		else if (index >= 9)
		{
			index = 4;
		}
		return result;
	}

	public string Encrypt(string input)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		using MD5 mD = MD5.Create();
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
	}

	public void GetUserInfo(string post, Action<string> callback = null, bool usePost = false)
	{
		string text = Singleton<HuaShanLunJianManager>.Instance.url + post;
		WWWForm wForm = new WWWForm();
		ShowMask(isShow: true);
		AppGame.Instance.StartCoroutine(SendWebRwquest(text, wForm, callback, usePost));
	}

	private IEnumerator SendWebRwquest(string _url, WWWForm _wForm, Action<string> success, bool usePost = false)
	{
		UnityWebRequest connectRequest;
		if (usePost)
		{
			string[] array = _url.Split("?");
			string[] array2 = array[1].Split("&");
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split("=");
				if (Debuger.EnableLog)
				{
					Debuger.LogError("name=" + array3[0] + ",value=" + array3[1]);
				}
				_wForm.AddField(array3[0], array3[1]);
			}
			connectRequest = UnityWebRequest.Post(array[0], _wForm);
		}
		else
		{
			connectRequest = UnityWebRequest.Get(_url);
		}
		connectRequest.timeout = 10000;
		yield return connectRequest.SendWebRequest();
		if (connectRequest.result == UnityWebRequest.Result.ConnectionError || connectRequest.result == UnityWebRequest.Result.ProtocolError)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Send failed:" + connectRequest.error);
			}
			Tools.ShowItemUsedPop(LocalString.neterror2);
			ShowMask(isShow: false);
		}
		else
		{
			try
			{
				if (connectRequest.downloadHandler.text.StartsWith("验证未通过") || connectRequest.downloadHandler.text.StartsWith("缺少参数"))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("url=" + _url);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogError(connectRequest.downloadHandler.text ?? "");
					}
				}
				else
				{
					success?.Invoke(connectRequest.downloadHandler.text);
				}
			}
			catch (Exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(connectRequest.downloadHandler.text ?? "");
				}
				connectRequest.Dispose();
				throw;
			}
			finally
			{
				ShowMask(isShow: false);
			}
		}
		connectRequest.Dispose();
	}

	public void QueryByAccount(string[] @params = null, Action<string> callback = null)
	{
		string text = "get_by_acc";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void QueryByZrId(string[] @params, Action<string> callback = null)
	{
		string text = "get_by_zrid";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void UploadZr(string[] @params, Action<string> callback = null)
	{
		string text = "insert";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback, usePost: true);
		}
	}

	public void DeleteZr(string[] @params, Action<string> callback = null)
	{
		string text = "del";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void UpdateZr(string[] @params, Action<string> callback = null)
	{
		string text = "update";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback, usePost: true);
		}
	}

	public void GetRandomZr(string[] @params, Action<string> callback = null)
	{
		string text = "get_zr";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void ThumbDownAndUp(string[] @params, Action<string> callback = null)
	{
		string text = "dz";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void GetScore(string[] @params, Action<string> callback = null)
	{
		string text = "jifen";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void UpdateScore(string[] @params, Action<string> callback = null)
	{
		string text = "jifen";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	public void UploadResult(string[] @params, Action<string> callback = null)
	{
		string text = "jifen";
		if (@params == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("缺少参数！");
			}
		}
		else
		{
			GetUserInfo(text + "?" + string.Join("&", @params), callback);
		}
	}

	private void ShowMask(bool isShow)
	{
		MPEventArgs e = new MPEventArgs(MPETypes.GetHuaShanData);
		e.Params.Add(isShow);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void ReadyBattle()
	{
		MainView.instance?.HideAll();
		if (selectedSect != null)
		{
			IsBattle = true;
			enermyPos = new Vector3(selectedSect.enermyPosX, selectedSect.enermyPosY, selectedSect.enermyPosZ);
			myPos = new Vector3(selectedSect.myPosX, selectedSect.myPosY, selectedSect.myPosZ);
			targetPos = new Vector3(selectedSect.battlePosX, selectedSect.battlePosY, selectedSect.battlePosZ);
			JsonData jsonData = JsonMapper.ToObject(myBattleZr.zhenrong_json);
			npcs1 = FromJsonCombatTeamMembers(jsonData);
			jsonData = JsonMapper.ToObject(enermyBattleZr.zhenrong_json);
			npcs2 = FromJsonCombatTeamMembers(jsonData);
			m_StateType = StateType.Init;
		}
	}

	public void ManagerUpdate()
	{
		switch (m_StateType)
		{
		case StateType.Init:
			MainView.instance?.HideAll();
			blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
			blackScreenView.ShowBlackScreenImm();
			PlayerController.Instance.SetPosition(targetPos);
			m_StateType = StateType.Ready;
			timer = 15f;
			firstState = true;
			break;
		case StateType.Ready:
			if (!MySceneManager.Instance.IsLoading())
			{
				PlayerController.Instance.SetPosition(targetPos);
				WorldManager.Instance.ShowHideOtherNpc(show: false);
				Vector3 zero = Vector3.zero;
				for (int i = 0; i < npcs1.Count; i++)
				{
					zero = myPos + new Vector3(i / 2, 0f, i % 2);
					RandomNpcManager.Instance.RefreshHSLJNpcEntity(npcs1[i], zero);
					TeamManager.Instance.AddTeamMember(m_TeamIndex + 1, npcs1[i].guid);
				}
				for (int j = 0; j < npcs2.Count; j++)
				{
					zero = enermyPos + new Vector3(j / 2, 0f, j % 2);
					RandomNpcManager.Instance.RefreshHSLJNpcEntity(npcs2[j], zero);
					TeamManager.Instance.AddTeamMember(m_TeamIndex + 2, npcs2[j].guid);
				}
				m_StateType = StateType.Start;
			}
			break;
		case StateType.Start:
		{
			for (int k = 0; k < npcs1.Count; k++)
			{
				if (npcs1[k].m_UnitController == null || !(npcs1[k].m_UnitController as NpcController).m_LoadBodyComplete)
				{
					return;
				}
			}
			for (int l = 0; l < npcs2.Count; l++)
			{
				if (npcs2[l].m_UnitController == null || !(npcs2[l].m_UnitController as NpcController).m_LoadBodyComplete)
				{
					return;
				}
			}
			PlayerController.Instance.EnterHSLJ();
			blackScreenView.HideBlackScreen();
			for (int m = 0; m < npcs1.Count; m++)
			{
				npcs1[m].m_Controller.transform.LookAt(targetPos);
				npcs1[m].m_UnitController.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			}
			for (int n = 0; n < npcs2.Count; n++)
			{
				npcs2[n].m_Controller.transform.LookAt(targetPos);
				npcs2[n].m_UnitController.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			}
			CommonTipView.Instance.Counter(delegate
			{
				for (int num = 0; num < npcs1.Count; num++)
				{
					npcs1[num].SetCanBeKill();
				}
				for (int num2 = 0; num2 < npcs2.Count; num2++)
				{
					npcs2[num2].SetCanBeKill();
				}
				TeamManager.Instance.AddHostility(m_TeamIndex + 1, m_TeamIndex + 2);
				m_StateType = StateType.Combat;
			});
			m_StateType = StateType.Wait;
			break;
		}
		case StateType.Combat:
			OnNpcDead();
			timer -= Time.deltaTime;
			if (timer <= 0f)
			{
				timer += 5f;
				if (firstState)
				{
					AddBuffToAll(515);
				}
				else
				{
					AddBuffToAll(516);
				}
				firstState = false;
			}
			break;
		case StateType.End:
			PlayerController.Instance.ExitHSLJ();
			m_StateType = StateType.None;
			foreach (NpcEntity item in npcs1)
			{
				if (item != null)
				{
					item.ChangeAttriEnterHSLJ(isAdd: false);
					WorldManager.Instance.RemoveEntity(item.guid);
				}
			}
			foreach (NpcEntity item2 in npcs2)
			{
				if (item2 != null)
				{
					item2.ChangeAttriEnterHSLJ(isAdd: false);
					WorldManager.Instance.RemoveEntity(item2.guid);
				}
			}
			npcs1.Clear();
			npcs2.Clear();
			WorldManager.Instance.ShowHideOtherNpc(show: true);
			EndBattle(win);
			break;
		case StateType.Wait:
		case StateType.None:
			break;
		}
	}

	private void AddBuffToAll(int spellEffctId)
	{
		for (int i = 0; i < npcs1.Count; i++)
		{
			npcs1[i].m_UnitController.CastEffect(spellEffctId, null, 0L);
		}
		for (int j = 0; j < npcs2.Count; j++)
		{
			npcs2[j].m_UnitController.CastEffect(spellEffctId, null, 0L);
		}
	}

	private void RemoveBuffFromAll(int spellEffctId)
	{
		for (int i = 0; i < npcs1.Count; i++)
		{
			npcs1[i].m_UnitController.RemoveSpellAuraBySpellId(spellEffctId);
		}
		for (int j = 0; j < npcs2.Count; j++)
		{
			npcs2[j].m_UnitController.RemoveSpellAuraBySpellId(spellEffctId);
		}
	}

	public static List<NpcEntity> FromJsonCombatTeamMembers(JsonData jsonData)
	{
		List<NpcEntity> list = new List<NpcEntity>();
		for (int i = 0; i < 4; i++)
		{
			if (!jsonData.Keys.Contains($"Team_Key_{i}"))
			{
				continue;
			}
			JsonData jsonData2 = jsonData[$"Team_Key_{i}"];
			int result = 0;
			int.TryParse(jsonData2["id"].ToString(), out result);
			if (result == 1)
			{
				PlayerEntity playerEntity = new PlayerEntity();
				playerEntity.isPlayerTemplate = true;
				JsonData data = jsonData[$"Team_Key_{i}"]["data"][result.ToString()];
				playerEntity.guid = result;
				playerEntity.LoadForHSLJ(data);
				list.Add(playerEntity);
				continue;
			}
			NpcPrototype infoById = NpcPrototype.GetInfoById(result, mbShowLog: false);
			int result2 = 0;
			JsonData jsonData3 = jsonData[$"Team_Key_{i}"]["data"];
			if (jsonData2.Keys.Contains("randomNpcid"))
			{
				int.TryParse(jsonData2["randomNpcid"].ToString(), out result2);
				infoById = NpcPrototype.GetInfoById(result2, mbShowLog: false);
			}
			JsonData jsonData4 = ((!jsonData3.ContainsKey(result.ToString())) ? jsonData3 : jsonData3[result.ToString()]);
			NpcEntity npcEntity = new NpcEntity(result, infoById);
			npcEntity.Load(jsonData4);
			list.Add(npcEntity);
		}
		return list;
	}

	public static string[] ToJsonCombatTeamMember(List<NpcEntity> npcs)
	{
		JsonData jsonData = new JsonData();
		for (int i = 0; i < npcs.Count; i++)
		{
			if (npcs[i].guid == 1)
			{
				PlayerEntity playerEntity = npcs[i] as PlayerEntity;
				JsonData jsonData2 = new JsonData();
				playerEntity.SaveForHSLJ(jsonData2);
				JsonData jsonData3 = new JsonData();
				jsonData3["id"] = playerEntity.guid;
				jsonData3["data"] = jsonData2;
				jsonData[$"Team_Key_{i}"] = jsonData3;
				continue;
			}
			JsonData jsonData4 = new JsonData();
			JsonWriterWrap jsonWriterWrap = new JsonWriterWrap();
			jsonWriterWrap.jsonData = jsonData4;
			npcs[i].Save(jsonWriterWrap);
			JsonData jsonData5 = new JsonData();
			jsonData5["id"] = npcs[i].guid;
			if (npcs[i].protoGuid != 0L && npcs[i].protoGuid != npcs[i].guid)
			{
				jsonData5["randomNpcid"] = npcs[i].protoGuid;
			}
			jsonData5["data"] = jsonData4;
			jsonData[$"Team_Key_{i}"] = jsonData5;
		}
		string text = Singleton<HuaShanLunJianManager>.Instance.account;
		string text2 = JsonMapper.ToJson(jsonData);
		int count = npcs.Count;
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text3 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(text + text2 + count + num + "digua");
		return new string[5]
		{
			"acc_uin=" + text,
			"zr_json=" + text2,
			$"zr_length={count}",
			$"time={num}",
			"code=" + text3
		};
	}

	public int GetAliveNum(int team)
	{
		List<NpcEntity> list = ((team == 2 + m_TeamIndex) ? npcs2 : npcs1);
		int num = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			NpcEntity npcEntity = list[i];
			if (npcEntity == null || npcEntity.IsDead())
			{
				num--;
			}
		}
		return num;
	}

	private void OnNpcDead()
	{
		if (GetAliveNum(2 + m_TeamIndex) == 0)
		{
			win = true;
			m_StateType = StateType.End;
		}
		else if (GetAliveNum(1 + m_TeamIndex) == 0)
		{
			win = false;
			m_StateType = StateType.End;
		}
	}

	public void EndBattle(bool win)
	{
		isJieSuaning = true;
		MainView.instance?.ShowAll();
		if (true)
		{
			(MainUILayer.Instance.PushForm("HuaShanLunJianView") as HuaShanLunJianView).ShowJiesuanPanel(win);
		}
		IsBattle = false;
	}

	public void ClearLocalData()
	{
		enermyBattleZr = null;
		myBattleZr = null;
		selectedSect = null;
		m_StateType = StateType.None;
		waitTime = 3f;
		npcs1.Clear();
		npcs2.Clear();
		win = false;
	}

	public NpcEntity CreateNPC(Vector3 pos, int npcId)
	{
		long spawn = GetSpawn(pos, npcId);
		NpcEntity obj = WorldManager.Instance.GetEntity(spawn) as NpcEntity;
		obj.savePos = Tools.PolarCoordinates(pos, UnityEngine.Random.Range(0, 360), UnityEngine.Random.Range(0, 3));
		return obj;
	}

	public long GetSpawn(Vector3 pos, int npcId)
	{
		List<SpawnPointPrototype> list = WorldManager.Instance.RandomMinDistanceSpawnPointList(pos);
		long realPointId = RandomNpcManager.Instance.SingleRefresh(list[UnityEngine.Random.Range(0, list.Count)].id, needUpdateOnce: true, npcId);
		return RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
	}

	public void OnDead(NpcEntity npcEntity)
	{
		foreach (NpcEntity item in npcs1)
		{
			if (item == npcEntity)
			{
				return;
			}
		}
		using List<NpcEntity>.Enumerator enumerator = npcs2.GetEnumerator();
		while (enumerator.MoveNext() && enumerator.Current != npcEntity)
		{
		}
	}
}
