using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class VersionChangeManager : MonoBehaviour
{
	public static VersionChangeManager Instance;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void AddData()
	{
		if (VersionChange.maxVersionId <= GameSaving.Instance.saveFileVersion)
		{
			return;
		}
		UnitEntity unitEntity = null;
		bool flag = false;
		foreach (KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> item in VersionChange.mTemplateDir)
		{
			if (item.Key <= GameSaving.Instance.saveFileVersion || !item.Value.ContainsKey(1))
			{
				continue;
			}
			foreach (KeyValuePair<int, List<long>> item2 in item.Value[1])
			{
				foreach (long item3 in item2.Value)
				{
					switch ((VersionSheetType)item2.Key)
					{
					case VersionSheetType.VST_NPCPRO:
					{
						NpcPrototype infoById2 = NpcPrototype.GetInfoById(item3, mbShowLog: false);
						if (infoById2 == null)
						{
							break;
						}
						unitEntity = WorldManager.Instance.GetEntity(infoById2.id);
						flag = false;
						if (unitEntity != null)
						{
							flag = unitEntity.activeByScript;
						}
						if (infoById2.characterlineFlag == 0 || (infoById2.characterlineFlag & WorldManager.Instance.GetCharacterLine()) != 0)
						{
							if (infoById2.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL)
							{
								WorldManager.Instance.RemoveEntity(infoById2.id);
								EntityFactory.CreateEntity(infoById2.id, infoById2.id);
							}
							else if (infoById2.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL)
							{
								WorldManager.Instance.RemoveEntity(infoById2.id);
								EntityFactory.CreateEntity(infoById2.id, infoById2.id);
							}
							unitEntity = WorldManager.Instance.GetEntity(infoById2.id);
							if (unitEntity != null && flag)
							{
								unitEntity.isActive = true;
								unitEntity.activeByScript = true;
							}
						}
						break;
					}
					case VersionSheetType.VST_AREATRIGGER:
					{
						Areatrigger infoById = Areatrigger.GetInfoById(item3);
						if (infoById != null && infoById.bSave == 1)
						{
							AreaTriggerEntity areaTriggerEntity = new AreaTriggerEntity();
							areaTriggerEntity.guid = infoById.id;
							areaTriggerEntity.tempid = infoById.id;
							areaTriggerEntity.count = infoById.triggerCount;
							areaTriggerEntity.m_EntityType = EntityType.P_TRIGGER;
							areaTriggerEntity.saveMapid = infoById.mapID;
							areaTriggerEntity.isActive = infoById.isactive == 1;
							WorldManager.Instance.AddEntity(areaTriggerEntity.guid, areaTriggerEntity);
						}
						break;
					}
					}
				}
			}
		}
	}

	public void IsNeedDelete()
	{
		_ = VersionChange.maxVersionId;
		_ = GameSaving.Instance.saveFileVersion;
	}

	public bool WillModDataNpcAttriDynamic(NpcEntity npcEntity)
	{
		if (npcEntity == null)
		{
			return false;
		}
		if (VersionChange.maxVersionId <= GameSaving.Instance.saveFileVersion)
		{
			return false;
		}
		NpcAttriDynamic info = NpcAttriDynamic.GetInfo(npcEntity);
		if (info == null)
		{
			return false;
		}
		long id = info.id;
		foreach (KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> item in VersionChange.mTemplateDir)
		{
			if (item.Key > GameSaving.Instance.saveFileVersion && item.Value.ContainsKey(3) && item.Value[3].ContainsKey(5) && item.Value[3][5].Contains(id))
			{
				return true;
			}
		}
		return false;
	}
}
