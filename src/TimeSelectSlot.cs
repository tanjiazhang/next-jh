using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeSelectSlot : UIItemSlot
{
	[NonSerialized]
	private ExpSelectedBtnData data;

	private TextMeshProUGUI text;

	private GameObject effect;

	private RectTransform slotRect;

	private Button slotBtn;

	protected override void Awake()
	{
		base.Awake();
		slotRect = base.transform as RectTransform;
		text = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("TimeText");
		slotBtn = GetComponent<Button>();
		slotBtn.onClick.RemoveAllListeners();
		slotBtn.onClick.AddListener(OnClickItem);
		effect = base.transform.FindChildGameObjectRecursively("Select");
	}

	protected override void Update()
	{
		base.Update();
		effect.SetActivate(RectTransformUtility.RectangleContainsScreenPoint(slotRect, Input.mousePosition));
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ExpSelectedBtnData>();
		if (data != null)
		{
			switch (data.type)
			{
			case 0:
				text.SetLocalText(LocalString.year2, Tools.NumberToChinese(data.time));
				break;
			case 1:
				text.SetLocalText(Tools.NumberToChinese(data.time, first: true, isMonth: true));
				break;
			case 2:
				text.SetLocalText(LocalString.day3, Tools.NumberToChinese(data.time));
				break;
			}
		}
	}
}
