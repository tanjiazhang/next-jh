using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowItem : UIItemSlot
{
	[SerializeField]
	private ShowItemView m_view;

	[SerializeField]
	public Image m_select;

	[SerializeField]
	private Image m_icon;

	[SerializeField]
	private Image m_quality;

	[SerializeField]
	private Image m_type;

	[SerializeField]
	private TextMeshProUGUI m_name;

	[SerializeField]
	private TextMeshProUGUI m_count;

	[SerializeField]
	private TextMeshProUGUI m_ratio;

	[SerializeField]
	private Button m_button;

	[SerializeField]
	private RectTransform m_learntRect;

	public Item m_item;

	public int m_group;

	private new void Awake()
	{
		m_select.enabled = false;
		m_button.onClick.AddListener(OnClickItem);
		m_ratio.SetActivate(active: false);
	}

	public void SetRatio(int value)
	{
		m_ratio.SetActivate(active: true);
		m_ratio.SetLocalText($"{value}%");
	}

	protected override void OnReset()
	{
		base.OnReset();
		OnRefresh(GetItemData<Item>());
	}

	public void OnRefresh(Item item)
	{
		m_item = item;
		m_ratio.SetActivate(m_view.m_ShowItemType == NpcInteract.INTERACT_TYPE.IT_QIAOQV);
		if (m_view.m_ShowItemType == NpcInteract.INTERACT_TYPE.IT_QIAOQV)
		{
			SetRatio(m_view.GetRatio(m_item));
		}
		m_icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_item.Proto_NOS().icon);
		m_quality.sprite = Tools.GetIconByQua(m_item.m_Quality);
		if (m_item.IsEquip_NOS)
		{
			m_type.sprite = m_item.WeaponTypeIcon_NOS();
		}
		else
		{
			m_type.sprite = m_item.ItemTypeIcon_NOS();
		}
		m_name.SetLocalText(m_item.NameDesWithIntensify_NOS + "(" + m_item.LevelDes_NOS + ")");
		m_count.SetLocalText($"x {m_item.Amount_NOS}");
		if (m_item == m_view.m_item && m_view.m_ShowItemType == NpcInteract.INTERACT_TYPE.IT_CHUSHI)
		{
			m_group = int.Parse(m_item.Proto_NOS().miscvalue2);
		}
		bool active = IsLearnt();
		m_learntRect.SetActivate(active);
	}

	private bool IsLearnt()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if ((m_item.Proto_NOS().type == 4 && m_item.Proto_NOS().subType == 7) || (m_item.Proto_NOS().type == 4 && m_item.Proto_NOS().subType == 21) || (m_item.Proto_NOS().type == 4 && m_item.Proto_NOS().subType == 8))
		{
			if (playerEntity.m_PlayerUsedItemCount.ContainsKey(m_item.m_pProtoId))
			{
				return true;
			}
		}
		else if (m_item.Proto_NOS().type == 4 && m_item.Proto_NOS().subType == 15)
		{
			if (playerEntity.m_MiJiMgr.HaveMiJi(m_item.m_pProtoId))
			{
				return true;
			}
		}
		else if (m_item.Proto_NOS().type == 4 && m_item.Proto_NOS().subType == 20)
		{
			int.TryParse(m_item.Proto_NOS().miscvalue1, out var result);
			if (playerEntity.m_SpellManager.IsLearntSpell(result))
			{
				return true;
			}
		}
		if (Tools.IsStrAvailable(m_item.Proto_NOS().miscvalue2) && (long)m_item.Proto_NOS().type == 4 && (long)m_item.Proto_NOS().subType == 17)
		{
			int item = int.Parse(m_item.Proto_NOS().miscvalue2);
			if (playerEntity.GetMystiques() != null && playerEntity.GetMystiques().Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		m_view.OnItemClick(m_item);
	}

	protected override void OnSelected()
	{
		m_select.enabled = true;
	}

	protected override void OnDeselected()
	{
		m_select.enabled = false;
	}
}
