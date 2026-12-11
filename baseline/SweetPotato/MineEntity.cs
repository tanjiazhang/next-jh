using LitJson;

namespace SweetPotato;

public class MineEntity : NpcEntity
{
	public override void Init(long id, NpcPrototype npcProtoType, bool notCreateRelationShip = false, bool notAddMenPai = false)
	{
		guid = id;
		m_EntityType = EntityType.P_NPC;
		m_NpcPrototype = npcProtoType;
		protoGuid = m_NpcPrototype.id;
		base.isActive = true;
		m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcPrototype.baseId);
	}

	public override void Load(JsonData data)
	{
	}

	public override bool IsNeedSave()
	{
		return false;
	}

	public override void Save(JsonWriterWrap data)
	{
	}
}
