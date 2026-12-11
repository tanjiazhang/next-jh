using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class XinFaSelectView : MonoBehaviour
{
	public UIItemGrid xinfaSelectGrid;

	public void OnClickOpenUI(OpenXinFaType openType)
	{
	}

	public void XinFaSelect(UIItemSlot selected)
	{
		if (selected != null && selected as XinFaSelectItemslot != null)
		{
			OnClickClose();
		}
	}

	public void OnClickClose()
	{
		base.gameObject.SetActive(value: false);
		UIItemGrid uIItemGrid = xinfaSelectGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(XinFaSelect));
	}

	private List<UIItemData> GetXinFaDatas(List<int> ids)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (int id in ids)
		{
			JingMaiXinFaData jingMaiXinFaData = new JingMaiXinFaData();
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(id);
			if (spellProtype != null)
			{
				jingMaiXinFaData.m_SpellPrototype = spellProtype;
				jingMaiXinFaData.spellID = id;
				list.Add(jingMaiXinFaData);
			}
		}
		return list;
	}
}
