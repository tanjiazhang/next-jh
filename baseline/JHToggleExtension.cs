using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JHToggleExtension : MonoBehaviour
{
	public RectTransform defaultUI;

	public RectTransform selectedUI;

	public Image checkMark;

	public RectTransform unhoverUI;

	public RectTransform hoverUI;

	public RectTransform switchedUI;

	private void Awake()
	{
		Toggle component = GetComponent<Toggle>();
		if (component != null)
		{
			component.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnValueChanged(isOn);
			});
			OnValueChanged(component.isOn);
		}
		PointerInOutComponnet component2 = GetComponent<PointerInOutComponnet>();
		if (!(component2 != null))
		{
			return;
		}
		component2.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(component2.On_MouseIn, (Action<PointerEventData>)delegate
		{
			if (unhoverUI != null)
			{
				unhoverUI.gameObject.SetActive(value: false);
			}
			if (hoverUI != null)
			{
				hoverUI.gameObject.SetActive(value: true);
			}
		});
		component2.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(component2.On_MouseOut, (Action<PointerEventData>)delegate
		{
			if (unhoverUI != null)
			{
				unhoverUI.gameObject.SetActive(value: true);
			}
			if (hoverUI != null)
			{
				hoverUI.gameObject.SetActive(value: false);
			}
		});
	}

	private void OnValueChanged(bool isOn)
	{
		if (defaultUI != null)
		{
			defaultUI.gameObject.SetActive(!isOn);
		}
		if (selectedUI != null)
		{
			selectedUI.gameObject.SetActive(isOn);
		}
		if (checkMark != null)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				checkMark.material = checkMark.defaultMaterial;
				checkMark.color = Color.white;
			}
			checkMark.gameObject.SetActive(isOn);
			if (isOn && !AppGame.Instance.m_MobileTest)
			{
				if (checkMark.material != null && checkMark.material.HasFloat("_StartTime"))
				{
					checkMark.material.SetFloat("_StartTime", Time.timeSinceLevelLoad);
				}
				else
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("没有材质!");
					}
					checkMark.color = Color.white;
				}
			}
		}
		if (switchedUI != null)
		{
			switchedUI.gameObject.SetActive(isOn);
		}
	}
}
