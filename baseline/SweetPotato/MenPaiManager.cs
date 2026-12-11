using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class MenPaiManager : Singleton<MenPaiManager>
{
	private Dictionary<long, MenPaiEntity> m_MenPaiDic = new Dictionary<long, MenPaiEntity>();

	private Dictionary<long, List<int>> m_NpcMenPaiDic = new Dictionary<long, List<int>>();

	private bool m_Inited;

	private Dictionary<int, Dictionary<int, int>> m_PaiBieHaoGan = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, Dictionary<int, List<long>>> m_MenPaiDefaultJobDict = new Dictionary<int, Dictionary<int, List<long>>>();

	private static readonly ProfilerMarker sInitOneMenPaiEntityById = new ProfilerMarker("InitOneMenPaiEntityById");

	private static readonly ProfilerMarker sNpcLeaveMenPai = new ProfilerMarker("NpcLeaveMenPai");

	private static readonly ProfilerMarker sNpcAddMenPaiHaoGan = new ProfilerMarker("NpcAddMenPaiHaoGan");

	private static Dictionary<int, int> m_悬赏任务好感奖励配置 = new Dictionary<int, int>
	{
		{ 102, 4 },
		{ 104, 4 },
		{ 105, 5 },
		{ 106, 5 },
		{ 107, 5 },
		{ 108, 8 }
	};

	private static Dictionary<int, float> m_身份好感加成系数 = new Dictionary<int, float>
	{
		{ 0, 1f },
		{ 1, 2f },
		{ 2, 1.62f },
		{ 3, 1.3f },
		{ 4, 1.05f },
		{ 5, 1f }
	};

	public static Dictionary<int, float> m_身份好感令牌加成系数 = new Dictionary<int, float>
	{
		{ 0, 1f },
		{ 1, 1.05f },
		{ 2, 1.3f },
		{ 3, 1.62f },
		{ 4, 2f },
		{ 5, 1f }
	};

	public Dictionary<long, MenPaiEntity> MenPaiDic => m_MenPaiDic;

	public void Init(bool isNewGame)
	{
		if (m_Inited)
		{
			return;
		}
		m_MenPaiDic.Clear();
		foreach (KeyValuePair<int, MenPai> mTemplate in MenPai.mTemplateList)
		{
			MenPai value = mTemplate.Value;
			InitOneMenPaiEntity(value, isNewGame);
		}
		m_Inited = true;
	}

	private void InitOneMenPaiEntityById(long menPaiId)
	{
		using (sInitOneMenPaiEntityById.Auto())
		{
			MenPai infoById = MenPai.GetInfoById(menPaiId);
			if (infoById != null)
			{
				InitOneMenPaiEntity(infoById);
			}
		}
	}

	private void InitOneMenPaiEntity(MenPai menPaiPrototype, bool isNewGame = false)
	{
		if (!m_MenPaiDic.ContainsKey(menPaiPrototype.sectid))
		{
			MenPaiEntity menPaiEntity = new MenPaiEntity(menPaiPrototype.sectid, menPaiPrototype, isNewGame);
			m_MenPaiDic[menPaiEntity.m_MenPaiId] = menPaiEntity;
		}
	}

	public void InitByTalent()
	{
		foreach (KeyValuePair<long, MenPaiEntity> item in m_MenPaiDic)
		{
			item.Value.InitPlayerHaoGanByTalent();
		}
	}

	public string GetMenPaiName(int menPaiId, string basename)
	{
		if (m_MenPaiDic.TryGetValue(menPaiId, out var value))
		{
			return value.GetMenPaiName();
		}
		return basename;
	}

	public MenPaiEntity GetMenPaiEntity(long menPaiId)
	{
		if (!m_MenPaiDic.TryGetValue(menPaiId, out var value))
		{
			InitOneMenPaiEntityById(menPaiId);
			m_MenPaiDic.TryGetValue(menPaiId, out value);
		}
		return value;
	}

	public MenPaiEntity NpcJoinMenPai(long guid, long menPaiId)
	{
		return NpcJoinMenPai(guid, menPaiId, 1);
	}

	public MenPaiEntity NpcJoinMenPai(long guid, long menPaiId, int menId)
	{
		if (!m_MenPaiDic.TryGetValue(menPaiId, out var value))
		{
			InitOneMenPaiEntityById(menPaiId);
			m_MenPaiDic.TryGetValue(menPaiId, out value);
		}
		if (value == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("门派不存在,门派ID:{0}", menPaiId);
			}
			return null;
		}
		if (!IsNpcCanJoinMenPai(guid, menPaiId))
		{
			return null;
		}
		value.NpcAddMenPai(guid, menId);
		if (!m_NpcMenPaiDic.TryGetValue(guid, out var value2))
		{
			value2 = new List<int>();
			m_NpcMenPaiDic[guid] = value2;
		}
		if (!value2.Contains(value.m_MenPaiId))
		{
			value2.Add(value.m_MenPaiId);
		}
		if (WorldManager.Instance.IsPlayer(guid))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.joined, value.m_MenPaiProptype.name));
			HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.joined, value.m_MenPaiProptype.name));
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_IsPlayerJoinedCurrentNpcMenPai);
			Singleton<MenPaiWarManager>.Instance.InitMenPaiWar();
		}
		return value;
	}

	public void NpcJoinShiLi(long npcid, long joinMenPaiId, bool fromInteract = false)
	{
		if (WorldManager.Instance.GetEntity(npcid) is NpcEntity entity)
		{
			NpcJoinShiLi(entity, joinMenPaiId, fromInteract);
		}
	}

	public void NpcJoinShiLi(NpcEntity entity, long joinMenPaiId, bool fromInteract = false)
	{
		GetMenPaiEntity(joinMenPaiId);
		int num = GetNpcMenPai(entity)?.m_MenPaiId ?? 0;
		if (num != 0)
		{
			NpcLeaveMenPai(entity.guid, num);
			Singleton<SectSystem>.Instance.ModifySectMember(0, entity);
		}
		MenPaiEntity menPaiEntity = NpcJoinMenPai(entity.guid, joinMenPaiId);
		if (menPaiEntity == null)
		{
			return;
		}
		menPaiEntity.AssignNpcJob(entity.guid);
		if (entity.m_UnitController == null)
		{
			entity.isActive = false;
		}
		else
		{
			Singleton<MenPaiWarManager>.Instance.AddHideNpc(entity.guid);
		}
		if (fromInteract)
		{
			if (entity.IsEntrustTarget)
			{
				entity.RemoveEntrust();
			}
			if (Singleton<XuanShangManager>.Instance.CheckNpcIsXuanShangQuestTarget(entity, out var quest))
			{
				quest.DoFail();
			}
		}
	}

	public void InitMenPaiDefaultJobDict()
	{
		m_MenPaiDefaultJobDict.Clear();
		int num = 0;
		MenPaiWorkType menPaiWorkType = MenPaiWorkType.未分配;
		foreach (KeyValuePair<long, int[]> item in NpcPrototype.m_MenPaiNpcDict)
		{
			num = item.Value[0];
			menPaiWorkType = (MenPaiWorkType)item.Value[3];
			AssignMenPaiDefaultJob(num, menPaiWorkType, item.Key);
		}
	}

	private void AssignMenPaiDefaultJob(int menPaiId, MenPaiWorkType workType, long npcId)
	{
		if (!m_MenPaiDefaultJobDict.ContainsKey(menPaiId))
		{
			m_MenPaiDefaultJobDict.Add(menPaiId, new Dictionary<int, List<long>>());
		}
		if (!m_MenPaiDefaultJobDict[menPaiId].ContainsKey((int)workType))
		{
			m_MenPaiDefaultJobDict[menPaiId].Add((int)workType, new List<long>());
		}
		if (!m_MenPaiDefaultJobDict[menPaiId][(int)workType].Contains(npcId))
		{
			m_MenPaiDefaultJobDict[menPaiId][(int)workType].Add(npcId);
		}
	}

	public Dictionary<int, List<long>> GetDefaultJobDict(int menPaiId)
	{
		if (m_MenPaiDefaultJobDict.ContainsKey(menPaiId))
		{
			return m_MenPaiDefaultJobDict[menPaiId];
		}
		return null;
	}

	public void NpcJoinMenPaiByScript(int npcid, int joinMenPaiId)
	{
		int menPaiId = GetNpcMenPai(npcid).m_MenPaiId;
		if (menPaiId != 0)
		{
			NpcLeaveMenPai(npcid, menPaiId);
			NpcEntity entity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
			Singleton<SectSystem>.Instance.ModifySectMember(0, entity);
		}
		NpcJoinMenPai(npcid, joinMenPaiId);
	}

	public bool NpcLeaveMenPai(long guid, int menPaiId)
	{
		using (sNpcLeaveMenPai.Auto())
		{
			if (!m_MenPaiDic.TryGetValue(menPaiId, out var value))
			{
				InitOneMenPaiEntityById(menPaiId);
				m_MenPaiDic.TryGetValue(menPaiId, out value);
			}
			if (value == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("门派不存在,门派ID:{}", menPaiId);
				}
				return false;
			}
			value.OnLeaveMenPai(guid);
			value.NpcRemoveMenPai(guid);
			value.ClearNpcGongZiInfo(guid);
			if (m_NpcMenPaiDic.TryGetValue(guid, out var value2))
			{
				value2.Remove(value.m_MenPaiId);
			}
			if (WorldManager.Instance.IsPlayer(guid))
			{
				try
				{
					Singleton<EntrustGlobalManager>.Instance?.OnNpcLeaveMenPai(guid, value.m_MenPaiId);
					Singleton<EntrustGlobalManager>.Instance?.OnPlayerLeaveMenPai(value.m_MenPaiId);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				WorldManager.Instance.m_PlayerEntity.m_Quest.ForgetAllMenPaiQuest(menPaiId);
				Singleton<MenPaiWarManager>.Instance.OnMenPaiWarStop();
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.left, value.m_MenPaiProptype.name));
				HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.left, value.m_MenPaiProptype.name));
			}
			NpcAddMenPaiHaoGan(guid, value.m_MenPaiId, -50);
			return true;
		}
	}

	public bool IsNpcHaveMenPai(long guid)
	{
		MenPaiEntity npcMenPai = GetNpcMenPai(guid);
		if (npcMenPai == null || npcMenPai.m_MenPaiId == 0)
		{
			return false;
		}
		return true;
	}

	public bool IsNpcCanJoinMenPai(long guid, long menPaiId)
	{
		bool result = true;
		if (IsNpcHaveMenPai(guid))
		{
			result = false;
		}
		return result;
	}

	public List<MenPaiEntity> GetNpcMenPaiList(int guid)
	{
		List<MenPaiEntity> list = new List<MenPaiEntity>();
		if (m_NpcMenPaiDic.TryGetValue(guid, out var value) && value.Count > 0)
		{
			foreach (int item in value)
			{
				if (m_MenPaiDic.TryGetValue(item, out var value2))
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public List<MenPai> GetMenPaiByCountry(int type)
	{
		return MenPai.m_CountryDir[type];
	}

	public bool CheckShouTu(float ratio, bool have, int haogan)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if ((float)(int)(have ? (5f + (float)haogan * 0.45f) : (25f + (float)haogan * 0.75f)) * ratio < (float)num)
		{
			return false;
		}
		return true;
	}

	public bool IsMainMenPai(int menPaiId)
	{
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		if (menPaiEntity != null && menPaiEntity.m_MenPaiId > 0)
		{
			return menPaiEntity.IsMain;
		}
		return false;
	}

	public MenPaiEntity GetNpcMenPai(long guid)
	{
		NpcEntity entity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		return GetNpcMenPai(entity);
	}

	public MenPaiEntity GetNpcMenPai(NpcEntity entity)
	{
		if (entity == null)
		{
			return null;
		}
		if (m_NpcMenPaiDic.TryGetValue(entity.guid, out var value) && value.Count > 0)
		{
			foreach (int item in value)
			{
				if (m_MenPaiDic.TryGetValue(item, out var value2))
				{
					return value2;
				}
			}
		}
		return GetMenPaiEntity(entity.sectid);
	}

	public bool IsPlayerShiLi(int menpaiId)
	{
		return GetMenPaiEntity(menpaiId).IsPlayerShiLi;
	}

	public bool IsHavePlayerMenPaiByList(List<int> keys)
	{
		bool result = false;
		int mainMenPaiId = WorldManager.Instance.m_PlayerEntity.GetMenPai().MainMenPaiId;
		for (int i = 0; i < keys.Count; i++)
		{
			if (GetMenPaiEntity(keys[i]).MainMenPaiId == mainMenPaiId)
			{
				return true;
			}
		}
		return result;
	}

	public string GetNpcMenPaiName(long guid)
	{
		string result = "";
		MenPaiEntity npcMenPai = GetNpcMenPai(guid);
		if (npcMenPai != null && npcMenPai.m_MenPaiProptype.country > 0)
		{
			result = npcMenPai.m_MenPaiProptype.name;
		}
		return result;
	}

	public void NpcAddMenPaiHaoGan(long guid, int menPaiId, int addValue)
	{
		using (sNpcAddMenPaiHaoGan.Auto())
		{
			if (addValue == 0)
			{
				return;
			}
			MenPaiEntity menPaiEntity = GetMenPaiEntity(menPaiId);
			if (menPaiEntity == null || menPaiEntity.m_MenPaiId <= 0 || menPaiEntity.m_MenPaiProptype.country <= 0)
			{
				return;
			}
			Dictionary<MenPaiMenType, int> haoGanLimit = MenPaiEntity.m_HaoGanLimit;
			MenPaiEntity npcMenPai = GetNpcMenPai(guid);
			int num = 0;
			int num2 = 0;
			if (menPaiEntity == npcMenPai)
			{
				MenPaiMenType npcMenPaiMenType = menPaiEntity.GetNpcMenPaiMenType(guid);
				int num3 = (num = menPaiEntity.GetMenPaiHaoGan(guid));
				int b = haoGanLimit[npcMenPaiMenType];
				if (npcMenPaiMenType == MenPaiMenType.亲传)
				{
					b = 100;
				}
				num2 = Mathf.Clamp(Mathf.Min(num3 + addValue, b), -100, 100) - num;
				menPaiEntity.ModMenPaiHaoGan(guid, num2);
			}
			else
			{
				num2 = Mathf.Clamp(Mathf.Min((num = menPaiEntity.GetMenPaiHaoGan(guid)) + addValue, haoGanLimit[MenPaiMenType.没加入]), -100, 100) - num;
				menPaiEntity.ModMenPaiHaoGan(guid, num2);
			}
			if (WorldManager.Instance.IsPlayer(guid))
			{
				int menPaiHaoGan = menPaiEntity.GetMenPaiHaoGan(guid);
				CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
				if (menPaiHaoGan != num && ((addValue > 0 && num2 > 0) || (addValue < 0 && num2 < 0)))
				{
					string text = ((num2 > 0) ? "+" : "");
					commonTipView.PopTiShiMsg(string.Format(LocalString.shili, menPaiEntity.m_MenPaiProptype.name, text, num2, menPaiHaoGan));
					HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.shili, menPaiEntity.m_MenPaiProptype.name, text, num2, menPaiHaoGan));
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_CheckPlayerMenPaiHaoGan);
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_IsPlayerJoinedCurrentNpcMenPai);
		}
	}

	public int GetNpcMenPaiHaoGan(long guid, int menPaiId)
	{
		return GetMenPaiEntity(menPaiId)?.GetMenPaiHaoGan(guid) ?? 0;
	}

	public void NpcMenPaiShenFenLevelUp(long guid)
	{
		MenPaiEntity npcMenPai = GetNpcMenPai(guid);
		if (npcMenPai == null)
		{
			return;
		}
		MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(guid);
		if (npcMenPaiMenType >= MenPaiMenType.掌门)
		{
			return;
		}
		MenPaiMenType menPaiMenType = npcMenPaiMenType + 1;
		npcMenPai.NpcExitMen(guid, npcMenPaiMenType);
		npcMenPai.NpcEnterMen(guid, menPaiMenType);
		if (WorldManager.Instance.IsPlayer(guid))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.became, npcMenPai.m_MenPaiProptype.name, LocalStringArray.menpaiNameList[(int)menPaiMenType]));
			HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.became, npcMenPai.m_MenPaiProptype.name, LocalStringArray.menpaiNameList[(int)menPaiMenType]));
			if (menPaiMenType == MenPaiMenType.掌门)
			{
				Singleton<MenPaiWarManager>.Instance.OnMenPaiWarStart();
			}
		}
	}

	public void NpcMenPaiShenFenLevelDown(long guid)
	{
		MenPaiEntity npcMenPai = GetNpcMenPai(guid);
		if (npcMenPai == null)
		{
			return;
		}
		MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(guid);
		if (npcMenPaiMenType == MenPaiMenType.没加入 || npcMenPaiMenType <= MenPaiMenType.没加入)
		{
			return;
		}
		MenPaiMenType menPaiMenType = npcMenPaiMenType - 1;
		npcMenPai.NpcExitMen(guid, npcMenPaiMenType);
		npcMenPai.NpcEnterMen(guid, menPaiMenType);
		if (WorldManager.Instance.IsPlayer(guid))
		{
			if (menPaiMenType != MenPaiMenType.掌门)
			{
				_ = LocalString.dizi;
			}
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.became, npcMenPai.m_MenPaiProptype.name, LocalStringArray.menpaiNameList[(int)menPaiMenType]));
			HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.became, npcMenPai.m_MenPaiProptype.name, LocalStringArray.menpaiNameList[(int)menPaiMenType]));
		}
	}

	public bool CanNpcShenFenLevelUp(long guid)
	{
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity { jingjieGangLevel: var jingjieGangLevel } && (jingjieGangLevel == 4 || jingjieGangLevel == 8 || jingjieGangLevel == 12))
		{
			return true;
		}
		return false;
	}

	public void InitPaiBieHaoGan(int menPaiId)
	{
		if (Singleton<MenPaiManager>.Instance.m_PaiBieHaoGan.TryGetValue(menPaiId, out var value) || !MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(menPaiId, out var value2) || value2.Count != 2)
		{
			return;
		}
		value = new Dictionary<int, int>();
		foreach (MenPaiPaiBie item in value2)
		{
			value[item.id] = 50;
		}
		Singleton<MenPaiManager>.Instance.m_PaiBieHaoGan[menPaiId] = value;
	}

	public int GetPaiBieHaoGan(int menPaiId, int paiBieId)
	{
		InitPaiBieHaoGan(menPaiId);
		if (m_PaiBieHaoGan.TryGetValue(menPaiId, out var value) && value.TryGetValue(paiBieId, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public int ModifyPaiBieHaoGan(int menPaiId, int paiBieId, int modifyValue)
	{
		if (m_PaiBieHaoGan.TryGetValue(menPaiId, out var value))
		{
			int value2 = 0;
			value.TryGetValue(paiBieId, out value2);
			value[paiBieId] = value2 + modifyValue;
			return value[paiBieId];
		}
		return 0;
	}

	public void ResetPaiBieHaoGan(int menPaiId)
	{
		if (m_PaiBieHaoGan.TryGetValue(menPaiId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value[i] = 50;
			}
		}
	}

	public void OnFinishXuanShangQuest(XuanShangQuest xuanShangQuest)
	{
		if (!(WorldManager.Instance.GetEntity(xuanShangQuest.m_NpcId) is NpcEntity npcEntity))
		{
			return;
		}
		MenPaiEntity npcMenPai = GetNpcMenPai(npcEntity.guid);
		if (npcMenPai != null && xuanShangQuest.Prototype != null)
		{
			MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
			int value = 1;
			m_悬赏任务好感奖励配置.TryGetValue(xuanShangQuest.Prototype.eventType, out value);
			float value2 = 1f;
			m_身份好感加成系数.TryGetValue((int)npcMenPaiMenType, out value2);
			value = Mathf.FloorToInt((float)value * value2);
			NpcAddMenPaiHaoGan(WorldManager.Instance.m_PlayerEntity.guid, npcMenPai.m_MenPaiId, value);
			if (Debuger.EnableLog)
			{
				Debuger.Log("完成了门派悬赏任务 加好感");
			}
		}
	}

	public void OnNpcDead(UnitController attacker, UnitController unitController)
	{
		try
		{
			if (!WorldManager.Instance.IsPlayer(attacker.guid))
			{
				return;
			}
			long guid = unitController.guid;
			int npcAttribute = unitController.m_Entity.m_NpcPrototype.npcAttribute;
			if ((2 & npcAttribute) > 0)
			{
				return;
			}
			MenPaiEntity npcMenPai = GetNpcMenPai(guid);
			if (npcMenPai != null && !unitController.m_Entity.m_NotChangeHaogan)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("你击败了人他的门派的好友门派要减好感");
				}
				NpcAddMenPaiHaoGan(WorldManager.Instance.m_PlayerEntity.guid, npcMenPai.m_MenPaiId, UnityEngine.Random.Range(-5, -2));
				if (Debuger.EnableLog)
				{
					Debuger.Log("你击败了人他的门派的敌对门派要加好感");
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void OnEntrustFailed(EntrustManager entrustManager)
	{
		foreach (KeyValuePair<long, MenPaiEntity> item in m_MenPaiDic)
		{
			item.Value.OnEntrustFailed(entrustManager);
		}
	}

	public void OnEntrustFinished(EntrustManager entrustManager)
	{
		foreach (KeyValuePair<long, MenPaiEntity> item in m_MenPaiDic)
		{
			item.Value.OnEntrustFinished(entrustManager);
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}

	public void OnNpcWin(UnitController attacker, UnitController unitController)
	{
		foreach (KeyValuePair<long, MenPaiEntity> item in m_MenPaiDic)
		{
			MenPaiEntity value = item.Value;
			if (value.m_IsInQieCuo || value.m_IsInTiaoZhan)
			{
				value.OnNpcWin(attacker, unitController);
			}
		}
	}

	public void Save(JsonWriterWrap baseData)
	{
		JsonWriterWrap jsonWriterWrap = baseData.NewJsonData("MenPaiManager");
		jsonWriterWrap.WriteObjectStart();
		if (m_MenPaiDic.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_MenPaiDicKyes", m_MenPaiDic.Keys.ToList());
			foreach (KeyValuePair<long, MenPaiEntity> item in m_MenPaiDic)
			{
				long key = item.Key;
				MenPaiEntity value = item.Value;
				string name = $"m_MenPaiDicKyes_{key}";
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(name);
				jsonWriterWrap2.WriteObjectStart();
				value.Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		if (m_NpcMenPaiDic.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_NpcMenPaiDicKyes", m_NpcMenPaiDic.Keys.ToList());
			foreach (KeyValuePair<long, List<int>> item2 in m_NpcMenPaiDic)
			{
				long key2 = item2.Key;
				List<int> value2 = item2.Value;
				string name2 = $"m_NpcMenPaiDicKyes_{key2}";
				jsonWriterWrap.WritePropertyJson(name2, value2);
			}
		}
		jsonWriterWrap.WriteEndObject();
		SerializePaiBieHaoGan(baseData);
	}

	public void Load(JsonData baseData)
	{
		m_MenPaiDic.Clear();
		m_PaiBieHaoGan.Clear();
		if (!baseData.ContainsKey("MenPaiManager"))
		{
			return;
		}
		JsonData jsonData = baseData["MenPaiManager"];
		if (jsonData.ContainsKey("m_MenPaiDicKyes"))
		{
			foreach (int item in JsonMapper.ToObject<List<int>>(jsonData["m_MenPaiDicKyes"].ToString()))
			{
				string text = $"m_MenPaiDicKyes_{item}";
				if (jsonData.ContainsKey(text))
				{
					JsonData baseData2 = jsonData[text];
					MenPaiEntity menPaiEntity = new MenPaiEntity();
					menPaiEntity.Load(baseData2);
					m_MenPaiDic[item] = menPaiEntity;
				}
			}
			foreach (KeyValuePair<long, BuildEntity> item2 in WorldManager.Instance.m_BuildEntityDir)
			{
				BuildEntity value = item2.Value;
				if (value != null)
				{
					if (value.m_NpcPrototype.sectGenreValue != null && value.m_NpcPrototype.sectGenreValue.Length != 0)
					{
						GetMenPaiEntity(value.m_NpcPrototype.sectGenreValue[0])?.AddBuildEntity(value);
					}
					else if (value._MenpaiId > 0)
					{
						GetMenPaiEntity(value._MenpaiId)?.AddBuildEntity(value);
					}
				}
			}
		}
		if (jsonData.ContainsKey("m_NpcMenPaiDicKyes"))
		{
			foreach (int item3 in JsonMapper.ToObject<List<int>>(jsonData["m_NpcMenPaiDicKyes"].ToString()))
			{
				string text2 = $"m_NpcMenPaiDicKyes_{item3}";
				if (jsonData.ContainsKey(text2))
				{
					m_NpcMenPaiDic[item3] = JsonMapper.ToObject<List<int>>(jsonData[text2].ToString());
				}
			}
		}
		foreach (KeyValuePair<long, List<int>> item4 in m_NpcMenPaiDic)
		{
			if (WorldManager.Instance.GetEntity(item4.Key) is NpcEntity npcEntity)
			{
				int num = ((item4.Value.Count > 0) ? item4.Value[0] : 0);
				if (num != 0 && npcEntity.GetMenPai().m_MenPaiId != num)
				{
					NpcJoinShiLi(npcEntity, num);
				}
			}
		}
		DeserializePaiBieHaoGan(baseData);
	}

	public void CheckMainMenPai()
	{
		KeyValuePair<long, MenPaiEntity>[] array = m_MenPaiDic.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<long, MenPaiEntity> keyValuePair = array[i];
			if (keyValuePair.Value.BaseMainMenPaiId > 0)
			{
				keyValuePair.Value.CheckMainMenPai();
			}
		}
	}

	public void CheckMenPaiWorker()
	{
		KeyValuePair<long, MenPaiEntity>[] array = m_MenPaiDic.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<long, MenPaiEntity> keyValuePair = array[i];
			if (keyValuePair.Value.BaseMainMenPaiId > 0)
			{
				keyValuePair.Value.CheckNpcWorkDict();
			}
		}
	}

	public void CheckMenPaiQuest()
	{
		KeyValuePair<long, MenPaiEntity>[] array = m_MenPaiDic.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<long, MenPaiEntity> keyValuePair = array[i];
			if (keyValuePair.Value.BaseMainMenPaiId > 0)
			{
				keyValuePair.Value.CheckQuestAndEntrust();
			}
		}
	}

	public void AssignDefaultJob()
	{
		KeyValuePair<long, MenPaiEntity>[] array = m_MenPaiDic.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<long, MenPaiEntity> keyValuePair = array[i];
			if (keyValuePair.Value.BaseMainMenPaiId > 0)
			{
				keyValuePair.Value.CheckQuestAndEntrust();
			}
		}
	}

	public void HideOldMenRen()
	{
		KeyValuePair<long, MenPaiEntity>[] array = m_MenPaiDic.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<long, MenPaiEntity> keyValuePair = array[i];
			if (keyValuePair.Value.BaseMainMenPaiId > 0)
			{
				keyValuePair.Value.HideOldMenRen();
			}
		}
	}

	public void SerializePaiBieHaoGan(JsonWriterWrap baseData)
	{
		baseData.WritePropertyJson("m_PaiBieHaoGan", m_PaiBieHaoGan);
	}

	public void DeserializePaiBieHaoGan(JsonData baseData)
	{
		if (baseData.ContainsKey("m_PaiBieHaoGan"))
		{
			m_PaiBieHaoGan = JsonMapper.ToObject<Dictionary<int, Dictionary<int, int>>>(baseData["m_PaiBieHaoGan"].ToString());
		}
	}
}
