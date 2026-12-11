using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GamePadBigSmallKeyImageTip : MonoBehaviour
{
	private RectTransform m_KeyTipParent;

	private Transform m_LeftOrTopKeyTip;

	private Transform m_RightOrBottomKeyTip;

	public BigMenuKeyTipAnchor keyTipAnchor;

	public Vector2 leftOrTopOffset;

	public Vector2 rightOrBottomOffset;

	private MenuKeyPairMode m_bReceiveBigMenu;

	private Vector3 m_SelfLeftOrTopScreenPoint = Vector3.zero;

	private Vector3 m_SelfRightOrBottomScreenPoint = Vector3.zero;

	private void Awake()
	{
		SelectableMenuKey component = GetComponent<SelectableMenuKey>();
		if (component != null)
		{
			m_bReceiveBigMenu = component.receiveBigMenu;
		}
		InitKeyTip();
	}

	private void Start()
	{
		if (!(AppGame.Instance == null))
		{
			Vector3[] array = new Vector3[4];
			GetComponent<RectTransform>().GetWorldCorners(array);
			Vector3 vector = AppGame.WorldToScreenPoint(array[0]);
			Vector3 vector2 = AppGame.WorldToScreenPoint(array[1]);
			Vector3 vector3 = AppGame.WorldToScreenPoint(array[2]);
			Vector3 vector4 = AppGame.WorldToScreenPoint(array[3]);
			if (keyTipAnchor == BigMenuKeyTipAnchor.LeftAndRight)
			{
				m_SelfLeftOrTopScreenPoint = new Vector3(vector.x, (vector.y + vector2.y) / 2f, 0f);
				m_SelfRightOrBottomScreenPoint = new Vector3(vector4.x, (vector4.y + vector3.y) / 2f, 0f);
			}
			else
			{
				m_SelfLeftOrTopScreenPoint = new Vector3((vector2.x + vector3.x) / 2f, vector2.y, 0f);
				m_SelfRightOrBottomScreenPoint = new Vector3((vector.x + vector4.x) / 2f, vector4.y, 0f);
			}
		}
	}

	private IEnumerator CoroutineForDetectGamePad()
	{
		while (true)
		{
			m_KeyTipParent.gameObject.SetActive(WorldManager.Instance.IsShouBingMode);
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	private void OnEnable()
	{
		m_KeyTipParent.gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
		m_KeyTipParent.gameObject.SetActive(value: false);
	}

	private void InitKeyTip()
	{
		Transform parent = base.transform.parent;
		if (parent == null)
		{
			parent = base.transform;
		}
		m_KeyTipParent = CreateObject("ShouBingKeyTipParent", parent);
		Sprite sprite = null;
		Sprite sprite2 = null;
		switch (m_bReceiveBigMenu)
		{
		case MenuKeyPairMode.STAR_SELECT_KEY:
			sprite = SelectableKeyListener.keySprite[6];
			sprite2 = SelectableKeyListener.keySprite[5];
			break;
		case MenuKeyPairMode.BIGMENU_KEY:
			sprite = SelectableKeyListener.keySprite[9];
			sprite2 = SelectableKeyListener.keySprite[10];
			break;
		case MenuKeyPairMode.SMALLMENU_KEY:
			sprite = SelectableKeyListener.keySprite[7];
			sprite2 = SelectableKeyListener.keySprite[8];
			break;
		}
		m_LeftOrTopKeyTip = CreateObject("LeftOrTopKeyTip", m_KeyTipParent.transform);
		AddImage(m_LeftOrTopKeyTip.gameObject, sprite);
		m_RightOrBottomKeyTip = CreateObject("RightOrBottomKeyTip", m_KeyTipParent.transform);
		AddImage(m_RightOrBottomKeyTip.gameObject, sprite2);
	}

	private RectTransform CreateObject(string name, Transform parent)
	{
		GameObject obj = new GameObject(name);
		obj.AddComponent<RectTransform>();
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localScale = Vector3.one;
		obj.transform.localRotation = Quaternion.identity;
		return obj.transform as RectTransform;
	}

	private void AddImage(GameObject obj, Sprite sprite)
	{
		obj.AddComponent<CanvasRenderer>();
		Image image = obj.AddComponent<Image>();
		image.sprite = sprite;
		if (image.sprite != null)
		{
			obj.GetComponent<RectTransform>().sizeDelta = new Vector2(image.sprite.rect.width, image.sprite.rect.height);
		}
	}

	public void SetKeyTipPosition(RectTransform leftOrTopRectTransform, RectTransform rightOrBottomRectTransform)
	{
		if (!(AppGame.Instance == null))
		{
			Vector3[] array = new Vector3[4];
			leftOrTopRectTransform.GetWorldCorners(array);
			Vector3[] array2 = new Vector3[4];
			rightOrBottomRectTransform.GetWorldCorners(array2);
			Vector3 vector5;
			Vector3 vector6;
			if (keyTipAnchor == BigMenuKeyTipAnchor.LeftAndRight)
			{
				Vector3 vector = AppGame.WorldToScreenPoint(array[0]);
				Vector3 vector2 = AppGame.WorldToScreenPoint(array[1]);
				Vector3 vector3 = RectTransformUtility.WorldToScreenPoint(AppGame.Instance.uiCamera, array2[3]);
				Vector3 vector4 = AppGame.WorldToScreenPoint(array2[2]);
				vector5 = new Vector3(vector.x, (vector.y + vector2.y) / 2f, 0f);
				vector6 = new Vector3(vector3.x, (vector3.y + vector4.y) / 2f, 0f);
				vector5 = ((vector5.x + 10f < m_SelfLeftOrTopScreenPoint.x) ? m_SelfLeftOrTopScreenPoint : vector5);
				vector6 = ((vector6.x - 10f > m_SelfRightOrBottomScreenPoint.x) ? m_SelfRightOrBottomScreenPoint : vector6);
			}
			else
			{
				Vector3 vector7 = AppGame.WorldToScreenPoint(array[1]);
				Vector3 vector8 = RectTransformUtility.WorldToScreenPoint(AppGame.Instance.uiCamera, array[2]);
				Vector3 vector9 = AppGame.WorldToScreenPoint(array2[0]);
				Vector3 vector10 = AppGame.WorldToScreenPoint(array2[3]);
				vector5 = new Vector3((vector7.x + vector8.x) / 2f, vector7.y, 0f);
				vector6 = new Vector3((vector9.x + vector10.x) / 2f, vector9.y, 0f);
				vector5 = ((vector5.y - 10f > m_SelfLeftOrTopScreenPoint.y) ? m_SelfLeftOrTopScreenPoint : vector5);
				vector6 = ((vector6.y + 10f < m_SelfRightOrBottomScreenPoint.y) ? m_SelfRightOrBottomScreenPoint : vector6);
			}
			if (AppGame.ScreenPointToLocalPointInRectangle(m_KeyTipParent, new Vector2(vector5.x, vector5.y), out var localPoint) && AppGame.ScreenPointToLocalPointInRectangle(m_KeyTipParent, new Vector2(vector6.x, vector6.y), out var localPoint2))
			{
				localPoint += leftOrTopOffset;
				localPoint2 += rightOrBottomOffset;
				m_LeftOrTopKeyTip.transform.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
				m_RightOrBottomKeyTip.transform.localPosition = new Vector3(localPoint2.x, localPoint2.y, 0f);
			}
			m_KeyTipParent.gameObject.SetActive(value: false);
		}
	}

	public void OnFocus(bool focus)
	{
		if (m_KeyTipParent != null)
		{
			m_KeyTipParent.gameObject.SetActive(focus);
		}
	}
}
