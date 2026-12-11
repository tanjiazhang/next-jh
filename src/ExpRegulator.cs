using System.Collections.Generic;
using UnityEngine;

public class ExpRegulator : MonoBehaviour
{
	public ExperienceMapNew m_View;

	public ExpTimeSlotUI timePrefab;

	public ExperienceElementSlotUI elePrefab;

	public Queue<ExpTimeSlotUI> timeQue = new Queue<ExpTimeSlotUI>();

	public Queue<ExperienceElementSlotUI> eleQue = new Queue<ExperienceElementSlotUI>();

	public Transform tf_removeItemRoot;

	public Transform tf_removeNodeRoot;

	public ExpTimeSlotUI TimeDequeue()
	{
		if (tf_removeNodeRoot.childCount > 0)
		{
			ExpTimeSlotUI component = tf_removeNodeRoot.GetChild(0).GetComponent<ExpTimeSlotUI>();
			component.gameObject.SetActive(value: true);
			return component;
		}
		return Object.Instantiate(timePrefab, base.transform);
	}

	public void TimeEnqueue(ExpTimeSlotUI timeUI)
	{
		if (!(timeUI == null))
		{
			timeQue.Enqueue(timeUI);
			timeUI.gameObject.SetActive(value: false);
		}
	}

	public bool IsInitializedCurrentDayNode(int day)
	{
		return false;
	}

	public void ClearTimeQue()
	{
		foreach (ExpTimeSlotUI item in timeQue)
		{
			Object.Destroy(item);
		}
		timeQue.Clear();
	}

	public void SetTimeUI(ExpTimeSlotUI tempSlot, Vector3 position, ExperienceElementData data)
	{
		tempSlot.gameObject.SetActive(value: true);
		tempSlot.transform.position = position;
		tempSlot.Data = data;
	}

	public ExperienceElementSlotUI EleDequeue()
	{
		if (tf_removeItemRoot.childCount > 0)
		{
			ExperienceElementSlotUI component = tf_removeItemRoot.GetChild(0).GetComponent<ExperienceElementSlotUI>();
			component.gameObject.SetActive(value: true);
			component.transform.SetParent(m_View.tempTimeUI.m_root);
			return component;
		}
		return Object.Instantiate(elePrefab, m_View.tempTimeUI.m_root);
	}

	public void EleEnqueue(ExperienceElementSlotUI eleUI)
	{
		if (!(eleUI == null))
		{
			eleQue.Enqueue(eleUI);
			eleUI.gameObject.SetActive(value: false);
		}
	}

	public void SetEleUI(ExperienceElementSlotUI eleUI, ExperienceElementData data, Vector3 position)
	{
		eleUI.gameObject.SetActive(value: true);
		eleUI.transform.position = position;
		eleUI.Data = data;
	}

	public void AllEnqueue()
	{
		ExpTimeSlotUI[] componentsInChildren = GetComponentsInChildren<ExpTimeSlotUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			TimeEnqueue(componentsInChildren[i]);
		}
		ExperienceElementSlotUI[] componentsInChildren2 = GetComponentsInChildren<ExperienceElementSlotUI>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			EleEnqueue(componentsInChildren2[j]);
		}
	}

	public void ResetWidth()
	{
		float num = 0f;
		ExpTimeSlotUI[] componentsInChildren = GetComponentsInChildren<ExpTimeSlotUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.activeSelf)
			{
				num += componentsInChildren[i].GetComponent<RectTransform>().rect.width;
			}
		}
		ExperienceElementSlotUI[] componentsInChildren2 = GetComponentsInChildren<ExperienceElementSlotUI>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			if (componentsInChildren2[j].gameObject.activeSelf)
			{
				num += componentsInChildren2[j].GetComponent<RectTransform>().rect.width;
			}
		}
		GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
	}

	public void ClearEleQue()
	{
		foreach (ExperienceElementSlotUI item in eleQue)
		{
			Object.Destroy(item);
		}
		eleQue.Clear();
	}

	public void ClearAll()
	{
		ClearTimeQue();
		ClearEleQue();
	}
}
