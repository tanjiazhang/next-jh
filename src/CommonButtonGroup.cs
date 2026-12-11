using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class CommonButtonGroup : MonoBehaviour
{
	public RectTransform content;

	public Button buttonPrefab;

	private List<Button> buttons = new List<Button>();

	private RectTransform parent;

	private RectTransform selfRect;

	private Sequence sequence;

	private Vector2 btnOriginSize;

	private bool isClosing;

	private bool unClose;

	private void Awake()
	{
		buttonPrefab.gameObject.SetActive(value: false);
		parent = base.transform.parent.GetComponent<RectTransform>();
		selfRect = GetComponent<RectTransform>();
		btnOriginSize = buttonPrefab.GetComponent<RectTransform>().sizeDelta;
	}

	private void Update()
	{
		if (unClose)
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, Input.mousePosition, null, out var localPoint);
		Vector2 vector = localPoint - selfRect.anchoredPosition;
		if (vector.x < 0f || vector.y < 0f)
		{
			if (vector.magnitude > 100f)
			{
				Close();
			}
		}
		else if (vector.magnitude > 300f)
		{
			Close();
		}
	}

	public void ClearButtons()
	{
		foreach (Button button in buttons)
		{
			if (button != null)
			{
				UnityEngine.Object.Destroy(button.gameObject);
			}
		}
		buttons.Clear();
	}

	public void HideAllButton()
	{
		foreach (Button button in buttons)
		{
			if (button != null)
			{
				button.gameObject.SetActive(value: false);
			}
		}
	}

	public void AddButton(string btnName, Action action)
	{
		Button button = GetOneUnUsedBtn();
		if (button == null)
		{
			button = UnityEngine.Object.Instantiate(buttonPrefab, content);
			buttons.Add(button);
		}
		button.transform.GetComponentInChildren<Text>().text = btnName;
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			action();
		});
		button.gameObject.SetActive(value: true);
		DoOpenButtonAnim();
	}

	private Button GetOneUnUsedBtn()
	{
		return buttons.Where((Button e) => e != null && !e.gameObject.activeSelf).FirstOrDefault();
	}

	public void Open()
	{
		isClosing = false;
		HideAllButton();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(base.transform.parent.GetComponent<RectTransform>(), Input.mousePosition, null, out var localPoint);
		base.transform.GetComponent<RectTransform>().anchoredPosition = localPoint;
		DoOpenButtonAnim();
		base.gameObject.SetActive(value: true);
	}

	public void Open(Vector2 screenPos, bool unClose = true)
	{
		isClosing = false;
		HideAllButton();
		base.transform.GetComponent<RectTransform>().anchoredPosition = screenPos;
		this.unClose = unClose;
		DoOpenButtonAnim();
		base.gameObject.SetActive(value: true);
	}

	public void DoOpenButtonAnim()
	{
		if (sequence != null)
		{
			sequence.Kill();
		}
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (Button button in buttons)
		{
			RectTransform rectTransform = button.GetComponent<RectTransform>();
			sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				rectTransform.sizeDelta = Vector2.Lerp(Vector2.zero, btnOriginSize, v);
			}, 1f, 0.25f));
		}
	}

	public void Close()
	{
		if (isClosing)
		{
			return;
		}
		isClosing = true;
		if (sequence != null)
		{
			sequence.Kill();
		}
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (Button button in buttons)
		{
			RectTransform rectTransform = button.GetComponent<RectTransform>();
			sequence.Append(DOTween.To(() => 1f, delegate(float v)
			{
				rectTransform.sizeDelta = Vector2.Lerp(Vector2.zero, btnOriginSize, v);
			}, 0f, 0.25f));
		}
		sequence.AppendCallback(delegate
		{
			isClosing = false;
			sequence = null;
			base.gameObject.SetActivate(active: false);
			HideAllButton();
		});
	}
}
