using DG.Tweening;
using SweetPotato;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScrollViewItem : MonoBehaviour
{
	[Header("默认淡入淡出的时间")]
	public float m_ShowHideDuration = 0.1f;

	[HideInInspector]
	public ScrollViewItemData m_Data;

	[HideInInspector]
	public ScrollViewGrid m_Grid;

	[HideInInspector]
	public int m_ItemIndex;

	[HideInInspector]
	public Form m_View;

	[HideInInspector]
	public RectTransform m_RectTransform;

	protected CanvasGroup m_CanvasGroup;

	private Sequence m_ViewSequnece;

	[HideInInspector]
	public bool m_InView;

	public virtual void GetComponent()
	{
		if (m_CanvasGroup == null)
		{
			m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		}
		if (m_RectTransform == null)
		{
			m_RectTransform = GetComponent<RectTransform>();
		}
		m_InView = base.gameObject.activeSelf;
	}

	private void Awake()
	{
		GetComponent();
		OnAwake();
	}

	public virtual void OnAwake()
	{
	}

	public virtual void Reset()
	{
		GetComponent();
		base.transform.name = "item_" + m_ItemIndex;
	}

	public T GetData<T>()
	{
		if (m_Data != null)
		{
			return m_Data.GetData<T>();
		}
		return default(T);
	}

	public virtual void CheckView()
	{
		GetComponent();
		if (m_Grid.CheckItemInView(this))
		{
			if (!m_InView || !CheckIsInViewAnimed())
			{
				OnInView();
			}
		}
		else if (m_InView || CheckIsInViewAnimed())
		{
			OnOverView();
		}
	}

	public void MarkItemSizeDeltaChange()
	{
		m_Grid.MarkItemSizeDeltaChange();
	}

	public virtual void OnInView()
	{
		m_InView = true;
		DoInViewAnim();
	}

	public virtual void DoInViewAnim()
	{
		if (m_ViewSequnece != null)
		{
			m_ViewSequnece.Kill();
			m_ViewSequnece = null;
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		m_CanvasGroup.alpha = 0f;
		if (m_ShowHideDuration > 0f)
		{
			m_ViewSequnece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => m_CanvasGroup.alpha, delegate(float v)
			{
				m_CanvasGroup.alpha = v;
			}, 1f, m_ShowHideDuration));
		}
		else
		{
			m_CanvasGroup.alpha = 1f;
		}
	}

	public virtual void OnOverView()
	{
		m_InView = false;
		DoOverViewAnim();
	}

	public virtual void DoOverViewAnim()
	{
		if (m_ViewSequnece != null)
		{
			m_ViewSequnece.Kill();
			m_ViewSequnece = null;
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		m_CanvasGroup.alpha = 1f;
		if (m_ShowHideDuration > 0f)
		{
			m_ViewSequnece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => m_CanvasGroup.alpha, delegate(float v)
			{
				m_CanvasGroup.alpha = v;
			}, 0f, m_ShowHideDuration))
				.AppendCallback(delegate
				{
					if (base.gameObject.activeSelf)
					{
						base.gameObject.SetActive(value: false);
					}
				});
		}
		else
		{
			m_CanvasGroup.alpha = 0f;
			base.gameObject.SetActive(value: false);
		}
	}

	public virtual bool CheckIsInViewAnimed()
	{
		return m_CanvasGroup.alpha == 1f;
	}
}
