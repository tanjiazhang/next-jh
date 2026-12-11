using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class HeadBuffDetailView : MonoBehaviour
{
	private bool mbOpen;

	public ScrollRect scrollView;

	public UIItemGrid cur_gridEffect;

	private float origContentHeight;

	public void OnOpen(List<UIItemData> itemDataList)
	{
		scrollView.gameObject.SetActive(value: true);
		base.gameObject.SetActive(value: true);
		origContentHeight = scrollView.content.GetComponent<RectTransform>().sizeDelta.y;
		mbOpen = true;
		ShowAllBuffDetails(itemDataList);
	}

	public void OnClose()
	{
		Vector2 sizeDelta = scrollView.content.GetComponent<RectTransform>().sizeDelta;
		scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, origContentHeight);
		base.gameObject.SetActive(value: false);
		scrollView.gameObject.SetActive(value: false);
	}

	private void ShowAllBuffDetails(List<UIItemData> itemDataList)
	{
		if (itemDataList.Count != 0)
		{
			cur_gridEffect.DataProvider = itemDataList;
			StartCoroutine(OnShowBuffDetailRoutine(itemDataList));
		}
	}

	private IEnumerator OnShowBuffDetailRoutine(List<UIItemData> itemDataList)
	{
		if (itemDataList.Count == 0)
		{
			yield break;
		}
		UIItemGrid gridEffect = cur_gridEffect;
		yield return null;
		float num = 0f;
		float num2 = 0f;
		if (itemDataList.Count > 0)
		{
			BuffDetailSlot[] componentsInChildren = gridEffect.transform.GetComponentsInChildren<BuffDetailSlot>(includeInactive: false);
			for (int i = 0; i < itemDataList.Count; i++)
			{
				num += componentsInChildren[i].GetComponent<RectTransform>().sizeDelta.y;
			}
			gridEffect.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect.GetComponent<RectTransform>().sizeDelta.x, num);
			num2 = gridEffect.GetComponent<RectTransform>().anchoredPosition.y;
		}
		Vector2 sizeDelta = scrollView.content.GetComponent<RectTransform>().sizeDelta;
		float b = origContentHeight + num - num2;
		b = Mathf.Max(sizeDelta.y, b) + 50f;
		scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, b);
	}
}
