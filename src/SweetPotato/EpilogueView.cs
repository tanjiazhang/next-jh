using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace SweetPotato;

public class EpilogueView : Form
{
	public float duration;

	public List<string> spriteName_1;

	public List<string> spriteName_2;

	public RectTransform rect_ItemRoot;

	public GameObject itemPrefab;

	private List<string> m_CurSpriteName;

	private bool m_IsPlaying;

	public float ItemHeight => rect_ItemRoot.rect.height;

	public bool IsPlaying => m_IsPlaying;

	private new void Awake()
	{
		rect_ItemRoot.anchoredPosition = Vector2.zero;
	}

	private new void OnDisable()
	{
		while (rect_ItemRoot.childCount > 0)
		{
			Object.DestroyImmediate(rect_ItemRoot.GetChild(0).gameObject);
		}
		Resources.UnloadUnusedAssets();
	}

	public void Open(int spriteType, float playTime)
	{
		switch (spriteType)
		{
		case 1:
			m_CurSpriteName = spriteName_1;
			break;
		case 2:
			m_CurSpriteName = spriteName_2;
			break;
		}
		if (m_CurSpriteName != null && m_CurSpriteName.Count != 0)
		{
			duration = playTime;
			StartPlay();
		}
	}

	private void StartPlay()
	{
		m_IsPlaying = true;
		EpilogueItem component = Object.Instantiate(itemPrefab, rect_ItemRoot).GetComponent<EpilogueItem>();
		component.SetActivate(active: true);
		component.InitItem(0);
		rect_ItemRoot.DOAnchorPosY(ItemHeight * (float)(m_CurSpriteName.Count - 1), duration).SetEase(Ease.Linear).OnComplete(delegate
		{
			m_IsPlaying = false;
		});
	}

	public void OnItemVisible()
	{
		EpilogueItem component = rect_ItemRoot.GetChild(rect_ItemRoot.childCount - 1).GetComponent<EpilogueItem>();
		if (component.Index < m_CurSpriteName.Count - 1)
		{
			EpilogueItem component2 = rect_ItemRoot.GetChild(0).GetComponent<EpilogueItem>();
			if (component2.Visible)
			{
				component2 = Object.Instantiate(itemPrefab, rect_ItemRoot).GetComponent<EpilogueItem>();
				component2.SetActivate(active: true);
				component2.InitItem(component.Index + 1);
			}
			component2.transform.SetAsLastSibling();
			component2.InitItem(component.Index + 1);
		}
	}

	public string GetSpriteName(int index)
	{
		if (index >= 0 && index < m_CurSpriteName.Count)
		{
			return m_CurSpriteName[index];
		}
		return "-1";
	}
}
