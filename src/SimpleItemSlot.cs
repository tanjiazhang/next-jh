using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleItemSlot : UIItemSlot
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI valueText;

	public SimpleItemData itemData;

	public bool mbInMiJi;

	public Image mijibuffIcon;

	public Image mijibuffActiveBgSelf;

	public Image mijibuffActiveBgTarget;

	public RectTransform parentRectTrans;

	public bool mbUseNameHeightAsSlotHeight;

	public bool mbUseValueHeightAsSlotHeight;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SimpleItemData>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.SetLocalText(itemData.textStr);
			}
			if (valueText != null)
			{
				valueText.SetLocalText(itemData.valueStr);
				valueText.color = new Color(valueText.color.r, valueText.color.g, valueText.color.b, (float)itemData.alpha / 255f);
			}
			Refresh();
		}
	}

	private void Refresh()
	{
		if (mbInMiJi)
		{
			int length = itemData.valueStr.Length;
			length = ((Singleton<LocalMgr>.Instance.curLanguage == Language.zh_CN || Singleton<LocalMgr>.Instance.curLanguage == Language.zh_TC) ? length : (length / 2));
			if (mijibuffIcon != null)
			{
				mijibuffIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(78 + Mathf.Max(0, length - 2) * 22, 37f);
			}
			if (mijibuffActiveBgSelf != null)
			{
				mijibuffActiveBgSelf.SetActivate(itemData.mbMiJiActive && itemData.mbMiJiBuffActiveSelf);
				mijibuffActiveBgSelf.GetComponent<RectTransform>().sizeDelta = new Vector2(90 + Mathf.Max(0, length - 2) * 22, 46f);
			}
			if (mijibuffActiveBgTarget != null)
			{
				mijibuffActiveBgTarget.SetActivate(itemData.mbMiJiActive && !itemData.mbMiJiBuffActiveSelf);
				mijibuffActiveBgTarget.GetComponent<RectTransform>().sizeDelta = new Vector2(90 + Mathf.Max(0, length - 2) * 22, 46f);
			}
			Vector2 sizeDelta = GetComponent<RectTransform>().sizeDelta;
			LayoutRebuilder.ForceRebuildLayoutImmediate(nameText.rectTransform);
			Vector2 sizeDelta2 = nameText.GetComponent<RectTransform>().sizeDelta;
			sizeDelta2.y = nameText.GetPreferredValues(nameText.text, sizeDelta2.x, 0f).y + 15f;
			GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, sizeDelta2.y);
			Vector2 sizeDelta3 = mItemGrid.GetComponent<RectTransform>().sizeDelta;
			List<UIItemSlot> itemSlots = mItemGrid.GetItemSlots();
			VerticalLayoutGroup component = mItemGrid.GetComponent<VerticalLayoutGroup>();
			float num = 0f;
			foreach (UIItemSlot item in itemSlots)
			{
				num += item.GetComponent<RectTransform>().sizeDelta.y;
			}
			mItemGrid.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, 15f + num + (float)(mItemGrid.DataProvider.Count - 1) * component.spacing);
			LayoutRebuilder.ForceRebuildLayoutImmediate(mItemGrid.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(parentRectTrans);
			RectTransform component2 = parentRectTrans.parent.GetComponent<RectTransform>();
			if (component2 != null)
			{
				component2.sizeDelta = new Vector2(component2.sizeDelta.x, parentRectTrans.sizeDelta.y);
			}
		}
		if (mbUseNameHeightAsSlotHeight)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(nameText.rectTransform);
			Vector2 sizeDelta4 = GetComponent<RectTransform>().sizeDelta;
			Vector2 sizeDelta5 = nameText.GetComponent<RectTransform>().sizeDelta;
			GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta4.x, sizeDelta5.y);
		}
		if (mbUseValueHeightAsSlotHeight)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(valueText.rectTransform);
			Vector2 sizeDelta6 = GetComponent<RectTransform>().sizeDelta;
			Vector2 sizeDelta7 = valueText.GetComponent<RectTransform>().sizeDelta;
			GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta6.x, sizeDelta7.y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(mItemGrid.GetComponent<RectTransform>());
		}
	}
}
