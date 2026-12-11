using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class WayPointEventManager : MonoBehaviour
{
	public static WayPointEventManager Instance;

	public bool mbPause;

	public Dictionary<long, WayPointEventEntity> m_WayPointEventEntityDir = new Dictionary<long, WayPointEventEntity>();

	public HashSet<long> wayPointEventGuidList = new HashSet<long>();

	public HashSet<long> usedWayPointIdList = new HashSet<long>();

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void ClearData()
	{
		mbPause = false;
		m_WayPointEventEntityDir.Clear();
		wayPointEventGuidList.Clear();
		usedWayPointIdList.Clear();
	}

	public void RemoveByWayPointEventType(WayPointEventType wayPointEventType)
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, WayPointEventEntity> item in m_WayPointEventEntityDir)
		{
			if (item.Value != null)
			{
				WayPointEvent infoById = WayPointEvent.GetInfoById(item.Value.wayPointEventId);
				if (infoById != null && (WayPointEventType)infoById.type == wayPointEventType)
				{
					list.Add(item.Key);
				}
			}
		}
		foreach (long item2 in list)
		{
			Remove(item2);
		}
	}

	public void OnFinishWayPiont(long guid)
	{
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (!(unit == null))
		{
			long closestPointIndex = WayPoint.GetClosestPointIndex(unit.Position);
			DoAction(guid, closestPointIndex);
		}
	}

	public bool CanContinueWayPointEvent()
	{
		if (WorldManager.Instance.m_bEnterEditMode)
		{
			return false;
		}
		if (WorldManager.Instance.m_bLoadingSceneMain)
		{
			return false;
		}
		if (WorldManager.Instance.m_bLoadingScene)
		{
			return false;
		}
		if (!AppGame.Instance.mbRandomNpc)
		{
			return false;
		}
		if (mbPause)
		{
			return false;
		}
		if (WorldManager.Instance.m_IsInJuQing)
		{
			return false;
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if (npcChatView != null && !npcChatView.IsClosed())
		{
			return false;
		}
		if (PlayerController.Instance.m_IsInCombat)
		{
			return false;
		}
		if (!PlayerController.Instance.m_AllowPlayerAction)
		{
			return false;
		}
		if (!PlayerController.Instance.canInteract)
		{
			return false;
		}
		if (PlayerController.Instance.m_bBanMoveByScript)
		{
			return false;
		}
		if (!PlayerController.Instance.m_CanCastSpell)
		{
			return false;
		}
		if (WorldManager.Instance.m_IsConditionAnim)
		{
			return false;
		}
		if (!PlayerController.Instance.m_PlayerEntity.m_CanContinueWayPointEvent)
		{
			return false;
		}
		if (PlayerController.Instance.m_PlayerEntity.m_JailFriendHelp)
		{
			return false;
		}
		Form form = MainUILayer.Instance.TopForm();
		if (form != null && !form.IsClosed() && form.GetFormType() != FormType.FORM_TYPE_MAINVIEW)
		{
			return false;
		}
		if (WorldManager.Instance.m_TouchInput != null && !WorldManager.Instance.m_TouchInput.Enable)
		{
			return false;
		}
		if ((double)(Time.time - NpcChatView.npcChatViewCloseTime) < 0.5)
		{
			return false;
		}
		if (PlayerController.Instance.DoingAction)
		{
			return false;
		}
		if ((!PlayerController.Instance.CanMove() && !PlayerController.Instance.IsCastingMoveSpell()) || PlayerController.Instance.DoingAction || PlayerController.Instance.m_CanCombo)
		{
			return false;
		}
		if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.GetCameraCtrlType() == CameraCtrlType.Camera_Anim)
		{
			return false;
		}
		if (Tools.HasOtherViewOpen())
		{
			return false;
		}
		if (PlayerController.Instance.m_PlayerStateComponent != null && PlayerController.Instance.m_PlayerStateComponent.m_IsDashing)
		{
			return false;
		}
		if (!PlayerController.Instance.enabled)
		{
			return false;
		}
		if (MySceneManager.Instance != null && MySceneManager.Instance.IsLoading() && PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE && LoadingView.Instance != null)
		{
			return false;
		}
		return true;
	}

	public void DoAction(long guid, long wayPointId, bool mbUseType1And2 = false)
	{
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (unit == null || !(unit.m_entity is NpcEntity npcEntity) || !npcEntity.IsRandomNpc() || (npcEntity.IsRandomNpc() && npcEntity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU) || wayPointEventGuidList.Contains(guid) || !CanContinueWayPointEvent() || npcEntity.IsJailNpc() || Singleton<JailManager>.Instance.IsJailNpc(guid) || TeamManager.Instance.IsPlayerTeamID(npcEntity.m_TeamId))
		{
			return;
		}
		WayPoint infoById = WayPoint.GetInfoById(wayPointId);
		if (infoById == null)
		{
			return;
		}
		WayPointEvent wayPointEvent = null;
		if (WorldManager.Instance.m_PlayerEntity.m_ItemActionType != ItemActionType.None && Vector3.Distance(unit.Position, PlayerController.Instance.Position) <= 15f)
		{
			switch (WorldManager.Instance.m_PlayerEntity.m_ItemActionType)
			{
			case ItemActionType.HuaYuan:
				wayPointEvent = WayPointEvent.GetInfoById(120000);
				break;
			case ItemActionType.Music:
				wayPointEvent = WayPointEvent.GetInfoById(120000);
				break;
			}
		}
		if (wayPointEvent == null)
		{
			if (!mbUseType1And2 && WayPoint.mSingleJointList.Contains(infoById.id) && Random.Range(0, 10000) <= 8000)
			{
				mbUseType1And2 = true;
			}
			if (WayPointEvent.mTemplateGroupDir.ContainsKey(infoById.eventGroup))
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (WayPointEvent item in WayPointEvent.mTemplateGroupDir[infoById.eventGroup])
				{
					if (item == null || !AnswerViewNew.IsMatchMultCondition(item.condition, null) || dictionary.ContainsKey(item.id))
					{
						continue;
					}
					if (mbUseType1And2)
					{
						WayPointEventType type = (WayPointEventType)item.type;
						if ((uint)type > 1u)
						{
							continue;
						}
					}
					dictionary.Add(item.id, item.chance);
				}
				wayPointEvent = WayPointEvent.GetInfoById(Tools.RandomOne(dictionary));
			}
		}
		if (wayPointEvent != null)
		{
			new WayPointEventEntity(guid, wayPointId, wayPointEvent.id).DoAction();
		}
	}

	public void Remove(long guid)
	{
		if (m_WayPointEventEntityDir.ContainsKey(guid))
		{
			m_WayPointEventEntityDir[guid]?.Remove();
		}
	}

	public bool IsSpecialQieCuoEventNpc(long guid)
	{
		if (m_WayPointEventEntityDir.ContainsKey(guid))
		{
			WayPointEventEntity wayPointEventEntity = m_WayPointEventEntityDir[guid];
			if (wayPointEventEntity != null)
			{
				WayPointEvent infoById = WayPointEvent.GetInfoById(wayPointEventEntity.wayPointEventId);
				if (infoById != null)
				{
					WayPointEventType type = (WayPointEventType)infoById.type;
					if ((uint)(type - 14) <= 1u)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void FreezeTime(long guid)
	{
		if (Instance.m_WayPointEventEntityDir.ContainsKey(guid) && Instance.m_WayPointEventEntityDir[guid] != null && WorldManager.Instance.GetEntity(guid) is NpcEntity entity)
		{
			AutomatScriptManager.Instance.PauseScript(200L, entity);
		}
	}

	public void UnFreezeTime(long guid)
	{
		if (Instance.m_WayPointEventEntityDir.ContainsKey(guid) && Instance.m_WayPointEventEntityDir[guid] != null && WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			AutomatScriptManager.Instance.UnPauseScript(200L, npcEntity);
			NpcController npcController = npcEntity.m_UnitController as NpcController;
			if (npcController != null)
			{
				npcController.m_AutomatAIScript.m_bUpdateable = false;
			}
		}
	}

	public void AddEventGuid(long guid)
	{
		if (!wayPointEventGuidList.Contains(guid))
		{
			wayPointEventGuidList.Add(guid);
		}
	}

	public void RemoveEventGuid(long guid)
	{
		if (wayPointEventGuidList.Contains(guid))
		{
			wayPointEventGuidList.Remove(guid);
		}
	}
}
