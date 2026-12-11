using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiRelation : MonoBehaviour
{
	public MenPaiEntity m_MenPaiEntity;

	public MenPaiRelationItem prefab;

	public Toggle[] toggles;

	public Color[] colors;

	public RectTransform content;

	private SelectablePanel selectablePanel;

	private Stack<MenPaiRelationItem> pool = new Stack<MenPaiRelationItem>();

	private List<MenPaiRelationItem> itemList = new List<MenPaiRelationItem>();

	private int curToggleIndex = -1;

	private void Awake()
	{
		prefab.SetActivate(active: false);
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.AddListener(delegate
			{
				OnToggleClick();
			});
		}
		selectablePanel = base.gameObject.GetComponentInParent<SelectablePanel>();
	}

	public void Init()
	{
		m_MenPaiEntity = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity);
		OnToggleClick();
		RefreshAllToggle();
	}

	private void RefreshAllToggle()
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			Toggle toggle = toggles[i];
			toggle.GetComponent<XOtherTool>()._Text.color = colors[(!toggle.isOn) ? 1u : 0u];
		}
	}

	public void OnToggleClick()
	{
		XOtherTool xOtherTool = null;
		for (int i = 0; i < toggles.Length; i++)
		{
			if (toggles[i].isOn)
			{
				xOtherTool = toggles[i].GetComponent<XOtherTool>();
			}
		}
		if (curToggleIndex != xOtherTool.index)
		{
			curToggleIndex = xOtherTool.index;
			for (int j = 0; j < itemList.Count; j++)
			{
				EnterPool(itemList[j]);
			}
			itemList.Clear();
			RefreshAllToggle();
			List<MenPai> menPaiByCountry = Singleton<MenPaiManager>.Instance.GetMenPaiByCountry(curToggleIndex);
			for (int k = 0; k < menPaiByCountry.Count; k++)
			{
				MenPaiRelationItem menPaiRelationItem = OnPop();
				menPaiRelationItem.Init(menPaiByCountry[k]);
				itemList.Add(menPaiRelationItem);
			}
			if (selectablePanel != null)
			{
				selectablePanel.FirstSelectable = itemList[0].GetComponent<Selectable>();
				selectablePanel.ReCalcSelectables();
				selectablePanel.CurrentSelection(null);
				selectablePanel.OnFocus();
			}
		}
	}

	public MenPaiRelationItem OnPop()
	{
		MenPaiRelationItem menPaiRelationItem = ((pool.Count <= 0) ? Object.Instantiate(prefab.gameObject, content).GetComponent<MenPaiRelationItem>() : pool.Pop());
		menPaiRelationItem.SetActivate(active: true);
		return menPaiRelationItem;
	}

	public void EnterPool(MenPaiRelationItem item)
	{
		item.SetActivate(active: false);
		pool.Push(item);
	}
}
