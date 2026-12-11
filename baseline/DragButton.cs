using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragButton : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
	private Vector3 initpos;

	private long m_effectHandle = -1L;

	private Vector3 centerPos;

	public static List<long> m_PopList = new List<long>();

	public static DragButton Instance = null;

	public GameObject m_SearchButton;

	public Vector3 dir = Vector3.zero;

	private void Awake()
	{
		Instance = this;
		initpos = base.gameObject.transform.localPosition;
	}

	void IDragHandler.OnDrag(PointerEventData eventData)
	{
		Vector3 serachButtonPos = GetSerachButtonPos(eventData);
		m_SearchButton.transform.localPosition = serachButtonPos;
		Vector3 vector = serachButtonPos;
		DebugManager.ExDebugLog("dragPos" + vector.ToString());
	}

	private Vector3 GetSerachButtonPos(PointerEventData eventData)
	{
		Vector3 vector = new Vector3(eventData.delta.x, eventData.delta.y, 0f);
		Vector3 vector2 = base.gameObject.transform.localPosition + vector;
		Vector3 vector3 = vector2 - initpos;
		vector3.x = Mathf.Clamp(vector3.x, -120f, 120f);
		vector3.y = Mathf.Clamp(vector3.y, -120f, 120f);
		vector2 = initpos + vector3;
		base.gameObject.transform.localPosition = vector2;
		Vector3 vector4 = base.gameObject.transform.localPosition - initpos;
		Vector3 result = new Vector3(-Screen.width / 2, Screen.height / 2);
		result.x += vector4.x / 120f * (float)Screen.width / 2f;
		result.y += vector4.y / 120f * (float)Screen.height / 2f;
		return result;
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
	{
		m_SearchButton.SetActive(value: true);
		m_SearchButton.transform.localPosition = new Vector3(-Screen.width / 2, Screen.height / 2);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
	{
		m_SearchButton.SetActive(value: false);
		m_SearchButton.transform.localPosition = new Vector3(-Screen.width / 2, Screen.height / 2);
	}

	void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
	{
		m_PopList.Clear();
	}

	void IEndDragHandler.OnEndDrag(PointerEventData eventData)
	{
		Vector3 serachButtonPos = GetSerachButtonPos(eventData);
		Vector3 vector = serachButtonPos;
		DebugManager.ExDebugLog("m_SearchButton.transform.localPosition " + vector.ToString());
		Vector3 vector2 = serachButtonPos + new Vector3(Screen.width, 0f);
		vector = vector2;
		DebugManager.ExDebugLog("clickPos" + vector.ToString());
		base.gameObject.transform.localPosition = initpos;
		PopClickList(vector2);
		m_SearchButton.SetActive(value: false);
		m_SearchButton.transform.localPosition = new Vector3(-Screen.width / 2, Screen.height / 2);
	}

	public void Reset()
	{
		if (m_effectHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_effectHandle);
			m_effectHandle = -1L;
		}
		base.gameObject.transform.localPosition = initpos;
	}

	private void PopClickList(Vector3 clickPos)
	{
		Ray ray = Camera.main.ScreenPointToRay(clickPos);
		Vector3 linePoint = ray.origin - ray.direction * 10000f;
		Vector3 linePoint2 = ray.origin + ray.direction * 10000f;
		float num = 25f;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			Vector3 vector = item.Value.transform.position - PlayerController.Instance.gameObject.transform.position;
			vector.y = 0f;
			if (vector.magnitude >= num)
			{
				continue;
			}
			NpcController npcController = item.Value as NpcController;
			if (npcController == null || item.Value == PlayerController.Instance || npcController.m_NpcEntity.m_NpcPrototype.nameId == 0L || WorldManager.Instance.m_PlayerEntity.m_Team.GetAllRelativeGuid().Contains(npcController.m_Entity.guid))
			{
				continue;
			}
			Vector3 vector2 = Camera.main.WorldToViewportPoint(item.Value.transform.position);
			if (!(vector2.x < 0f) && !(vector2.y < 0f) && !(vector2.x > 1f) && !(vector2.y > 1f))
			{
				item.Value.gameObject.GetComponentInChildren<MeshRenderer>();
				float num2 = DisPoint2Line(item.Value.transform.position, linePoint, linePoint2);
				if (num2 < 3f && !m_PopList.Contains(item.Key))
				{
					DebugManager.ExDebugLog("ss" + item.Key + ":" + num2);
					m_PopList.Add(item.Key);
				}
			}
		}
		if (m_PopList.Count > 0)
		{
			MainUILayer.Instance.PushForm("PopClickView");
		}
	}

	public static float DisPoint2Line(Vector3 point, Vector3 linePoint1, Vector3 linePoint2)
	{
		Vector3 vector = point - linePoint1;
		Vector3 onNormal = linePoint2 - linePoint1;
		Vector3 vector2 = Vector3.Project(vector, onNormal);
		return Mathf.Sqrt(Mathf.Pow(Vector3.Magnitude(vector), 2f) - Mathf.Pow(Vector3.Magnitude(vector2), 2f));
	}

	public static float distancePoint2Line(Vector3 point, Vector3 linePoint1, Vector3 linePoint2)
	{
		float num = Vector3.Dot(point - linePoint1, (linePoint1 - linePoint2).normalized);
		return Mathf.Sqrt((point - linePoint1).sqrMagnitude - num * num);
	}
}
