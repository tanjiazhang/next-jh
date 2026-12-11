using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using SweetPotato.Identity;
using Unity.Profiling;
using UnityEngine;

public class StuntManager
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	[MemoryInclude(false)]
	public PlayerEntity m_PlayerEntity;

	public Dictionary<long, StuntInfo> m_StuntInfos = new Dictionary<long, StuntInfo>();

	public List<long> m_CastedStuntIds = new List<long>();

	public Dictionary<int, StuntCustomEffect> m_StuntEffects = new Dictionary<int, StuntCustomEffect>();

	public Dictionary<int, long> m_EquipedStuntIds = new Dictionary<int, long>();

	public List<WordEntryItem> words = new List<WordEntryItem>();

	public Action Act_OnStuntRefresh;

	private Dictionary<int, long> m_SpecialEquipStuntIds = new Dictionary<int, long>();

	private static readonly ProfilerMarker sInitLoad = new ProfilerMarker("StuntManager.InitLoad");

	private List<int> m_StuntIds = new List<int>();

	public StuntManager(NpcEntity npcEntity)
	{
		m_UnitEntity = npcEntity;
		if (npcEntity is PlayerEntity)
		{
			m_PlayerEntity = npcEntity as PlayerEntity;
		}
	}

	public void RefreshPrototypes()
	{
		m_StuntEffects.Clear();
		words.Clear();
		foreach (StuntCustomType value4 in Enum.GetValues(typeof(StuntCustomType)))
		{
			m_StuntEffects[(int)value4] = null;
		}
		long num = 0L;
		foreach (KeyValuePair<int, long> specialEquipStuntId in m_SpecialEquipStuntIds)
		{
			num = specialEquipStuntId.Value;
			if (m_StuntInfos.TryGetValue(num, out var value))
			{
				CastStuntSpell(value);
				AddStuntEffect(value);
				AddStuntWords(value);
			}
		}
		foreach (KeyValuePair<int, long> equipedStuntId in m_EquipedStuntIds)
		{
			num = equipedStuntId.Value;
			if (m_StuntInfos.TryGetValue(num, out var value2))
			{
				CastStuntSpell(value2);
				AddStuntEffect(value2);
				AddStuntWords(value2);
			}
		}
		string value3 = CustomDataInfo.GetValue(12);
		if (!value3.Equals(string.Empty) && HaveStunt(int.Parse(value3)))
		{
			Singleton<XiangShi>.Instance.ShowAllPoint();
		}
		m_UnitEntity?.m_AttriManager?.SetDirty();
		m_UnitEntity?.m_WordEntryManager?.ReCalWordEntry();
		Act_OnStuntRefresh?.Invoke();
	}

	public void AddStunt(long stuntId, bool showPop = true)
	{
		if (!m_StuntInfos.Keys.Contains(stuntId))
		{
			if (!StuntPrototype.mTemplateList.ContainsKey(stuntId))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NPC {0}  的特技ID {1} 不存在", m_UnitEntity.guid, stuntId);
				}
				return;
			}
			m_StuntInfos[stuntId] = new StuntInfo(stuntId);
			List<IdentityPrototype> byType = IdentityPrototype.GetByType(m_StuntInfos[stuntId].m_StuntPrototype.stunt_type);
			if (showPop && byType.Count > 0 && byType[0].level < IdentityPrototype.IGNORE_GROUP)
			{
				Tools.ShowItemUsedPop(string.Format(LocalString.tejilearnt, Stringlang.GetStr(m_StuntInfos[stuntId].m_StuntPrototype.name)));
			}
			EquipStunt(stuntId);
		}
		RefreshPrototypes();
	}

	public void RemoveStunt(int stuntId)
	{
		m_StuntInfos.Remove(stuntId);
		RefreshPrototypes();
	}

	public bool HaveStunt(long stuntId)
	{
		return m_StuntInfos.ContainsKey(stuntId);
	}

	public bool IsMatchTejiCondition(StuntPrototype stuntPrototype)
	{
		if (stuntPrototype.condition == null)
		{
			return true;
		}
		if (AnswerViewNew.IsMatchMultCondition(stuntPrototype.condition, null))
		{
			return true;
		}
		return false;
	}

	private void CastStuntSpell(StuntInfo stuntInfo)
	{
		if (stuntInfo.m_StuntPrototype.type == 1 && IsMatchTejiCondition(stuntInfo.m_StuntPrototype) && !m_CastedStuntIds.Contains(stuntInfo.m_StuntPrototype.id))
		{
			m_UnitEntity.m_UnitController.CastSpellDirect(stuntInfo.m_StuntPrototype.spellId, m_UnitEntity.guid, doEffect: true);
			m_CastedStuntIds.Add(stuntInfo.m_StuntPrototype.id);
		}
	}

	private void AddStuntEffect(StuntInfo stuntInfo)
	{
		if (!IsMatchTejiCondition(stuntInfo.m_StuntPrototype))
		{
			return;
		}
		StuntCustomEffect stuntCustomEffect = new StuntCustomEffect();
		stuntCustomEffect.type = stuntInfo.m_StuntPrototype.type;
		stuntCustomEffect.stuntId = stuntInfo.m_StuntPrototype.id;
		stuntCustomEffect.subtype = stuntInfo.m_StuntPrototype.subType;
		stuntCustomEffect.value1 = stuntInfo.m_StuntPrototype.value1;
		stuntCustomEffect.value2 = stuntInfo.m_StuntPrototype.value2;
		stuntCustomEffect.value3 = stuntInfo.m_StuntPrototype.value3;
		if (!string.IsNullOrEmpty(stuntInfo.m_StuntPrototype.addattri))
		{
			string[] array = stuntInfo.m_StuntPrototype.addattri.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				List<int> item = (from e in array[i].Split("|")
					select int.Parse(e)).ToList();
				stuntCustomEffect.addattris.Add(item);
			}
		}
		m_StuntEffects[stuntCustomEffect.subtype] = stuntCustomEffect;
	}

	private void AddStuntWords(StuntInfo stuntInfo)
	{
		if (stuntInfo.m_StuntPrototype.type == 4)
		{
			StuntPrototype stuntPrototype = stuntInfo.m_StuntPrototype;
			float num = (float)stuntPrototype.value1 * 0.01f * (float)stuntPrototype.value2 / (float)stuntPrototype.value3;
			if (num > (float)stuntPrototype.value1 * 0.01f)
			{
				num = (float)stuntPrototype.value1 * 0.01f;
			}
			words.Add(new WordEntryItem(stuntPrototype.subType, Mathf.RoundToInt(num)));
		}
	}

	public void EquipStunt(long stuntId)
	{
		if (HaveStunt(stuntId))
		{
			StuntPrototype byId = StuntPrototype.GetById(stuntId);
			m_EquipedStuntIds[byId.stunt_type] = stuntId;
			RefreshPrototypes();
		}
	}

	public void UnEquipStunt(long stuntId)
	{
		StuntPrototype byId = StuntPrototype.GetById(stuntId);
		if (byId != null)
		{
			m_EquipedStuntIds.Remove(byId.stunt_type);
		}
		RefreshPrototypes();
	}

	public bool IsEquiped(long stuntID)
	{
		if (!HaveStunt(stuntID))
		{
			return false;
		}
		StuntPrototype byId = StuntPrototype.GetById(stuntID);
		if (m_EquipedStuntIds.TryGetValue(byId.stunt_type, out var value) && value == stuntID)
		{
			return true;
		}
		return false;
	}

	public float GetStuntEffectValue(StuntCustomType stuntCustomType, float baseValue)
	{
		if (!m_StuntEffects.ContainsKey((int)stuntCustomType))
		{
			return 0f;
		}
		if (m_StuntEffects[(int)stuntCustomType] == null)
		{
			return 0f;
		}
		StuntCustomEffect stuntCustomEffect = m_StuntEffects[(int)stuntCustomType];
		float num = (float)stuntCustomEffect.value1 * 0.01f * (baseValue + (float)stuntCustomEffect.value2) / (float)stuntCustomEffect.value3;
		if (num > (float)stuntCustomEffect.value1 * 0.01f)
		{
			num = (float)stuntCustomEffect.value1 * 0.01f;
		}
		return num;
	}

	public void OnCostJingli(int jingli, StuntCustomType type)
	{
		if (m_PlayerEntity != null)
		{
			m_PlayerEntity.m_UnitController.OnVigorChanged(Mathf.CeilToInt((float)(-jingli) + GetStuntEffectValue(type, jingli)));
		}
	}

	public void OnEntrustFinish()
	{
		CheckStuntsAndActive(NewConditionType.FinishEntrust);
	}

	public void OnLunDaoFinish(long npcId)
	{
		CheckStuntsAndActive(NewConditionType.LunDaoWithNpc);
	}

	public void OnAttriChange()
	{
		CheckStuntsAndActive(NewConditionType.NPCATTRI);
	}

	public void OnBeatSomeNPC()
	{
		CheckStuntsAndActive(NewConditionType.IsBeatSomeNPC);
	}

	public void OnZhengSongNpcItem()
	{
		CheckStuntsAndActive(NewConditionType.ZhengSongNpcItem);
	}

	public void OnUsedItem()
	{
		CheckStuntsAndActive(NewConditionType.UsedItem);
	}

	public void OnChessSuccess()
	{
		CheckStuntsAndActive(NewConditionType.XiaQiSuccess);
	}

	public void OnDiaoYuFinished()
	{
		CheckStuntsAndActive(NewConditionType.DiaoYuCount);
	}

	public void OnAutoChatFinished()
	{
		CheckStuntsAndActive(NewConditionType.AutoChat);
	}

	private void CheckStuntsAndActive(NewConditionType newConditionType)
	{
		foreach (StuntPrototype needCheckStunt in GetNeedCheckStunts(newConditionType))
		{
			bool flag = true;
			foreach (NewCondDef activeCondition in needCheckStunt.m_ActiveConditions)
			{
				bool flag2 = false;
				try
				{
					flag2 = ConditionPrototype.CheckOneNewCondDef(activeCondition);
				}
				catch (Exception message)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("stuntPrototype id=" + needCheckStunt.id + " 配置错误");
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message);
					}
				}
				flag = flag2;
				if (needCheckStunt.m_NewConditionTag == 1)
				{
					if (flag)
					{
						break;
					}
				}
				else if (needCheckStunt.m_NewConditionTag == 0 && !flag)
				{
					break;
				}
			}
			if (flag)
			{
				AddStunt(needCheckStunt.id);
			}
		}
	}

	private List<StuntPrototype> GetNeedCheckStunts(NewConditionType newConditionType)
	{
		List<StuntPrototype> list = new List<StuntPrototype>();
		foreach (KeyValuePair<long, StuntPrototype> mTemplate in StuntPrototype.mTemplateList)
		{
			StuntPrototype value = mTemplate.Value;
			if (!HaveStunt(value.id) && value.IsNeedCheckActiveCondition(newConditionType))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public int GetStuntLevel(AttriType attritype)
	{
		int num = -1;
		foreach (KeyValuePair<long, StuntInfo> stuntInfo in m_StuntInfos)
		{
			if (stuntInfo.Value.m_StuntPrototype.stunt_type == (int)attritype)
			{
				num = ((num < stuntInfo.Value.m_StuntPrototype.level) ? stuntInfo.Value.m_StuntPrototype.level : num);
			}
		}
		return num;
	}

	public void AddSpecialStunts(string stunts)
	{
		string[] array = stunts.Split("|");
		new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			StuntPrototype byId = StuntPrototype.GetById(int.Parse(array[i]));
			if (byId == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("要添加的特性" + array[i] + "在stunt表中不存在");
				}
			}
			else if (IdentityPrototype.GetByType(byId.stunt_type)[0].group < 100)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("要添加的特性" + array[i] + "不是老身份");
				}
			}
			else if (m_SpecialEquipStuntIds.ContainsKey(byId.stunt_type))
			{
				m_SpecialEquipStuntIds[byId.stunt_type] = byId.id;
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"要添加的特性{array[i]}所代表的身份类型{byId.stunt_type}已经添加了一个特性{m_SpecialEquipStuntIds[byId.stunt_type]}, 此次添加操作会替换原本特性");
				}
			}
			else
			{
				m_SpecialEquipStuntIds[byId.stunt_type] = byId.id;
				if (Debuger.EnableLog)
				{
					Debuger.LogError("特性" + array[i] + "添加成功");
				}
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_StuntInfos.Count > 0)
		{
			data.WritePropertyJson("m_StuntIds", m_StuntInfos.Keys.ToList());
		}
		if (m_EquipedStuntIds.Count > 0)
		{
			data.WritePropertyJson("m_EquipedStuntIds", m_EquipedStuntIds);
		}
		if (m_SpecialEquipStuntIds.Count > 0)
		{
			data.WritePropertyJson("m_SpecialEquipStuntIds", m_SpecialEquipStuntIds);
		}
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_StuntIds"))
		{
			m_StuntIds = JsonMapper.ToObject<List<int>>(data["m_StuntIds"].ToString());
		}
		if (data.ContainsKey("m_EquipedStuntIds"))
		{
			m_EquipedStuntIds = JsonMapper.ToObject<Dictionary<int, long>>(data["m_EquipedStuntIds"].ToString());
		}
		if (data.ContainsKey("m_SpecialEquipStuntIds"))
		{
			m_SpecialEquipStuntIds = JsonMapper.ToObject<Dictionary<int, long>>(data["m_SpecialEquipStuntIds"].ToString());
		}
	}

	public void InitLoad()
	{
		using (sInitLoad.Auto())
		{
			foreach (int stuntId in m_StuntIds)
			{
				if (!StuntPrototype.mTemplateList.ContainsKey(stuntId))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("NPC {0}  的特技ID {0} 不存在", m_UnitEntity.guid, stuntId);
					}
				}
				else
				{
					m_StuntInfos[stuntId] = new StuntInfo(stuntId);
				}
			}
			m_StuntIds.Clear();
			RefreshPrototypes();
		}
	}
}
