using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class JiemiSearch : MonoBehaviour
{
	public GameObject bgjiemisearch;

	public UIItemGrid grid;

	public ToggleEx zhengciToggle;

	public ToggleEx xiansuoToggle;

	public JiemiZhengHe jiemiZhengHe;

	public RectTransform desc;

	private int jiemiPairCount;

	private List<int> zhengciIdList = new List<int>();

	private List<int> xiansuoIdList = new List<int>();

	private LifeItemSlot liftItemSlot;

	private QuestLog questLog;

	private bool mbfirstLog;

	public RectTransform content1;

	public JiemiSearchSlotCopy m_selectedScaledSlot;

	public Sequence m_selectedSequence;

	public bool m_IsBackToXiansuoPart;

	private int pageIndex = 1;

	private JieMiType laseSelectType;

	public void Open(LifeItemSlot _liftItemSlot, QuestLog _questLog, bool _mbfirstLog)
	{
		if (_questLog == null || _questLog.m_questPro == null)
		{
			return;
		}
		AudioController.PlayBtn("system_jiemikai");
		bgjiemisearch.SetActive(value: true);
		questLog = _questLog;
		liftItemSlot = _liftItemSlot;
		mbfirstLog = _mbfirstLog;
		jiemiPairCount = 0;
		zhengciIdList.Clear();
		xiansuoIdList.Clear();
		base.gameObject.SetActive(value: true);
		jiemiZhengHe.Close();
		if (Tools.IsStrAvailable(questLog.m_questPro.strJieMi))
		{
			string[] array = questLog.m_questPro.strJieMi.Split('&');
			if (array.Length == 2)
			{
				jiemiPairCount = int.Parse(array[0]);
				string[] array2 = array[1].Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					int num = int.Parse(array2[i]);
					QuestJieMi infoById = QuestJieMi.GetInfoById(num);
					if (infoById != null)
					{
						switch ((JieMiType)infoById.type)
						{
						case JieMiType.ZhengCi:
							zhengciIdList.Add(num);
							break;
						case JieMiType.XianSuo:
							xiansuoIdList.Add(num);
							break;
						}
					}
				}
			}
		}
		pageIndex = 1;
		OnClickZhengCi();
		zhengciToggle.isOn = true;
	}

	public void Close()
	{
		if (m_IsBackToXiansuoPart)
		{
			LifeView lifeView = FormManager.Instance.Find("LifeView") as LifeView;
			if (lifeView != null)
			{
				lifeView.OpenXiansuoPart();
			}
			m_IsBackToXiansuoPart = false;
		}
		bgjiemisearch.SetActive(value: false);
		base.gameObject.SetActive(value: false);
		jiemiZhengHe.Close();
	}

	public void OnClickZhengCi()
	{
		if (!zhengciToggle.isOn)
		{
			return;
		}
		AudioController.PlayBtn("system_jiemiqie");
		if (laseSelectType != JieMiType.ZhengCi)
		{
			laseSelectType = JieMiType.ZhengCi;
			pageIndex = 1;
		}
		desc.gameObject.SetActive(value: false);
		if (content1 != null)
		{
			content1.gameObject.SetActive(value: false);
		}
		List<UIItemData> list = new List<UIItemData>();
		List<int> list2 = zhengciIdList.Where(delegate(int e)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(e);
			if (infoById2 == null)
			{
				return false;
			}
			return QuestJieMi.CheckStrShowCondition(infoById2.Id) ? true : false;
		}).ToList();
		int num = 0;
		for (int num2 = pageIndex * 4 - 4; num2 < pageIndex * 4; num2++)
		{
			if (num2 >= list2.Count)
			{
				continue;
			}
			int id = list2[num2];
			QuestJieMi infoById = QuestJieMi.GetInfoById(id);
			if (infoById != null)
			{
				if (!QuestJieMi.CheckStrShowCondition(infoById.Id))
				{
					num2--;
					continue;
				}
				JiemiSearchItemData jiemiSearchItemData = new JiemiSearchItemData();
				jiemiSearchItemData.jieMiType = JieMiType.ZhengCi;
				jiemiSearchItemData.id = id;
				jiemiSearchItemData.index = num++;
				list.Add(jiemiSearchItemData);
			}
		}
		grid.AutoSelect = true;
		grid.DataProvider = list;
	}

	public void OnClickXianSuo()
	{
		if (!xiansuoToggle.isOn)
		{
			return;
		}
		AudioController.PlayBtn("system_jiemiqie");
		if (laseSelectType != JieMiType.XianSuo)
		{
			laseSelectType = JieMiType.XianSuo;
			pageIndex = 1;
		}
		desc.gameObject.SetActive(value: false);
		if (content1 != null)
		{
			content1.gameObject.SetActive(value: false);
		}
		List<UIItemData> list = new List<UIItemData>();
		List<int> list2 = xiansuoIdList.Where(delegate(int e)
		{
			QuestJieMi infoById2 = QuestJieMi.GetInfoById(e);
			if (infoById2 == null)
			{
				return false;
			}
			return QuestJieMi.CheckStrShowCondition(infoById2.Id) ? true : false;
		}).ToList();
		int num = 0;
		for (int num2 = pageIndex * 4 - 4; num2 < pageIndex * 4; num2++)
		{
			if (num2 < list2.Count)
			{
				int id = list2[num2];
				QuestJieMi infoById = QuestJieMi.GetInfoById(id);
				if (infoById != null && QuestJieMi.CheckStrShowCondition(infoById.Id))
				{
					JiemiSearchItemData jiemiSearchItemData = new JiemiSearchItemData();
					jiemiSearchItemData.jieMiType = JieMiType.XianSuo;
					jiemiSearchItemData.id = id;
					jiemiSearchItemData.index = num++;
					list.Add(jiemiSearchItemData);
				}
			}
		}
		grid.AutoSelect = true;
		grid.DataProvider = list;
	}

	public void OnClickZhengHe()
	{
		jiemiZhengHe.Open(liftItemSlot, questLog, jiemiPairCount, zhengciIdList, xiansuoIdList, mbfirstLog);
		AudioController.PlayBtn("system_jiemidian");
	}

	public void OnClickLeft()
	{
		int num = pageIndex;
		pageIndex--;
		if (pageIndex < 1)
		{
			pageIndex = 1;
		}
		if (num != pageIndex)
		{
			OnClickXianSuo();
			OnClickZhengCi();
		}
	}

	public void OnClickRight()
	{
		int num = pageIndex;
		pageIndex++;
		int num2 = 1;
		if (xiansuoToggle.isOn)
		{
			num2 = (int)((float)xiansuoIdList.Where(delegate(int e)
			{
				QuestJieMi infoById = QuestJieMi.GetInfoById(e);
				if (infoById == null)
				{
					return false;
				}
				return QuestJieMi.CheckStrShowCondition(infoById.Id) ? true : false;
			}).ToList().Count / 4f) + 1;
		}
		else if (zhengciToggle.isOn)
		{
			num2 = (int)((float)zhengciIdList.Where(delegate(int e)
			{
				QuestJieMi infoById = QuestJieMi.GetInfoById(e);
				if (infoById == null)
				{
					return false;
				}
				return QuestJieMi.CheckStrShowCondition(infoById.Id) ? true : false;
			}).ToList().Count / 4f) + 1;
		}
		if (pageIndex > num2)
		{
			pageIndex = num2;
		}
		if (num != pageIndex)
		{
			OnClickXianSuo();
			OnClickZhengCi();
		}
	}
}
