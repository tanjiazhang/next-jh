using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class XOtherTool : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
{
	public int index;

	public string des;

	public bool isKeepDown;

	public bool isSelected;

	public Button _button;

	public TextMeshProUGUI _Text;

	public List<TextMeshProUGUI> _texts;

	public TextMeshProUGUI _TextOther;

	public Image _Image;

	public Image _ImageOther;

	public Sprite[] _Sprite;

	public Sprite[] _SpriteOther;

	public Color[] _Colors;

	public float interval = 0.2f;

	public float keepTimer;

	public float runTimer;

	public Slider _Slider;

	public bool select;

	public bool hide;

	public bool HightSelect;

	public Image m_line;

	private Vector2 startPoint;

	private Vector2 endPoint;

	public event Action keepDownEvent;

	private void Awake()
	{
		if (_button == null)
		{
			_button = base.gameObject.GetComponent<Button>();
		}
		if (select || HightSelect)
		{
			PointerInOutClickComponnet orAddComponent = _button.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = ShowSelectBtn;
			orAddComponent.On_MouseOut = HideSelectBtn;
		}
		if (!HightSelect)
		{
			return;
		}
		_Image.SetActivate(active: false);
		if (_Text != null)
		{
			_Text.color = _Colors[0];
		}
		if (_texts == null)
		{
			return;
		}
		foreach (TextMeshProUGUI text in _texts)
		{
			text.color = _Colors[0];
		}
	}

	private void ShowSelectBtn(PointerEventData obj)
	{
		Show();
	}

	private void Show()
	{
		if (select)
		{
			if (_Image != null)
			{
				_Image.sprite = _Sprite[0];
			}
			if (_ImageOther != null)
			{
				_ImageOther.sprite = _SpriteOther[0];
			}
			if (_Text != null)
			{
				_Text.color = _Colors[0];
			}
			if (_texts != null)
			{
				foreach (TextMeshProUGUI text in _texts)
				{
					text.color = _Colors[0];
				}
			}
		}
		if (!HightSelect)
		{
			return;
		}
		_Image.SetActivate(active: true);
		if (_Text != null)
		{
			_Text.color = _Colors[0];
		}
		if (_texts == null)
		{
			return;
		}
		foreach (TextMeshProUGUI text2 in _texts)
		{
			text2.color = _Colors[0];
		}
	}

	private void HideSelectBtn(PointerEventData obj)
	{
		Hide();
	}

	private void Hide()
	{
		if (select)
		{
			if (_Image != null)
			{
				_Image.sprite = _Sprite[1];
			}
			if (_ImageOther != null)
			{
				_ImageOther.sprite = _SpriteOther[1];
			}
			if (_Text != null)
			{
				_Text.color = _Colors[1];
			}
			if (_texts != null)
			{
				foreach (TextMeshProUGUI text in _texts)
				{
					text.color = _Colors[1];
				}
			}
		}
		if (!HightSelect)
		{
			return;
		}
		_Image.SetActivate(active: false);
		if (_Text != null)
		{
			_Text.color = _Colors[1];
		}
		if (_texts == null)
		{
			return;
		}
		foreach (TextMeshProUGUI text2 in _texts)
		{
			text2.color = _Colors[1];
		}
	}

	public void SetEndPoint(Vector2 newPoint)
	{
		endPoint = newPoint;
	}

	public void LineReset()
	{
		m_line.rectTransform.Rotate(0f, 0f, GetAngle());
		m_line.rectTransform.localRotation = Quaternion.AngleAxis(GetAngle(), Vector3.forward);
		float y = Vector2.Distance(endPoint, startPoint) - 100f;
		m_line.rectTransform.sizeDelta = new Vector2(30f, y);
	}

	public float GetAngle()
	{
		startPoint = m_line.rectTransform.anchoredPosition;
		Vector2 vector = endPoint - startPoint;
		return Vector2.SignedAngle(to: new Vector2(vector.x, vector.y), from: Vector2.up);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		isKeepDown = false;
		runTimer = 0f;
		keepTimer = 0f;
	}

	private void Update()
	{
		if (!isKeepDown)
		{
			return;
		}
		runTimer += Time.deltaTime;
		if (runTimer >= keepTimer + 1f)
		{
			keepTimer += interval;
			if (this.keepDownEvent != null)
			{
				this.keepDownEvent();
			}
		}
	}

	private void OnDisable()
	{
		isKeepDown = false;
		if (select)
		{
			Hide();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		isKeepDown = true;
	}
}
