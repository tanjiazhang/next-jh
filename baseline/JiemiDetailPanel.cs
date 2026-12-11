using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class JiemiDetailPanel : MonoBehaviour
{
	public UIItemGrid desgrid;

	public UIItemGrid conditiongrid;

	public bool canZhaiLu;

	public QuestLog questLog;

	public TextMeshProUGUI title;

	public RectTransform desRect;

	public List<RectTransform> hideZailuRects;

	private bool closeView;

	public TextMeshProUGUI XuanshangJiemiText;

	public void Open(QuestLog _questLog, bool closeView = false, bool hideZailu = false)
	{
		canZhaiLu = false;
		questLog = _questLog;
		base.gameObject.SetActive(value: true);
		this.closeView = closeView;
		List<UIItemData> list = new List<UIItemData>();
		new List<UIItemData>();
		if (title != null)
		{
			title.SetLocalText(QuestPrototype.GetNameStr(_questLog.m_questPro));
		}
		long num = questLog.m_questPro.questDes;
		if (Dialoguelist.mTemplateList.ContainsKey(num))
		{
			for (Dialoguelist infoById = Dialoguelist.GetInfoById(num); infoById != null; infoById = Dialoguelist.GetInfoById(num))
			{
				list.Add(Dialoguelist.mTemplateList[num]);
				num = Dialoguelist.mTemplateList[num].nextid;
			}
		}
		desgrid.DataProvider = list;
		List<UIItemData> list2 = new List<UIItemData>();
		foreach (long zhailuDialogId in questLog.zhailuDialogIdList)
		{
			Dialoguelist infoById2 = Dialoguelist.GetInfoById(zhailuDialogId);
			if (infoById2 != null)
			{
				list2.Add(infoById2);
			}
		}
		conditiongrid.DataProvider = list2;
		HideZailu(hideZailu);
	}

	public void SetXuanshangJieMiDes()
	{
		if (XuanshangJiemiText != null && questLog != null && questLog.m_questPro != null)
		{
			XuanshangJiemiText.SetLocalText(DataManager.GetOrigStringLangByStr(questLog.m_questPro.GetJieMiDes()));
		}
	}

	public void HideZailu(bool hide = true)
	{
		if (hide)
		{
			desRect.sizeDelta = new Vector2(desRect.sizeDelta.x, 408f);
			foreach (RectTransform hideZailuRect in hideZailuRects)
			{
				hideZailuRect.gameObject.SetActive(value: false);
			}
			XuanshangJiemiText?.gameObject.SetActive(value: true);
			desgrid.gameObject.SetActive(value: false);
			return;
		}
		desRect.sizeDelta = new Vector2(desRect.sizeDelta.x, 192.5f);
		foreach (RectTransform hideZailuRect2 in hideZailuRects)
		{
			hideZailuRect2.gameObject.SetActive(value: true);
		}
		XuanshangJiemiText?.gameObject.SetActive(value: false);
		desgrid.gameObject.SetActive(value: true);
	}

	public void Close()
	{
		base.gameObject.SetActive(value: false);
		canZhaiLu = false;
		if (closeView)
		{
			Form componentInParent = base.transform.GetComponentInParent<Form>();
			if (componentInParent != null)
			{
				componentInParent.SafeClose();
			}
		}
	}

	public void OnClickBi()
	{
		canZhaiLu = !canZhaiLu;
	}

	public void AddToCondtion(Dialoguelist dialoguelist)
	{
		if (dialoguelist == null || questLog.zhailuDialogIdList.Contains(dialoguelist.id))
		{
			return;
		}
		questLog.zhailuDialogIdList.Add(dialoguelist.id);
		questLog.zhailuDialogIdList.Sort((long a, long b) => b.CompareTo(a));
		List<UIItemData> list = new List<UIItemData>();
		foreach (long zhailuDialogId in questLog.zhailuDialogIdList)
		{
			Dialoguelist infoById = Dialoguelist.GetInfoById(zhailuDialogId);
			if (infoById != null)
			{
				list.Add(infoById);
			}
		}
		conditiongrid.DataProvider = list;
	}

	public void RemoveInCondtion(Dialoguelist dialoguelist)
	{
		if (dialoguelist == null || !questLog.zhailuDialogIdList.Contains(dialoguelist.id))
		{
			return;
		}
		questLog.zhailuDialogIdList.Remove(dialoguelist.id);
		List<UIItemData> list = new List<UIItemData>();
		foreach (long zhailuDialogId in questLog.zhailuDialogIdList)
		{
			Dialoguelist infoById = Dialoguelist.GetInfoById(zhailuDialogId);
			if (infoById != null)
			{
				list.Add(infoById);
			}
		}
		conditiongrid.DataProvider = list;
		foreach (UIItemSlot itemSlot in desgrid.GetItemSlots())
		{
			LifeDetailDesSlot lifeDetailDesSlot = itemSlot as LifeDetailDesSlot;
			if (!(lifeDetailDesSlot == null) && lifeDetailDesSlot.dialog == dialoguelist)
			{
				lifeDetailDesSlot.HideRed();
				break;
			}
		}
	}
}
