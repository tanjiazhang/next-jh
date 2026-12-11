using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RelationRoleNew : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public RelationMapNew rmView;

	public RelationPanelNew panelView;

	public Sprite[] sp_NameBg;

	private RectTransform roleRect;

	public RectTransform lineRect;

	public GameObject selectGO;

	public GameObject deadGO;

	public Image portraitImg;

	public Image nameImg;

	public Button introduceBtn;

	public TextMeshProUGUI relationText;

	public TextMeshProUGUI nameText;

	public Transform connectPos;

	public int guid;

	private string namestr;

	private bool isDead;

	private string description = string.Empty;

	private long ownedGuid;

	private RELATION_TYPE relationType;

	private void Awake()
	{
		this.SetActivate(active: false);
		selectGO.SetActivate(active: false);
		roleRect = base.transform as RectTransform;
		introduceBtn.onClick.AddListener(delegate
		{
			if (guid != ownedGuid)
			{
				MPEventArgs e = new MPEventArgs(MPETypes.ON_RELATIONMAP_ROLEUI_CLICKED)
				{
					Params = { (object)guid }
				};
				if (guid <= 0)
				{
					e.Params.Add(namestr);
					e.Params.Add(description);
					e.Params.Add(isDead);
					e.Params.Add(ownedGuid);
					e.Params.Add(relationType);
				}
				rmView.HideAllSelect();
				CommonTipView.Instance.ShowRoleInformation(e);
				AudioController.PlayBtn("system_guanxidian");
				SetSelected(selected: true);
			}
		});
	}

	public void OnInitNew(int guid, RELATION_TYPE relationType, long ownedGuid)
	{
		this.SetActivate(active: true);
		namestr = "";
		description = "";
		isDead = false;
		this.guid = guid;
		this.relationType = relationType;
		this.ownedGuid = ownedGuid;
		Refresh();
	}

	public void Refresh()
	{
		relationText.SetLocalText(RelationShipManager.Instance.GetTypeDes(relationType));
		if (!(WorldManager.Instance.GetEntity(guid, mbFromUI: true) is NpcEntity npcEntity))
		{
			this.SetActivate(active: false);
			return;
		}
		Sprite iconSprite;
		if (guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			PlayerEntity playerEntity = npcEntity as PlayerEntity;
			iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, playerEntity.m_PlayerPrototype.headicon);
		}
		else
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.m_NpcPrototypeBase.id.ToString());
		}
		if (WorldManager.Instance.IsPlayer(guid))
		{
			namestr = WorldManager.Instance.m_PlayerEntity.m_name;
			isDead = WorldManager.Instance.m_PlayerEntity.IsDead();
		}
		else if (guid > 0)
		{
			if (!(WorldManager.Instance.GetEntity(guid, mbFromUI: true) is NpcEntity npcEntity2))
			{
				iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, "default");
				namestr = "不详";
				isDead = true;
			}
			else
			{
				iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity2.GetHeadIcon().ToString());
				namestr = npcEntity2.GetNpcName();
				isDead = npcEntity2.IsDead();
			}
		}
		else
		{
			namestr = RelationShipManager.Instance.GetRandomRelationShipName(ownedGuid, relationType);
			iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, RelationShipManager.Instance.GetRandomRelationShipHeadIcon(ownedGuid, relationType));
			isDead = RelationShipManager.Instance.IsRandomRelationShipNpcDead(ownedGuid, relationType);
			description = RelationShipManager.Instance.GetRandomRelationShipNpcDesc(ownedGuid, relationType);
		}
		nameText.SetLocalText(namestr);
		deadGO.SetActivate(isDead);
		portraitImg.sprite = iconSprite;
		nameImg.sprite = sp_NameBg[isDead ? 1 : 0];
		ExUtils.SetUIGray(portraitImg.gameObject, isDead);
	}

	public void SetSelected(bool selected)
	{
		selectGO.SetActive(selected);
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (WorldManager.Instance.IsShouBing())
		{
			introduceBtn.onClick.Invoke();
		}
	}

	public void Select()
	{
		panelView.OnSelect(this);
	}

	public void OnShowInfo()
	{
		if (guid != ownedGuid)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.ON_RELATIONMAP_ROLEUI_CLICKED);
			e.Params.Add(guid);
			if (guid <= 0)
			{
				e.Params.Add(namestr);
				e.Params.Add(description);
				e.Params.Add(isDead);
				e.Params.Add(ownedGuid);
				e.Params.Add(relationType);
			}
			rmView?.HideAllSelect();
			CommonTipView.Instance.ShowRoleInformation(e);
			AudioController.PlayBtn("system_guanxidian");
		}
	}
}
