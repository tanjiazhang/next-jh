using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonGroupElement : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private ButtonGroup m_Group;

	[HideInInspector]
	public int m_Index;

	private Button m_Button;

	private TextMeshProUGUI m_Text;

	public Button button
	{
		get
		{
			if (m_Button == null)
			{
				m_Button = GetComponent<Button>();
				m_Button.transition = Selectable.Transition.None;
			}
			return m_Button;
		}
	}

	public TextMeshProUGUI text
	{
		get
		{
			if (m_Text == null)
			{
				m_Text = GetComponentInChildren<TextMeshProUGUI>();
			}
			return m_Text;
		}
	}

	public bool Interactalbe
	{
		get
		{
			return button.interactable;
		}
		set
		{
			button.interactable = value;
		}
	}

	public void GroupOffer(ButtonGroup group)
	{
		m_Group = group;
		AddClickEvent();
	}

	public void Invoke()
	{
		m_Group.m_ClickIndex = m_Index;
		button.onClick.Invoke();
	}

	public void TextOffer(string text)
	{
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	private void AddClickEvent()
	{
		button.onClick.RemoveListener(m_Group.OnButtonClickEvent);
		button.onClick.AddListener(m_Group.OnButtonClickEvent);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		m_Group.m_ClickIndex = m_Index;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		m_Group.m_ClickIndex = -1;
	}
}
