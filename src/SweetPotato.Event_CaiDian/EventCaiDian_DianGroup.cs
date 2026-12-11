using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato.Event_CaiDian;

public class EventCaiDian_DianGroup : MonoBehaviour
{
	public MapAreaEvent m_MapAreaEvent;

	private int totalDianCount;

	private List<EventCaiDian_Dian> _eventCaiDianDians = new List<EventCaiDian_Dian>();

	private bool awaked;

	private List<string> m_NeedHideDianPosStr = new List<string>();

	public void Awake()
	{
		if (awaked)
		{
			return;
		}
		awaked = true;
		_eventCaiDianDians.AddRange(GetComponentsInChildren<EventCaiDian_Dian>());
		totalDianCount = _eventCaiDianDians.Count;
		List<EventCaiDian_Dian> list = new List<EventCaiDian_Dian>();
		foreach (EventCaiDian_Dian item in _eventCaiDianDians)
		{
			Vector3 pos = item.transform.position;
			string item2 = $"{pos.x:F2},{pos.y:F2},{pos.z:F2}";
			if (m_NeedHideDianPosStr.Contains(item2))
			{
				Object.Destroy(item.gameObject);
				continue;
			}
			item.m_OnDianEnter = delegate
			{
				m_MapAreaEvent?.OnCaiDianCaiLe($"{pos.x:F2},{pos.y:F2},{pos.z:F2}");
				Object.Destroy(item.gameObject);
				_eventCaiDianDians.Remove(item);
			};
		}
		foreach (EventCaiDian_Dian item3 in list)
		{
			_eventCaiDianDians.Remove(item3);
		}
	}

	public void Init(List<string> needHideDianPosStr)
	{
		m_NeedHideDianPosStr = needHideDianPosStr;
	}

	public void SetTarget(Transform target)
	{
		foreach (EventCaiDian_Dian eventCaiDianDian in _eventCaiDianDians)
		{
			eventCaiDianDian.SetTarget(target);
		}
	}

	public bool IsCaiLeAll()
	{
		return _eventCaiDianDians.Count == 0;
	}

	public int GetTotalCount()
	{
		return totalDianCount;
	}

	public int GetFinishedCount()
	{
		return totalDianCount - _eventCaiDianDians.Count;
	}

	public Vector3 GetFirstDianPos()
	{
		EventCaiDian_Dian eventCaiDian_Dian = _eventCaiDianDians.FirstOrDefault();
		if (eventCaiDian_Dian != null)
		{
			return eventCaiDian_Dian.transform.position;
		}
		return Vector3.zero;
	}

	public List<EventCaiDian_Dian> GetAllMeiCaiDian()
	{
		return _eventCaiDianDians;
	}
}
