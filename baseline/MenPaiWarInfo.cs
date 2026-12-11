using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MenPaiWarInfo
{
	public delegate void BattleEndCallback();

	public Dictionary<int, List<MenPaiSoldierTeamInfo>> m_ShiLiSoldierTeamDict = new Dictionary<int, List<MenPaiSoldierTeamInfo>>();

	private int m_DefenderMenPaiId;

	private long m_FlagGuid;

	private float m_RemainingBattleTime = -1f;

	private bool m_IsOneOnOne;

	private bool m_IsInRealBattle;

	private bool m_OutOfRangeTip;

	private Dictionary<int, MenPaiRealBattleTeamInfo> m_RealBattleTeamDict = new Dictionary<int, MenPaiRealBattleTeamInfo>();

	private BattleEndCallback m_BattleEndCallback;

	private MenPaiEntity m_DefenderMenPai;

	private BuildEntity m_FlagEntity;

	public long FlagGuid => m_FlagGuid;

	public bool IsOneOnOne => m_IsOneOnOne;

	public int DefenderMenPaiId => m_DefenderMenPaiId;

	public float RemainingBattleTime => m_RemainingBattleTime;

	public bool IsInBattle => m_RemainingBattleTime > 0f;

	public bool IsInRealBattle => m_IsInRealBattle;

	public MenPaiEntity DefenderMenPai
	{
		get
		{
			if (m_DefenderMenPai == null && m_DefenderMenPaiId != 0)
			{
				m_DefenderMenPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(m_DefenderMenPaiId);
			}
			return m_DefenderMenPai;
		}
	}

	public BuildEntity FlagEntity
	{
		get
		{
			if (m_FlagEntity == null && m_FlagGuid != 0L)
			{
				m_FlagEntity = WorldManager.Instance.GetEntity(m_FlagGuid) as BuildEntity;
			}
			return m_FlagEntity;
		}
	}

	public MenPaiWarInfo()
	{
	}

	public MenPaiWarInfo(int menPaiId, bool isOneOnOne = false)
	{
		m_DefenderMenPaiId = menPaiId;
		m_IsOneOnOne = isOneOnOne;
	}

	public void Update()
	{
		if (m_ShiLiSoldierTeamDict.Count != 0 && !m_IsInRealBattle && IsInBattle)
		{
			m_RemainingBattleTime -= Time.unscaledDeltaTime * MenPaiWarManager.WAR_TIME_SCALE;
			if (m_RemainingBattleTime < 0f)
			{
				OnAutoBattleEnd();
			}
		}
	}

	public bool CanJoinBattle(MenPaiSoldierTeamInfo soldierTeam)
	{
		if (!IsInBattle)
		{
			return false;
		}
		if (soldierTeam.SelfMenPai.MainMenPaiId != DefenderMenPai.MainMenPaiId)
		{
			return m_ShiLiSoldierTeamDict.ContainsKey(soldierTeam.SelfMenPai.MainMenPaiId);
		}
		return true;
	}

	public void JoinBattle(MenPaiSoldierTeamInfo soldierTeam)
	{
		if (FlagEntity == null && (soldierTeam.SelfMenPai.IsPlayerShiLi || HavePlayerShiLi()))
		{
			m_FlagEntity = WorldManager.Instance.CreateBuildEntityById(BuildPrototype.GetInfoByType(BuildType.战场旗帜).npcprototype) as BuildEntity;
			m_FlagEntity.savePos = soldierTeam.TargetMenPai.ShiLiInfo.battlePos;
			m_FlagEntity._MenpaiId = soldierTeam.TargetMenPaiId;
			m_FlagGuid = m_FlagEntity.guid;
			Debuger.LogError($"生成旗帜：{m_FlagGuid}");
			FlagEntity.isActive = true;
		}
		AddBattleTeam(soldierTeam);
	}

	private void AddBattleTeam(MenPaiSoldierTeamInfo soldierTeam)
	{
		bool flag = false;
		int mainMenPaiId = soldierTeam.SelfMenPai.MainMenPaiId;
		if (!m_ShiLiSoldierTeamDict.ContainsKey(mainMenPaiId))
		{
			m_ShiLiSoldierTeamDict.Add(mainMenPaiId, new List<MenPaiSoldierTeamInfo>());
			flag = true;
		}
		if (!m_ShiLiSoldierTeamDict[mainMenPaiId].Contains(soldierTeam))
		{
			m_ShiLiSoldierTeamDict[mainMenPaiId].Add(soldierTeam);
		}
		soldierTeam.SetState(MenPaiSoldierState.战斗);
		if (!IsInBattle)
		{
			m_RemainingBattleTime = MenPaiWarManager.AUTO_BATTLE_TIME;
			Singleton<MenPaiWarManager>.Instance.CreateSupportTeam(this);
			MPEventArgs e = new MPEventArgs(MPETypes.OnMenPaiWarBegin);
			e.Params.Add(m_DefenderMenPaiId);
			MPEventManager.Instance.AddNewEventImmediately(e);
		}
		if (m_IsInRealBattle && IsInBattle)
		{
			m_RealBattleTeamDict[mainMenPaiId].AddSoldier(soldierTeam.GetAllNpc());
			if (flag)
			{
				CommonTipView.Instance.RefreshMenPaiWar();
			}
			MPEventArgs e2 = new MPEventArgs(MPETypes.OnMenPaiRealWarTeamRefresh);
			e2.Params.Add(mainMenPaiId);
			MPEventManager.Instance.AddNewEvent(e2);
		}
		if (m_IsOneOnOne && soldierTeam.SelfMenPai.IsPlayerShiLi)
		{
			m_IsOneOnOne = false;
		}
		MPEventArgs e3 = new MPEventArgs(MPETypes.OnMenPaiWarTeamChange);
		e3.Params.Add(m_DefenderMenPaiId);
		e3.Params.Add(soldierTeam.SelfMenPaiId);
		e3.Params.Add(soldierTeam.MainNpcId);
		MPEventManager.Instance.AddNewEventImmediately(e3);
	}

	public void RemoveBattleTeam(List<MenPaiSoldierTeamInfo> teamList)
	{
		int mainMenPaiId = teamList[0].SelfMenPai.MainMenPaiId;
		if (!m_ShiLiSoldierTeamDict.TryGetValue(mainMenPaiId, out var value) || value.Count == 0)
		{
			return;
		}
		foreach (MenPaiSoldierTeamInfo team in teamList)
		{
			if (value.Contains(team))
			{
				value.Remove(team);
				if (IsInRealBattle)
				{
					m_RealBattleTeamDict[mainMenPaiId].RemoveSoldier(team.GetAllNpc());
				}
			}
		}
		if (value.Count != 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in m_ShiLiSoldierTeamDict)
		{
			if (item.Value.Count > 0)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count == 0)
		{
			m_RemainingBattleTime = 0.001f;
		}
		else if (list.Count == 1 && (!DefenderMenPai.IsPlayerMenPai || (DefenderMenPai.IsPlayerShiLi && list[0] == DefenderMenPai.MainMenPaiId)))
		{
			m_RemainingBattleTime = 0.001f;
		}
		if (IsInRealBattle)
		{
			if (teamList.Count == 0)
			{
				CommonTipView.Instance.RefreshMenPaiWar();
			}
			else
			{
				MPEventArgs e = new MPEventArgs(MPETypes.OnMenPaiRealWarTeamRefresh);
				e.Params.Add(mainMenPaiId);
				MPEventManager.Instance.AddNewEvent(e);
			}
		}
		MPEventArgs e2 = new MPEventArgs(MPETypes.OnMenPaiWarTeamChange);
		e2.Params.Add(m_DefenderMenPaiId);
		e2.Params.Add(-1);
		MPEventManager.Instance.AddNewEvent(e2);
	}

	private void OnAutoBattleEnd()
	{
		if (IsOneOnOne)
		{
			OnBattleEnd(DefenderMenPai.MainMenPaiId);
			return;
		}
		if (!HavePlayerShiLiTeam())
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in m_ShiLiSoldierTeamDict)
			{
				if (item.Value.Count > 0)
				{
					list.Add(item.Key);
				}
			}
			if (list.Count == 0)
			{
				OnBattleEnd(DefenderMenPai.MainMenPaiId);
			}
			else
			{
				OnBattleEnd(list[UnityEngine.Random.Range(0, list.Count)]);
			}
			return;
		}
		int num = 0;
		int num2 = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item2 in m_ShiLiSoldierTeamDict)
		{
			int num3 = 0;
			foreach (MenPaiSoldierTeamInfo item3 in item2.Value)
			{
				num3 += item3.TotalJingJie;
				num2 += item3.TotalJingJie;
			}
			dictionary.Add(item2.Key, num3);
		}
		int num4 = UnityEngine.Random.Range(1, num2 + 1);
		int num5 = 0;
		foreach (KeyValuePair<int, int> item4 in dictionary)
		{
			num5 += item4.Value;
			if (num4 <= num5)
			{
				num = item4.Key;
				break;
			}
		}
		if (num == 0)
		{
			num = DefenderMenPai.MainMenPaiId;
		}
		OnBattleEnd(num);
	}

	public void ForceEndBattle()
	{
		m_RemainingBattleTime = 0.0001f;
	}

	public bool HaveDefender()
	{
		if (m_ShiLiSoldierTeamDict.ContainsKey(DefenderMenPai.MainMenPaiId))
		{
			return m_ShiLiSoldierTeamDict[DefenderMenPai.MainMenPaiId].Count > 0;
		}
		return false;
	}

	public bool HavePlayerShiLi()
	{
		if (m_IsOneOnOne || DefenderMenPai.IsPlayerShiLi)
		{
			return true;
		}
		return HavePlayerShiLiTeam();
	}

	public bool HavePlayerShiLiTeam()
	{
		return m_ShiLiSoldierTeamDict.ContainsKey(MenPaiWarManager.PLAYER_MENPAI);
	}

	public void CancelOneOnOneState()
	{
		m_IsOneOnOne = false;
		m_RemainingBattleTime = 0f;
		OnBattleEnd(DefenderMenPai.MainMenPaiId);
	}

	private void OnBattleEnd(int winShiLi)
	{
		if (FlagEntity != null)
		{
			WorldManager.Instance.RemoveEntity(m_FlagGuid);
			m_FlagGuid = 0L;
		}
		m_RemainingBattleTime = 0f;
		if (m_IsInRealBattle)
		{
			WorldManager.Instance.FreezeTime();
			bool result = winShiLi == MenPaiWarManager.PLAYER_MENPAI;
			CommonTipView.Instance.OnMenPaiWarOver(result, delegate
			{
				BattleEnd(winShiLi);
				m_IsInRealBattle = false;
				MenPaiWarManager.PLAYER_IN_WAR = false;
				CommonTipView.Instance.HideMenPaiWar();
				WorldManager.Instance.UnFreezeTime();
			});
		}
		else
		{
			BattleEnd(winShiLi);
		}
	}

	private void BattleEnd(int winShiLi)
	{
		if (winShiLi != DefenderMenPai.MainMenPaiId)
		{
			DefenderMenPai.ChangeMainShiLi(winShiLi);
		}
		if (m_IsInRealBattle)
		{
			foreach (KeyValuePair<int, MenPaiRealBattleTeamInfo> item in m_RealBattleTeamDict)
			{
				item.Value.OnBattleEnd();
			}
			m_RealBattleTeamDict.Clear();
		}
		m_IsOneOnOne = false;
		Singleton<MenPaiWarManager>.Instance.OnWarFinish(this);
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item2 in m_ShiLiSoldierTeamDict)
		{
			foreach (MenPaiSoldierTeamInfo item3 in item2.Value)
			{
				item3.OnBattleEnd();
			}
		}
		m_ShiLiSoldierTeamDict.Clear();
		m_BattleEndCallback?.Invoke();
		m_BattleEndCallback = null;
	}

	public List<MenPaiSoldierTeamInfo> GetTeamList(int mainMenPaiId)
	{
		if (m_ShiLiSoldierTeamDict.ContainsKey(mainMenPaiId))
		{
			return m_ShiLiSoldierTeamDict[mainMenPaiId];
		}
		return null;
	}

	public void AddBattleEndCallback(BattleEndCallback callBack)
	{
		m_BattleEndCallback = (BattleEndCallback)Delegate.Combine(m_BattleEndCallback, callBack);
	}

	public void RemoveBattleEndCallback(BattleEndCallback callBack)
	{
		m_BattleEndCallback = (BattleEndCallback)Delegate.Remove(m_BattleEndCallback, callBack);
	}

	public void OnRealBattleBegin()
	{
		if (m_ShiLiSoldierTeamDict.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.battleend);
			return;
		}
		foreach (MenPaiSoldierTeamInfo item in Singleton<MenPaiWarManager>.Instance.GetTeamByDefenderMenPai(m_DefenderMenPaiId))
		{
			if (item.SelfMenPai.IsPlayerShiLi || item.SelfMenPai.MainMenPaiId == DefenderMenPai.MainMenPaiId)
			{
				AddBattleTeam(item);
			}
		}
		ChangeTeamHostility(isAdd: true);
		MenPaiRealBattleTeamInfo.BATTLE_POS = FlagEntity.savePos;
		InitBattleTeamInfo();
		foreach (KeyValuePair<int, MenPaiRealBattleTeamInfo> item2 in m_RealBattleTeamDict)
		{
			item2.Value.OnInit();
		}
		MenPaiWarManager.PLAYER_IN_WAR = true;
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.battlestart);
		FlagEntity.isActive = false;
		m_IsInRealBattle = true;
		CommonTipView.Instance.ShowMenPaiWar(this);
		PlayerController.Instance.m_AllowPlayerAction = false;
		CameraControllerNew.Instance.MenPaiZhanStartRotate();
		AppGame.Instance.WaitTimeDo(3f, delegate
		{
			CommonTipView.Instance.Counter(delegate
			{
				CameraControllerNew.Instance.MenPaiZhanStart();
				PlayerController.Instance.m_AllowPlayerAction = true;
				foreach (KeyValuePair<int, MenPaiRealBattleTeamInfo> item3 in m_RealBattleTeamDict)
				{
					item3.Value.OnBattleBegin();
				}
			});
		});
	}

	private void ChangeTeamHostility(bool isAdd)
	{
		long num = 0L;
		long num2 = 0L;
		List<int> list = m_ShiLiSoldierTeamDict.Keys.ToList();
		foreach (int item in list)
		{
			if (item != MenPaiWarManager.PLAYER_MENPAI)
			{
				num = MenPaiWarManager.MENPAI_TEAM_INDEX + item;
				if (isAdd)
				{
					TeamManager.Instance.AddHostility(num, 1L);
				}
				else
				{
					TeamManager.Instance.RemoveHostility(num, 1L);
				}
			}
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			num = MenPaiWarManager.MENPAI_TEAM_INDEX + list[i];
			for (int j = i + 1; j < list.Count; j++)
			{
				num2 = MenPaiWarManager.MENPAI_TEAM_INDEX + list[j];
				if (isAdd)
				{
					TeamManager.Instance.AddHostility(num, num2);
				}
				else
				{
					TeamManager.Instance.RemoveHostility(num, num2);
				}
			}
		}
	}

	private void InitBattleTeamInfo()
	{
		m_RealBattleTeamDict.Clear();
		int num = m_ShiLiSoldierTeamDict.Count;
		bool flag = HavePlayerShiLiTeam();
		if (!flag)
		{
			num++;
		}
		float num2 = 360 / num;
		float num3 = 0f;
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in m_ShiLiSoldierTeamDict)
		{
			if (item.Key != DefenderMenPai.MainMenPaiId)
			{
				num3 += num2;
			}
			List<long> list = new List<long>();
			foreach (MenPaiSoldierTeamInfo item2 in item.Value)
			{
				list.AddRange(item2.GetAllNpc());
			}
			MenPaiRealBattleTeamInfo value = new MenPaiRealBattleTeamInfo(item.Key, list, (item.Key == DefenderMenPai.MainMenPaiId) ? 0f : num3);
			m_RealBattleTeamDict.Add(item.Key, value);
		}
		if (!flag)
		{
			num3 += num2;
			MenPaiRealBattleTeamInfo value2 = new MenPaiRealBattleTeamInfo(MenPaiWarManager.PLAYER_MENPAI, new List<long>(), DefenderMenPai.IsPlayerShiLi ? 0f : num3);
			m_RealBattleTeamDict.Add(MenPaiWarManager.PLAYER_MENPAI, value2);
		}
	}

	public void OnNpcDead(NpcEntity npcEntity)
	{
		if (!m_IsInRealBattle)
		{
			return;
		}
		using (Dictionary<int, MenPaiRealBattleTeamInfo>.Enumerator enumerator = m_RealBattleTeamDict.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.Value.OnNpcDead(npcEntity))
			{
			}
		}
		RealBattleUpdate();
	}

	public void RealBattleUpdate(bool byTime = false)
	{
		if (!m_IsInRealBattle || !IsInBattle)
		{
			return;
		}
		if (byTime)
		{
			Vector3 vector = PlayerController.Instance.Position - FlagEntity.savePos;
			if (vector.magnitude > MenPaiWarManager.REAL_BATTLE_FAILED_RANGE && m_OutOfRangeTip)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaizhanforceend);
				OnRealBattleForceEnd();
				return;
			}
			if (vector.magnitude > MenPaiWarManager.REAL_BATTLE_RANGE)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaizhanoutofrange);
				m_OutOfRangeTip = true;
			}
			else
			{
				m_OutOfRangeTip = false;
			}
		}
		if (OnlyOneShiLiAlive(out var shiLiId))
		{
			OnRealBattleEnd(shiLiId);
			return;
		}
		foreach (KeyValuePair<int, MenPaiRealBattleTeamInfo> item in m_RealBattleTeamDict)
		{
			item.Value.Update();
		}
	}

	private bool OnlyOneShiLiAlive(out int shiLiId)
	{
		shiLiId = 0;
		int num = 0;
		foreach (KeyValuePair<int, MenPaiRealBattleTeamInfo> item in m_RealBattleTeamDict)
		{
			if (item.Value.RemainCount > 0)
			{
				shiLiId = item.Key;
				num++;
			}
		}
		return num == 1;
	}

	private void OnRealBattleEnd(int winShiLi)
	{
		ChangeTeamHostility(isAdd: false);
		OnBattleEnd(winShiLi);
	}

	private void OnRealBattleForceEnd()
	{
		ChangeTeamHostility(isAdd: false);
		List<int> list = new List<int>();
		foreach (int key in m_RealBattleTeamDict.Keys)
		{
			if (key != MenPaiWarManager.PLAYER_MENPAI)
			{
				list.Add(key);
			}
		}
		int num = list[UnityEngine.Random.Range(0, list.Count)];
		if (num == 0)
		{
			num = DefenderMenPai.MainMenPaiId;
		}
		OnBattleEnd(num);
	}

	public void OnPlayerDead()
	{
		m_IsInRealBattle = false;
		CommonTipView.Instance.HideMenPaiWar();
	}

	public int GetSoldierCount(int mainMenPaiId)
	{
		if (m_RealBattleTeamDict.TryGetValue(mainMenPaiId, out var value))
		{
			return value.TotalCount;
		}
		return 0;
	}

	public int GetRemainSoldierCount(int mainMenPaiId)
	{
		if (m_RealBattleTeamDict.TryGetValue(mainMenPaiId, out var value))
		{
			if (value.IsPlayerShiLi)
			{
				return value.RemainCount - 1;
			}
			return value.RemainCount;
		}
		return 0;
	}

	public void Save(JsonWriterWrap jsonData)
	{
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("MenPaiWarInfo");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WriteProperty("m_DefenderMenPaiId", m_DefenderMenPaiId);
		jsonWriterWrap.WriteProperty("m_FlagGuid", m_FlagGuid);
		jsonWriterWrap.WriteProperty("m_RemainingBattleTime", m_RemainingBattleTime);
		jsonWriterWrap.WriteProperty("m_IsOneOnOne", m_IsOneOnOne);
		Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
		foreach (List<MenPaiSoldierTeamInfo> value in m_ShiLiSoldierTeamDict.Values)
		{
			foreach (MenPaiSoldierTeamInfo item in value)
			{
				if (!dictionary.ContainsKey(item.SelfMenPaiId))
				{
					dictionary[item.SelfMenPaiId] = new List<long>();
				}
				dictionary[item.SelfMenPaiId].Add(item.MainNpcId);
			}
		}
		jsonWriterWrap.WritePropertyJson("soldierDict", dictionary);
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		m_ShiLiSoldierTeamDict.Clear();
		JsonData jsonData2 = jsonData["MenPaiWarInfo"];
		m_DefenderMenPaiId = (int)jsonData2["m_DefenderMenPaiId"];
		m_FlagGuid = (long)jsonData2["m_FlagGuid"];
		m_RemainingBattleTime = (long)jsonData2["m_RemainingBattleTime"];
		m_IsOneOnOne = (bool)jsonData2["m_IsOneOnOne"];
		Dictionary<int, List<long>> dictionary = JsonMapper.ToObject<Dictionary<int, List<long>>>(jsonData2["soldierDict"].ToString());
		MenPaiEntity menPaiEntity = null;
		MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = null;
		foreach (KeyValuePair<int, List<long>> item in dictionary)
		{
			menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(item.Key);
			foreach (long item2 in item.Value)
			{
				menPaiSoldierTeamInfo = menPaiEntity.GetSoldierTeamByMainNpc(item2);
				if (m_ShiLiSoldierTeamDict.ContainsKey(menPaiEntity.MainMenPaiId))
				{
					m_ShiLiSoldierTeamDict[menPaiEntity.MainMenPaiId] = new List<MenPaiSoldierTeamInfo>();
				}
				m_ShiLiSoldierTeamDict[menPaiEntity.MainMenPaiId].Add(menPaiSoldierTeamInfo);
			}
		}
	}
}
