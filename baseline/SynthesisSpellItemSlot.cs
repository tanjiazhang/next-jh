using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SynthesisSpellItemSlot : UIItemSlot
{
	public SpellEditView spellEditView;

	public ItemPrototype itemData;

	public TextMeshProUGUI nameText;

	public Image icon;

	public Image iconSpellType;

	public Image iconPianXiang;

	private RectTransform rectTransform;

	private GameObject iconDrag;

	private SpellPrototype spellPrototype;

	public Action OnDragSuccess;

	public bool SetIconDragCanvas;

	protected override void OnReset()
	{
		base.OnReset();
		rectTransform = GetComponent<RectTransform>();
		itemData = GetItemData<ItemPrototype>();
		if (itemData != null)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(itemData.itemId);
			nameText.SetLocalText(ItemPrototype.GetNameStr(itemData, mbUseQuaColor: false));
			nameText.transform.FindChildCustom<Image>("Image").SetActivate(active: false);
			icon.SetActivate(active: false);
			iconSpellType.SetActivate(active: false);
			iconPianXiang.SetActivate(active: false);
			if (spellPrototype != null)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
			}
		}
	}

	public void Refresh()
	{
		if (LearnViewNew.Instance.isShowNpc)
		{
			SetGray(!LearnViewNew.Instance.npcEntity.m_SpellManager.IsLearntSpell(itemData.itemId));
		}
		else
		{
			SetGray(!WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(itemData.itemId));
		}
	}

	private void SetGray(bool mbSetGray)
	{
		Image[] componentsInChildren = GetComponentsInChildren<Image>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (i != 0)
			{
				componentsInChildren[i].color = (mbSetGray ? new Color(0.33f, 0.33f, 0.33f) : Color.white);
			}
		}
		nameText.color = (mbSetGray ? new Color(0.33f, 0.33f, 0.33f) : new Color(0.94509804f, 0.9843137f, 73f / 85f));
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			AudioController.PlayBtn("system_wuxuemiji");
			base.OnSelected();
			spellEditView.RefreshCanwu(itemData);
		}
	}
}
