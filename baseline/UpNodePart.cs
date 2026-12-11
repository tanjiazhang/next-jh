using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class UpNodePart : MonoBehaviour
{
	public GameObject gbMask;

	public GameObject gbUpNodePart;

	public UIItemGrid gridCur;

	public UIItemGrid gridNext;

	public Button okbtn;

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}

	public void ShowUpNodePart(bool _mbXiLian, List<WordEntryItem> cur, List<WordEntryItem> next)
	{
		okbtn.interactable = false;
		gbUpNodePart.SetActive(value: true);
		gridCur.DataProvider = GetItemAttrDatas(cur);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gridCur.GetComponent<RectTransform>());
		gridNext.DataProvider = GetItemAttrDatas(next);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gridNext.GetComponent<RectTransform>());
		ShowUpNodePartAnim(cur, next);
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	private void ShowUpNodePartAnim(List<WordEntryItem> listGulingCur, List<WordEntryItem> listGulingNext)
	{
		MainViewSettings.X_Instance?.SetDisableInput(dis: true);
		List<JingMaiAttriItemSlot> list = new List<JingMaiAttriItemSlot>();
		Sequence m_SequenceTemp = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(0.01f);
		if (listGulingCur.Count > 0 || listGulingNext.Count > 0)
		{
			List<UIItemSlot> itemSlots = gridCur.GetItemSlots();
			List<UIItemSlot> itemSlots2 = gridNext.GetItemSlots();
			UIItemSlot[] array = new UIItemSlot[itemSlots.Count + itemSlots2.Count];
			if (itemSlots.Count <= itemSlots2.Count)
			{
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < itemSlots.Count; i++)
				{
					array[i * 2] = itemSlots[i];
					array[i * 2 + 1] = itemSlots2[i];
					num = i;
					num2 = i * 2 + 1;
				}
				for (int j = num2 + 1; j < array.Length; j++)
				{
					if (num >= itemSlots2.Count)
					{
						break;
					}
					array[j] = itemSlots2[num + 1];
					num++;
				}
			}
			else
			{
				int num3 = 0;
				int num4 = 0;
				for (int k = 0; k < itemSlots2.Count; k++)
				{
					array[k * 2] = itemSlots[k];
					array[k * 2 + 1] = itemSlots2[k];
					num3 = k;
					num4 = k * 2 + 1;
				}
				for (int l = num4 + 1; l < array.Length; l++)
				{
					if (num3 >= itemSlots.Count)
					{
						break;
					}
					array[l] = itemSlots[num3 + 1];
					num3++;
				}
			}
			UIItemSlot[] array2 = array;
			foreach (UIItemSlot uIItemSlot in array2)
			{
				if (uIItemSlot == null)
				{
					continue;
				}
				JingMaiAttriItemSlot jingMaiAttriItemSlot = uIItemSlot as JingMaiAttriItemSlot;
				if (!(jingMaiAttriItemSlot == null) && jingMaiAttriItemSlot.GetItemData<WordEntryItem>() != null)
				{
					list.Add(jingMaiAttriItemSlot);
					m_SequenceTemp.AppendCallback(delegate
					{
						jingMaiAttriItemSlot.ShowTextWithTypeWriter();
					}).AppendInterval(0.1f);
				}
			}
		}
		m_SequenceTemp.AppendCallback(delegate
		{
			m_SequenceTemp = null;
			okbtn.interactable = true;
		});
		m_SequenceTemp.PlayForward();
	}
}
