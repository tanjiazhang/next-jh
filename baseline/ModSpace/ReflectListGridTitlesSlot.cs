using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ModSpace;

public class ReflectListGridTitlesSlot : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_ID;

	[SerializeField]
	private UIModItemGrid rowItemGrid;

	private void Awake()
	{
	}

	public void Init(Type key, Type data)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (key != null)
		{
			foreach (ItemTextShow item in ReflectMethod.GetPropertyTitle(key))
			{
				list.Add(item);
			}
		}
		if (data != null)
		{
			foreach (ItemTextShow item2 in ReflectMethod.GetPropertyTitle(data))
			{
				list.Add(item2);
			}
		}
		rowItemGrid.DataProvider = list;
	}
}
