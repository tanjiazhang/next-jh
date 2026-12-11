using System.Collections.Generic;
using Excalibur;
using Unity.VisualScripting;
using UnityEngine;

namespace SweetPotato.Identity;

public class XiangShi : Excalibur.Singleton<XiangShi>
{
	public Dictionary<long, NpcEntity> daZuoDict = new Dictionary<long, NpcEntity>();

	private bool m_ShowAllPoint;

	private bool m_FirstUnlockAllPoint = true;

	public NpcEntity ClosestPoint { get; private set; }

	private UnitController playerCon => WorldManager.Instance.m_PlayerEntity.m_UnitController;

	private PlayerEntity playerEntity => WorldManager.Instance.m_PlayerEntity;

	public void GetClosestDaZuoPoint()
	{
		if (daZuoDict.Count == 0)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.completexiulian);
			ClosestPoint = null;
		}
		else
		{
			if (playerCon == null)
			{
				return;
			}
			float num = 0f;
			float num2 = -1f;
			NpcEntity npcEntity = null;
			foreach (KeyValuePair<long, NpcEntity> item in daZuoDict)
			{
				if (item.Value != null && item.Value.isActive)
				{
					num = Vector3.Distance(playerCon.Position, item.Value.savePos);
					if (num2 == -1f)
					{
						num2 = num;
						npcEntity = item.Value;
					}
					else if (num < num2)
					{
						num2 = num;
						npcEntity = item.Value;
					}
				}
			}
			if (npcEntity != ClosestPoint)
			{
				ClosestPoint = npcEntity;
				if (ClosestPoint != null)
				{
					MainView.instance?.m_MapPart?.m_MarkActiveChangedNpcIds.Add(ClosestPoint.guid);
					playerEntity.m_IsGuideToDaZuoPoint = true;
					playerEntity.m_Quest.ClearQuestZuiZhongCondId();
					Excalibur.Singleton<EntrustGlobalManager>.Instance.SetEntrustZhiYing(null);
					Excalibur.Singleton<XuanShangManager>.Instance.SetXuanShangQuestZhiYing(null);
					Excalibur.Singleton<MapAreaEventManager>.Instance.SetZhiYing(null);
					MainView.instance?.m_MainViewQuestView?.OnZuiZhongCondition();
				}
				else
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.noxiulianpoint);
				}
			}
		}
	}

	public void CancelSelectClosestPoint()
	{
		if (ClosestPoint != null && !m_ShowAllPoint)
		{
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(ClosestPoint.guid);
		}
		ClosestPoint = null;
		MainView.instance?.m_MapPart.ClearClosestDaZuoPoint();
	}

	public bool IsClosestPoint(long guid)
	{
		if (ClosestPoint != null)
		{
			return ClosestPoint.guid == guid;
		}
		return false;
	}

	public void DaZuoCompleted(long guid)
	{
		if (daZuoDict.ContainsKey(guid))
		{
			daZuoDict.Remove(guid);
			if (ClosestPoint != null && guid == ClosestPoint.guid)
			{
				ClosestPoint = null;
			}
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(guid);
		}
	}

	public void ShowAllPoint()
	{
		m_ShowAllPoint = true;
		if (playerEntity != null && m_FirstUnlockAllPoint)
		{
			if (!playerEntity.m_MapViewNewFilterToggle.ContainsKey(13))
			{
				playerEntity.m_MapViewNewFilterToggle[13] = false;
			}
			MainView.instance?.m_MapPart?.m_MarkActiveChangedNpcIds.AddRange(daZuoDict.Keys);
			m_FirstUnlockAllPoint = false;
		}
	}

	public void ShowOrHideAllPoint(bool isShow)
	{
		m_ShowAllPoint = isShow;
		if (!m_ShowAllPoint)
		{
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.AddRange(daZuoDict.Keys);
		}
		else
		{
			MainView.instance?.m_MapPart?.m_MarkActiveChangedNpcIds.AddRange(daZuoDict.Keys);
		}
	}

	public bool CanShowPoint(long guid, bool isBigMap = false)
	{
		if (m_ShowAllPoint && daZuoDict.ContainsKey(guid))
		{
			return true;
		}
		if (!isBigMap && ClosestPoint != null && ClosestPoint.guid == guid)
		{
			return true;
		}
		return false;
	}

	public void Clear()
	{
		daZuoDict.Clear();
		if (ClosestPoint != null)
		{
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(ClosestPoint.guid);
		}
		ClosestPoint = null;
		m_ShowAllPoint = false;
		m_FirstUnlockAllPoint = true;
		MainView.instance?.m_MapPart?.ClearClosestDaZuoPoint();
	}

	public void LoadDaZuoPoint()
	{
		daZuoDict.Clear();
		NpcEntity npcEntity = null;
		foreach (KeyValuePair<long, DaZuoInfo> mTemplate in DaZuoInfo.mTemplateList)
		{
			if (WorldManager.Instance.GetEntity(mTemplate.Key) is NpcEntity { isActive: not false } npcEntity2 && npcEntity2.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && npcEntity2.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DaZuo)
			{
				daZuoDict.Add(mTemplate.Key, npcEntity2);
			}
		}
	}
}
