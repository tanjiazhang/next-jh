using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseItemSlot : UIItemSlot
{
	public GameObject btnAdd;

	public GameObject btnAddXinfa;

	public GameObject bg13;

	public GameObject bg4;

	public Image icon;

	public TextMeshProUGUI textName;

	public ChooseItemData itemData;

	public GameObject choosePos;

	public GameObject gbXinfaPartPos;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ChooseItemData>();
		if (itemData == null)
		{
			return;
		}
		btnAdd.gameObject.SetActive(value: false);
		btnAddXinfa.gameObject.SetActive(value: false);
		bg13.SetActive(value: false);
		bg4.SetActive(value: false);
		icon.gameObject.SetActive(value: false);
		switch (itemData.assisantType)
		{
		case AssisantType.DAOJU:
		case AssisantType.DANYAO:
		case AssisantType.MIJUAN:
			if (itemData.item == null)
			{
				btnAdd.gameObject.SetActive(value: true);
				switch (itemData.assisantType)
				{
				case AssisantType.DAOJU:
					textName.SetLocalText(LocalString.item);
					break;
				case AssisantType.DANYAO:
					textName.SetLocalText(LocalString.title_danyao);
					break;
				case AssisantType.MIJUAN:
					textName.SetLocalText(LocalString.mijuan);
					break;
				}
			}
			else
			{
				ItemPrototype itemPro = itemData.item.GetItemPro();
				if (itemPro != null)
				{
					bg13.SetActive(value: true);
					bg13.GetComponent<Image>().sprite = itemData.item.IconBGNotEquip_NOS();
					icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPro.icon);
					icon.gameObject.SetActive(value: true);
				}
			}
			break;
		case AssisantType.XINFA:
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
			if (spellProtype == null)
			{
				textName.SetLocalText(LocalString.xinfa);
				btnAddXinfa.gameObject.SetActive(value: true);
			}
			else
			{
				bg4.SetActive(value: true);
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
				icon.gameObject.SetActive(value: true);
			}
			break;
		}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
		switch (itemData.assisantType)
		{
		case AssisantType.DAOJU:
		case AssisantType.DANYAO:
		case AssisantType.MIJUAN:
		{
			CommonTipView commonTipView3 = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView3 != null)
			{
				commonTipView3.CloseXinfaSelect();
				commonTipView3.Close();
			}
			if (gbXinfaPartPos != null)
			{
				gbXinfaPartPos.SetActive(value: false);
			}
			_ = mItemGrid.LastSelectItem == this;
			if (true)
			{
				BagTipView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
				obj.SetFiltrate(Filtrate.Xiulian, hasExtra: true, 3);
				obj.SetJingMaiChooseData(itemData);
				obj.ShowBag(PlayerController.Instance.guid, choosePos.transform, autoSelect: false);
				if (itemData.chooseItemFromType == ChooseItemFromType.MiJi)
				{
					MPEventArgs args2 = new MPEventArgs(MPETypes.ON_ShowMiJiAssisantMask);
					MPEventManager.Instance.AddNewEvent(args2);
				}
			}
			break;
		}
		case AssisantType.XINFA:
		{
			bool flag = true;
			if (mItemGrid.LastSelectItem == this)
			{
				CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
				if (commonTipView != null)
				{
					commonTipView.CloseXinfaSelect();
					commonTipView.Close();
					mItemGrid.LastSelectItem = null;
					mItemGrid.SelectItem = null;
					flag = false;
				}
			}
			if (flag)
			{
				CommonTipView commonTipView2 = HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView;
				gbXinfaPartPos.SetActive(value: true);
				if (gbXinfaPartPos.activeInHierarchy)
				{
					commonTipView2.OnShowXinfaSelect(itemData, gbXinfaPartPos.transform.position);
				}
				if (itemData.chooseItemFromType == ChooseItemFromType.MiJi)
				{
					MPEventArgs args = new MPEventArgs(MPETypes.ON_ShowMiJiAssisantMask);
					MPEventManager.Instance.AddNewEvent(args);
				}
			}
			break;
		}
		}
	}
}
