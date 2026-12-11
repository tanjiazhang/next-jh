using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcRelationNodeNew : NpcBaseNode
{
	private static NpcRelationNodeNew _instance;

	[Header("人物介绍")]
	[SerializeField]
	private Image img_Headbg;

	[SerializeField]
	private Image img_Portrait;

	[SerializeField]
	private Image img_WeaponType;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Introduce;

	[SerializeField]
	private Sprite[] sps_Headbg;

	[SerializeField]
	private Button btn_Portrait;

	[SerializeField]
	private RelationMap relationMap;

	public static NpcRelationNodeNew Instance => _instance;

	private void Awake()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	protected override void Show()
	{
		base.Show();
		relationMap.InitRelationMap(base._NpcEntity.guid);
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		relationMap.OnClose();
	}

	public void ShowIntroduce(long npcid, bool dead = false, RELATION_TYPE curType = RELATION_TYPE.RT_COUNT)
	{
		img_WeaponType.sprite = Tools.GetWeaponTypeIcon(npcid);
		if (npcid > 0)
		{
			if (npcid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				img_Headbg.sprite = sps_Headbg[1];
				img_Portrait.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcid.ToString());
				txt_Name.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_name);
				txt_Introduce.SetLocalText(Stringlang.GetStr(WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.des));
			}
			else
			{
				if (npcid == base._NpcEntity.guid)
				{
					img_Headbg.sprite = sps_Headbg[0];
				}
				else if (dead)
				{
					img_Headbg.sprite = sps_Headbg[2];
				}
				else
				{
					img_Headbg.sprite = sps_Headbg[1];
				}
				if (WorldManager.Instance.GetEntity(npcid) is NpcEntity { m_NpcPrototype: not null, m_NpcPrototypeBase: not null } npcEntity)
				{
					img_Portrait.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
					btn_Portrait.interactable = !dead;
					txt_Name.SetLocalText(npcEntity.GetNpcName());
					txt_Introduce.SetLocalText(npcEntity.NpcIntroduce_NOS);
				}
			}
			ExUtils.SetUIGray(img_Portrait.gameObject, dead);
		}
		else
		{
			long guid = NpcInteractionViewNew.Instance.NpcEntity.guid;
			txt_Name.SetLocalText(RelationShipManager.Instance.GetRandomRelationShipName(guid, curType));
			img_Portrait.sprite = Tools.GetIconSprite(IconType.IT_HEAD, RelationShipManager.Instance.GetRandomRelationShipHeadIcon(guid, curType));
			dead = RelationShipManager.Instance.IsRandomRelationShipNpcDead(guid, curType);
			img_Headbg.sprite = sps_Headbg[1];
			btn_Portrait.interactable = !dead;
			if (dead)
			{
				img_Headbg.sprite = sps_Headbg[2];
			}
			txt_Introduce.SetLocalText(RelationShipManager.Instance.GetRandomRelationShipNpcDesc(guid, curType));
		}
	}

	public void SetSelected(GameObject go)
	{
		relationMap.SetSelected(go);
	}
}
