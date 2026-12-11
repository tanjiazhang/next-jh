using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingMaiAttriItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Transform hoverTipPos;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI valueText;

	public NodeAttriItemData itemData;

	public WordEntryItem itemDataWordEntry;

	public bool mbUseAttriColor = true;

	public bool mbFromMiJi;

	public bool mbMiJiShowNull;

	public bool mbInJingMai;

	public bool mbFromJingMaiEditAttri;

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (mbFromMiJi && mbMiJiShowNull)
		{
			valueText.gameObject.SetActive(value: false);
		}
		itemData = GetItemData<NodeAttriItemData>();
		if (itemData != null)
		{
			if (!mbUseAttriColor)
			{
				nameText.SetLocalText(LocalStringArray.m_AttrName[(int)itemData.attriType] + ":");
			}
			else
			{
				nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(Tools.GetColorQualityByAttriType(itemData.attriType)), LocalStringArray.m_AttrName[(int)itemData.attriType] + ":"));
			}
			valueText.SetLocalText("+" + itemData.value);
			if (!string.IsNullOrEmpty(itemData.name_NOS))
			{
				nameText.SetLocalText(itemData.name_NOS);
				valueText.SetLocalText("");
			}
		}
		else if (GetItemData<WordEntryItem>() != null)
		{
			itemDataWordEntry = GetItemData<WordEntryItem>();
			if (mbFromMiJi)
			{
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
			}
			else
			{
				valueText.SetLocalText(Tools.GetQualityDes(itemDataWordEntry.Quality_NOS(), itemDataWordEntry.Name_NOS()) + "    " + itemDataWordEntry.Description_NOS());
			}
			if (!mbInJingMai)
			{
				Vector2 sizeDelta = GetComponent<RectTransform>().sizeDelta;
				sizeDelta.y = valueText.GetPreferredValues(valueText.text, sizeDelta.x, 0f).y + 10f;
				GetComponent<RectTransform>().sizeDelta = sizeDelta;
				LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
				LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.parent.GetComponent<RectTransform>());
			}
			else
			{
				GetComponent<RectTransform>().sizeDelta = new Vector2(218f, 41f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
				LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.parent.GetComponent<RectTransform>());
			}
		}
		else if (mbMiJiShowNull)
		{
			valueText.SetLocalText("");
		}
		else
		{
			valueText.SetLocalText("<color=#ff0000>" + LocalString.lingwu + "</color>");
		}
	}

	public void ShowTextWithTypeWriter()
	{
		valueText.gameObject.SetActive(value: true);
		Tools.ExtAddComp<TypeWriterEffect>(valueText.gameObject).StartEffect();
	}
}
