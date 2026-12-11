using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class JoystickView : Form
{
	private static JoystickView _instance;

	private float radius;

	private Vector3 guiCenter;

	private bool isShow;

	private static float showTime = 0.1f;

	private Image guiBk;

	private Image gui;

	private Image bow;

	private float guiBkScaleOrig;

	private float guiScaleOrig;

	private Coroutine hideCoroutine;

	public static JoystickView Instance => _instance;

	public bool IsOperate { get; private set; }

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_JOYSTICK;
	}

	protected override void Awake()
	{
		base.Awake();
		float num = 720f / (float)Screen.height * ((float)Screen.height / (float)Screen.width / 0.5625f);
		guiBk = Tools.GetGameobjectByName(base.transform, "Bk").GetComponent<Image>();
		guiBk.GetComponent<RectTransform>().sizeDelta = new Vector2((float)Screen.height * 0.28f, (float)Screen.height * 0.28f) * num;
		guiBkScaleOrig = guiBk.transform.localScale.x;
		gui = Tools.GetGameobjectByName(base.transform, "Joy").GetComponent<Image>();
		bow = Tools.GetGameobjectByName(base.transform, "Bow").GetComponent<Image>();
		gui.GetComponent<RectTransform>().sizeDelta = new Vector2((float)Screen.height * 0.28f * 0.5f, (float)Screen.height * 0.28f * 0.5f) * num;
		bow.GetComponent<RectTransform>().sizeDelta = new Vector2((float)Screen.height * 0.28f, (float)Screen.height * 0.28f) * num;
		guiScaleOrig = gui.transform.localScale.x;
		radius = Mathf.Min(guiBk.GetComponent<RectTransform>().sizeDelta.x * 0.5f, guiBk.GetComponent<RectTransform>().sizeDelta.y * 0.5f);
		radius *= 1.5f;
		isShow = false;
		SetAxisPosByMouse(new Vector2((float)Screen.height * 0.26f, (float)Screen.height * 0.15f));
		gui.gameObject.transform.position = guiBk.transform.position;
		bow.transform.position = guiBk.transform.position;
		bow.SetActivate(active: false);
		ResetPosition();
		IsOperate = false;
		_instance = this;
	}

	public bool SetAxisPosByMouse(Vector3 mousePos)
	{
		guiCenter = new Vector3(mousePos.x - 0.5f * (float)Screen.width, mousePos.y - 0.5f * (float)Screen.height, 0f);
		guiBk.transform.localPosition = guiCenter;
		SetJoyPosByMouse(mousePos);
		return true;
	}

	private void RefreshScale()
	{
		float num = guiBkScaleOrig * (float)Screen.width / 1280f;
		float num2 = guiScaleOrig * (float)Screen.width / 1280f;
		guiBk.transform.localScale = num * Vector3.one;
		gui.transform.localScale = num2 * Vector3.one;
		bow.transform.localScale = num2 * Vector3.one;
	}

	public Vector3 GetCenterPos()
	{
		return guiCenter;
	}

	public Vector3 SetJoyPosByMouse(Vector3 mousePos)
	{
		Vector3 vector = new Vector3(mousePos.x - 0.5f * (float)Screen.width, mousePos.y - 0.5f * (float)Screen.height, 0f);
		Vector3 vector2 = vector - guiCenter;
		float magnitude = vector2.magnitude;
		vector2 = vector2.normalized;
		if (magnitude > radius)
		{
			magnitude = radius;
			vector = guiCenter + vector2 * magnitude;
		}
		gui.transform.localPosition = vector;
		float z = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
		bow.transform.rotation = Quaternion.Euler(0f, 0f, z);
		bow.transform.position = guiBk.transform.position;
		bow.SetActivate(active: true);
		return gui.transform.localPosition - guiBk.transform.localPosition;
	}

	public Vector3 GetMoveDir()
	{
		return gui.transform.localPosition - guiBk.transform.localPosition;
	}

	public void Show(bool show)
	{
		if (show && !IsVisible())
		{
			return;
		}
		if (show)
		{
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(value: true);
				Color color = gui.color;
				Color color2 = guiBk.color;
				Tweener t = gui.DOColor(new Color(color.r, color.g, color.b, 1f), showTime);
				Tweener t2 = guiBk.DOColor(new Color(color2.r, color2.g, color2.b, 1f), showTime);
				IsOperate = true;
				gui.gameObject.transform.position = guiBk.transform.position;
				Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
				s.Append(t);
				s.Join(t2);
				RefreshScale();
				Interrupt();
			}
		}
		else if (base.gameObject.activeSelf)
		{
			ResetPosition();
		}
		isShow = show;
	}

	public void ResetPosition()
	{
		if (!(AppGame.Instance == null) && hideCoroutine == null)
		{
			hideCoroutine = AppGame.Instance.StartCoroutine(ResetPositionRoutine());
		}
	}

	public void Interrupt()
	{
		if (hideCoroutine != null)
		{
			AppGame.Instance.StopCoroutine(hideCoroutine);
			hideCoroutine = null;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	private bool IsAllowVisible()
	{
		if (GameSaving.Instance.m_bShowJoyStickAlways && WorldManager.Instance.m_TouchInput.Enable && PlayerController.Instance != null)
		{
			return PlayerController.Instance.m_AllowPlayerAction;
		}
		return false;
	}

	private bool IsVisible()
	{
		if (WorldManager.Instance.m_TouchInput.Enable && PlayerController.Instance != null)
		{
			return PlayerController.Instance.m_AllowPlayerAction;
		}
		return false;
	}

	private IEnumerator ResetPositionRoutine()
	{
		Color color = gui.color;
		Color color2 = guiBk.color;
		Tweener t = gui.rectTransform.DOMove(guiBk.transform.position, showTime);
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		s.Append(t);
		if (IsAllowVisible())
		{
			Tweener t2 = gui.DOColor(new Color(color.r, color.g, color.b, 1f), showTime);
			Tweener t3 = guiBk.DOColor(new Color(color2.r, color2.g, color2.b, 1f), showTime);
			IsOperate = true;
			s.Join(t2);
			s.Join(t3);
			yield return new WaitForSeconds(showTime);
			JoystickView joystickView = MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_JOYSTICK) as JoystickView;
			if (joystickView == null)
			{
				yield break;
			}
			joystickView.SetAxisPosByMouse(new Vector2((float)Screen.height * 0.26f, (float)Screen.height * 0.15f));
			joystickView.gui.gameObject.transform.position = guiBk.transform.position;
			joystickView.bow.SetActivate(active: false);
			joystickView.RefreshScale();
			joystickView.gameObject.SetActive(value: true);
		}
		else
		{
			Tweener t4 = gui.DOColor(new Color(color.r, color.g, color.b, 0f), showTime);
			Tweener t5 = guiBk.DOColor(new Color(color2.r, color2.g, color2.b, 0f), showTime);
			IsOperate = false;
			s.Join(t4);
			s.Join(t5);
			yield return new WaitForSeconds(showTime);
			JoystickView joystickView2 = MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_JOYSTICK) as JoystickView;
			if (joystickView2 == null)
			{
				yield break;
			}
			joystickView2.gameObject.SetActive(value: false);
			joystickView2.bow.SetActivate(active: false);
		}
		hideCoroutine = null;
	}

	public bool IsInMoveRegion(Vector3 mousePos)
	{
		if (mousePos.x * 3f >= (float)Screen.width)
		{
			return false;
		}
		Vector3 localPosition = (guiCenter = new Vector3(mousePos.x - 0.5f * (float)Screen.width, mousePos.y - 0.5f * (float)Screen.height, 0f));
		guiBk.transform.localPosition = localPosition;
		return true;
	}
}
