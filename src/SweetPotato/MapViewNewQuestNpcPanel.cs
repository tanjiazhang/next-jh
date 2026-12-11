using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class MapViewNewQuestNpcPanel : MonoBehaviour
{
	public ScrollRect m_ScrollRect;

	public RectTransform m_Content;

	public RectTransform m_QuestNpcItemPrefab;

	public CanvasGroup m_CanvasGroup;

	public object m_Data;

	public MapViewNewLeftScrollViewItemType m_MapViewNewLeftScrollViewItemType;

	private List<MapViewNewQuestNpcItem> m_CreatedMapViewNewQuestNpcItem = new List<MapViewNewQuestNpcItem>();

	private Vector2 originPos;

	private void Awake()
	{
		m_QuestNpcItemPrefab.SetActivate(active: false);
		m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		m_CanvasGroup.alpha = 0f;
		m_CanvasGroup.interactable = false;
		GetComponent<Image>().raycastTarget = false;
		originPos = GetComponent<RectTransform>().anchoredPosition;
	}

	public void Open()
	{
		if (m_CanvasGroup == null)
		{
			m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		}
		m_CanvasGroup.alpha = 1f;
		m_CanvasGroup.interactable = true;
		GetComponent<Image>().raycastTarget = true;
		if (originPos != Vector2.zero)
		{
			GetComponent<RectTransform>().anchoredPosition = originPos;
		}
		m_Data = null;
		RectTransform mouseInLeftChecker = MapViewNew.Instance.m_MouseInLeftChecker;
		Vector2 mouseInLeftCheckerOriginSize = MapViewNew.Instance.m_MouseInLeftCheckerOriginSize;
		mouseInLeftChecker.sizeDelta = new Vector2(mouseInLeftCheckerOriginSize.x * 2.2f, mouseInLeftCheckerOriginSize.y);
	}

	public void Close()
	{
		if (m_CanvasGroup == null)
		{
			m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		}
		m_CanvasGroup.alpha = 0f;
		m_CanvasGroup.interactable = false;
		GetComponent<Image>().raycastTarget = false;
		if (originPos != Vector2.zero)
		{
			GetComponent<RectTransform>().anchoredPosition = originPos + Vector2.left * 2000f;
		}
		m_Data = null;
		RectTransform mouseInLeftChecker = MapViewNew.Instance.m_MouseInLeftChecker;
		Vector2 mouseInLeftCheckerOriginSize = MapViewNew.Instance.m_MouseInLeftCheckerOriginSize;
		mouseInLeftChecker.sizeDelta = mouseInLeftCheckerOriginSize;
	}

	public void SetData(object data, MapViewNewLeftScrollViewItemType type)
	{
		m_Data = data;
		m_MapViewNewLeftScrollViewItemType = type;
		ResetUI();
	}

	public void ResetUI()
	{
		if (m_Data == null)
		{
			Close();
			return;
		}
		m_CreatedMapViewNewQuestNpcItem.ClearListGameObject();
		switch (m_MapViewNewLeftScrollViewItemType)
		{
		case MapViewNewLeftScrollViewItemType.主线:
		case MapViewNewLeftScrollViewItemType.支线:
			foreach (QuestLog item in m_Data as List<QuestLog>)
			{
				CreatedOneMapViewNewQuestNpcItem().SetData(item);
			}
			break;
		case MapViewNewLeftScrollViewItemType.悬赏:
			foreach (XuanShangQuest item2 in m_Data as List<XuanShangQuest>)
			{
				CreatedOneMapViewNewQuestNpcItem().SetData(item2);
			}
			break;
		case MapViewNewLeftScrollViewItemType.委托:
			foreach (EntrustInfo item3 in m_Data as List<EntrustInfo>)
			{
				CreatedOneMapViewNewQuestNpcItem().SetData(item3);
			}
			break;
		case MapViewNewLeftScrollViewItemType.固定NPC:
		case MapViewNewLeftScrollViewItemType.随机NPC:
		case MapViewNewLeftScrollViewItemType.红名NPC:
		case MapViewNewLeftScrollViewItemType.商人:
		case MapViewNewLeftScrollViewItemType.宝箱:
		case MapViewNewLeftScrollViewItemType.悬赏接取人:
		case MapViewNewLeftScrollViewItemType.车夫:
		case MapViewNewLeftScrollViewItemType.生活:
		{
			List<NpcController> list = m_Data as List<NpcController>;
			if (m_MapViewNewLeftScrollViewItemType == MapViewNewLeftScrollViewItemType.固定NPC || m_MapViewNewLeftScrollViewItemType == MapViewNewLeftScrollViewItemType.随机NPC)
			{
				list.Sort(delegate(NpcController a, NpcController b)
				{
					int haoganValue = RelationShipManager.Instance.GetHaoganValue(a.guid, WorldManager.Instance.m_PlayerEntity.guid);
					int haoganValue2 = RelationShipManager.Instance.GetHaoganValue(b.guid, WorldManager.Instance.m_PlayerEntity.guid);
					if (haoganValue < haoganValue2)
					{
						return 1;
					}
					return (haoganValue > haoganValue2) ? (-1) : 0;
				});
			}
			Dictionary<string, List<NpcController>> dictionary = new Dictionary<string, List<NpcController>>();
			foreach (NpcController item4 in list)
			{
				string text = "";
				text = ((m_MapViewNewLeftScrollViewItemType != MapViewNewLeftScrollViewItemType.固定NPC && m_MapViewNewLeftScrollViewItemType != MapViewNewLeftScrollViewItemType.随机NPC) ? MapManager.Instance.GetPosAreaName(item4.Position) : RelationShipManager.Instance.GetHaoGanDescription(item4.guid));
				if (!dictionary.ContainsKey(text))
				{
					dictionary[text] = new List<NpcController>();
				}
				dictionary[text].Add(item4);
			}
			foreach (KeyValuePair<string, List<NpcController>> item5 in dictionary)
			{
				MapViewNewQuestNpcItemNpcData mapViewNewQuestNpcItemNpcData = new MapViewNewQuestNpcItemNpcData();
				mapViewNewQuestNpcItemNpcData.m_Title = item5.Key;
				mapViewNewQuestNpcItemNpcData.m_Npcs = item5.Value;
				CreatedOneMapViewNewQuestNpcItem().SetData(mapViewNewQuestNpcItemNpcData);
			}
			break;
		}
		}
		LayoutGroup[] componentsInChildren = base.transform.GetComponentsInChildren<LayoutGroup>();
		ContentSizeFitter[] componentsInChildren2 = base.transform.GetComponentsInChildren<ContentSizeFitter>();
		LayoutGroup[] array = componentsInChildren;
		for (int num = 0; num < array.Length; num++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(array[num].GetComponent<RectTransform>());
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
		ContentSizeFitter[] array2 = componentsInChildren2;
		foreach (ContentSizeFitter obj in array2)
		{
			obj.enabled = true;
			obj.SetLayoutVertical();
		}
		m_ScrollRect.verticalNormalizedPosition = 1f;
	}

	private MapViewNewQuestNpcItem CreatedOneMapViewNewQuestNpcItem()
	{
		RectTransform rectTransform = Object.Instantiate(m_QuestNpcItemPrefab, m_Content);
		rectTransform.SetActivate(active: true);
		MapViewNewQuestNpcItem orAddComponent = rectTransform.GetOrAddComponent<MapViewNewQuestNpcItem>();
		m_CreatedMapViewNewQuestNpcItem.Add(orAddComponent);
		return orAddComponent;
	}
}
