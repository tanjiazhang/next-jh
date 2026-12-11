using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PaiMaiHangListItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public int m_ItemIndex;

	public Image bg;

	public RectTransform m_UnLockGroup;

	public RectTransform m_Lock;

	public RectTransform m_AddShangJia;

	public TextMeshProUGUI m_NameText;

	public Image m_SelectImg;

	public TextMeshProUGUI m_JiaGeText;

	public Image m_ItemIcon;

	public Image m_ItemType;

	public Image m_ItemQuality;

	public Image m_YiChengJiaoSuccessImg;

	public Image m_YiChengJiaoFailImg;

	public Image m_YiChuJiaImg;

	public Button m_QueDingBtn;

	public Button m_HuiShouBtn;

	public Item item;

	private PaiMaiHangView m_PaiMaiHangView;

	public PaiMaiHangListItemModel m_Model;

	public Button btn_Select;

	private void Awake()
	{
		btn_Select.onClick.AddListener(OnClick);
	}

	public void Reset()
	{
		m_PaiMaiHangView = PaiMaiHangView.Instance;
		item = m_Model.m_Item;
		m_AddShangJia.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
		m_UnLockGroup.SetActivate(active: false);
		if (item == null)
		{
			int num = 0;
			int costLongJiaoLing = 0;
			int needbuyejingpoint = 0;
			int needCostMoney = 0;
			int buyejingpoint = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
			int haoganvalue = RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, m_PaiMaiHangView.enterNpcId);
			int needHaoGan = 0;
			int costedLongJiaoLing = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(BuYeJingManager.m_LongJiaoLingItemId);
			int costedMoney = BuYeJingManager.HuaFeiMoney;
			string boxstr = "";
			if (haoganvalue >= 15 && buyejingpoint >= 20)
			{
				num = 4;
				needHaoGan = 15;
				needbuyejingpoint = 20;
			}
			if (haoganvalue >= 25 && buyejingpoint >= 30 && costedLongJiaoLing >= 10 && costedMoney >= 500)
			{
				num = 8;
				needHaoGan = 25;
				costLongJiaoLing = 10;
				needbuyejingpoint = 30;
				needCostMoney = 500;
			}
			if (haoganvalue >= 50 && buyejingpoint >= 0 && costedLongJiaoLing >= 15 && costedMoney >= 1000)
			{
				num = 12;
				needHaoGan = 50;
				costLongJiaoLing = 15;
				needbuyejingpoint = 45;
				needCostMoney = 1000;
			}
			if (m_ItemIndex >= num)
			{
				string npcName = (WorldManager.Instance.GetEntity(m_PaiMaiHangView.enterNpcId, mbFromUI: true) as NpcEntity).GetNpcName();
				m_AddShangJia.SetActivate(active: false);
				m_Lock.SetActivate(active: true);
				m_AddShangJia.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
				m_Lock.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					if (m_ItemIndex < 4)
					{
						needHaoGan = 15;
						needbuyejingpoint = 20;
						boxstr = string.Format(LocalString.lockguapai, npcName, haoganvalue, needHaoGan, buyejingpoint, needbuyejingpoint);
					}
					else if (m_ItemIndex < 8)
					{
						needHaoGan = 25;
						costLongJiaoLing = 10;
						needbuyejingpoint = 30;
						needCostMoney = 500;
						boxstr = string.Format(LocalString.lockguapai2, npcName, haoganvalue, needHaoGan, buyejingpoint, needbuyejingpoint, costedMoney, needCostMoney, costedLongJiaoLing, costLongJiaoLing);
					}
					else if (m_ItemIndex < 12)
					{
						needHaoGan = 50;
						costLongJiaoLing = 15;
						needbuyejingpoint = 45;
						needCostMoney = 1000;
						boxstr = string.Format(LocalString.lockguapai2, npcName, haoganvalue, needHaoGan, buyejingpoint, needbuyejingpoint, costedMoney, needCostMoney, costedLongJiaoLing, costLongJiaoLing);
					}
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(boxstr, null, confirmBtnOnly: true);
				};
			}
			else
			{
				m_AddShangJia.SetActivate(active: true);
				m_Lock.SetActivate(active: false);
				m_AddShangJia.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					m_PaiMaiHangView.OnShangJiaClick(costLongJiaoLing);
				};
				m_Lock.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
			}
			return;
		}
		m_Lock.SetActivate(active: false);
		m_AddShangJia.SetActivate(active: false);
		m_UnLockGroup.SetActivate(active: true);
		UnSelected();
		m_NameText.SetLocalText(item.NameDesWithIntensify_NOS);
		if (item.m_GuaPaiShiJian > 0.0)
		{
			m_JiaGeText.SetLocalText(item.m_GuaPaiJiaGe.ToString());
		}
		m_JiaGeText.SetLocalText(item.GetPrice().ToString());
		m_ItemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
		if (m_ItemType != null)
		{
			if (item.IsEquip_NOS)
			{
				m_ItemType.sprite = item.WeaponTypeIcon_NOS();
			}
			else
			{
				m_ItemType.sprite = item.ItemTypeIcon_NOS();
			}
		}
		if (m_ItemQuality != null)
		{
			m_ItemQuality.sprite = GetIconByQua(item.m_Quality);
		}
		m_YiChengJiaoSuccessImg.SetActivate(active: false);
		m_YiChengJiaoFailImg.SetActivate(active: false);
		m_YiChuJiaImg.SetActivate(active: false);
		btn_Select.interactable = true;
		m_HuiShouBtn.SetActivate(active: false);
		m_QueDingBtn.SetActivate(active: false);
		if (item.m_YiChuJia)
		{
			m_YiChuJiaImg.SetActivate(active: true);
			btn_Select.interactable = false;
			if (item.m_YiChengJiao)
			{
				m_YiChuJiaImg.SetActivate(active: false);
				if (item.m_ChengJiaoSuccess)
				{
					m_YiChengJiaoSuccessImg.SetActivate(active: true);
				}
				else
				{
					m_YiChengJiaoFailImg.SetActivate(active: true);
				}
			}
		}
		if (!(item.m_GuaPaiShiJian > 0.0))
		{
			return;
		}
		m_JiaGeText.SetLocalText(item.m_GuaPaiJiaGe.ToString());
		if (!(item.m_GuaPaiChengJiaoShiJian > 0.0))
		{
			return;
		}
		if (item.m_GuaPaiChengJiao)
		{
			m_QueDingBtn.SetActivate(active: true);
			m_QueDingBtn.onClick.RemoveAllListeners();
			m_QueDingBtn.onClick.AddListener(delegate
			{
				OnGetChengJiao();
			});
			m_YiChengJiaoSuccessImg.SetActivate(active: true);
		}
		else
		{
			m_HuiShouBtn.SetActivate(active: true);
			m_HuiShouBtn.onClick.RemoveAllListeners();
			m_HuiShouBtn.onClick.AddListener(delegate
			{
				OnGetWeiChengJiao();
			});
			m_YiChengJiaoFailImg.SetActivate(active: true);
		}
	}

	public static Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void OnGetChengJiao()
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, item.m_GuaPaiJiaGe);
		Singleton<BuYeJingManager>.Instance.m_ListingItems.Remove(item);
		m_PaiMaiHangView.RefreshPanelList();
	}

	private void OnGetWeiChengJiao()
	{
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1).CreateData(item);
		Singleton<BuYeJingManager>.Instance.m_ListingItems.Remove(item);
		m_PaiMaiHangView.RefreshPanelList();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		m_PaiMaiHangView.OnItemSelected(this);
	}

	public void OnClick()
	{
		m_PaiMaiHangView.OnItemSelected(this);
	}

	public void Selected()
	{
		if (!m_SelectImg.gameObject.activeSelf)
		{
			m_SelectImg.gameObject.SetActive(value: true);
		}
	}

	public void UnSelected()
	{
		if (m_SelectImg.gameObject.activeSelf)
		{
			m_SelectImg.gameObject.SetActive(value: false);
		}
	}
}
