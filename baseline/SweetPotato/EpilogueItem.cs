using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class EpilogueItem : MonoBehaviour
{
	private Image img_Sprite;

	private bool m_Visible;

	private int m_Index = -1;

	private RectTransform m_RectTrans;

	private EpilogueView m_ParentView;

	private float m_PosY;

	private static float LIMIT_POS_Y = 50f;

	public bool Visible => m_Visible;

	public int Index => m_Index;

	private void Awake()
	{
		m_RectTrans = GetComponent<RectTransform>();
		img_Sprite = GetComponent<Image>();
	}

	private void Update()
	{
		if (m_ParentView == null || m_Index == -1)
		{
			return;
		}
		m_PosY = m_ParentView.rect_ItemRoot.anchoredPosition.y + m_RectTrans.anchoredPosition.y;
		if (m_Visible)
		{
			if (m_PosY <= 0f - m_ParentView.ItemHeight - LIMIT_POS_Y || m_PosY >= m_ParentView.ItemHeight + LIMIT_POS_Y)
			{
				OnItemInvisible();
			}
		}
		else if (m_PosY > 0f - m_ParentView.ItemHeight - LIMIT_POS_Y && m_PosY < m_ParentView.ItemHeight + LIMIT_POS_Y)
		{
			OnItemVisible();
		}
	}

	public void InitItem(int index)
	{
		OnItemInvisible();
		m_Index = index;
		m_ParentView = GetComponentInParent<EpilogueView>();
		m_RectTrans.anchoredPosition = Vector2.down * m_ParentView.ItemHeight * m_Index;
		string spriteName = m_ParentView.GetSpriteName(m_Index);
		if (!spriteName.Equals("-1"))
		{
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_Epilogue, spriteName);
			if (iconSprite != null)
			{
				img_Sprite.enabled = true;
				img_Sprite.sprite = iconSprite;
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"epilogue log: index {m_Index} spritename {spriteName} is null by tools load");
			}
		}
	}

	private void OnItemVisible()
	{
		if (m_ParentView != null)
		{
			m_Visible = true;
			m_ParentView.OnItemVisible();
		}
	}

	private void OnItemInvisible()
	{
		m_Visible = false;
		img_Sprite.sprite = null;
		img_Sprite.enabled = false;
		m_Index = -1;
	}

	private void OnDisable()
	{
		img_Sprite = null;
	}
}
