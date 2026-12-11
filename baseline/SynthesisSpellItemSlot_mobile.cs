using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SynthesisSpellItemSlot_mobile : UIItemSlot
{
	public SpellEditView spellEditView;

	public ItemPrototype itemData;

	public TextMeshProUGUI nameText;

	public Image icon;

	public Image iconSpellType;

	public Image iconPianXiang;

	public TextMeshProUGUI canwuText;

	private SpellPrototype spellPrototype;

	public List<Sprite> sprites;

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (MPETypes.SynthesisSpell == args.Type && (args.Params[0] as SpellSynthesis).itemId == itemData.itemId)
		{
			SetCanwuTextColor("#141313");
			canwuText.SetLocalText(LocalString.canwu2);
			SetAlphaRecursive(base.transform, 1f);
		}
		return true;
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ItemPrototype>();
		if (itemData != null)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(itemData.itemId);
			nameText.SetLocalText(ItemPrototype.GetNameStr(itemData, mbUseQuaColor: false));
			nameText.transform.FindChildCustom<Image>("Image").SetActivate(active: false);
			iconSpellType.SetActivate(active: false);
			iconPianXiang.SetActivate(active: false);
			bool flag = IsCanwu();
			canwuText.SetLocalText(flag ? LocalString.canwu2 : LocalString.weicanwu);
			SetCanwuTextColor(flag ? "#b2a58c" : "#a3a3a3");
		}
	}

	private bool IsCanwu()
	{
		NpcEntity npcEntity = (LearnViewNew.Instance.isShowNpc ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity);
		if (itemData.subType == 20)
		{
			return npcEntity.m_SpellManager.IsSynthesisSpell(itemData.itemId);
		}
		SpellSynthesis synthesisByItemId = SpellSynthesis.GetSynthesisByItemId(itemData.itemId);
		return npcEntity.m_MiJiMgr.HaveMiJi(synthesisByItemId.itemId);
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
			ColorUtility.TryParseHtmlString("#141313", out var color);
			nameText.color = color;
			iconSpellType.sprite = sprites[0];
			SetCanwuTextColor("#141313");
			spellEditView.RefreshCanwu(itemData);
			SetAlphaRecursive(base.transform, 1f);
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		if (itemData != null)
		{
			AudioController.PlayBtn("system_wuxuemiji");
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
			nameText.color = color;
			iconSpellType.sprite = sprites[1];
			bool flag = IsCanwu();
			SetCanwuTextColor(flag ? "#b2a58c" : "#a3a3a3");
			SetAlphaRecursive(base.transform, flag ? 1f : 0.5f);
		}
	}

	public void SetCanwuTextColor(string colorStr)
	{
		if (ColorUtility.TryParseHtmlString(colorStr, out var color))
		{
			canwuText.color = color;
		}
	}

	private void SetAlphaRecursive(Transform parent, float alpha)
	{
		foreach (Transform item in parent)
		{
			if (item.gameObject.activeSelf)
			{
				Graphic[] components = item.GetComponents<Graphic>();
				foreach (Graphic obj in components)
				{
					Color color = obj.color;
					color.a = alpha;
					obj.color = color;
				}
				if (item.childCount > 0)
				{
					SetAlphaRecursive(item, alpha);
				}
			}
		}
	}
}
