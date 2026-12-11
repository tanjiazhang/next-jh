using Excalibur;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class SpawnPointChild
{
	public SpawnPointEntity m_SpawnPointEntity_NOS;

	public int guid;

	public int protoId;

	public int count;

	public int maxcount;

	public int interval;

	public float refreshTime;

	public float x;

	public float y;

	public float z;

	private static RaycastHit s_TempRaycastHit;

	private static readonly ProfilerMarker m_CreateObject1 = new ProfilerMarker("CreateUnitEntity");

	public void SetRefresh(float time)
	{
		refreshTime = time;
		guid = 0;
	}

	private Vector3 GetRandomPos(Vector3 pos)
	{
		if (!m_SpawnPointEntity_NOS.isRepeatRefresh && m_SpawnPointEntity_NOS.m_SpawnPointPrototype.refreshCount <= 1)
		{
			return pos;
		}
		int radiusMin = m_SpawnPointEntity_NOS.m_SpawnPointPrototype.radiusMin;
		int radiusMax = m_SpawnPointEntity_NOS.m_SpawnPointPrototype.radiusMax;
		pos.x += Random.Range(radiusMin, radiusMax);
		pos.z += Random.Range(radiusMin, radiusMax);
		Vector3 hitPos;
		if (Physics.Raycast(pos + Vector3.up, Vector3.down, out s_TempRaycastHit, 1.5f, 1 << LayerManager.layerDefault, QueryTriggerInteraction.Ignore))
		{
			if (!(Mathf.Abs(pos.y - s_TempRaycastHit.point.y) > 1.2f) || guid <= 20000000)
			{
				pos = s_TempRaycastHit.point;
			}
		}
		else if (!MoveComponent.USECUSTOMNAVMESH && MoveComponent.GetPositionOnNavMesh(pos + new Vector3(0f, 0f, 0f), out hitPos, 3f) && Mathf.Abs(hitPos.y - pos.y) <= 1.2f)
		{
			pos = hitPos;
		}
		return pos;
	}

	public bool CreateUnitEntity()
	{
		using (m_CreateObject1.Auto())
		{
			guid = protoId;
			if (m_SpawnPointEntity_NOS != null && m_SpawnPointEntity_NOS.m_ForceSetNpcTemplateId > 0)
			{
				protoId = m_SpawnPointEntity_NOS.m_ForceSetNpcTemplateId;
			}
			SpawnPointPrototype.REFRESH_TYPE refreshType = (SpawnPointPrototype.REFRESH_TYPE)m_SpawnPointEntity_NOS.m_SpawnPointPrototype.refreshType;
			if (refreshType == SpawnPointPrototype.REFRESH_TYPE.RRT_RANDOM_UNREFRESH || (uint)(refreshType - 12) <= 1u)
			{
				guid = RandomNpcManager.Instance.g_nGuid++;
				NpcPrototype infoById = NpcPrototype.GetInfoById(protoId);
				if (infoById != null)
				{
					NpcPrototype.NPC_SUB_TYPE npcSubType = infoById.NpcSubType;
					NpcPrototype.NPC_TYPE npcType = infoById.NpcType;
					if ((uint)(npcType - 3) <= 2u)
					{
						switch (npcSubType)
						{
						default:
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("SpawnPointId:{0}中的Npc模板Id:{1}不是随机Npc", m_SpawnPointEntity_NOS.m_SpawnPointPrototype.id, protoId);
							}
							break;
						case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
						case NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN:
						case NpcPrototype.NPC_SUB_TYPE.NST_TUFEIWODIAN:
						case NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN_N:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_MENPAI:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_WANJIA:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT:
						case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW:
						case (NpcPrototype.NPC_SUB_TYPE)106:
						case (NpcPrototype.NPC_SUB_TYPE)107:
						case (NpcPrototype.NPC_SUB_TYPE)108:
						case (NpcPrototype.NPC_SUB_TYPE)109:
							break;
						}
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("SpawnPointId:{0}中的Npc模板Id:{1}不是随机Npc", m_SpawnPointEntity_NOS.m_SpawnPointPrototype.id, protoId);
					}
				}
			}
			else
			{
				guid = RefreshManager.Instance.g_nGuid++;
			}
			Vector3 vector = new Vector3(m_SpawnPointEntity_NOS.m_SpawnPointPrototype.x, m_SpawnPointEntity_NOS.m_SpawnPointPrototype.y, m_SpawnPointEntity_NOS.m_SpawnPointPrototype.z);
			if (Vector3.zero == vector)
			{
				vector = ((!(WorldManager.Instance.m_PlayerEntity.m_Controller == null)) ? WorldManager.Instance.m_PlayerEntity.m_UnitController.Position : WorldManager.Instance.m_PlayerEntity.savePos);
			}
			vector = GetRandomPos(vector);
			x = vector.x;
			y = vector.y;
			z = vector.z;
			if (m_SpawnPointEntity_NOS.IsAuctionNpcPoint)
			{
				if (!Singleton<BuYeJingManager>.Instance.InAuctionProgress && Singleton<BuYeJingManager>.Instance.auctionType != BuYeJingManager.AuctionType.ENTRUST)
				{
					return false;
				}
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
				while (npcEntity != null && npcEntity.m_NpcPrototype.baseId != protoId)
				{
					guid = RandomNpcManager.Instance.g_nGuid++;
					npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
				}
			}
			if (WorldManager.Instance.HasEntity(guid))
			{
				return true;
			}
			NpcEntity npcEntity2 = EntityFactory.CreateEntity(guid, protoId, fromRefreshManager: true, m_SpawnPointEntity_NOS.m_NotCreateRelationShip, m_SpawnPointEntity_NOS.m_NotAddMenPai) as NpcEntity;
			if (!RefreshManager.Instance.m_SpawnedNpcCount.ContainsKey(protoId))
			{
				RefreshManager.Instance.m_SpawnedNpcCount[protoId] = 0;
			}
			RefreshManager.Instance.m_SpawnedNpcCount[protoId]++;
			if (npcEntity2 != null)
			{
				if (m_SpawnPointEntity_NOS.m_SpawnPointPrototype.refreshType <= 3)
				{
					npcEntity2.m_bNeedSave = false;
				}
				bool flag = false;
				if (m_SpawnPointEntity_NOS.m_ForceSetNpcTemplateId > 0)
				{
					flag = true;
				}
				if (m_SpawnPointEntity_NOS.m_FromSingleRefresh)
				{
					flag = true;
				}
				npcEntity2.SetUnitEntityActive(active: true);
				if ((npcEntity2.m_bNeedSave && npcEntity2.mbSaveMapPos) || flag)
				{
					npcEntity2.savePos = vector;
					npcEntity2.saveAngleY = m_SpawnPointEntity_NOS.m_SpawnPointPrototype.o;
				}
				else
				{
					npcEntity2.UpdateBlockIndex(vector);
				}
				npcEntity2.spawnPointChild = this;
				if (!WorldManager.Instance.HasEntity(npcEntity2.guid))
				{
					WorldManager.Instance.AddEntity(npcEntity2.guid, npcEntity2);
				}
				return true;
			}
			count++;
			return false;
		}
	}
}
