using System.Collections.Generic;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class WayPointEventEntity
{
	public long guid;

	public long wayPointId;

	public int wayPointEventId;

	public long scriptUseTargetNpcGuid;

	public int scriptUsePopId;

	public int scriptUseChatId;

	public int scriptUseChatId1;

	public int scriptUseChatId2;

	public string scriptUseAnim;

	public string scriptUseTargetNpcAnim;

	public WayPointEventEntity(long _guid, long _wayPointId, int _wayPointEventId)
	{
		guid = _guid;
		wayPointId = _wayPointId;
		wayPointEventId = _wayPointEventId;
	}

	public void Reset()
	{
	}

	public void DoAction()
	{
		NpcController npcController = WorldManager.Instance.GetUnit(guid) as NpcController;
		if (npcController == null || npcController.m_NpcEntity == null || !npcController.gameObject.activeInHierarchy)
		{
			return;
		}
		WayPointEvent infoById = WayPointEvent.GetInfoById(wayPointEventId);
		if (infoById == null)
		{
			return;
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		bool flag = false;
		List<long> list = new List<long>();
		switch ((WayPointEventType)infoById.type)
		{
		case WayPointEventType.WPET_RandomAction:
			if (SetWayPointNpcAnim(infoById))
			{
				flag = true;
			}
			break;
		case WayPointEventType.WPET_FixedAction:
			if (SetWayPointNpcAnim(infoById))
			{
				scriptUseTargetNpcGuid = guid;
				scriptUsePopId = infoById.misvalueInt;
				flag = true;
			}
			break;
		case WayPointEventType.WPET_TalkWithNpc:
			list = GetNpcListAround(npcController, 5.5f);
			if (list.Count > 0 && SetWayPointNpcAnim(infoById))
			{
				int index2 = Random.Range(0, list.Count);
				if (SetWayPointTargetNpcAnim(list[index2]))
				{
					scriptUseTargetNpcGuid = list[index2];
					scriptUsePopId = infoById.misvalueInt;
					flag = true;
				}
			}
			break;
		case WayPointEventType.WPET_AcceptWeiTuo:
		{
			list = GetNpcListAround(npcController, 5.5f);
			for (int i = 0; i < list.Count; i++)
			{
				if (!Singleton<EntrustGlobalManager>.Instance.IsNpcHaveEntrust(list[i]))
				{
					list.RemoveAt(i);
					i--;
				}
			}
			if (list.Count > 0 && SetWayPointNpcAnim(infoById))
			{
				int index = Random.Range(0, list.Count);
				if (SetWayPointTargetNpcAnim(list[index]))
				{
					scriptUseTargetNpcGuid = list[index];
					scriptUsePopId = infoById.misvalueInt;
					flag = true;
				}
			}
			break;
		}
		case WayPointEventType.WPET_FaBuWeiTuo:
			if (!WayPointEventManager.Instance.wayPointEventGuidList.Contains(1L) && !PlayerController.Instance.m_IsInSightCombat && Singleton<EntrustGlobalManager>.Instance.IsNpcHaveEntrust(npcController.guid) && !Singleton<EntrustGlobalManager>.Instance.IsMaxAcceptEntrustCount() && Vector3.Distance(npcController.Position, PlayerController.Instance.Position) < 5.5f)
			{
				string[] array4 = infoById.misVauleStr.Split('|');
				if (array4.Length != 0)
				{
					int num4 = Random.Range(0, array4.Length);
					int.TryParse(array4[num4], out scriptUseChatId);
					scriptUseTargetNpcGuid = guid;
					scriptUsePopId = infoById.misvalueInt;
					flag = true;
					WayPointEventManager.Instance.AddEventGuid(1L);
				}
			}
			break;
		case WayPointEventType.WPET_PlayerQieCuo:
		case WayPointEventType.WPET_PlayerBiDou:
		case WayPointEventType.WPET_PlayerQingJiao:
		case WayPointEventType.WPET_PlayerRob:
		case WayPointEventType.WPET_PlayerYouPian:
		{
			if (npcController.m_NpcEntity.IsBaiXingType() || (npcChatView != null && !npcChatView.IsClosed()) || WayPointEventManager.Instance.wayPointEventGuidList.Contains(1L) || PlayerController.Instance.m_IsInSightCombat || !(Vector3.Distance(npcController.Position, PlayerController.Instance.Position) < 5.5f))
			{
				break;
			}
			string[] array = infoById.misVauleStr.Split('|');
			if (array.Length != 0)
			{
				int num = Random.Range(0, array.Length);
				int.TryParse(array[num], out scriptUseChatId);
				scriptUseTargetNpcGuid = guid;
				scriptUsePopId = infoById.misvalueInt;
				flag = true;
				WayPointEventManager.Instance.AddEventGuid(1L);
			}
			if (!flag)
			{
				break;
			}
			WayPointEventType type = (WayPointEventType)infoById.type;
			if ((uint)(type - 14) <= 1u)
			{
				string[] array2 = infoById.misVauleStr1.Split('|');
				if (array2.Length != 0)
				{
					int num2 = Random.Range(0, array2.Length);
					int.TryParse(array2[num2], out scriptUseChatId1);
				}
				string[] array3 = infoById.misVauleStr2.Split('|');
				if (array3.Length != 0)
				{
					int num3 = Random.Range(0, array3.Length);
					int.TryParse(array3[num3], out scriptUseChatId2);
				}
			}
			break;
		}
		case WayPointEventType.WPET_FindShopNpc:
		{
			NpcController unitByType = WorldManager.Instance.GetUnitByType(7, 0, guid);
			if (unitByType != null && SetWayPointNpcAnim(infoById))
			{
				Random.Range(0, list.Count);
				if (SetWayPointTargetNpcAnim(unitByType.guid))
				{
					scriptUseTargetNpcGuid = unitByType.guid;
					scriptUsePopId = (NpcInteract.mTemplateListMerchant.ContainsKey(unitByType.guid) ? NpcInteract.GetInfoById(NpcInteract.mTemplateListMerchant[unitByType.guid]).param0 : 0);
					flag = true;
				}
			}
			break;
		}
		case WayPointEventType.WPET_VirtualEvent:
		{
			List<VirtualEvent> npcVirtualEvents = Singleton<VirtualEventManager>.Instance.GetNpcVirtualEvents(guid);
			List<VirtualEvent> list2 = new List<VirtualEvent>();
			foreach (VirtualEvent item in npcVirtualEvents)
			{
				if (item != null && item.Prototype != null && item.Prototype.finishCondition != null && item.Prototype.finishCondition.Length != 0 && item.Prototype.finishCondition[0].answerValue.Length != 0)
				{
					AnswerViewNew.ExtraConditonType conditionType = item.Prototype.finishCondition[0].answerValue[0].conditionType;
					if (conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua || conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustCanFiniseEntrustKeys)
					{
						list2.Add(item);
					}
				}
			}
			if (list2.Count > 0 && SetWayPointNpcAnim(infoById))
			{
				int index3 = Random.Range(0, list2.Count);
				npcController.m_NpcEntity.targetOfRandomVirtualEvent = list2[index3];
				flag = true;
			}
			break;
		}
		case WayPointEventType.WPET_InvitePlayerAcceptWeiTuo:
			if ((!(npcChatView != null) || npcChatView.IsClosed()) && Singleton<EntrustGlobalManager>.Instance.IsNpcHaveEntrust(npcController.guid) && !Singleton<EntrustGlobalManager>.Instance.IsMaxAcceptEntrustCount())
			{
				string[] array5 = infoById.misVauleStr.Split('|');
				if (array5.Length != 0)
				{
					int num5 = Random.Range(0, array5.Length);
					int.TryParse(array5[num5], out scriptUseChatId);
					scriptUseTargetNpcGuid = guid;
					scriptUsePopId = infoById.misvalueInt;
					flag = true;
				}
			}
			break;
		case WayPointEventType.WPET_PlayerHuaYuan:
			if ((!(npcChatView != null) || npcChatView.IsClosed()) && WorldManager.Instance.m_PlayerEntity.m_ItemActionType == ItemActionType.HuaYuan)
			{
				scriptUseTargetNpcGuid = guid;
				scriptUsePopId = infoById.misvalueInt;
				flag = true;
				WayPointEventManager.Instance.AddEventGuid(1L);
				ActionItemManager.Instance.AddNpcId(guid);
			}
			break;
		case WayPointEventType.WPET_PlayerMusic:
			if ((!(npcChatView != null) || npcChatView.IsClosed()) && WorldManager.Instance.m_PlayerEntity.m_ItemActionType == ItemActionType.Music)
			{
				scriptUseTargetNpcGuid = guid;
				scriptUsePopId = infoById.misvalueInt;
				flag = true;
				WayPointEventManager.Instance.AddEventGuid(1L);
				ActionItemManager.Instance.AddNpcId(guid);
			}
			break;
		}
		if (!flag || WayPointEventManager.Instance.usedWayPointIdList.Contains(wayPointId))
		{
			return;
		}
		WayPointEventManager.Instance.usedWayPointIdList.Add(wayPointId);
		if (!WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(guid))
		{
			WayPointEventManager.Instance.m_WayPointEventEntityDir.Add(guid, this);
		}
		else
		{
			WayPointEventManager.Instance.m_WayPointEventEntityDir[guid] = this;
		}
		npcController.m_AutomatAIScript.m_bUpdateable = false;
		npcController.StopMoveAlongWayPoint();
		if (npcController.m_NpcXiuXianAnimComponent != null)
		{
			npcController.m_NpcXiuXianAnimComponent.ExitXiuXian();
		}
		WayPointEventManager.Instance.AddEventGuid(npcController.guid);
		npcController.m_Entity.targetOfRandomNpc = scriptUseTargetNpcGuid;
		NpcController npcController2 = WorldManager.Instance.GetUnit(scriptUseTargetNpcGuid) as NpcController;
		if (npcController2 != null)
		{
			WayPointEventManager.Instance.AddEventGuid(npcController2.guid);
			npcController2.m_AutomatAIScript.m_bUpdateable = false;
			npcController2.StopMoveAlongWayPoint();
			if (npcController2.m_NpcXiuXianAnimComponent != null)
			{
				npcController2.m_NpcXiuXianAnimComponent.ExitXiuXian();
			}
		}
		AutomatScriptManager.Instance.ExeScript(200L, npcController.m_Entity, AutomatScript.ScriptType.ST_AI);
	}

	public void Remove()
	{
		WayPointEvent infoById = WayPointEvent.GetInfoById(wayPointEventId);
		if (infoById == null)
		{
			return;
		}
		WayPointEventManager.Instance.RemoveEventGuid(guid);
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			_ = infoById.type;
			_ = 12;
			AutomatScriptManager.Instance.RemoveScript(200u, npcEntity);
			npcEntity.targetOfRandomNpc = 0L;
			if (npcEntity.m_UnitController != null)
			{
				NpcController npcController = npcEntity.m_UnitController as NpcController;
				if (npcController != null)
				{
					npcController.StopMoveAlongWayPoint();
					if ((infoById.type != 5 || (npcController.m_MoveComponent != null && npcController.m_MoveComponent.IsNavStop())) && npcController.m_AnimationComponent != null)
					{
						npcController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
					}
					if (npcController.m_AutomatAIScript != null)
					{
						npcController.m_AutomatAIScript.m_bUpdateable = true;
					}
				}
			}
		}
		WayPointEventType type = (WayPointEventType)infoById.type;
		if ((uint)(type - 4) <= 3u || (uint)(type - 14) <= 1u)
		{
			WayPointEventManager.Instance.RemoveEventGuid(1L);
		}
		if (scriptUseTargetNpcGuid != guid)
		{
			WayPointEventManager.Instance.RemoveEventGuid(scriptUseTargetNpcGuid);
			NpcController npcController2 = WorldManager.Instance.GetUnit(scriptUseTargetNpcGuid) as NpcController;
			if (npcController2 != null)
			{
				if (npcController2.m_AnimationComponent != null)
				{
					npcController2.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
				}
				if (npcController2.m_AutomatAIScript != null)
				{
					npcController2.m_AutomatAIScript.m_bUpdateable = true;
				}
				if (npcController2.m_NpcPatrolComponent != null)
				{
					npcController2.m_NpcPatrolComponent.EnterPatrol();
				}
			}
		}
		WayPointEventManager.Instance.m_WayPointEventEntityDir.Remove(guid);
		WayPointEventManager.Instance.usedWayPointIdList.Remove(wayPointId);
		if (WayPoint.mSingleJointList.Contains(wayPointId))
		{
			type = (WayPointEventType)infoById.type;
			if ((uint)type <= 1u && Random.Range(0, 10000) <= 5000)
			{
				WayPointEventManager.Instance.DoAction(guid, wayPointId, mbUseType1And2: true);
			}
		}
	}

	public bool SetWayPointNpcAnim(WayPointEvent wayPointEvent)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return false;
		}
		if (Tools.IsStrAvailable(wayPointEvent.misVauleStr))
		{
			string[] array = wayPointEvent.misVauleStr.Split('&');
			if (array.Length != 0)
			{
				string[] array2 = array[0].Split('|');
				string[] array3 = null;
				if (array.Length == 2)
				{
					array3 = array[1].Split('|');
				}
				if (array2.Length != 0 && npcEntity.IsMale())
				{
					int num = Random.Range(0, array2.Length);
					scriptUseAnim = array2[num];
				}
				else if (array3.Length != 0 && npcEntity.IsFemale())
				{
					int num = Random.Range(0, array3.Length);
					scriptUseAnim = array3[num];
				}
				if (Tools.IsStrAvailable(scriptUseAnim))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool SetWayPointTargetNpcAnim(long targetNpcGuid)
	{
		NpcController npc = WorldManager.Instance.GetNpc(targetNpcGuid);
		if (npc == null)
		{
			return false;
		}
		if (npc.m_NpcXiuXianAnimComponent == null)
		{
			return false;
		}
		if (!npc.m_MeshComponent.m_MeshObject.activeInHierarchy)
		{
			return false;
		}
		List<string> allAnims = npc.m_NpcXiuXianAnimComponent.GetAllAnims();
		if (allAnims.Count > 0)
		{
			int index = Random.Range(0, allAnims.Count);
			scriptUseTargetNpcAnim = allAnims[index];
			if (Tools.IsStrAvailable(scriptUseTargetNpcAnim))
			{
				return true;
			}
		}
		return false;
	}

	private List<long> GetNpcListAround(NpcController npcController, float distance)
	{
		List<long> list = new List<long>();
		foreach (LocatableController value in WorldManager.Instance.m_Dir.Values)
		{
			if (value == null || !(value is NpcController))
			{
				continue;
			}
			NpcController npcController2 = (NpcController)value;
			if (!npcController2.m_Entity.m_CompareWithPlayer && !npcController2.m_Entity.m_RobbedByPlayer && !npcController2.IsInSightCombat() && !npcController2.m_IsInCombat && npcController2.m_MeshComponent.IsLoadComplete() && npcController2.m_Entity.m_nHostileColor != HOSTILE_COLOR.HOS_COLOR_RED && npcController2.m_MeshComponent.m_MeshObject.activeInHierarchy && !(npcController2 == null) && !npcController2.m_Entity.IsDead() && npcController2.m_Entity.m_CanInteract && !WorldManager.Instance.m_WillRemoveId.Contains(value.guid) && (npcController2.m_NpcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FUCTION || !npcController2.m_AutomatChatScript.m_Loaded) && npcController2.m_NpcEntity.IsJiaoHuNpc() && npcController2.m_NpcEntity.IsHumanOrAnimal() && !npcController2.m_NpcEntity.IsAnimal())
			{
				NpcPrototype.NPC_SUB_TYPE npcSubType = npcController2.m_NpcEntity.m_NpcPrototype.NpcSubType;
				if ((uint)(npcSubType - 2) > 1u && (uint)(npcSubType - 5) > 7u && value.guid != npcController.guid && !WayPointEventManager.Instance.wayPointEventGuidList.Contains(value.guid) && !WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(value.guid) && npcController2.m_NpcEntity.m_NpcPrototypeBase.id != 3061 && Vector3.Distance(npcController.Position, npcController2.Position) < distance)
				{
					list.Add(value.guid);
				}
			}
		}
		return list;
	}
}
