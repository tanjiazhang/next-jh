using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenPaiItem : MonoBehaviour
{
	[SerializeField]
	private MenPaiShopStoreView m_MenPaiShopStoreView;

	[SerializeField]
	private MenPaiShopStoreView_mobile m_MenPaiShopStoreView_mobile;

	public Image icon;

	public Item m_item;

	public TextMeshProUGUI txt_money;

	public Image img_select;

	public Image img_Null;

	public RectTransform yixuexi;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Count;

	public ShopProto shopProto;

	private bool select;

	public bool show;

	public MenPaiShopStoreItemData data;

	public void OnInit(MenPaiShopStoreItemData _data)
	{
		data = _data;
		shopProto = data.shopProto;
		m_item = data.item;
		Refresh();
	}

	public void Refresh()
	{
		icon.sprite = ItemPrototype.GetIcon(shopProto.itemid);
		if (m_MenPaiShopStoreView != null)
		{
			if (m_MenPaiShopStoreView.menpaiLevel == 5)
			{
				txt_money.SetLocalText(LocalString.free);
			}
			else
			{
				txt_money.SetLocalText(shopProto.costItemCount.ToString());
			}
		}
		if (m_MenPaiShopStoreView_mobile != null)
		{
			if (m_MenPaiShopStoreView_mobile.menpaiLevel == 5)
			{
				txt_money.SetLocalText(LocalString.free);
			}
			else
			{
				txt_money.SetLocalText(shopProto.costItemCount.ToString());
			}
		}
		img_select.SetActivate(active: false);
		bool flag = data.count <= 0;
		img_Null.SetActivate(flag);
		if (flag)
		{
			yixuexi.SetActivate(active: false);
		}
		else
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			bool active = false;
			if (m_item.Proto_NOS().type == 4)
			{
				switch ((ItemPrototype._SUB_CLASS)m_item.Proto_NOS().subType)
				{
				case ItemPrototype._SUB_CLASS.SC_PENDANT:
				case ItemPrototype._SUB_CLASS.SC_TRESURE:
				case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
					active = playerEntity.m_PlayerUsedItemCount.ContainsKey(m_item.m_pProtoId);
					break;
				case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
					active = playerEntity.m_MiJiMgr.HaveMiJi(m_item.m_pProtoId);
					break;
				case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
				{
					int.TryParse(m_item.Proto_NOS().miscvalue1, out var result);
					active = playerEntity.m_SpellManager.IsLearntSpell(result);
					break;
				}
				case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
					if (Tools.IsStrAvailable(m_item.Proto_NOS().miscvalue2))
					{
						int item = int.Parse(m_item.Proto_NOS().miscvalue2);
						active = playerEntity.GetMystiques() != null && playerEntity.GetMystiques().Contains(item);
					}
					break;
				}
			}
			yixuexi.SetActivate(active);
		}
		txt_Name.SetLocalText(m_item.NameDes_NOS);
		txt_Count.SetLocalText(data.count.ToString());
		if (!show)
		{
			PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
			if (!AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseIn = OnMouseIn;
				orAddComponent.On_MouseOut = OnMouseOut;
			}
			orAddComponent.On_MouseClick = OnMouseClick;
		}
	}

	public void OnSelect()
	{
		select = true;
		img_select.SetActivate(select);
		if (m_MenPaiShopStoreView != null)
		{
			m_MenPaiShopStoreView.OnSelect(this);
		}
		else if (m_MenPaiShopStoreView_mobile != null)
		{
			m_MenPaiShopStoreView_mobile.OnSelect(this);
		}
	}

	public void UnSelect()
	{
		select = false;
		img_select.SetActivate(select);
	}

	private void OnMouseClick(PointerEventData obj)
	{
		if (m_MenPaiShopStoreView != null)
		{
			m_MenPaiShopStoreView.OnSelectAllHide();
		}
		else if (m_MenPaiShopStoreView_mobile != null)
		{
			m_MenPaiShopStoreView_mobile.OnSelectAllHide();
		}
		OnSelect();
		if (AppGame.Instance.m_MobileTest && m_item != null)
		{
			CommonTipView obj2 = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
			AppGame.ScreenPointToLocalPointInRectangle(screenPoint: AppGame.WorldToScreenPoint(base.transform.position), rect: m_MenPaiShopStoreView_mobile.GetComponent<RectTransform>(), localPoint: out var localPoint);
			Vector2 pos = new Vector2((Input.mousePosition.x >= (float)(Screen.width / 2)) ? (localPoint.x - 430f) : (localPoint.x + 430f), -80f);
			obj2.ShowItemDetail(m_item, pos, mbFromDaTing: false, showButton: false);
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView).ShowItemDetail(null, Input.mousePosition);
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (m_item != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(m_item, new Vector2(-900f, 0f), mbFromDaTing: false, showButton: false);
		}
	}
}
