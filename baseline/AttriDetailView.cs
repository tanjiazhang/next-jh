using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine.UI;

public class AttriDetailView : Form
{
	public Text textAttriName;

	public Text textAttriDesc;

	public InputField searchInputField;

	public UIItemGrid m_DetailAttriItemGrid;

	private Dictionary<string, string> attriDic = new Dictionary<string, string>();

	protected override void Awake()
	{
		base.Awake();
		InitAttriIdNameDic();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ATTRI_DETAIL;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_DetailAttriItemGrid._OnSelect = null;
		UIItemGrid detailAttriItemGrid = m_DetailAttriItemGrid;
		detailAttriItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(detailAttriItemGrid._OnSelect, new UIItemGrid.OnSelect(OnAttriSlotSelect));
		searchInputField.text = "";
		OnClickSearchBtn();
	}

	public void OnClickClose()
	{
		UIItemGrid detailAttriItemGrid = m_DetailAttriItemGrid;
		detailAttriItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(detailAttriItemGrid._OnSelect, new UIItemGrid.OnSelect(OnAttriSlotSelect));
		Form.SafeClose(FormType.FORM_TYPE_ATTRI_DETAIL);
	}

	private void InitAttriIdNameDic()
	{
		attriDic = new Dictionary<string, string>();
		string key = "";
		string text = "";
		for (int i = 0; i < 21; i++)
		{
			text = DataManager.GetStringLangById(50000 + i);
			if (!attriDic.ContainsKey(key))
			{
				attriDic.Add(key, text);
			}
			else
			{
				attriDic[text] = text;
			}
		}
		foreach (KeyValuePair<int, Talentprotype> mTemplate in Talentprotype.mTemplateList)
		{
			key = Talentprotype.GetName(mTemplate.Key);
			text = Talentprotype.GetDesc(mTemplate.Key);
			if (!attriDic.ContainsKey(key))
			{
				attriDic.Add(key, text);
			}
			else
			{
				attriDic[text] = text;
			}
		}
	}

	private List<string> GetSearchAttriIdListByStr(string str)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in attriDic)
		{
			if (item.Key.Contains(str))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	private void OnAttriSlotSelect(UIItemSlot selected)
	{
		if (!(selected == null))
		{
			AttriDescItemSlot attriDescItemSlot = selected as AttriDescItemSlot;
			if (!(attriDescItemSlot == null) && attriDescItemSlot.itemData != null)
			{
				textAttriName.text = attriDescItemSlot.itemData.nameText;
				textAttriDesc.text = attriDescItemSlot.itemData.detailText;
			}
		}
	}

	public void OnClickSearchBtn()
	{
		string text = searchInputField.text;
		List<string> list = new List<string>();
		if (text == "" || string.IsNullOrEmpty(text))
		{
			foreach (KeyValuePair<string, string> item in attriDic)
			{
				list.Add(item.Key);
			}
		}
		else
		{
			list = GetSearchAttriIdListByStr(text);
		}
		RefreshDetailEffect(list);
	}

	private void RefreshDetailEffect(List<string> attriStrList)
	{
		if (attriStrList.Count == 0)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < attriStrList.Count; i++)
		{
			AttriDescItemData attriDescItemData = new AttriDescItemData();
			attriDescItemData.nameText = attriStrList[i];
			attriDescItemData.detailText = attriDic[attriStrList[i]];
			list.Add(attriDescItemData);
		}
		int maxViewCount = m_DetailAttriItemGrid.maxViewCount;
		if (list.Count < maxViewCount)
		{
			for (int j = list.Count; j < maxViewCount; j++)
			{
				AttriDescItemData attriDescItemData2 = new AttriDescItemData();
				attriDescItemData2.nameText = "";
				attriDescItemData2.detailText = "";
				list.Add(attriDescItemData2);
			}
		}
		m_DetailAttriItemGrid.AutoSelect = true;
		m_DetailAttriItemGrid.DataProvider = list;
	}
}
