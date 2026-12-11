using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiAttriItemSlot_mobile : UIItemSlot
{
	public Transform hoverTipPos;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI valueText;

	public TextMeshProUGUI tipText;

	public NodeAttriItemData itemData;

	public WordEntryItem itemDataWordEntry;

	public List<Sprite> sprites;

	public Image bgImage;

	protected override void Awake()
	{
		base.Awake();
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		_ = args.Type;
		_ = 144;
		return true;
	}

	public void RefreshDesc(bool haveMaterisl)
	{
		if (nIndex == 0)
		{
			valueText.SetLocalText(LocalString.randomoneproperty);
			if (ColorUtility.TryParseHtmlString("#bab8b4", out var color))
			{
				tipText.color = color;
			}
			if (ColorUtility.TryParseHtmlString("#ede5da", out color))
			{
				valueText.color = color;
			}
			if (ColorUtility.TryParseHtmlString("#272727", out color))
			{
				bgImage.color = color;
			}
			return;
		}
		if (haveMaterisl)
		{
			valueText.SetLocalText(haveMaterisl ? LocalString.randomoneproperty : LocalString.addmaterialforproper);
		}
		else
		{
			Refresh();
		}
		if (ColorUtility.TryParseHtmlString(haveMaterisl ? "#bab8b4" : "#747370", out var color2))
		{
			tipText.color = color2;
		}
		if (ColorUtility.TryParseHtmlString(haveMaterisl ? "#ede5da" : "#8e8e8e", out color2))
		{
			valueText.color = color2;
		}
		if (ColorUtility.TryParseHtmlString(haveMaterisl ? "#4b3622" : "#272727", out color2))
		{
			bgImage.color = color2;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		Refresh();
	}

	private void Refresh()
	{
		itemData = GetItemData<NodeAttriItemData>();
		if (itemData != null)
		{
			nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(Tools.GetColorQualityByAttriType(itemData.attriType)), LocalStringArray.m_AttrName[(int)itemData.attriType] + ":"));
			valueText.SetLocalText("+" + itemData.value);
			if (!string.IsNullOrEmpty(itemData.name_NOS))
			{
				nameText.SetLocalText(itemData.name_NOS);
				valueText.SetLocalText("");
			}
			bgImage.SetActivate(active: false);
		}
		else if (GetItemData<WordEntryItem>() != null)
		{
			bgImage.SetActivate(active: false);
			itemDataWordEntry = GetItemData<WordEntryItem>();
			string text = Tools.GetQualityDes(itemDataWordEntry.Quality_NOS(), itemDataWordEntry.Name_NOS()) + ":    " + itemDataWordEntry.Description_NOS();
			switch (itemDataWordEntry.assisantType_NOS)
			{
			case AssisantType.NONE:
				valueText.SetLocalText(text);
				break;
			case AssisantType.DAOJU:
				valueText.SetLocalText(LocalString.liying + text);
				break;
			case AssisantType.DANYAO:
				valueText.SetLocalText(LocalString.fushan + text);
				break;
			case AssisantType.MIJUAN:
				valueText.SetLocalText(LocalString.zhanhao + text);
				break;
			}
			valueText.SetLocalText(Tools.GetQualityDes(itemDataWordEntry.Quality_NOS(), itemDataWordEntry.Name_NOS()) + "    " + itemDataWordEntry.Description_NOS());
		}
		else
		{
			valueText.SetLocalText(LocalString.addmaterialforproper);
		}
		bgImage.SetActivate(active: true);
		if (nIndex == 0)
		{
			tipText.SetLocalText(LocalString.inherent);
		}
		else
		{
			tipText.SetLocalText("(" + LocalStringArray.jingmaititles[nIndex - 1] + ")");
		}
	}
}
