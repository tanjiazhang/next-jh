using Cinemachine;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class CameraFreeController : MonoSingleton<CameraFreeController>
{
	public CinemachineVirtualCamera _Camera;

	public float m_CameraAngleX;

	public float m_CameraAngleY;

	public float m_PrefabAngleY;

	public int _BuildLayoutMask;

	public int _TerrainLayoutMask;

	public Vector3 _BeforePos;

	private Vector3 m_Pos;

	private Vector3 m_Dir;

	public float _MoveSpeed => Singleton<BuildManager>.Instance.m_BuildMoveSpeed;

	public float _AngleSpeed => Singleton<BuildManager>.Instance.m_BuildAngleSpeed;

	public float _ObjAngleSpeed => Singleton<BuildManager>.Instance.m_BuildObjAngleSpeed;

	public float _Duration => Singleton<BuildManager>.Instance.m_BuildDuration;

	protected override void Awake()
	{
		base.Awake();
		_BuildLayoutMask = LayerMask.GetMask("BuildCreate");
		_TerrainLayoutMask = LayerMask.GetMask("Default", "BuildCreate");
	}

	public void Update()
	{
		InputHandle();
	}

	public void EnterFreeController()
	{
		base.enabled = true;
		if (_Camera == null)
		{
			_Camera = Object.Instantiate(new GameObject()).AddComponent<CinemachineVirtualCamera>();
			_Camera.gameObject.name = "Build_CM vcam1";
		}
		_Camera.SetActivate(active: true);
		m_Pos = CameraControllerNew.Instance.gameObject.transform.position;
		m_Dir = CameraControllerNew.Instance.gameObject.transform.forward;
		_Camera.transform.position = m_Pos;
		_Camera.transform.forward = m_Dir;
		MySceneManager.Instance.EnterModEditor = true;
		CameraControllerNew.Instance.enabled = false;
	}

	public void ExitFreeController()
	{
		CameraControllerNew.Instance.gameObject.transform.position = m_Pos;
		CameraControllerNew.Instance.gameObject.transform.forward = m_Dir;
		CameraControllerNew.Instance.enabled = true;
		MySceneManager.Instance.EnterModEditor = false;
		Object.Destroy(_Camera.gameObject);
		Object.Destroy(this);
	}

	public void InputHandle()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		Vector3 position = _Camera.transform.position;
		if (Input.GetKey(KeyCode.Q))
		{
			position -= _Camera.transform.up.normalized * _MoveSpeed;
		}
		else if (Input.GetKey(KeyCode.E))
		{
			position += _Camera.transform.up.normalized * _MoveSpeed;
		}
		if (Input.GetKey(KeyCode.W))
		{
			position += _Camera.transform.forward.normalized * _MoveSpeed;
		}
		else if (Input.GetKey(KeyCode.S))
		{
			position -= _Camera.transform.forward.normalized * _MoveSpeed;
		}
		if (Input.GetKey(KeyCode.A))
		{
			position -= _Camera.transform.right.normalized * _MoveSpeed;
		}
		else if (Input.GetKey(KeyCode.D))
		{
			position += _Camera.transform.right.normalized * _MoveSpeed;
		}
		if (Input.GetMouseButton(1))
		{
			float num = 0f - Input.GetAxis("Mouse X");
			m_CameraAngleY = num * Time.deltaTime * _AngleSpeed;
			float num2 = 0f - Input.GetAxis("Mouse Y");
			m_CameraAngleX += num2 * Time.deltaTime * _AngleSpeed;
			m_CameraAngleX = Mathf.Clamp(m_CameraAngleX, -90f, 90f);
			if (num != 0f || num2 != 0f)
			{
				_Camera.transform.DOLocalRotate(new Vector3(m_CameraAngleX, _Camera.transform.eulerAngles.y - m_CameraAngleY, 0f), _Duration);
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			WorldManager.Instance.ShowOrHideCursor(show: false, checkCameraLock: false);
		}
		if (Input.GetMouseButtonUp(1))
		{
			WorldManager.Instance.ShowOrHideCursor(show: true, checkCameraLock: false);
		}
		if (axis != 0f)
		{
			position += _Camera.transform.forward.normalized * _MoveSpeed * ((axis > 0f) ? 1 : (-1));
		}
		_Camera.transform.DOMove(position, _Duration);
	}
}
