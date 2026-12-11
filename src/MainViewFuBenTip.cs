using SweetPotato;
using TMPro;
using UnityEngine;

public class MainViewFuBenTip : MonoBehaviour
{
	private CanvasGroup m_CanvasGroup;

	public TextMeshProUGUI m_FuBenTitle;

	public TextMeshProUGUI m_RemainCount;

	public TextMeshProUGUI m_BoShuCount;

	public FuBen m_CurrentFuBen;

	private void Awake()
	{
		m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
	}

	public void Update()
	{
		if (m_CanvasGroup.alpha != 0f && m_CurrentFuBen != null)
		{
			if (!m_FuBenTitle.text.Equals(Stringlang.GetStr(m_CurrentFuBen.m_FuBenPrototype.title)))
			{
				m_FuBenTitle.SetLocalText(Stringlang.GetStr(m_CurrentFuBen.m_FuBenPrototype.title));
			}
			int num = m_CurrentFuBen.m_CreatedNpcIds.Count - m_CurrentFuBen.m_KilledNpcIds.Count;
			if (!m_RemainCount.text.Equals(num.ToString()))
			{
				m_RemainCount.SetLocalText(num.ToString());
			}
			int currentBo = m_CurrentFuBen.m_CurrentBo;
			int count = m_CurrentFuBen.m_FuBenPrototype.NpcTemplateAndCountList.Count;
			currentBo = Mathf.Clamp(currentBo, 1, count);
			if (!m_BoShuCount.text.Equals($"{currentBo}/{count}"))
			{
				m_BoShuCount.SetLocalText($"{currentBo}/{count}");
			}
		}
	}

	public void SetCurrentFuBen(FuBen fuBen)
	{
		m_CurrentFuBen = fuBen;
		if (m_CurrentFuBen != null)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	public void Show()
	{
		m_CanvasGroup.alpha = 1f;
		m_CanvasGroup.blocksRaycasts = false;
		m_CanvasGroup.interactable = false;
	}

	public void Hide()
	{
		m_CanvasGroup.alpha = 0f;
		m_CanvasGroup.blocksRaycasts = false;
		m_CanvasGroup.interactable = false;
	}
}
