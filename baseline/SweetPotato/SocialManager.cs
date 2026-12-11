using System;
using System.Collections;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class SocialManager
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	public List<int> m_talkedUnitId = new List<int>();

	public List<long> auto_talkedUnitId = new List<long>();

	public SocialManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		m_talkedUnitId.Clear();
		auto_talkedUnitId.Clear();
	}

	public bool IsPlayerAutoTalked(long talkid)
	{
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return false;
		}
		return auto_talkedUnitId.Contains(talkid);
	}

	public void AddPlayerAutoTalk(long talkid)
	{
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return;
		}
		if (!auto_talkedUnitId.Contains(talkid))
		{
			auto_talkedUnitId.Add(talkid);
		}
		AppGame.Instance.StartCoroutine(WaitSendEvent(talkid));
		try
		{
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_AutoChat);
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}

	private IEnumerator WaitSendEvent(long talkid)
	{
		yield return new WaitForSeconds(0.5f);
		while (Tools.HasOtherViewOpen())
		{
			yield return new WaitForEndOfFrame();
		}
		WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat, talkid);
		WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat, talkid, NewConditionType.AutoChat);
		WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnAutoChatFinished();
	}

	public void DeletePlayerAutoTalk(int talkid)
	{
		if (IsPlayerAutoTalked(talkid))
		{
			auto_talkedUnitId.Remove(talkid);
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("m_talkedUnitId"))
		{
			m_talkedUnitId = JsonMapper.ToObject<List<int>>(data["m_talkedUnitId"].ToString());
		}
		if (data.Keys.Contains("auto_talkedUnitId"))
		{
			auto_talkedUnitId = JsonMapper.ToObject<List<long>>(data["auto_talkedUnitId"].ToString());
		}
	}

	public void InitLoad()
	{
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_talkedUnitId.Count > 0)
		{
			data.WritePropertyJson("m_talkedUnitId", m_talkedUnitId);
		}
		if (auto_talkedUnitId.Count > 0)
		{
			data.WritePropertyJson("auto_talkedUnitId", auto_talkedUnitId);
		}
	}
}
