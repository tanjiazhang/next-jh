using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ModSpace;

public class MultiSelectTMPDropdown : TMP_Dropdown
{
	private List<int> selectedIndices = new List<int>();

	public List<int> SelectedIndices => selectedIndices;

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (IsActive() && IsInteractable())
		{
			Show();
		}
	}

	protected override void DestroyDropdownList(GameObject dropdownList)
	{
		if (dropdownList != null)
		{
			for (int i = 0; i < m_Items.Count; i++)
			{
				DropdownItem dropdownItem = m_Items[i];
				if (dropdownItem != null && dropdownItem.toggle != null)
				{
					dropdownItem.toggle.onValueChanged.RemoveAllListeners();
				}
			}
		}
		base.DestroyDropdownList(dropdownList);
	}

	public override void RefreshShownValue()
	{
		if (m_CaptionText != null)
		{
			m_CaptionText.text = string.Join(", ", selectedIndices.ConvertAll((int index) => base.options[index].text));
		}
	}

	public void SetSelectedIndices(List<int> indices)
	{
		selectedIndices = indices;
		RefreshShownValue();
	}

	public override void Show()
	{
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
			ImmediateDestroyDropdownList();
		}
		if (!IsActive() || !IsInteractable() || m_Dropdown != null)
		{
			return;
		}
		List<Canvas> list = TMP_ListPool<Canvas>.Get();
		base.gameObject.GetComponentsInParent(includeInactive: false, list);
		if (list.Count == 0)
		{
			return;
		}
		Canvas canvas = list[list.Count - 1];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].isRootCanvas)
			{
				canvas = list[i];
				break;
			}
		}
		TMP_ListPool<Canvas>.Release(list);
		if (!validTemplate)
		{
			SetupTemplate();
			if (!validTemplate)
			{
				return;
			}
		}
		m_Template.gameObject.SetActive(value: true);
		m_Template.GetComponent<Canvas>().sortingLayerID = canvas.sortingLayerID;
		m_Dropdown = CreateDropdownList(m_Template.gameObject);
		m_Dropdown.name = "Dropdown List";
		m_Dropdown.SetActive(value: true);
		RectTransform rectTransform = m_Dropdown.transform as RectTransform;
		rectTransform.SetParent(m_Template.transform.parent, worldPositionStays: false);
		DropdownItem componentInChildren = m_Dropdown.GetComponentInChildren<DropdownItem>();
		RectTransform rectTransform2 = componentInChildren.rectTransform.parent.gameObject.transform as RectTransform;
		componentInChildren.rectTransform.gameObject.SetActive(value: true);
		Rect rect = rectTransform2.rect;
		Rect rect2 = componentInChildren.rectTransform.rect;
		Vector2 vector = rect2.min - rect.min + (Vector2)componentInChildren.rectTransform.localPosition;
		Vector2 vector2 = rect2.max - rect.max + (Vector2)componentInChildren.rectTransform.localPosition;
		Vector2 size = rect2.size;
		m_Items.Clear();
		Toggle toggle = null;
		for (int j = 0; j < base.options.Count; j++)
		{
			OptionData data = base.options[j];
			DropdownItem item = AddItem(data, base.value == j, componentInChildren, m_Items);
			if (!(item == null))
			{
				item.toggle.isOn = selectedIndices.Contains(j);
				item.toggle.onValueChanged.AddListener(delegate
				{
					OnMultiSelectItem(item.toggle);
				});
				if (item.toggle.isOn)
				{
					item.toggle.Select();
				}
				if (toggle != null)
				{
					Navigation navigation = toggle.navigation;
					Navigation navigation2 = item.toggle.navigation;
					navigation.mode = Navigation.Mode.Explicit;
					navigation2.mode = Navigation.Mode.Explicit;
					navigation.selectOnDown = item.toggle;
					navigation.selectOnRight = item.toggle;
					navigation2.selectOnLeft = toggle;
					navigation2.selectOnUp = toggle;
					toggle.navigation = navigation;
					item.toggle.navigation = navigation2;
				}
				toggle = item.toggle;
			}
		}
		Vector2 sizeDelta = rectTransform2.sizeDelta;
		sizeDelta.y = size.y * (float)m_Items.Count + vector.y - vector2.y;
		rectTransform2.sizeDelta = sizeDelta;
		float num = rectTransform.rect.height - rectTransform2.rect.height;
		if (num > 0f)
		{
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y - num);
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		RectTransform rectTransform3 = canvas.transform as RectTransform;
		Rect rect3 = rectTransform3.rect;
		for (int num2 = 0; num2 < 2; num2++)
		{
			bool flag = false;
			for (int num3 = 0; num3 < 4; num3++)
			{
				Vector3 vector3 = rectTransform3.InverseTransformPoint(array[num3]);
				if ((vector3[num2] < rect3.min[num2] && !Mathf.Approximately(vector3[num2], rect3.min[num2])) || (vector3[num2] > rect3.max[num2] && !Mathf.Approximately(vector3[num2], rect3.max[num2])))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				RectTransformUtility.FlipLayoutOnAxis(rectTransform, num2, keepPositioning: false, recursive: false);
			}
		}
		for (int num4 = 0; num4 < m_Items.Count; num4++)
		{
			RectTransform rectTransform4 = m_Items[num4].rectTransform;
			rectTransform4.anchorMin = new Vector2(rectTransform4.anchorMin.x, 0f);
			rectTransform4.anchorMax = new Vector2(rectTransform4.anchorMax.x, 0f);
			rectTransform4.anchoredPosition = new Vector2(rectTransform4.anchoredPosition.x, vector.y + size.y * (float)(m_Items.Count - 1 - num4) + size.y * rectTransform4.pivot.y);
			rectTransform4.sizeDelta = new Vector2(rectTransform4.sizeDelta.x, size.y);
		}
		AlphaFadeList(m_AlphaFadeSpeed, 0f, 1f);
		m_Template.gameObject.SetActive(value: false);
		componentInChildren.gameObject.SetActive(value: false);
		m_Blocker = CreateBlocker(canvas);
	}

	protected void OnMultiSelectItem(Toggle toggle)
	{
		int num = -1;
		Transform transform = toggle.transform;
		Transform parent = transform.parent;
		for (int i = 0; i < parent.childCount; i++)
		{
			if (parent.GetChild(i) == transform)
			{
				num = i - 1;
				break;
			}
		}
		if (num >= 0)
		{
			if (!toggle.isOn)
			{
				selectedIndices.Remove(num);
			}
			else
			{
				selectedIndices.Add(num);
			}
			RefreshShownValue();
			UISystemProfilerApi.AddMarker("Dropdown.value", this);
			m_OnValueChanged.Invoke(m_Value);
		}
	}
}
