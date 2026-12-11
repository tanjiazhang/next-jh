using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UILayOut : MonoBehaviour
{
	public enum layoutdir
	{
		h,
		w,
		both
	}

	public layoutdir mylayoutdir;

	public Vector2 ExtraSpace = Vector2.zero;

	public List<GameObject> UIs = new List<GameObject>();

	public bool autorefresh = true;

	public int autorefreshrate = 1;

	public bool useSelectChild;

	public bool istween;

	public float tweentime = 1f;

	private UIItemDataByShan MyUIData;

	private void Start()
	{
		RefreshForFrame();
	}

	private IEnumerator LateUpdateRefresh()
	{
		yield return new WaitForEndOfFrame();
		SetUIs();
	}

	public void RefreshForFrame()
	{
		StartCoroutine(LateUpdateRefresh());
	}

	private void Update()
	{
		if (autorefresh)
		{
			if (autorefreshrate == 0)
			{
				SetUIs();
			}
			else if (Time.time % (float)autorefreshrate < 0.02f)
			{
				SetUIs();
			}
		}
	}

	public void SetUIs()
	{
		if (!useSelectChild)
		{
			UIs = new List<GameObject>();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				if (base.transform.GetChild(i).gameObject.activeSelf)
				{
					UIs.Add(base.transform.GetChild(i).gameObject);
				}
			}
		}
		if (!istween)
		{
			ResetPix();
		}
		else
		{
			ResetPixWithTween(tweentime);
		}
	}

	private void ResetPix()
	{
		if (UIs.Count >= 1)
		{
			float y = GetComponent<RectTransform>().rect.height + ExtraSpace.y;
			float x = GetComponent<RectTransform>().rect.width + ExtraSpace.x;
			if (mylayoutdir == layoutdir.both || mylayoutdir == layoutdir.h)
			{
				y = 0f - UIs[UIs.Count - 1].GetComponent<RectTransform>().anchoredPosition.y + UIs[UIs.Count - 1].GetComponent<RectTransform>().rect.height / 2f;
			}
			if (mylayoutdir == layoutdir.both || mylayoutdir == layoutdir.w)
			{
				x = UIs[UIs.Count - 1].GetComponent<RectTransform>().anchoredPosition.x + UIs[UIs.Count - 1].GetComponent<RectTransform>().rect.width / 2f;
			}
			GetComponent<RectTransform>().sizeDelta = new Vector2(x, y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}
	}

	private void ResetPixWithTween(float time)
	{
		if (UIs.Count >= 1)
		{
			float y = GetComponent<RectTransform>().rect.height + ExtraSpace.y;
			float x = GetComponent<RectTransform>().rect.width + ExtraSpace.x;
			if (mylayoutdir == layoutdir.both || mylayoutdir == layoutdir.h)
			{
				y = 0f - UIs[UIs.Count - 1].GetComponent<RectTransform>().anchoredPosition.y + UIs[UIs.Count - 1].GetComponent<RectTransform>().rect.height / 2f;
			}
			if (mylayoutdir == layoutdir.both || mylayoutdir == layoutdir.w)
			{
				x = UIs[UIs.Count - 1].GetComponent<RectTransform>().anchoredPosition.x + UIs[UIs.Count - 1].GetComponent<RectTransform>().rect.width / 2f;
			}
			GetComponent<RectTransform>().DOSizeDelta(new Vector2(x, y), time);
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}
	}

	private void OnSelect()
	{
	}

	private void GetMyItemUI()
	{
	}

	public void SetUIData(UIItemDataByShan data)
	{
		MyUIData = data;
	}

	public UIItemDataByShan GetUIData()
	{
		return MyUIData;
	}
}
