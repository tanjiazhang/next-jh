using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class CinematicManager : MonoBehaviour
{
	private static CinematicManager mInstance;

	public Animator cinematicAnimator;

	public string animName = "main";

	public string dir = "";

	public RuntimeAnimatorController runtimeAnimatorController;

	public bool isPlay;

	public bool isPlayBeginCinematicEffect;

	public bool isPlayEndCinematicEffect;

	private Vector3 position;

	private float angle;

	private float oldlodbias = 1f;

	private List<CinematicNpcInfo> m_CinematicNpcInfoList = new List<CinematicNpcInfo>();

	private Vector3 _resetLocalPosition;

	private bool _lockX;

	private bool _lockY;

	private bool _lockZ;

	private AnimatorPlayable _animator;

	private Transform _overrideTarget;

	private Vector3 _additivePosition;

	private Coroutine _maintainBindCoroutine;

	public static CinematicManager Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	public void LoadSample(string cinematicName)
	{
		animName = cinematicName;
		if (cinematicName != "")
		{
			Object obj = Resources.Load("Anim/" + cinematicName + "Controller");
			runtimeAnimatorController = obj as RuntimeAnimatorController;
			cinematicAnimator = base.gameObject.GetComponent<Animator>();
			if (cinematicAnimator == null)
			{
				cinematicAnimator = base.gameObject.AddComponent<Animator>();
			}
			cinematicAnimator.runtimeAnimatorController = obj as RuntimeAnimatorController;
		}
	}

	public void LoadSample2(string cinematicName)
	{
		animName = cinematicName;
		if (cinematicName != "")
		{
			Object obj = Resources.Load("Anim/" + cinematicName + "Controller");
			runtimeAnimatorController = obj as RuntimeAnimatorController;
			cinematicAnimator = base.gameObject.GetComponent<Animator>();
			if (cinematicAnimator == null)
			{
				cinematicAnimator = base.gameObject.AddComponent<Animator>();
			}
			cinematicAnimator.runtimeAnimatorController = obj as RuntimeAnimatorController;
		}
	}

	public void SetPos(Vector3 pos, float tangle)
	{
		position = pos;
		angle = tangle;
	}

	public void PlayerCinematic(string cinematicName, bool newCine = false)
	{
		oldlodbias = QualitySettings.lodBias;
		QualitySettings.lodBias = 5f;
		if (DragButton.Instance != null)
		{
			DragButton.Instance.Reset();
		}
		if (WorldManager.Instance.m_TouchInput != null)
		{
			WorldManager.Instance.m_TouchInput.TouchEnd(Vector3.zero, 0);
		}
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		WorldManager.Instance.m_PlayerEntity.m_Team.PauseFollow();
		isPlayBeginCinematicEffect = true;
		AutomatManager.Script_BeginCinematic(null, null);
		StartCoroutine(PlayCinematic(cinematicName, newCine));
	}

	public IEnumerator PlayCinematic(string cinematicName, bool newCine)
	{
		yield return new WaitForSeconds(ScreenToColorEffect.RunTime);
		isPlayBeginCinematicEffect = false;
		UnitIcon2DView unitIcon2DView = FormManager.Instance.FindStack("UnitIcon2DView") as UnitIcon2DView;
		if (unitIcon2DView != null)
		{
			unitIcon2DView.gameObject.SetActive(value: false);
		}
		animName = cinematicName;
		Object obj;
		if (newCine)
		{
			obj = Resources.Load(cinematicName);
			dir = cinematicName.Substring(0, cinematicName.LastIndexOf('/'));
			Camera.main.fieldOfView = 60f;
			SetCinematicLayer(enter: true);
		}
		else
		{
			obj = Resources.Load("Anim/" + cinematicName + "Controller");
		}
		runtimeAnimatorController = obj as RuntimeAnimatorController;
		cinematicAnimator = base.gameObject.GetComponent<Animator>();
		if (cinematicAnimator == null)
		{
			cinematicAnimator = base.gameObject.AddComponent<Animator>();
		}
		cinematicAnimator.runtimeAnimatorController = obj as RuntimeAnimatorController;
		CameraController.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
		cinematicAnimator.Play(cinematicName, 0, 0f);
		WorldManager.Instance.m_PlayerEntity.m_Team.HideFollow();
		isPlay = true;
	}

	public void PushInfo(List<int> m_npclist)
	{
		m_CinematicNpcInfoList.Clear();
		for (int i = 0; i < m_npclist.Count; i++)
		{
			int num = m_npclist[i];
			CinematicNpcInfo cinematicNpcInfo = new CinematicNpcInfo();
			UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(num);
			if (unitEntity != null)
			{
				cinematicNpcInfo.active = unitEntity.isActive;
				cinematicNpcInfo.pos = unitEntity.savePos;
				cinematicNpcInfo.y = unitEntity.saveAngleY;
				cinematicNpcInfo.loadAnim = false;
				cinematicNpcInfo.guid = num;
				unitEntity.savePos = position;
				unitEntity.saveAngleY = angle;
				unitEntity.isActive = true;
				UnitController unit = WorldManager.Instance.GetUnit(num);
				if (unit != null)
				{
					unit.SetPosition(position);
					unit.SetDirectionY(angle);
				}
				m_CinematicNpcInfoList.Add(cinematicNpcInfo);
			}
		}
	}

	public void SetCinematicLayer(bool enter)
	{
	}

	public void PopInfo()
	{
		for (int i = 0; i < m_CinematicNpcInfoList.Count; i++)
		{
			if (m_CinematicNpcInfoList[i].loadAnim)
			{
				continue;
			}
			int guid = m_CinematicNpcInfoList[i].guid;
			UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(guid);
			if (unitEntity == null)
			{
				continue;
			}
			unitEntity.savePos = m_CinematicNpcInfoList[i].pos;
			unitEntity.saveAngleY = m_CinematicNpcInfoList[i].y;
			UnitController unit = WorldManager.Instance.GetUnit(guid);
			if (unit != null)
			{
				Animator componentInChildren = unit.gameObject.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					componentInChildren.runtimeAnimatorController = m_CinematicNpcInfoList[i].controller;
				}
				unit.SetPosition(m_CinematicNpcInfoList[i].pos);
				unit.SetDirectionY(m_CinematicNpcInfoList[i].y);
			}
			unitEntity.isActive = m_CinematicNpcInfoList[i].active;
		}
		m_CinematicNpcInfoList.Clear();
	}

	public void UpdateLoadAnim()
	{
		for (int i = 0; i < m_CinematicNpcInfoList.Count; i++)
		{
			if (m_CinematicNpcInfoList[i].loadAnim)
			{
				continue;
			}
			UnitController unit = WorldManager.Instance.GetUnit(m_CinematicNpcInfoList[i].guid);
			if (unit != null && unit.m_MeshComponent.IsLoadComplete())
			{
				Animator componentInChildren = unit.gameObject.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					Object obj = Resources.Load(dir + "/" + m_CinematicNpcInfoList[i].guid + "_Controller");
					m_CinematicNpcInfoList[i].controller = componentInChildren.runtimeAnimatorController;
					componentInChildren.runtimeAnimatorController = obj as RuntimeAnimatorController;
				}
			}
		}
	}

	public void EndCinematic()
	{
		QualitySettings.lodBias = oldlodbias;
		SetCinematicLayer(enter: false);
		PopInfo();
		Camera.main.fieldOfView = 30f;
		WorldManager.Instance.m_PlayerEntity.m_Team.ShowFollow();
		isPlayEndCinematicEffect = true;
		AutomatManager.Script_EndCinematic(null, null);
		StartCoroutine(EndCinemat());
	}

	public IEnumerator EndCinemat()
	{
		WorldManager.Instance.m_PlayerEntity.m_Team.ResumeFollow();
		yield return new WaitForSeconds(ScreenToColorEffect.RunTime);
		isPlayEndCinematicEffect = false;
		isPlay = false;
		CameraController.Instance.SetCameraCtrlType(CameraController.Instance.m_Camera_last_type);
		UnitIcon2DView unitIcon2DView = FormManager.Instance.FindStack("UnitIcon2DView") as UnitIcon2DView;
		if (unitIcon2DView != null)
		{
			unitIcon2DView.gameObject.SetActive(value: true);
		}
		Object.Destroy(cinematicAnimator);
		WorldManager.Instance.ShowMapAndTouch(mbShow: true);
	}

	public void Pause()
	{
		if (cinematicAnimator != null)
		{
			cinematicAnimator.speed = 0f;
		}
	}

	public void Update()
	{
		if (isPlay)
		{
			UpdateLoadAnim();
			if (!IsPlayingCinematic() && !isPlayEndCinematicEffect)
			{
				EndCinematic();
			}
		}
	}

	private void LateUpdate()
	{
		if (!_additivePosition.Equals(Vector3.zero))
		{
			Camera.main.transform.position += Camera.main.transform.up * _additivePosition.y;
			Camera.main.transform.position += Camera.main.transform.forward * _additivePosition.x;
			Camera.main.transform.position += Camera.main.transform.right * _additivePosition.z;
		}
	}

	public void SlowPlay(float speed = 1f)
	{
		cinematicAnimator.speed = speed;
	}

	public void Resume()
	{
		if (cinematicAnimator != null)
		{
			cinematicAnimator.speed = 1f;
		}
	}

	public bool IsPlayingCinematic()
	{
		if (isPlayBeginCinematicEffect)
		{
			return true;
		}
		if (isPlayEndCinematicEffect)
		{
			return true;
		}
		if (cinematicAnimator != null && cinematicAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime <= 1f)
		{
			return true;
		}
		return false;
	}

	public void ApplyAnimationCurve(AnimatorPlayable animator, bool lockX = false, bool lockY = false, bool lockZ = false)
	{
		if (!(animator == null) && !(PlayerController.Instance == null))
		{
			_lockX = lockX;
			_lockY = lockY;
			_lockZ = lockZ;
			_animator = animator;
			_resetLocalPosition = PlayerController.Instance.transform.position - Camera.main.transform.position;
			_maintainBindCoroutine = StartCoroutine(MaintainBind());
		}
	}

	private IEnumerator MaintainBind()
	{
		while (!(_animator == null))
		{
			_additivePosition.y = _animator.GetFloat("CameraAdditiveY");
			yield return new WaitForSeconds(Time.deltaTime);
		}
		yield return null;
	}

	public void StopBindTransformPosition()
	{
		if (_maintainBindCoroutine != null)
		{
			StopCoroutine(_maintainBindCoroutine);
			_maintainBindCoroutine = null;
		}
		_animator = null;
		_additivePosition = Vector3.zero;
	}
}
