using SweetPotato;
using UnityEngine;

public class TouchInput
{
	public class TouchPurpose
	{
		public enum TouchPurposeEnum
		{
			TP_None,
			TP_Move,
			TP_Rotate
		}

		public TouchPurposeEnum purpose;

		public Vector3 lastPos = Vector3.zero;

		public Vector3 pressedViewPos = Vector3.zero;

		public Vector3 tempDelta = Vector3.zero;

		public float pressTime;

		public bool hasMoved;

		public void Clear()
		{
			purpose = TouchPurposeEnum.TP_None;
			lastPos = Vector3.zero;
			pressedViewPos = Vector3.zero;
			tempDelta = Vector3.zero;
			pressTime = 0f;
			hasMoved = false;
		}
	}

	public TouchPurpose[] m_touchPurpose;

	public GameObject processGO;

	public float movethreshold = 0.019f;

	public bool isShowJoy = true;

	private Ray ray;

	private Camera m_UICamera;

	public JoystickView joystick;

	private bool m_Enable = true;

	private const int s_MaxTouchCount = 2;

	public Vector2 MouseMoveRegion = Vector2.zero;

	public bool m_bControledByScript;

	public bool moveEnable = true;

	private int[] rotateTouchIds = new int[2];

	private float lastClickTime;

	private int lastTouchId = -1;

	public bool Enable
	{
		get
		{
			return m_Enable;
		}
		set
		{
			ResetInput();
			if (!m_bControledByScript && m_Enable != value)
			{
				m_Enable = value;
			}
		}
	}

	public TouchInput()
	{
		m_touchPurpose = new TouchPurpose[2];
		for (int i = 0; i < 2; i++)
		{
			if (m_touchPurpose[i] == null)
			{
				m_touchPurpose[i] = new TouchPurpose();
			}
		}
	}

	private void ResetInput()
	{
		for (int i = 0; i < 2; i++)
		{
			m_touchPurpose[i].Clear();
		}
	}

	private bool IsInMoveRegion(Vector3 viewPos, Vector3 touchPos)
	{
		if (joystick != null)
		{
			return joystick.IsInMoveRegion(touchPos);
		}
		return false;
	}

	private void CheckMoveTouch(Vector3 viewPos, Vector3 touchPos, int touchID, TouchPhase touchPhase)
	{
		switch (touchPhase)
		{
		case TouchPhase.Began:
		{
			bool flag = IsInMoveRegion(viewPos, touchPos);
			if (AppGame.Instance.IsPC)
			{
				flag = false;
			}
			if (moveEnable && flag)
			{
				if (m_touchPurpose[touchID].purpose == TouchPurpose.TouchPurposeEnum.TP_None)
				{
					m_touchPurpose[touchID].purpose = TouchPurpose.TouchPurposeEnum.TP_Move;
					_ = joystick != null;
					m_touchPurpose[touchID].lastPos = touchPos;
					m_touchPurpose[touchID].pressTime = Time.realtimeSinceStartup;
					m_touchPurpose[touchID].pressedViewPos = viewPos;
				}
			}
			else if (!flag && m_touchPurpose[touchID].purpose == TouchPurpose.TouchPurposeEnum.TP_None)
			{
				m_touchPurpose[touchID].purpose = TouchPurpose.TouchPurposeEnum.TP_Rotate;
				m_touchPurpose[touchID].lastPos = touchPos;
				m_touchPurpose[touchID].pressTime = Time.realtimeSinceStartup;
				m_touchPurpose[touchID].pressedViewPos = viewPos;
				m_touchPurpose[touchID].tempDelta = Vector3.zero;
			}
			MouseDown(touchPos);
			break;
		}
		case TouchPhase.Moved:
		{
			Vector3 vector = viewPos - m_touchPurpose[touchID].pressedViewPos;
			if (!(vector.magnitude >= 0f) && !m_touchPurpose[touchID].hasMoved)
			{
				break;
			}
			if (m_touchPurpose[touchID].purpose == TouchPurpose.TouchPurposeEnum.TP_Move)
			{
				if (vector.magnitude > movethreshold || m_touchPurpose[touchID].hasMoved)
				{
					Vector3 delta = Vector3.zero;
					if (joystick != null)
					{
						joystick.Show(show: true);
						delta = joystick.SetJoyPosByMouse(touchPos);
					}
					MouseMove(delta);
					m_touchPurpose[touchID].hasMoved = true;
				}
			}
			else if (m_touchPurpose[touchID].purpose == TouchPurpose.TouchPurposeEnum.TP_Rotate)
			{
				Vector3 tempDelta = touchPos - m_touchPurpose[touchID].lastPos;
				m_touchPurpose[touchID].tempDelta = tempDelta;
				m_touchPurpose[touchID].lastPos = touchPos;
			}
			break;
		}
		case TouchPhase.Ended:
			TouchEnd(touchPos, touchID);
			break;
		}
	}

	private bool CheckCurFrameScreenScale()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 2; i++)
		{
			if (m_touchPurpose[i] != null && m_touchPurpose[i].purpose == TouchPurpose.TouchPurposeEnum.TP_Rotate)
			{
				num++;
				if (num2 < 2)
				{
					rotateTouchIds[num2] = i;
					num2++;
				}
			}
		}
		if (num == 1 && m_touchPurpose[rotateTouchIds[0]].tempDelta != Vector3.zero)
		{
			MouseRotate(m_touchPurpose[rotateTouchIds[0]].tempDelta);
			m_touchPurpose[rotateTouchIds[0]].tempDelta = Vector3.zero;
		}
		if (m_UICamera == null)
		{
			return false;
		}
		_ = moveEnable;
		return false;
	}

	private void UpdateTouchInput()
	{
		if (Input.touchCount <= 0 || m_UICamera == null)
		{
			return;
		}
		int num = Mathf.Min(Input.touchCount, m_touchPurpose.Length);
		for (int i = 0; i < num; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.fingerId >= m_touchPurpose.Length)
			{
				continue;
			}
			if (touch.phase == TouchPhase.Began && !Tools.IsPointerOverUIObject(touch.position) && m_touchPurpose[touch.fingerId].purpose == TouchPurpose.TouchPurposeEnum.TP_None)
			{
				Vector3 viewPos = m_UICamera.ScreenToViewportPoint(touch.position);
				CheckMoveTouch(viewPos, touch.position, touch.fingerId, TouchPhase.Began);
			}
			if (m_touchPurpose[touch.fingerId].purpose != TouchPurpose.TouchPurposeEnum.TP_None)
			{
				Vector3 viewPos2 = m_UICamera.ScreenToViewportPoint(touch.position);
				if (touch.phase == TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
				{
					CheckMoveTouch(viewPos2, touch.position, touch.fingerId, TouchPhase.Ended);
				}
				else
				{
					CheckMoveTouch(viewPos2, touch.position, touch.fingerId, TouchPhase.Moved);
				}
			}
			else if (touch.phase == TouchPhase.Ended)
			{
				MouseClick(touch.position, touch.fingerId);
			}
		}
		CheckCurFrameScreenScale();
	}

	private void UpdateMouseInput()
	{
		if (!Tools.IsPointerOverUIObject(Input.mousePosition))
		{
			MousePos(Input.mousePosition);
		}
		if (Input.GetMouseButtonDown(1) && (bool)m_UICamera && !Tools.IsPointerOverUIObject(Input.mousePosition))
		{
			Vector3 viewPos = m_UICamera.ScreenToViewportPoint(Input.mousePosition);
			if (m_touchPurpose[1].purpose == TouchPurpose.TouchPurposeEnum.TP_None)
			{
				CheckMoveTouch(viewPos, Input.mousePosition, 1, TouchPhase.Began);
			}
		}
		if (m_touchPurpose[1].purpose != TouchPurpose.TouchPurposeEnum.TP_None)
		{
			Vector3 viewPos2 = m_UICamera.ScreenToViewportPoint(Input.mousePosition);
			if (Input.GetMouseButtonUp(1))
			{
				CheckMoveTouch(viewPos2, Input.mousePosition, 1, TouchPhase.Ended);
			}
			else
			{
				CheckMoveTouch(viewPos2, Input.mousePosition, 1, TouchPhase.Moved);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			Vector3 viewPos3 = m_UICamera.ScreenToViewportPoint(Input.mousePosition);
			CheckMoveTouch(viewPos3, Input.mousePosition, 0, TouchPhase.Began);
			CheckMoveTouch(viewPos3, Input.mousePosition, 0, TouchPhase.Ended);
		}
		CheckCurFrameScreenScale();
	}

	public void Init()
	{
		m_bControledByScript = false;
		if (m_UICamera == null)
		{
			GameObject gameObject = GameObject.Find("UICamera");
			if ((bool)gameObject)
			{
				m_UICamera = gameObject.GetComponent<Camera>();
			}
		}
	}

	public void InitJoyStick()
	{
		if (isShowJoy && !AppGame.Instance.IsPC)
		{
			joystick = MainUILayer.Instance.PushForm("JoystickView") as JoystickView;
			joystick.gameObject.SetActive(GameSaving.Instance.m_bShowJoyStickAlways);
		}
	}

	public void Destroy()
	{
	}

	public void HideInvisible()
	{
		if (joystick != null)
		{
			joystick.Interrupt();
			joystick.gameObject.SetActive(value: false);
		}
	}

	public void ShowVisible()
	{
		if (joystick != null)
		{
			joystick.Interrupt();
			joystick.ResetPosition();
		}
	}

	public void Update()
	{
		if (m_Enable)
		{
			UpdateMouseInput();
		}
	}

	private void MouseMove(Vector3 delta)
	{
		if (processGO != null)
		{
			processGO.SendMessage("MouseMove", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void TouchEnd(Vector3 touchPos, int touchID)
	{
		if (Time.realtimeSinceStartup - m_touchPurpose[touchID].pressTime < 0.3f && !m_touchPurpose[touchID].hasMoved)
		{
			MouseClick(touchPos, touchID);
		}
		MouseUp(touchPos, touchID);
		m_touchPurpose[touchID].Clear();
	}

	private void MoveEnd()
	{
		if (processGO != null)
		{
			processGO.SendMessage("MoveEnd", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseUp(Vector3 mousePos, int touchID)
	{
		if (processGO != null)
		{
			processGO.SendMessage("MouseUp", mousePos, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MousePos(Vector3 mousePos)
	{
		if (processGO != null)
		{
			processGO.SendMessage("MousePos", mousePos, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseDown(Vector3 mousePos)
	{
		if (joystick != null)
		{
			Vector3 viewPos = m_UICamera.ScreenToViewportPoint(mousePos);
			if (IsInMoveRegion(viewPos, mousePos) && moveEnable)
			{
				joystick.gameObject.SetActive(value: false);
			}
		}
		if (processGO != null)
		{
			processGO.SendMessage("MouseDown", mousePos, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseRotate(Vector3 mousePos)
	{
		if (processGO != null && !CameraControllerNew.Instance.isLookingAtTarget)
		{
			processGO.SendMessage("MouseRotate", mousePos, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseScale(float mouseScale)
	{
		if (processGO != null)
		{
			processGO.SendMessage("MouseScale", mouseScale, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseClick(Vector3 mousePos, int touchID)
	{
		if (touchID == 0 && processGO != null)
		{
			processGO.SendMessage("MouseClick", mousePos, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void MouseDoubleClick(Vector3 mousePos, int touchID)
	{
	}
}
