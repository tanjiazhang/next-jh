using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EnhanceItemSlot : UIItemSlot
{
	public EnhanceScrollView enhanceScrollView;

	public Image image;

	public RawImage rawImage;

	private int curveOffSetIndex;

	private int curRealIndex;

	private float dCurveCenterOffset;

	public int CurveOffSetIndex
	{
		get
		{
			return curveOffSetIndex;
		}
		set
		{
			curveOffSetIndex = value;
		}
	}

	public int RealIndex
	{
		get
		{
			return curRealIndex;
		}
		set
		{
			curRealIndex = value;
		}
	}

	public float CenterOffSet
	{
		get
		{
			return dCurveCenterOffset;
		}
		set
		{
			dCurveCenterOffset = value;
		}
	}

	public void UpdateScrollViewItems(float xValue, float depthCurveValue, int depthFactor, float itemCount, float yValue, float scaleValue, float scaleFactor)
	{
		Vector3 one = Vector3.one;
		Vector3 one2 = Vector3.one;
		one.x = xValue;
		one.y = yValue;
		base.transform.localPosition = one;
		float num = SetItemDepth(depthCurveValue, depthFactor, itemCount);
		int num2 = (int)num;
		if (Mathf.Abs((float)num2 - num) > 0.8f)
		{
			num2++;
		}
		if (num >= itemCount - 5f)
		{
			scaleValue = Mathf.Max(0f, Mathf.Min(1f - (itemCount - num) * scaleFactor, 1f));
		}
		one2.x = (one2.y = scaleValue);
		base.transform.localScale = one2;
	}

	private float SetItemDepth(float depthCurveValue, int depthFactor, float itemCount)
	{
		float num = depthCurveValue * itemCount;
		base.transform.SetSiblingIndex((int)num);
		return num;
	}

	public virtual void SetSelectState(bool isCenter)
	{
		if (isCenter)
		{
			OnClickItemWithoutSound();
		}
	}
}
