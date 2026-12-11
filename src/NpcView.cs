using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcView : Form
{
	public static NpcView instance;

	public GameObject lifepanel;

	public GameObject Relationpanel;

	public UIItemGrid lifegrid;

	public Text lifestarttime;

	protected override void OnOpen()
	{
		instance = this;
		base.OnOpen();
	}

	public void Init(int npcId)
	{
		List<UIItemData> list = new List<UIItemData>();
		WorldManager.Instance.FindEntityInDir(npcId);
		lifegrid.gameObject.SetActive(list.Count > 0);
		lifegrid.DataProvider = list;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPCVIEW;
	}

	public void OnClickLifePanel(bool ison)
	{
		if (ison)
		{
			SetAllPanelFalse();
			lifepanel.SetActive(value: true);
		}
	}

	public void OnClickRelationPanel(bool ison)
	{
		if (ison)
		{
			SetAllPanelFalse();
			Relationpanel.SetActive(value: true);
		}
	}

	public void SetAllPanelFalse()
	{
		lifepanel.SetActive(value: false);
		Relationpanel.SetActive(value: false);
	}

	public void OnClickClose()
	{
		SafeClose();
	}
}
