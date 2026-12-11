using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.QuestViewNew;

public class TextMeshLinkTip : MonoBehaviour
{
	public TextMeshProUGUI m_Text;

	public RectTransform m_Rect;

	public CanvasScaler m_CanvasScaler;

	public GameObject go_Mask;

	private void Awake()
	{
		base.gameObject.SetActive(value: false);
		if (m_Rect == null)
		{
			m_Rect = GetComponent<RectTransform>();
		}
		if ((bool)go_Mask)
		{
			go_Mask.SetActivate(active: false);
			go_Mask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				HideTip();
			};
		}
	}

	public void ShowTip(string tip, bool tujian = false)
	{
		go_Mask.SetActivate(active: true);
		base.gameObject.SetActive(value: true);
		m_Text.SetLocalText(tip);
		SetHeight(tip);
		SetMouseFollow(tujian);
		base.transform.SetAsLastSibling();
	}

	public void DisableMask()
	{
		go_Mask.SetActivate(active: false);
	}

	private void SetHeight(string tip)
	{
		Vector2 preferredValues = m_Text.GetPreferredValues();
		m_Rect.sizeDelta = new Vector2(m_Rect.sizeDelta.x, preferredValues.y + 45f);
	}

	public void HideTip()
	{
		base.gameObject.SetActive(value: false);
	}

	private void SetMouseFollow(bool tujian)
	{
		Vector2 vector = Input.mousePosition;
		float num = m_CanvasScaler.referenceResolution.x / (float)Screen.width;
		float num2 = m_CanvasScaler.referenceResolution.y / (float)Screen.height;
		m_Rect.anchoredPosition = vector * ((num > num2) ? num : num2) - m_CanvasScaler.referenceResolution / 2f + Vector2.up * (tujian ? 310 : 0) + Vector2.left * 5f;
		Tools.SetUIInScreen(m_Rect);
	}
}
