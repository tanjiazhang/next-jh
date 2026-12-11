using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiWorkerPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private MenPaiWorkerItem item_Pre;

	[SerializeField]
	private Transform trans_Pool;

	[SerializeField]
	private ScrollRect scroll;

	[Space]
	[SerializeField]
	private RectTransform rect_OptionBtn;

	[SerializeField]
	private Button btn_Replace;

	[SerializeField]
	private Button btn_Revert;

	private bool m_IsInit;

	private Dictionary<MenPaiWorkType, MenPaiWorkerItem> m_SingleJobItemDict = new Dictionary<MenPaiWorkType, MenPaiWorkerItem>();

	[SerializeField]
	private Dictionary<MenPaiWorkType, List<MenPaiWorkerItem>> m_NormalJobItemDict = new Dictionary<MenPaiWorkType, List<MenPaiWorkerItem>>();

	private List<MenPaiWorkerItem> m_PoolList = new List<MenPaiWorkerItem>();

	private MenPaiWorkerItem m_SelectItem;

	private MenPaiView BaseView;

	private void Awake()
	{
		btn_Back.onClick.AddListener(ClosePanel);
		item_Pre.SetActivate(active: false);
		scroll.onValueChanged.AddListener(OnScrollValueChanged);
		btn_Replace.onClick.AddListener(OnButtonReplaceClick);
		btn_Revert.onClick.AddListener(OnButtonRevertClick);
	}

	public void OpenPanel()
	{
		MenPaiWarManager.WAR_TIME_SCALE = 0f;
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		rect_OptionBtn.SetActivate(active: false);
		InitItemDict();
		RefreshAllItem();
		MenPaiView.Instance.RebuildRectTransform(scroll.content);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
		MenPaiWarManager.WAR_TIME_SCALE = 1f;
	}

	private void OnScrollValueChanged(Vector2 pos)
	{
		if (!(m_SelectItem == null))
		{
			CancelItemSelect();
		}
	}

	private void OnButtonReplaceClick()
	{
		BaseView.SelectMenPaiWorker(m_SelectItem.NpcId);
	}

	private void OnButtonRevertClick()
	{
		BaseView.RevertWorker(m_SelectItem.NpcId);
		OnNpcRevertWork(m_SelectItem.type, m_SelectItem.NpcId);
		CancelItemSelect();
	}

	private void CancelItemSelect()
	{
		m_SelectItem?.ChangeSelectState(isSelect: false);
		m_SelectItem = null;
		rect_OptionBtn.SetActivate(active: false);
	}

	private void InitItemDict()
	{
		if (m_IsInit)
		{
			return;
		}
		m_SingleJobItemDict.Clear();
		m_NormalJobItemDict.Clear();
		MenPaiWorkerItem[] componentsInChildren = scroll.GetComponentsInChildren<MenPaiWorkerItem>();
		foreach (MenPaiWorkerItem menPaiWorkerItem in componentsInChildren)
		{
			menPaiWorkerItem.InitItem();
			if (menPaiWorkerItem.ItemType == MenPaiWorkType.掌门)
			{
				continue;
			}
			if (MenPaiEntity.IsSingleJob(menPaiWorkerItem.ItemType))
			{
				m_SingleJobItemDict.Add(menPaiWorkerItem.ItemType, menPaiWorkerItem);
				continue;
			}
			if (!m_NormalJobItemDict.ContainsKey(menPaiWorkerItem.ItemType))
			{
				m_NormalJobItemDict.Add(menPaiWorkerItem.ItemType, new List<MenPaiWorkerItem>());
			}
			m_NormalJobItemDict[menPaiWorkerItem.ItemType].Add(menPaiWorkerItem);
		}
		m_IsInit = true;
	}

	private void RefreshAllItem()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<MenPaiWorkType, MenPaiWorkerItem> item in m_SingleJobItemDict)
		{
			list = MenPaiView.MenPaiEntity.GetNpcListByWorkType(item.Key);
			if (list != null && list.Count > 0)
			{
				item.Value.RefreshItem(list[0]);
			}
			else
			{
				item.Value.RefreshItem(0L);
			}
		}
		foreach (MenPaiWorkType key in m_NormalJobItemDict.Keys)
		{
			RefreshNormalWorkList(key);
		}
	}

	public void OnSelectItemClick(MenPaiWorkerItem item)
	{
		m_SelectItem?.ChangeSelectState(isSelect: false);
		m_SelectItem = item;
		m_SelectItem.ChangeSelectState(isSelect: true);
		rect_OptionBtn.SetActivate(m_SelectItem.HasNpc);
		if (m_SelectItem.HasNpc)
		{
			SetOptionsPos();
		}
		else
		{
			OnButtonReplaceClick();
		}
	}

	private void SetOptionsPos()
	{
		Vector3 vector = AppGame.WorldToScreenPoint(m_SelectItem.IconPos);
		AppGame.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), vector, out var localPoint);
		rect_OptionBtn.anchoredPosition = new Vector2(localPoint.x + 140f, localPoint.y);
	}

	public void OnNpcJoinWork(long npcId)
	{
		MenPaiWorkType npcWorkType = MenPaiView.MenPaiEntity.GetNpcWorkType(npcId);
		if (npcWorkType == m_SelectItem.ItemType && (MenPaiEntity.IsSingleJob(npcWorkType) || npcId == m_SelectItem.NpcId))
		{
			return;
		}
		if (BaseView.CheckNpcJoinWork(npcId, m_SelectItem.ItemType))
		{
			if (m_SelectItem.HasNpc && !MenPaiEntity.IsSingleJob(npcWorkType))
			{
				MenPaiView.MenPaiEntity.AssignNpcJob(m_SelectItem.NpcId);
			}
			Dictionary<MenPaiWorkType, long> dictionary = new Dictionary<MenPaiWorkType, long>();
			if (npcWorkType != MenPaiWorkType.未分配)
			{
				dictionary[npcWorkType] = 0L;
			}
			dictionary[m_SelectItem.ItemType] = npcId;
			foreach (KeyValuePair<MenPaiWorkType, long> item in dictionary)
			{
				if (MenPaiEntity.IsSingleJob(item.Key))
				{
					m_SingleJobItemDict[item.Key].RefreshItem(item.Value);
				}
				else
				{
					RefreshNormalWorkList(item.Key);
				}
			}
		}
		CancelItemSelect();
		MenPaiView.Instance.RebuildRectTransform(scroll.content);
	}

	public void OnNpcRevertWork(MenPaiWorkType type, long npcId)
	{
		if (MenPaiEntity.IsSingleJob(type))
		{
			if (m_SelectItem.type == type)
			{
				m_SelectItem.RefreshItem(0L);
				rect_OptionBtn.SetActivate(active: false);
			}
			else
			{
				m_SingleJobItemDict[type].RefreshItem(0L);
			}
			return;
		}
		bool num = m_SelectItem.type == type;
		RefreshNormalWorkList(type);
		if (num)
		{
			foreach (MenPaiWorkerItem item in m_NormalJobItemDict[type])
			{
				if (!item.HasNpc || item.NpcId == npcId)
				{
					if (m_SelectItem == item && m_SelectItem.HasNpc)
					{
						SetOptionsPos();
					}
					else
					{
						rect_OptionBtn.SetActivate(active: false);
					}
					m_SelectItem = item;
					m_SelectItem.ChangeSelectState(isSelect: true);
					break;
				}
			}
		}
		MenPaiView.Instance.RebuildRectTransform(scroll.content);
	}

	private void RefreshNormalWorkList(MenPaiWorkType type)
	{
		List<long> npcListByWorkType = MenPaiView.MenPaiEntity.GetNpcListByWorkType(type);
		List<MenPaiWorkerItem> list = m_NormalJobItemDict[type];
		int i = 0;
		MenPaiWorkerItem menPaiWorkerItem = null;
		if (npcListByWorkType != null && npcListByWorkType.Count > 0)
		{
			for (; i < npcListByWorkType.Count; i++)
			{
				if (i < list.Count)
				{
					menPaiWorkerItem = list[i];
				}
				else
				{
					menPaiWorkerItem = OutPool(list[0].transform.parent, type);
					list.Add(menPaiWorkerItem);
				}
				menPaiWorkerItem.RefreshItem(npcListByWorkType[i], clearSelectState: true);
			}
			if (i == npcListByWorkType.Count)
			{
				menPaiWorkerItem = OutPool(list[0].transform.parent, type);
				list.Add(menPaiWorkerItem);
			}
		}
		menPaiWorkerItem = list[i];
		menPaiWorkerItem.RefreshItem(0L);
		for (int num = list.Count - 1; num > i; num--)
		{
			EnterPool(list[num]);
			list.RemoveAt(num);
		}
	}

	private void EnterPool(MenPaiWorkerItem item)
	{
		item.ResetItem();
		item.transform.SetParent(trans_Pool);
		item.SetActivate(active: false);
		m_PoolList.Add(item);
	}

	private MenPaiWorkerItem OutPool(Transform parentTrans, MenPaiWorkType type)
	{
		MenPaiWorkerItem menPaiWorkerItem = null;
		if (m_PoolList.Count > 0)
		{
			menPaiWorkerItem = m_PoolList[0];
			m_PoolList.RemoveAt(0);
		}
		else
		{
			menPaiWorkerItem = Object.Instantiate(item_Pre, trans_Pool);
		}
		menPaiWorkerItem.InitItem(type);
		menPaiWorkerItem.transform.SetParent(parentTrans);
		menPaiWorkerItem.SetActivate(active: true);
		return menPaiWorkerItem;
	}
}
