using System;
using Unity.Profiling;

namespace SweetPotato;

public class EntityFactory
{
	private static readonly ProfilerMarker sCreateEntity = new ProfilerMarker("CreateEntity");

	public static UnitEntity CreateEntity(long guid, long protoid, bool fromRefreshManager = false, bool notCreateRelationShip = false, bool notAddMenPai = false)
	{
		using (sCreateEntity.Auto())
		{
			NpcEntity npcEntity = null;
			try
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(protoid, mbShowLog: false);
				if (infoById == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("CreateEntity,guid:{0},protoid:{1} npcPrototype == null", guid, protoid);
					}
					return null;
				}
				switch (infoById.NpcSubType)
				{
				case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
				{
					NpcEntity npcEntity4 = (npcEntity = new MineEntity());
					if (!WorldManager.Instance.HasEntity(guid))
					{
						WorldManager.Instance.AddEntity(guid, npcEntity);
					}
					npcEntity4.Init(guid, infoById);
					npcEntity4.DoAfterInitAction(fromRefreshManager);
					break;
				}
				case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
				{
					NpcEntity npcEntity3 = (npcEntity = new TreasureEntity());
					if (!WorldManager.Instance.HasEntity(guid))
					{
						WorldManager.Instance.AddEntity(guid, npcEntity);
					}
					npcEntity3.Init(guid, infoById);
					npcEntity3.DoAfterInitAction(fromRefreshManager);
					break;
				}
				case NpcPrototype.NPC_SUB_TYPE.NST_Build:
				{
					NpcEntity npcEntity5 = (npcEntity = new BuildEntity());
					if (!WorldManager.Instance.HasEntity(guid))
					{
						WorldManager.Instance.AddEntity(guid, npcEntity);
					}
					npcEntity5.Init(guid, infoById);
					npcEntity5.DoAfterInitAction(fromRefreshManager);
					break;
				}
				default:
				{
					NpcEntity npcEntity2 = (npcEntity = new NpcEntity(guid, infoById));
					if (!WorldManager.Instance.HasEntity(guid))
					{
						WorldManager.Instance.AddEntity(guid, npcEntity);
					}
					npcEntity2.Init(guid, infoById, notCreateRelationShip, notAddMenPai);
					npcEntity2.DoAfterInitAction(fromRefreshManager);
					break;
				}
				}
				if (npcEntity != null)
				{
					MPEventArgs e = new MPEventArgs(MPETypes.ENTITY_CREATED);
					e.Params.Add(npcEntity);
					MPEventManager.Instance.AddNewEvent(e);
				}
				_ = npcEntity.savePos;
			}
			catch (Exception ex)
			{
				string text = $"entity init error,guid:{guid},proGuid:{protoid},{ex} {ex.StackTrace} ";
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat(text);
				}
				UploadFile.SendClientErrorInfo(text);
				throw ex;
			}
			return npcEntity;
		}
	}
}
