using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class UISnapOnHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public float attractionRange = 100f;

	public float attractionSpeed = 50f;

	public float snapThreshold = 3f;

	private Camera uiCamera;

	private RectTransform rectTransform;

	private Vector2 currentCenterPos;

	private bool isMouseOver;

	private static List<UISnapOnHover> activeMagnets = new List<UISnapOnHover>();

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int x, int y);

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
		uiCamera = GameObject.Find("UICamera")?.GetComponent<Camera>();
		if (!uiCamera)
		{
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if ((bool)componentInParent && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				uiCamera = componentInParent.worldCamera;
			}
			if (!uiCamera)
			{
				uiCamera = Camera.main;
			}
		}
	}

	private void Update()
	{
		UpdateUICenter();
		if (isMouseOver && !(this != GetNearestMagnet()))
		{
			Vector2 vector = Input.mousePosition;
			if (Vector2.Distance(vector, currentCenterPos) <= attractionRange)
			{
				Vector2 cursorPositionSafe = Vector2.MoveTowards(vector, currentCenterPos, attractionSpeed * Time.unscaledDeltaTime);
				SetCursorPositionSafe(cursorPositionSafe);
			}
		}
	}

	private void UpdateUICenter()
	{
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector3 worldPoint = (array[0] + array[2]) * 0.5f;
		currentCenterPos = RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint);
	}

	private UISnapOnHover GetNearestMagnet()
	{
		float num = float.MaxValue;
		UISnapOnHover result = null;
		Vector2 a = Input.mousePosition;
		foreach (UISnapOnHover activeMagnet in activeMagnets)
		{
			if (activeMagnet.isMouseOver)
			{
				float num2 = Vector2.Distance(a, activeMagnet.currentCenterPos);
				if (num2 < num)
				{
					num = num2;
					result = activeMagnet;
				}
			}
		}
		return result;
	}

	private void SnapToCenter()
	{
		SetCursorPositionSafe(currentCenterPos);
	}

	private void SetCursorPositionSafe(Vector2 screenPos)
	{
		screenPos.x = Mathf.Clamp(screenPos.x, 0f, Screen.width - 1);
		screenPos.y = Mathf.Clamp(screenPos.y, 0f, Screen.height - 1);
		SetCursorPos((int)screenPos.x, (int)screenPos.y);
		if (Debuger.EnableLog)
		{
			Debuger.Log(screenPos);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isMouseOver = true;
		if (!activeMagnets.Contains(this))
		{
			activeMagnets.Add(this);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isMouseOver = false;
		activeMagnets.Remove(this);
	}

	private void OnDestroy()
	{
		activeMagnets.Remove(this);
	}
}
