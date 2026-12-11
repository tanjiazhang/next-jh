using System.IO;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class BuildEntity : NpcEntity
{
	public BuildInfo _Info;

	public int _MenpaiId = -1;

	public bool m_Create;

	public int infoId => m_NpcPrototype.miscValue2;

	public override void Init(long id, NpcPrototype npcProtoType, bool notCreateRelationShip = false, bool notAddMenPai = false)
	{
		guid = id;
		m_EntityType = EntityType.P_NPC;
		m_NpcPrototype = npcProtoType;
		protoGuid = m_NpcPrototype.id;
		base.isActive = npcProtoType.isactive == 1;
		m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(npcProtoType.baseId);
		WorldManager.Instance.AddBuildEntity(this);
	}

	public void InitBuildInfo()
	{
		BuildPrototype infoById = BuildPrototype.GetInfoById(infoId);
		AssetObjectRefHolder assetObjectRefHolder = ResourceManager.Instance.SyncLoadAssetExt("Prefab/prefabs_merger", "Prefab/Build/" + infoById.path);
		GameObject gameObject = Object.Instantiate(assetObjectRefHolder.gameObject, m_UnitController.m_MeshComponent.m_MeshObject.transform);
		gameObject.name = Path.GetFileNameWithoutExtension(infoById.path);
		_Info = gameObject.GetComponent<BuildInfo>();
		_Info.SetActivate(active: true);
		_Info.OnInit(infoById, BuildState.Created);
		_Info._Entity = this;
		_Info.assetObjectRef = assetObjectRefHolder.assetObjectRef;
	}

	public BuildPrototype GetBuildPrototype()
	{
		return BuildPrototype.GetInfoById(infoId);
	}

	public void ModMenPaiAttri(int value = 0)
	{
		BuildPrototype buildPrototype = GetBuildPrototype();
		if (buildPrototype.ouputtype == 2)
		{
			MenPaiEntity menPai = WorldManager.Instance.m_PlayerEntity.GetMenPai();
			MenPaiAttriType misvalue = (MenPaiAttriType)buildPrototype.misvalue1;
			value = ((value == 0) ? buildPrototype.misvalue2 : value);
			menPai.AttriManager.ModifyAttri(misvalue, value);
		}
		else if (buildPrototype.ouputtype == 1)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(buildPrototype.misvalue1, buildPrototype.misvalue2);
		}
	}

	public void OnInteractHandler()
	{
		if (WorldManager.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinmenpai2);
		}
		else if (GetBuildPrototype().type != 100)
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.MenPaiView, "MenPaiView") as MenPaiView).OnOpen(this);
		}
		else
		{
			Singleton<MenPaiWarManager>.Instance.BeginRealBattle(_MenpaiId);
		}
	}

	public override void Load(JsonData data)
	{
		LoadUnitEntity(data);
		if (data.ContainsKey("protoGuid"))
		{
			protoGuid = (int)data["protoGuid"];
			m_NpcPrototype = NpcPrototype.GetInfoById(protoGuid);
			m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcPrototype.baseId);
		}
		if (data.ContainsKey("MenpaiId"))
		{
			_MenpaiId = (int)data["MenpaiId"];
		}
		WorldManager.Instance.AddBuildEntity(this);
	}

	public override void Save(JsonWriterWrap subData)
	{
		SaveUnitEntity(subData);
		subData.WriteProperty("protoGuid", protoGuid);
		subData.WriteProperty("MenpaiId", _MenpaiId);
	}
}
