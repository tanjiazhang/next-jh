using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class LifeDetailDesSlot : UIItemSlot
{
	public Dialoguelist dialog;

	public bool mbZhaiLuSlot;

	public JiemiDetailPanel m_jiemiDetailPanel;

	public GameObject gbRed;

	public GameObject lineTemp;

	private static float lineTotalLenght = 555f;

	private int lineCount;

	private List<GameObject> lineList = new List<GameObject>();

	protected override void OnReset()
	{
		base.OnReset();
		if (gbRed != null)
		{
			gbRed.SetActive(value: false);
			lineList.Clear();
			lineList.Add(lineTemp);
			int num;
			for (num = 1; num < gbRed.transform.childCount; num++)
			{
				Object.DestroyImmediate(gbRed.transform.GetChild(num).gameObject);
				num--;
			}
		}
		dialog = GetItemData<Dialoguelist>();
		if (dialog == null)
		{
			return;
		}
		string text = "";
		string text2 = "";
		if (dialog.nameid == 0L)
		{
			text2 = LocalString.I + ":";
			text = $"<color=#893712>{text2}</color>";
		}
		else
		{
			text2 = Stringlang.GetStr(dialog.nameid) + ":";
			text = $"<color=#176C2B>{text2}</color>";
		}
		string text3 = text + DataManager.ParseString(null, DataManager.GetOrigStringLangByStr(Stringlang.GetStr(dialog.id)));
		GetComponent<TextMeshProUGUI>().SetLocalText(text3);
		string text4 = text2 + Stringlang.GetStr(dialog.id);
		int num2 = text4.Length / 25 + 1;
		int num3 = (text4.Length / 25 + 1) * 26;
		GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num3 + 26);
		if (!(gbRed != null))
		{
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			if (i > 0)
			{
				GameObject item = UnityHelper.AddChild(gbRed, lineTemp);
				lineList.Add(item);
			}
			if (i == num2 - 1)
			{
				float x = (float)(text4.Length - text4.Length / 25 * 25) * lineTotalLenght / 25f;
				Vector2 sizeDelta = lineList[i].GetComponent<RectTransform>().sizeDelta;
				lineList[i].GetComponent<RectTransform>().sizeDelta = new Vector2(x, sizeDelta.y);
			}
		}
		if (m_jiemiDetailPanel != null && m_jiemiDetailPanel.questLog != null && !mbZhaiLuSlot)
		{
			gbRed.SetActive(m_jiemiDetailPanel.questLog.zhailuDialogIdList.Contains(dialog.id));
		}
	}

	protected override void OnSelected()
	{
		if (dialog == null || !(m_jiemiDetailPanel != null))
		{
			return;
		}
		if (!mbZhaiLuSlot)
		{
			if (m_jiemiDetailPanel.canZhaiLu)
			{
				base.OnSelected();
				m_jiemiDetailPanel.AddToCondtion(dialog);
				if (gbRed != null)
				{
					gbRed.SetActive(value: true);
				}
			}
		}
		else
		{
			m_jiemiDetailPanel.RemoveInCondtion(dialog);
		}
	}

	public void HideRed()
	{
		if (gbRed != null)
		{
			gbRed.SetActive(value: false);
		}
	}
}
