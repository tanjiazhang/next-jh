using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class QianXingUI : SingletonMonoBehaviour<QianXingUI>
{
	[SerializeField]
	private RectTransform rect_Arrow;

	private RectTransform m_RectTrans;

	private List<RectTransform> m_ArrowList = new List<RectTransform>();

	private Dictionary<long, RectTransform> m_ArrowDict = new Dictionary<long, RectTransform>();

	private PlayerController m_PlayerCon => PlayerController.Instance;

	protected override void Awake()
	{
		base.Awake();
		m_ArrowList.Add(rect_Arrow);
		rect_Arrow.SetActivate(active: false);
		m_RectTrans = GetComponent<RectTransform>();
	}

	public void Clear()
	{
		m_ArrowDict.Clear();
		foreach (RectTransform arrow in m_ArrowList)
		{
			ResetFilter(arrow);
		}
	}

	public void ShowUI()
	{
		base.gameObject.SetActive(value: true);
		RefreshContainer();
	}

	private void UpdateRect(RectTransform rect, NpcController npcCon)
	{
		RectTransform component = rect.parent.GetComponent<RectTransform>();
		Vector3 vector = npcCon.Position - m_PlayerCon.Position;
		vector.y = 0f;
		Vector3 forward = Camera.main.transform.forward;
		forward.y = 0f;
		float num = Vector3.Angle(forward, vector);
		num = ((Vector3.Cross(forward, vector).y > 0f) ? (0f - num) : num);
		component.localEulerAngles = new Vector3(0f, 0f, num);
		Vector3 vector2 = Camera.main.WorldToScreenPoint(npcCon.Position);
		if (vector2.z < 0f)
		{
			vector2 = Camera.main.WorldToScreenPoint(m_PlayerCon.Position + vector.normalized * 1.5f);
		}
		if (vector2.magnitude > (float)Screen.width)
		{
			vector2 = vector2.normalized * Screen.width;
		}
		AppGame.ScreenPointToLocalPointInRectangle(m_RectTrans, vector2, out var localPoint);
		component.anchoredPosition = localPoint;
		Tools.SetUIInScreenEllipse(component, (float)Screen.width * 0.8f, (float)Screen.height * 0.8f, justCheck: false);
		rect.sizeDelta = new Vector2(m_ArrowList[0].rect.width * npcCon.AlertValue, rect.rect.height);
	}

	private void ResetFilter(RectTransform rectTrans)
	{
		rectTrans.sizeDelta = new Vector2(0f, rectTrans.rect.height);
		rectTrans.parent.SetActivate(active: false);
	}

	private RectTransform GetArrow()
	{
		foreach (RectTransform arrow in m_ArrowList)
		{
			if (!arrow.gameObject.activeSelf)
			{
				return arrow;
			}
		}
		RectTransform rectTransform = Object.Instantiate(rect_Arrow, base.transform);
		m_ArrowList.Add(rectTransform);
		rectTransform.SetActivate(active: false);
		return rectTransform;
	}

	public void RefreshContainer(bool isInit = false)
	{
		List<long> list = new List<long>();
		NpcController npcController = null;
		foreach (KeyValuePair<long, RectTransform> item in m_ArrowDict)
		{
			npcController = WorldManager.Instance.GetNpc(item.Key);
			if (npcController == null || npcController.IsDead() || npcController.AlertValue == 0f)
			{
				ResetFilter(item.Value);
				list.Add(item.Key);
			}
			else if (isInit)
			{
				UpdateRect(item.Value, npcController);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (long item2 in list)
		{
			m_ArrowDict.Remove(item2);
		}
	}

	public void UpdateUI(long id)
	{
		if (!m_ArrowDict.TryGetValue(id, out var value))
		{
			value = GetArrow().Find("Mask").GetComponent<RectTransform>();
			value.parent.SetActivate(active: true);
			m_ArrowDict[id] = value;
		}
		NpcController npc = WorldManager.Instance.GetNpc(id);
		if (npc == null || npc.IsDead())
		{
			ResetFilter(value);
			m_ArrowDict.Remove(id);
		}
		else
		{
			UpdateRect(value, npc);
		}
	}

	public void RemoveUI(long id)
	{
		if (m_ArrowDict.TryGetValue(id, out var value))
		{
			ResetFilter(value);
			m_ArrowDict.Remove(id);
		}
	}

	public void CloseUI()
	{
		base.gameObject.SetActive(value: false);
	}
}
