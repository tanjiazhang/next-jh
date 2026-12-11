using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EnhanceScrollView : MonoBehaviour
{
	public enum ShowXType
	{
		ST_CENTER,
		ST_LEFT,
		ST_RIGHT
	}

	public enum ShowYType
	{
		ST_FIXED,
		ST_CURVE
	}

	public AnimationCurve scaleCurve;

	public AnimationCurve positionCurve;

	public AnimationCurve positionYCurve;

	public AnimationCurve depthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[Tooltip("The Start center index")]
	public int startCenterIndex;

	private bool mbFixCellWidth = true;

	public float cellWidth = 10f;

	private float curCellWidth = 10f;

	public float totalHorizontalWidth = 500f;

	public float totalVerticalWidth = 300f;

	public float yFixedPositionValue = 46f;

	public float lerpDuration = 0.2f;

	private float mCurrentDuration;

	private int mCenterIndex;

	public bool enableLerpTween = true;

	private EnhanceItemSlot curCenterItem;

	private EnhanceItemSlot preCenterItem;

	private bool canChangeItem = true;

	private float dFactor = 0.2f;

	private float originHorizontalValue = 0.1f;

	public float curHorizontalValue = 0.5f;

	private int depthFactor = 5;

	public float scaleFactor = 0.25f;

	private List<EnhanceItemSlot> listEnhanceItems = new List<EnhanceItemSlot>();

	private List<EnhanceItemSlot> listSortedItems = new List<EnhanceItemSlot>();

	public UIItemGrid itemGrid;

	public Mask mask;

	private Vector2 itemParentOffset;

	[HideInInspector]
	public ShowXType curShowXType;

	[HideInInspector]
	public ShowYType curShowYType;

	public float factor = 0.001f;

	private void Awake()
	{
		curCellWidth = cellWidth;
	}

	public IEnumerator Init(EnhanceItemSlot[] itemSlotList, ShowXType showXType = ShowXType.ST_CENTER, ShowYType showYType = ShowYType.ST_FIXED)
	{
		curShowXType = showXType;
		curShowYType = showYType;
		curCellWidth = 0f;
		listEnhanceItems.Clear();
		listSortedItems.Clear();
		for (int i = 0; i < itemSlotList.Length; i++)
		{
			listEnhanceItems.Add(itemSlotList[i]);
		}
		yield return null;
		for (int j = 0; j < itemSlotList.Length; j++)
		{
			listEnhanceItems[j].gameObject.SetActive(value: false);
		}
		canChangeItem = true;
		int count = listEnhanceItems.Count;
		dFactor = (float)Mathf.RoundToInt(1f / (float)count * 10000f) * 0.0001f;
		switch (curShowXType)
		{
		case ShowXType.ST_CENTER:
			mCenterIndex = ((count % 2 == 0) ? (count / 2 - 1) : (count / 2));
			break;
		case ShowXType.ST_RIGHT:
			mCenterIndex = count;
			break;
		}
		int num = 0;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			listEnhanceItems[num2].CurveOffSetIndex = num2;
			listEnhanceItems[num2].CenterOffSet = dFactor * (float)(mCenterIndex - num);
			listEnhanceItems[num2].SetSelectState(isCenter: false);
			num++;
		}
		UDragEnhanceView component = GetComponent<UDragEnhanceView>();
		if (component != null)
		{
			component.SetScrollView(this);
		}
		if (startCenterIndex < 0 || startCenterIndex >= count)
		{
			DebugManager.ExDebugLogError("## startCenterIndex < 0 || startCenterIndex >= listEnhanceItems.Count  out of index ##");
			startCenterIndex = mCenterIndex;
		}
		listSortedItems = new List<EnhanceItemSlot>(listEnhanceItems.ToArray());
		if (mbFixCellWidth)
		{
			curCellWidth = ((count > 4) ? cellWidth : (cellWidth + 35f));
			totalHorizontalWidth = curCellWidth * (float)count;
			switch (curShowXType)
			{
			case ShowXType.ST_CENTER:
			{
				float num3 = (float)listEnhanceItems.Count * curCellWidth * 0.5f;
				float x = mask.GetComponent<RectTransform>().sizeDelta.x;
				itemParentOffset = -new Vector2(num3 - x / 2f, 0f);
				break;
			}
			case ShowXType.ST_RIGHT:
				itemParentOffset = -new Vector2(curCellWidth, 0f);
				break;
			}
		}
		else
		{
			curCellWidth = totalHorizontalWidth / (float)count;
			itemParentOffset = Vector2.zero;
		}
		itemGrid.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		itemGrid.GetComponent<RectTransform>().anchoredPosition += itemParentOffset;
		curCenterItem = listEnhanceItems[startCenterIndex];
		switch (curShowXType)
		{
		case ShowXType.ST_CENTER:
			curHorizontalValue = 0.5f - curCenterItem.CenterOffSet;
			break;
		case ShowXType.ST_RIGHT:
			curHorizontalValue = 1f - curCenterItem.CenterOffSet;
			break;
		}
		LerpTweenToTarget(0f, curHorizontalValue);
	}

	private void LerpTweenToTarget(float originValue, float targetValue, bool needTween = false)
	{
		if (!needTween)
		{
			SortEnhanceItem();
			originHorizontalValue = targetValue;
			UpdateEnhanceScrollView(targetValue);
			OnTweenOver();
		}
		else
		{
			originHorizontalValue = originValue;
			curHorizontalValue = targetValue;
			mCurrentDuration = 0f;
		}
		enableLerpTween = needTween;
	}

	public void DisableLerpTween()
	{
		enableLerpTween = false;
	}

	public void UpdateEnhanceScrollView(float fValue)
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			EnhanceItemSlot enhanceItemSlot = listEnhanceItems[i];
			float xPosValue = GetXPosValue(fValue, enhanceItemSlot.CenterOffSet);
			float scaleValue = GetScaleValue(fValue, enhanceItemSlot.CenterOffSet);
			float depthValue = GetDepthValue(fValue, enhanceItemSlot.CenterOffSet);
			switch (curShowYType)
			{
			case ShowYType.ST_FIXED:
				enhanceItemSlot.UpdateScrollViewItems(xPosValue, depthValue, depthFactor, listEnhanceItems.Count, yFixedPositionValue, scaleValue, scaleFactor);
				break;
			case ShowYType.ST_CURVE:
			{
				float yPosValue = GetYPosValue(fValue, enhanceItemSlot.CenterOffSet);
				enhanceItemSlot.UpdateScrollViewItems(xPosValue, depthValue, depthFactor, listEnhanceItems.Count, yPosValue, scaleValue, scaleFactor);
				break;
			}
			}
		}
	}

	private void Update()
	{
		if (enableLerpTween)
		{
			TweenViewToTarget();
		}
	}

	private void TweenViewToTarget()
	{
		mCurrentDuration += Time.deltaTime;
		if (mCurrentDuration > lerpDuration)
		{
			mCurrentDuration = lerpDuration;
		}
		float t = mCurrentDuration / lerpDuration;
		float fValue = Mathf.Lerp(originHorizontalValue, curHorizontalValue, t);
		UpdateEnhanceScrollView(fValue);
		if (mCurrentDuration >= lerpDuration)
		{
			canChangeItem = true;
			enableLerpTween = false;
			OnTweenOver();
		}
	}

	private void OnTweenOver()
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			listEnhanceItems[i].gameObject.SetActive(value: true);
		}
		if (preCenterItem != null)
		{
			preCenterItem.SetSelectState(isCenter: false);
		}
		if (curCenterItem != null)
		{
			curCenterItem.SetSelectState(isCenter: true);
		}
	}

	private float GetScaleValue(float sliderValue, float added)
	{
		return scaleCurve.Evaluate(sliderValue + added);
	}

	private float GetDepthValue(float sliderValue, float added)
	{
		return depthCurve.Evaluate(sliderValue + added);
	}

	private float GetXPosValue(float sliderValue, float added)
	{
		return positionCurve.Evaluate(sliderValue + added) * totalHorizontalWidth;
	}

	private float GetYPosValue(float sliderValue, float added)
	{
		float num = positionYCurve.Evaluate(sliderValue + added) * totalVerticalWidth;
		float y = mask.GetComponent<RectTransform>().sizeDelta.y;
		return num - y / 2f - totalVerticalWidth / (float)listEnhanceItems.Count;
	}

	private int GetMoveCurveFactorCount(EnhanceItemSlot preCenterItem, EnhanceItemSlot newCenterItem)
	{
		SortEnhanceItem();
		return Mathf.Abs(Mathf.Abs(newCenterItem.RealIndex) - Mathf.Abs(preCenterItem.RealIndex));
	}

	public static int SortPosition(EnhanceItemSlot a, EnhanceItemSlot b)
	{
		return a.transform.localPosition.x.CompareTo(b.transform.localPosition.x);
	}

	private void SortEnhanceItem()
	{
		listSortedItems.Sort(SortPosition);
		for (int num = listSortedItems.Count - 1; num >= 0; num--)
		{
			listSortedItems[num].RealIndex = num;
		}
	}

	public void SetHorizontalTargetItemIndex(EnhanceItemSlot selectItem)
	{
		if (canChangeItem && !(curCenterItem == selectItem))
		{
			canChangeItem = false;
			preCenterItem = curCenterItem;
			curCenterItem = selectItem;
			float num = 0f;
			switch (curShowXType)
			{
			case ShowXType.ST_CENTER:
				num = positionCurve.Evaluate(0.5f) * totalHorizontalWidth;
				break;
			case ShowXType.ST_RIGHT:
				num = positionCurve.Evaluate(1f) * totalHorizontalWidth;
				break;
			}
			bool num2 = selectItem.transform.localPosition.x > num;
			int moveCurveFactorCount = GetMoveCurveFactorCount(preCenterItem, selectItem);
			float num3 = 0f;
			num3 = ((!num2) ? (dFactor * (float)moveCurveFactorCount) : ((0f - dFactor) * (float)moveCurveFactorCount));
			float originValue = curHorizontalValue;
			LerpTweenToTarget(originValue, curHorizontalValue + num3, needTween: true);
		}
	}

	public void OnBtnRightClick()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
		if (canChangeItem)
		{
			int num = curCenterItem.CurveOffSetIndex + 1;
			if (num > listEnhanceItems.Count - 1)
			{
				num = 0;
			}
			SetHorizontalTargetItemIndex(listEnhanceItems[num]);
		}
	}

	public void OnBtnLeftClick()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
		if (canChangeItem)
		{
			int num = curCenterItem.CurveOffSetIndex - 1;
			if (num < 0)
			{
				num = listEnhanceItems.Count - 1;
			}
			SetHorizontalTargetItemIndex(listEnhanceItems[num]);
		}
	}

	public void OnDragEnhanceViewMove(Vector2 delta)
	{
		if (Mathf.Abs(delta.x) > 0f)
		{
			curHorizontalValue += delta.x * factor;
			LerpTweenToTarget(0f, curHorizontalValue);
		}
	}

	public void OnDragEnhanceViewEnd()
	{
		int index = 0;
		float f = curHorizontalValue - (float)(int)curHorizontalValue;
		float num = float.MaxValue;
		float num2 = 0f;
		switch (curShowXType)
		{
		case ShowXType.ST_CENTER:
			num2 = 0.5f * (float)((!(curHorizontalValue < 0f)) ? 1 : (-1));
			break;
		case ShowXType.ST_RIGHT:
			num2 = 0.99f * (float)((!(curHorizontalValue < 0f)) ? 1 : (-1));
			break;
		}
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			float num3 = Mathf.Abs(Mathf.Abs(f) - Mathf.Abs(num2 - listEnhanceItems[i].CenterOffSet));
			if (num3 < num)
			{
				index = i;
				num = num3;
			}
		}
		originHorizontalValue = curHorizontalValue;
		float targetValue = (float)(int)curHorizontalValue + (num2 - listEnhanceItems[index].CenterOffSet);
		preCenterItem = curCenterItem;
		curCenterItem = listEnhanceItems[index];
		LerpTweenToTarget(originHorizontalValue, targetValue, needTween: true);
		canChangeItem = false;
	}
}
