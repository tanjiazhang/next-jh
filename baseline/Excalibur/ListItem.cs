using System;
using UnityEngine;
using UnityEngine.UI;

namespace Excalibur;

[RequireComponent(typeof(Button))]
public abstract class ListItem : MonoBehaviour
{
	[SerializeField]
	private GameObject m_selectedGameObject;

	private Action<ListItem> m_onValueChanged;

	private Action<ListItem> m_onClicked;

	private RectTransform m_rectTransform;

	private Button m_button;

	private bool m_isSelected;

	public int id { get; private set; }

	public ListView.ESelectType selectType { get; private set; }

	public bool isSelected
	{
		get
		{
			return m_isSelected;
		}
		set
		{
			if (m_isSelected != value)
			{
				m_isSelected = value;
				UpdateSelectedUI();
			}
		}
	}

	private void Awake()
	{
		id = GetInstanceID();
		m_button = GetComponent<Button>();
		isSelected = false;
		m_button.onClick.AddListener(OnClicked);
		m_rectTransform = GetComponent<RectTransform>();
		m_rectTransform.anchorMin = Vector2.up;
		m_rectTransform.anchorMax = Vector2.up;
		m_rectTransform.pivot = new Vector2(0.5f, 0.5f);
	}

	public void Init(ListView.ESelectType type, Action<ListItem> onValueChanged, Action<ListItem> onClicked)
	{
		selectType = type;
		m_onValueChanged = onValueChanged;
		m_onClicked = onClicked;
	}

	private void OnClicked()
	{
		bool flag = false;
		if (selectType == ListView.ESelectType.Single)
		{
			if (!isSelected)
			{
				flag = true;
			}
			isSelected = true;
		}
		else
		{
			flag = true;
			isSelected = !isSelected;
		}
		if (flag)
		{
			m_onValueChanged?.Invoke(this);
		}
		m_onClicked?.Invoke(this);
	}

	private void ClearSelected()
	{
		isSelected = false;
	}

	protected virtual void UpdateSelectedUI()
	{
		if (m_selectedGameObject != null)
		{
			m_selectedGameObject.SetActive(isSelected);
		}
	}
}
