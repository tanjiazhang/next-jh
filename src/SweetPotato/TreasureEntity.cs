using LitJson;

namespace SweetPotato;

public class TreasureEntity : NpcEntity
{
	public int m_nOpenedTimes;

	public bool bWaitForOpen;

	public void AddOpenedTimes()
	{
		m_nOpenedTimes++;
	}

	public override void Init(long id, NpcPrototype npcProtoType, bool notCreateRelationShip = false, bool notAddMenPai = false)
	{
		guid = id;
		m_EntityType = EntityType.P_NPC;
		m_NpcPrototype = npcProtoType;
		protoGuid = m_NpcPrototype.id;
		base.isActive = npcProtoType.isactive == 1;
		m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(npcProtoType.baseId);
		WorldManager.Instance.CheckAddBoxDir(this);
	}

	public override void Load(JsonData data)
	{
		LoadUnitEntity(data);
		if (data.ContainsKey("protoGuid"))
		{
			protoGuid = (int)data["protoGuid"];
			m_NpcPrototype = NpcPrototype.GetInfoById(protoGuid);
			m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcPrototype.baseId);
			lock (WorldManager.Instance)
			{
				WorldManager.Instance.CheckAddBoxDir(this);
			}
		}
		if (data.ContainsKey("openTimes"))
		{
			m_nOpenedTimes = (int)data["openTimes"];
		}
		if (data.ContainsKey("bWaitForOpen"))
		{
			bWaitForOpen = (bool)data["bWaitForOpen"];
		}
	}

	public override void Save(JsonWriterWrap subData)
	{
		SaveUnitEntity(subData);
		subData.WriteProperty("protoGuid", protoGuid);
		if (m_nOpenedTimes != 0)
		{
			subData.WriteProperty("openTimes", m_nOpenedTimes);
		}
		if (bWaitForOpen)
		{
			subData.WriteProperty("bWaitForOpen", bWaitForOpen);
		}
	}
}
