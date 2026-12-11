using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiCangBaoGeListAdapterHolder : UIItemSlotHolder
{
	public MenPaiCangBaoGeListAdapterModle m_Model;

	public Image select;

	public Image iconBGImg;

	public Image iconImg;

	public Image weaponTypeImg;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI learnText;

	public TextMeshProUGUI priceText;

	public TextMeshProUGUI amountText;

	public Button btn;

	public Image img_Money;

	public Slider slider;

	public Image ConditionImg;

	public TextMeshProUGUI conditionText;

	private MenPaiCangBaoGePanel m_BasePanel;

	public MenPaiCangBaoGeListAdapter m_Adapter => Adapter as MenPaiCangBaoGeListAdapter;

	public override void CollectViews()
	{
		base.CollectViews();
		Transform transform = views.Find("root");
		transform.GetComponentAtPath<Image>("Select", out select);
		transform.GetComponentAtPath<Image>("IconBg", out iconBGImg);
		transform.GetComponentAtPath<Image>("Icon", out iconImg);
		transform.GetComponentAtPath<TextMeshProUGUI>("Name", out nameText);
		transform.GetComponentAtPath<TextMeshProUGUI>("Learn", out learnText);
		transform.GetComponentAtPath<TextMeshProUGUI>("Price", out priceText);
		transform.GetComponentAtPath<TextMeshProUGUI>("Amount", out amountText);
		transform.GetComponentAtPath<Image>("TypeIcon", out weaponTypeImg);
		transform.GetComponentAtPath<Slider>("Slider", out slider);
		transform.GetComponentAtPath<Button>("Button", out btn);
		transform.GetComponentAtPath<Image>("MoneyIcon", out img_Money);
		transform.GetComponentAtPath<Image>("ConditionImg", out ConditionImg);
		transform.GetComponentAtPath<TextMeshProUGUI>("Condition", out conditionText);
		btn.onClick.AddListener(OnClickItem);
		slider.onValueChanged.AddListener(OnSliderValueChange);
	}

	public int GetPrice()
	{
		float num = 1f;
		if (!m_Adapter.m_ShopType)
		{
			num = 0.25f;
		}
		return (int)((float)(m_Model.data.shopProto.costMoney * m_Model.count) * num);
	}

	private void OnSliderValueChange(float value)
	{
		SliderChance(value);
	}

	public void SliderChance(float value, bool isInit = false)
	{
		m_Model.count = (int)value;
		slider.minValue = 0f;
		if (m_Adapter.m_ShopType)
		{
			m_Model.count = m_BasePanel.CheckDataCount(m_Model.count, m_Model);
			slider.maxValue = m_BasePanel.GetMaxCount(m_Model);
		}
		else
		{
			slider.maxValue = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_Model.m_Item.m_pProtoId);
		}
		slider.value = m_Model.count;
		amountText.SetLocalText($"{slider.value}/{slider.maxValue}");
		if (!isInit)
		{
			m_BasePanel.OnItemCountChange(this);
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		slider.SetActivate(active: false);
		amountText.SetActivate(active: false);
		select.SetActivate(active: false);
		m_Model.m_Select = false;
		m_Model.count = 0;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		select.SetActivate(active: true);
		slider.SetActivate(active: true);
		amountText.SetActivate(active: true);
		m_BasePanel.OnSelectItem(this);
		SliderChance(m_Model.count);
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiCangBaoGeListAdapterModle;
		if (m_Model.data == null)
		{
			return;
		}
		if (m_BasePanel == null)
		{
			m_BasePanel = m_Adapter.GetComponentInParent<MenPaiCangBaoGePanel>();
		}
		m_Model.proto = ItemPrototype.GetItemPrototype(m_Model.data.shopProto.itemid);
		m_Model.m_Item = new Item();
		m_Model.m_Item.Create(m_Model.proto);
		int minimumValue = BaseProbability.GetMinimumValue(m_Model.proto.quality);
		BaseProbability.GetMinimumValue(m_Model.proto.levelPro);
		iconBGImg.sprite = Tools.GetIconByQua(minimumValue);
		iconImg.sprite = ItemPrototype.GetIcon(m_Model.data.shopProto.itemid);
		nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(minimumValue), ItemPrototype.GetNameStr(m_Model.data.shopProto.itemid, mbUseQuaColor: false)));
		if (m_Adapter.m_ShopType)
		{
			priceText.SetLocalText(m_Model.data.shopProto.costMoney.ToString());
		}
		else
		{
			priceText.SetLocalText($"{(int)((float)m_Model.data.shopProto.costMoney * 0.25f)}");
		}
		weaponTypeImg.SetActivate(active: true);
		if (m_Model.m_Item.IsEquip_NOS)
		{
			weaponTypeImg.sprite = m_Model.m_Item.WeaponTypeIcon_NOS();
		}
		else
		{
			weaponTypeImg.sprite = m_Model.m_Item.ItemTypeIcon_NOS();
		}
		if (m_Model.data.shopProto.moneyType == 0)
		{
			img_Money.sprite = m_Adapter.spList[0];
		}
		else if (m_Model.data.shopProto.moneyType == 10)
		{
			img_Money.sprite = m_Adapter.spList[1];
		}
		else if (m_Model.data.shopProto.moneyType == 9)
		{
			img_Money.sprite = m_Adapter.spList[2];
		}
		if (learnText != null)
		{
			learnText.SetLocalText("");
			if (((m_Model.m_Item.Proto_NOS().type == 4 && m_Model.m_Item.Proto_NOS().subType == 7) || (m_Model.m_Item.Proto_NOS().type == 4 && m_Model.m_Item.Proto_NOS().subType == 8)) && WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(m_Model.m_Item.m_pProtoId))
			{
				learnText.SetLocalText(LocalString.learnt5);
			}
		}
		bool flag = m_Model.data.item.m_Level > MenPaiView.Instance.GetBuildInfo(MenPaiBuildType.藏宝阁).fabricationLevel;
		ConditionImg.SetActivate(flag && m_Adapter.m_ShopType);
		conditionText.SetActivate(flag && m_Adapter.m_ShopType);
		conditionText.SetLocalText(string.Format(LocalString.cangbaogelv, m_Model.level));
		bool active = false;
		if (m_Adapter.m_ShopType)
		{
			if (m_BasePanel.ItemBuy != null && m_Model.proto.itemId == m_BasePanel.ItemBuy.itemId)
			{
				active = true;
				SliderChance(m_BasePanel.ItemBuy.sliderCount, isInit: true);
			}
		}
		else if (m_BasePanel.ItemSell != null && m_Model.proto.itemId == m_BasePanel.ItemSell.itemId)
		{
			active = true;
			SliderChance(m_BasePanel.ItemBuy.sliderCount, isInit: true);
		}
		select.SetActivate(active);
		slider.SetActivate(active);
		amountText.SetActivate(active);
	}
}
