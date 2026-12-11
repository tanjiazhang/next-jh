using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseItemSlot_mobile : UIItemSlot
{
	public RectTransform add;

	public Image icon;

	public Image quality;

	public Button removeBtn;

	public TextMeshProUGUI textName;

	public ChooseItemData itemData;

	private new void Awake()
	{
		removeBtn.onClick.AddListener(OnClickRemove);
	}

	private void OnClickRemove()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.OnClickRemoveItem);
		e.Params.Add(itemData.assisantType);
		MPEventManager.Instance.AddNewEvent(e);
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ChooseItemData>();
		if (itemData == null)
		{
			return;
		}
		icon.gameObject.SetActive(value: false);
		quality.SetActivate(active: false);
		removeBtn.SetActivate(active: false);
		switch (itemData.assisantType)
		{
		case AssisantType.DAOJU:
		case AssisantType.DANYAO:
		case AssisantType.MIJUAN:
		{
			bool flag = itemData.item == null;
			if (ColorUtility.TryParseHtmlString(flag ? "#747370" : "#bab8b4", out var color))
			{
				textName.color = color;
			}
			add.SetActivate(flag);
			icon.SetActivate(!flag);
			removeBtn.SetActivate(!flag);
			quality.SetActivate(!flag);
			if (flag)
			{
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
				if (itemPro == null)
				{
					return;
				}
				icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPro.icon);
				icon.gameObject.SetActive(value: true);
				quality.SetActivate(active: true);
				quality.sprite = GetIconByQua(itemData.item.m_Quality);
				removeBtn.SetActivate(active: true);
			}
			break;
		}
		case AssisantType.XINFA:
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
			if (spellProtype == null)
			{
				textName.SetLocalText(LocalString.xinfa);
				break;
			}
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			icon.gameObject.SetActive(value: true);
			quality.SetActivate(active: true);
			removeBtn.SetActivate(active: true);
			break;
		}
		}
		OnDeselected();
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	protected override void OnSelected()
	{
		if (itemData == null || itemData.item != null)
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
			CommonTipView commonTipView2 = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView2 != null)
			{
				commonTipView2.CloseXinfaSelect();
				commonTipView2.Close();
			}
			_ = mItemGrid.LastSelectItem == this;
			if (true)
			{
				BagTipView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
				obj.SetFiltrate(Filtrate.Xiulian, hasExtra: true, 3);
				obj.SetJingMaiChooseData(itemData);
				obj.ShowBag(PlayerController.Instance.guid, Vector2.zero, autoSelect: false);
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
				HintUILayer.Instance.PushForm("CommonTipView");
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
