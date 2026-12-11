using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class FaceSetItem : MonoBehaviour
{
	public FaceTitleType type;

	public ScreenShotFaceParam param;

	public RectTransform content;

	public Color[] colors;

	public Color[] showColors;

	public Vector3[] pifuColor;

	public Sprite[] sprites;

	public FaceSetColor colorPrefab;

	public FaceSetSelect selectPrefab;

	public RectTransform selectContent;

	public RectTransform colorContent;

	public Button btn_Revert;

	public int defaultSelectIndex;

	public int defaultColorIndex;

	public int curSelectIndex;

	public int curColorIndex;

	public RectTransform root;

	public RectTransform rectInfo;

	public Button btn_Title;

	public bool isShow;

	public FaceSetSelect defaultSelect;

	public FaceSetColor defaultColor;

	public FaceSetSlider[] faceSetSliders;

	private List<FaceSetSelect> allSetSelect = new List<FaceSetSelect>();

	private List<FaceSetColor> allSetColor = new List<FaceSetColor>();

	public List<int> hideIndex;

	private void Awake()
	{
		this.SetActivate(active: false);
		colorPrefab.SetActivate(active: false);
		selectPrefab.SetActivate(active: false);
		btn_Title.onClick.AddListener(Refresh);
		btn_Revert.onClick.AddListener(OnRevert);
	}

	public void OnRevert()
	{
		for (int i = 0; i < faceSetSliders.Length; i++)
		{
			faceSetSliders[i].OnRevert();
		}
		defaultColor?.OnClick();
		defaultSelect?.OnClick();
	}

	private void GetCurIndex()
	{
		CustomFaceInfo customFaceInfo = WorldManager.Instance.m_PlayerEntity.GetCurFaceInfo().Clone();
		switch (type)
		{
		case FaceTitleType.眉毛:
			curSelectIndex = customFaceInfo.Eye_Brow - 1;
			if (WorldManager.Instance.m_PlayerEntity.modelClothesId == 26000)
			{
				curColorIndex = 6;
			}
			else
			{
				curColorIndex = 5;
			}
			break;
		case FaceTitleType.眼睛:
			curSelectIndex = customFaceInfo.Eye_lris - 1;
			break;
		case FaceTitleType.眼线:
			curSelectIndex = customFaceInfo.Eyeliner - 1;
			break;
		case FaceTitleType.眼影:
			curSelectIndex = customFaceInfo.Eyeshadow - 1;
			break;
		case FaceTitleType.唇色:
			curSelectIndex = customFaceInfo.Lips - 1;
			break;
		case FaceTitleType.纹身:
			curSelectIndex = customFaceInfo.TattooMap - 1;
			break;
		case FaceTitleType.肤色:
			if (WorldManager.Instance.m_PlayerEntity.modelClothesId == 26000)
			{
				curColorIndex = 5;
			}
			else
			{
				curColorIndex = 0;
			}
			break;
		case FaceTitleType.发型:
			curSelectIndex = customFaceInfo.hairId - 1;
			break;
		case FaceTitleType.发色:
			curColorIndex = customFaceInfo.hairColor - 1;
			break;
		}
		if (curSelectIndex < allSetSelect.Count && curSelectIndex >= 0)
		{
			allSetSelect[curSelectIndex]?.OnClick();
		}
		if (curColorIndex < allSetColor.Count && curColorIndex >= 0)
		{
			allSetColor[curColorIndex]?.OnClick();
		}
	}

	private void SetBaseValue()
	{
		CustomFaceInfo info = WorldManager.Instance.m_PlayerEntity.GetBaseFaceInfo().Clone();
		SetInfo(info);
		if (curSelectIndex < allSetSelect.Count)
		{
			defaultSelectIndex = Mathf.Clamp(defaultSelectIndex, 0, allSetSelect.Count - 1);
			defaultSelect = allSetSelect[defaultSelectIndex];
		}
		if (curColorIndex < allSetColor.Count)
		{
			defaultColorIndex = Mathf.Clamp(defaultColorIndex, 0, allSetColor.Count - 1);
			defaultColor = allSetColor[defaultColorIndex];
		}
	}

	private void SetInfo(CustomFaceInfo info)
	{
		switch (type)
		{
		case FaceTitleType.眉毛:
			defaultSelectIndex = info.Eye_Brow - 1;
			if (WorldManager.Instance.m_PlayerEntity.modelClothesId == 26000)
			{
				defaultColorIndex = 6;
			}
			else
			{
				defaultColorIndex = 5;
			}
			break;
		case FaceTitleType.眼睛:
			defaultSelectIndex = info.Eye_lris - 1;
			break;
		case FaceTitleType.眼线:
			defaultSelectIndex = info.Eyeliner - 1;
			break;
		case FaceTitleType.眼影:
			defaultSelectIndex = info.Eyeshadow - 1;
			break;
		case FaceTitleType.唇色:
			defaultSelectIndex = info.Lips - 1;
			break;
		case FaceTitleType.纹身:
			defaultSelectIndex = info.TattooMap - 1;
			break;
		case FaceTitleType.肤色:
			if (WorldManager.Instance.m_PlayerEntity.modelClothesId == 26000)
			{
				defaultColorIndex = 5;
			}
			else
			{
				defaultColorIndex = 0;
			}
			break;
		case FaceTitleType.发型:
			defaultSelectIndex = info.hairId - 1;
			break;
		case FaceTitleType.发色:
			defaultColorIndex = info.hairColor - 1;
			break;
		}
	}

	public void Init()
	{
		this.SetActivate(active: true);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		SetBaseValue();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("SetBaseValue后");
		}
		for (int i = 0; i < colors.Length; i++)
		{
			GameObject obj = UnityEngine.Object.Instantiate(colorPrefab.gameObject, colorContent);
			obj.SetActivate(active: true);
			FaceSetColor component = obj.GetComponent<FaceSetColor>();
			if (component._faceType == FaceType.皮肤_肤色)
			{
				component.Init(pifuColor[i], showColors[i], i);
			}
			else if (component._faceType == FaceType.眉毛_颜色)
			{
				component.Init(colors[i], showColors[i], i);
			}
			else
			{
				component.Init(colors[i], i);
			}
			if (i == defaultColorIndex)
			{
				defaultColor = component;
			}
			allSetColor.Add(component);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("colors前");
		}
		for (int j = 0; j < sprites.Length; j++)
		{
			GameObject obj2 = UnityEngine.Object.Instantiate(selectPrefab.gameObject, selectContent);
			obj2.SetActivate(active: true);
			FaceSetSelect component2 = obj2.GetComponent<FaceSetSelect>();
			component2.Init(j);
			if (j == defaultSelectIndex)
			{
				defaultSelect = component2;
			}
			allSetSelect.Add(component2);
		}
		base.transform.SetParent(content);
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnRevert前");
		}
		defaultColor?.OnClick();
		defaultSelect?.Focus();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnRevert后");
		}
		Hide();
	}

	private IEnumerator WaitRefreshContent()
	{
		yield return new WaitForEndOfFrame();
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
	}

	public void Refresh()
	{
		bool flag = !isShow;
		param.HideAllSetTitle();
		if (flag)
		{
			isShow = flag;
			rectInfo.SetActivate(isShow);
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			StartCoroutine(WaitRefreshContent());
		}
	}

	public void Show()
	{
		if (!isShow)
		{
			isShow = true;
			rectInfo.SetActivate(isShow);
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine(WaitRefreshContent());
			}
		}
	}

	public void Hide()
	{
		if (isShow)
		{
			isShow = false;
			rectInfo.SetActivate(isShow);
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine(WaitRefreshContent());
			}
		}
	}

	public void HideAllSetSelect()
	{
		for (int i = 0; i < allSetSelect.Count; i++)
		{
			allSetSelect[i].HideSelect();
		}
	}

	public void HideAllSetColor()
	{
		for (int i = 0; i < allSetColor.Count; i++)
		{
			allSetColor[i].HideSelect();
		}
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.FaceSetItemRefresh)
		{
			SetBaseValue();
			GetCurIndex();
		}
		return true;
	}
}
