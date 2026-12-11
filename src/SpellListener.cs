using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class SpellListener
{
	private class AvailableStatus
	{
		private ListenerSpellListenConditionType m_ConditionType;

		private float m_LifeTime;

		public float Hourglass;

		public AvailableStatus()
		{
		}

		public AvailableStatus(ListenerSpellListenConditionType conditionType, float lifeTime)
		{
			m_ConditionType = conditionType;
			m_LifeTime = lifeTime;
			Hourglass = lifeTime;
		}

		public void Reset()
		{
			Hourglass = m_LifeTime;
		}
	}

	public long ownerGuid;

	public long skillId;

	public int skillListenerDataId;

	public float latestEnableTime;

	private SpellPrototype m_SpellPrototype;

	private ListenerSpellData m_ListenerSpellData;

	private List<ListenerSpellListenStage> m_ListenStages = new List<ListenerSpellListenStage>();

	private List<ListenerSpellListenStage> m_RemoveStages = new List<ListenerSpellListenStage>();

	private Dictionary<ListenerSpellListenConditionType, List<long>> m_ConditionDatas = new Dictionary<ListenerSpellListenConditionType, List<long>>();

	private Dictionary<ListenerSpellListenConditionType, float> m_ConditionAvailableLifeTimes = new Dictionary<ListenerSpellListenConditionType, float>();

	private bool m_Available;

	private float m_removeTimer;

	private Dictionary<ListenerSpellListenConditionType, AvailableStatus> m_AvailableStatus = new Dictionary<ListenerSpellListenConditionType, AvailableStatus>();

	public bool Initial(long guid, long skillId, int skillListenerDataId)
	{
		ownerGuid = guid;
		this.skillId = skillId;
		this.skillListenerDataId = skillListenerDataId;
		m_SpellPrototype = SpellPrototype.GetSpellProtype(skillId);
		m_ListenerSpellData = ListenerSpellData.GetListenerSpellData(skillListenerDataId);
		if (!IsValid())
		{
			return false;
		}
		m_Available = false;
		m_removeTimer = 0f;
		HandleStage();
		HandleListenCondition();
		Singleton<SpellEventManager>.Instance.AddListener(SpellEventType.ListenerSpell, OnListener);
		return true;
	}

	public void OnDestroy()
	{
		Singleton<SpellEventManager>.Instance.RemoveListener(SpellEventType.ListenerSpell, OnListener);
	}

	public bool IsValid()
	{
		if (m_SpellPrototype != null)
		{
			return m_ListenerSpellData != null;
		}
		return false;
	}

	public int GetHud()
	{
		return m_ListenerSpellData.hud;
	}

	private void HandleStage()
	{
		if (!IsValid())
		{
			return;
		}
		string[] array = m_ListenerSpellData.listenStage.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			if (Enum.TryParse<ListenerSpellListenStage>(array[i], out var result) && !m_ListenStages.Contains(result))
			{
				m_ListenStages.Add(result);
			}
		}
		string[] array2 = m_ListenerSpellData.removeStage.Split("|");
		for (int j = 0; j < array2.Length; j++)
		{
			if (Enum.TryParse<ListenerSpellListenStage>(array2[j], out var result2) && !m_RemoveStages.Contains(result2))
			{
				m_RemoveStages.Add(result2);
			}
		}
	}

	private void HandleListenCondition()
	{
		if (!IsValid())
		{
			return;
		}
		string[] array = m_ListenerSpellData.listenCondition.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(",");
			if (array2.Length != 3 || !Enum.TryParse<ListenerSpellListenConditionType>(array2[0], out var result))
			{
				continue;
			}
			if (!m_ConditionDatas.ContainsKey(result))
			{
				m_ConditionDatas.Add(result, new List<long>());
			}
			string[] array3 = array2[1].Split("&");
			for (int j = 0; j < array3.Length; j++)
			{
				if (int.TryParse(array3[j], out var result2) && !m_ConditionDatas[result].Contains(result2))
				{
					m_ConditionDatas[result].Add(result2);
				}
			}
			if (float.TryParse(array2[2], out var result3))
			{
				m_ConditionAvailableLifeTimes[result] = result3;
			}
		}
	}

	private void OnListener(ListenerSpellListenStage stage, params long[] datas)
	{
		if (datas.Length != 0 && datas[0] == ownerGuid)
		{
			if (Check(bEnable: true, m_ListenStages, stage, datas))
			{
				Enable();
			}
			if (Check(bEnable: false, m_RemoveStages, stage, datas))
			{
				Disable();
			}
		}
	}

	private bool Check(bool bEnable, List<ListenerSpellListenStage> stages, ListenerSpellListenStage stage, params long[] datas)
	{
		if (stages.Contains(stage))
		{
			switch (stage)
			{
			case ListenerSpellListenStage.SpellStart:
			case ListenerSpellListenStage.SpellEnd:
			case ListenerSpellListenStage.ChargeEnd:
			case ListenerSpellListenStage.ChannelEffect:
			case ListenerSpellListenStage.SpellPostCastDelayStart:
				return MeetCondition(bEnable, ListenConditionType.Skill, datas);
			case ListenerSpellListenStage.BuffStart:
			case ListenerSpellListenStage.BuffEnd:
				return MeetCondition(bEnable, ListenConditionType.Buff, datas);
			}
		}
		return false;
	}

	private bool MeetCondition(bool bEnable, ListenConditionType type, params long[] datas)
	{
		if (datas.Length < 2)
		{
			return false;
		}
		switch (type)
		{
		case ListenConditionType.Skill:
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(datas[1]);
			if (spellProtype == null)
			{
				return false;
			}
			foreach (KeyValuePair<ListenerSpellListenConditionType, List<long>> conditionData in m_ConditionDatas)
			{
				bool flag2 = false;
				switch (conditionData.Key)
				{
				case ListenerSpellListenConditionType.SkillId:
					flag2 = conditionData.Value.Contains(datas[1]);
					break;
				case ListenerSpellListenConditionType.SkillType:
					flag2 = conditionData.Value.Contains(spellProtype.spellType);
					break;
				case ListenerSpellListenConditionType.SkillRealType:
					flag2 = conditionData.Value.Contains(spellProtype.spellRealType);
					break;
				}
				if (flag2)
				{
					ConditionAvailableStatus(conditionData.Key, bEnable);
				}
			}
			break;
		}
		case ListenConditionType.Buff:
		{
			SpellEffect infoById = SpellEffect.GetInfoById(datas[0]);
			if (infoById == null)
			{
				return false;
			}
			foreach (KeyValuePair<ListenerSpellListenConditionType, List<long>> conditionData2 in m_ConditionDatas)
			{
				bool flag = false;
				switch (conditionData2.Key)
				{
				case ListenerSpellListenConditionType.EffectId:
					flag = conditionData2.Value.Contains(datas[0]);
					break;
				case ListenerSpellListenConditionType.EffectType:
					flag = conditionData2.Value.Contains(infoById.buffType);
					break;
				case ListenerSpellListenConditionType.EffectSubType:
					flag = conditionData2.Value.Contains(infoById.effectSubType);
					break;
				}
				if (flag)
				{
					ConditionAvailableStatus(conditionData2.Key, bEnable);
				}
			}
			break;
		}
		}
		return false;
	}

	private void ConditionAvailableStatus(ListenerSpellListenConditionType conditionType, bool bAdd)
	{
		if (bAdd)
		{
			if (m_AvailableStatus.ContainsKey(conditionType))
			{
				m_AvailableStatus[conditionType].Reset();
				return;
			}
			AvailableStatus value = new AvailableStatus(conditionType, m_ConditionAvailableLifeTimes[conditionType]);
			m_AvailableStatus[conditionType] = value;
		}
		else if (m_AvailableStatus.ContainsKey(conditionType))
		{
			m_AvailableStatus.Remove(conditionType);
		}
	}

	private void Enable()
	{
		latestEnableTime = Time.time;
	}

	private void Disable()
	{
	}

	public void Update()
	{
		if (!IsValid())
		{
			return;
		}
		int num = 0;
		while (num < m_AvailableStatus.Count)
		{
			KeyValuePair<ListenerSpellListenConditionType, AvailableStatus> keyValuePair = m_AvailableStatus.ElementAt(num);
			if (keyValuePair.Value.Hourglass > 0f)
			{
				keyValuePair.Value.Hourglass -= Time.deltaTime;
				num++;
			}
			else
			{
				m_AvailableStatus.Remove(keyValuePair.Key);
			}
		}
	}

	public bool Available()
	{
		foreach (KeyValuePair<ListenerSpellListenConditionType, AvailableStatus> item in m_AvailableStatus)
		{
			if (item.Value.Hourglass > 0f)
			{
				return true;
			}
		}
		return false;
	}
}
