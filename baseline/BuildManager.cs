using System.Collections.Generic;
using System.IO;
using Cinemachine;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildManager : Singleton<BuildManager>
{
	public bool isModel;

	public bool _CheckVirtual;

	public bool _DelModel;

	public CinemachineVirtualCamera _Camera;

	public float m_CameraAngleX;

	public float m_CameraAngleY;

	public float m_PrefabAngleY;

	public int _BuildLayoutMask = 268435456;

	public int _TerrainLayoutMask = 268435457;

	public BuildInfo _Prefab;

	public BuildPrototype _CurData;

	public BuildNodeInfo _RayInfo;

	public BuildInfo _SelectBuild;

	public bool _IsMenPaiModel;

	public bool _IsBuildView;

	public Vector3 _BeforePos;

	public Vector3 _MidPos;

	public float _BuildRayDistance;

	[Header("建筑模式 移动速度")]
	public float m_BuildMoveSpeed = 1f;

	[Header("建筑模式 镜头转角速度")]
	public float m_BuildAngleSpeed = 20f;

	[Header("建筑模式 移动时间")]
	public float m_BuildDuration;

	[Header("建筑模式 状态材质")]
	private List<Material> m_BuildMaterial = new List<Material>();

	[Header("建筑模式 检测射线距离")]
	public float m_BuildRayDistance = 40f;

	[Header("建筑模式 拟象持续时间")]
	public float m_BuildMeshTime = 0.1f;

	[Header("建筑模式 物体转角速度")]
	public float m_BuildObjAngleSpeed = 360f;

	[Header("建筑模式 镜头移动最大范围")]
	public float m_BuildCameraRange = 75f;

	public bool isMobileCreate;

	public bool enableMouseScroll = true;

	private bool isSingleTouch;

	private bool isTouchMoved;

	private BuildInfo tempInfo;

	public PlayerEntity _PlayerEntity => WorldManager.Instance.m_PlayerEntity;

	public float _MoveSpeed => m_BuildMoveSpeed;

	public float _AngleSpeed => m_BuildAngleSpeed;

	public float _ObjAngleSpeed => m_BuildObjAngleSpeed;

	public float _Duration => m_BuildDuration;

	public MenPaiEntity _MenPai => WorldManager.Instance.m_PlayerEntity.GetMenPai();

	public void ManagedUpdate()
	{
		if (!isModel)
		{
			return;
		}
		CheckRay();
		if (WorldManager.Instance.useMouse)
		{
			if (_IsBuildView && Input.GetKeyDown(KeyCode.T))
			{
				ChangeDelModeState(!_DelModel);
			}
			if (Input.GetKey(KeyCode.F))
			{
				ResetPos();
			}
			InputHandle();
		}
	}

	public List<Material> GetBuildMaterial()
	{
		if (m_BuildMaterial.Count == 0)
		{
			m_BuildMaterial.Add(new Material(ResourceManager.Instance.GetPrefabMix<Material>("Prefab/Build/Materials/buildnormal.mat")));
			m_BuildMaterial.Add(new Material(ResourceManager.Instance.GetPrefabMix<Material>("Prefab/Build/Materials/buildunbuildable.mat")));
		}
		return m_BuildMaterial;
	}

	public void CheckRay()
	{
		if (!Input.GetMouseButton(1) && _IsBuildView)
		{
			if (_DelModel)
			{
				_ = AppGame.Instance.m_MobileTest;
				BuildEntityRay();
			}
			else if (!(_Prefab == null) && (!_CheckVirtual || !BuildRay()) && !TerrainRay())
			{
				_Prefab.SetActivate(active: false);
			}
		}
	}

	private bool TerrainRay()
	{
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, m_BuildRayDistance, _TerrainLayoutMask))
		{
			_Prefab.SetActivate(active: true);
			_Prefab.transform.position = hitInfo.point;
			return true;
		}
		return false;
	}

	private bool BuildRay()
	{
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, m_BuildRayDistance, _BuildLayoutMask))
		{
			_RayInfo = hitInfo.collider.transform.parent.GetComponent<BuildNodeInfo>();
			if (_RayInfo == null)
			{
				return false;
			}
			_RayInfo.OnRayCastHit(_Prefab);
			return true;
		}
		_RayInfo = null;
		return false;
	}

	private bool BuildEntityRay()
	{
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, float.PositiveInfinity, _BuildLayoutMask))
		{
			if (_SelectBuild != null)
			{
				_SelectBuild?.DelRayCast(red: false);
			}
			_SelectBuild = hitInfo.collider.transform.GetComponentInParent<BuildInfo>();
			if (_SelectBuild == null)
			{
				return false;
			}
			_SelectBuild.DelRayCast(red: true);
			return true;
		}
		if (_SelectBuild != null)
		{
			_SelectBuild?.DelRayCast(red: false);
		}
		_SelectBuild = null;
		return false;
	}

	private void InputHandleMobile()
	{
		isSingleTouch = false;
		if (_Prefab != null || Input.touchCount < 1)
		{
			return;
		}
		if (Input.touchCount == 1)
		{
			isSingleTouch = true;
			Touch touch = Input.GetTouch(0);
			if (!IsClickMask(touch.position))
			{
				return;
			}
			if (touch.phase == TouchPhase.Began)
			{
				isTouchMoved = false;
			}
			if (touch.phase != TouchPhase.Moved)
			{
				return;
			}
			isTouchMoved = true;
			Vector3 position = _Camera.transform.position;
			if (touch.position.x * 2f > (float)Screen.width)
			{
				float num = 0f - touch.deltaPosition.x;
				m_CameraAngleY = num * Time.deltaTime * _AngleSpeed / 10f;
				float num2 = 0f - touch.deltaPosition.y;
				m_CameraAngleX += num2 * Time.deltaTime * _AngleSpeed / 10f;
				m_CameraAngleX = Mathf.Clamp(m_CameraAngleX, -90f, 90f);
				if (num != 0f || num2 != 0f)
				{
					_Camera.transform.DOLocalRotate(new Vector3(m_CameraAngleX, _Camera.transform.eulerAngles.y - m_CameraAngleY, 0f), _Duration);
				}
			}
			else
			{
				position -= _Camera.transform.up.normalized * _MoveSpeed * touch.deltaPosition.y / 50f;
				position -= _Camera.transform.right.normalized * _MoveSpeed * touch.deltaPosition.x / 50f;
			}
			bool flag = true;
			if (_IsMenPaiModel)
			{
				flag = Vector3.Distance(_MidPos, position) <= m_BuildCameraRange;
			}
			if (flag)
			{
				_Camera.transform.DOMove(position, _Duration);
			}
			return;
		}
		Touch touch2 = Input.GetTouch(0);
		Touch touch3 = Input.GetTouch(1);
		if (IsClickMask(touch2.position) && IsClickMask(touch3.position))
		{
			float num3 = Vector2.Distance(touch2.position, touch3.position);
			float num4 = Vector2.Distance(touch2.position - touch2.deltaPosition, touch3.position - touch3.deltaPosition);
			float num5 = num3 - num4;
			Vector3 position2 = _Camera.transform.position;
			if (num5 != 0f)
			{
				position2 += _Camera.transform.forward.normalized * _MoveSpeed * ((num5 > 0f) ? 1 : (-1));
			}
			bool flag2 = true;
			if (_IsMenPaiModel)
			{
				flag2 = Vector3.Distance(_MidPos, position2) <= m_BuildCameraRange;
			}
			if (flag2)
			{
				_Camera.transform.DOMove(position2, _Duration);
			}
		}
	}

	private bool IsClickMask(Vector2 screenPosition)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(screenPosition.x, screenPosition.y);
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current == null)
		{
			return false;
		}
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (BuildView.Instance != null)
		{
			if (list.Count > 0)
			{
				return list[0].gameObject == BuildView.Instance.mask;
			}
			return false;
		}
		if (MenPaiView.Instance != null)
		{
			if (list.Count > 0)
			{
				return list[0].gameObject == MenPaiView.Instance.Mask;
			}
			return false;
		}
		return false;
	}

	public void InputHandle()
	{
		if (!WorldManager.Instance.useMouse)
		{
			return;
		}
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
		if (Input.GetKey(KeyCode.R))
		{
			if (_Prefab != null && _Prefab.isActiveAndEnabled && axis != 0f)
			{
				m_PrefabAngleY -= axis * Time.deltaTime * _ObjAngleSpeed;
				_Prefab.gameObject.transform.DOLocalRotate(new Vector3(0f, m_PrefabAngleY, 0f), _Duration);
			}
		}
		else if (axis != 0f && enableMouseScroll)
		{
			position += _Camera.transform.forward.normalized * _MoveSpeed * ((axis > 0f) ? 1 : (-1));
		}
		bool flag = true;
		if (_IsMenPaiModel)
		{
			flag = Vector3.Distance(_MidPos, position) <= m_BuildCameraRange;
		}
		if (flag)
		{
			_Camera.transform.DOMove(position, _Duration);
		}
	}

	public void CheckCreate()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogError("建造模式");
		}
		if (_DelModel)
		{
			if (!(_SelectBuild != null))
			{
				return;
			}
			tempInfo = _SelectBuild;
			BuildPrototype buildPrototype = _SelectBuild._Entity.GetBuildPrototype();
			if (buildPrototype != null && buildPrototype.group == 1 && buildPrototype.type == 8)
			{
				MessageBox.Instance.Show(LocalString.chaichu, delegate
				{
					WorldManager.Instance.m_PlayerEntity.RemoveAllBuildEntity();
					_MenPai.ClearBuildEntity();
					ChangeDelModeState(isDelMode: false);
					MenPaiView.Instance.OnZongMenJiShiRemove();
					tempInfo = null;
				});
			}
			else
			{
				_MenPai.RemoveBuildEntity(tempInfo._Entity);
				WorldManager.Instance.m_PlayerEntity.RemoveBuild(tempInfo._Entity);
				tempInfo = null;
			}
		}
		else if (_Prefab != null && _Prefab.isActiveAndEnabled)
		{
			if (CanCreate(_CurData))
			{
				bool flag = false;
				Vector3 position = _Prefab.transform.position;
				Vector3 vector = ((_RayInfo == null) ? _Prefab.transform.eulerAngles : _RayInfo._NodeCollider.transform.eulerAngles);
				DestroyPrefab();
				SetModel(_CurData);
				BuildEntity buildEntity = WorldManager.Instance.CreateBuildEntityById(_CurData.npcprototype) as BuildEntity;
				buildEntity._Info = _Prefab;
				buildEntity.savePos = position;
				buildEntity.saveAngleY = vector.y;
				buildEntity._MenpaiId = _MenPai.m_MenPaiId;
				buildEntity.m_Create = true;
				BuildPrototype buildPrototype2 = buildEntity.GetBuildPrototype();
				if (buildPrototype2 != null && buildPrototype2.group == 1 && buildPrototype2.type == 8)
				{
					flag = true;
				}
				if (AppGame.Instance.m_MobileTest)
				{
					Singleton<BuildManager>.Instance.CreateBuild(buildEntity);
					BuildView.Instance.SetEntity(buildEntity, isNew: true);
					_Prefab = null;
					return;
				}
				WorldManager.Instance.m_PlayerEntity.AddBuildEntity(buildEntity);
				_MenPai.AddBuildEntity(buildEntity);
				ReduceMaterials();
				CreateBuild(buildEntity);
				if (flag)
				{
					ChangeDelModeState(isDelMode: false);
					SetModel(null);
					MenPaiView.Instance.OnZongMenJiShiBuild();
				}
			}
			else if (!AppGame.Instance.m_MobileTest)
			{
				BuildView.Instance.OnClickCancel();
			}
		}
		else
		{
			if (!AppGame.Instance.m_MobileTest || !isSingleTouch || isTouchMoved || isMobileCreate)
			{
				return;
			}
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("layer=" + LayerMask.NameToLayer("BuildCreate"));
			}
			if (Physics.Raycast(ray, out var hitInfo, m_BuildRayDistance, _TerrainLayoutMask))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"没点到{Input.mousePosition}");
				}
				if (_SelectBuild != null)
				{
					_SelectBuild.DelRayCast(red: false);
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogError("点击" + hitInfo.collider.name);
				}
				_SelectBuild = hitInfo.collider.transform.GetComponentInParent<BuildInfo>();
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"点到了{Input.mousePosition}");
			}
			if (_SelectBuild != null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("建筑名" + _SelectBuild.name);
				}
				_SelectBuild.DelRayCast(red: true);
				BuildView.Instance.SetEntity(_SelectBuild._Entity, isNew: false);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError("无建筑");
			}
		}
	}

	public void CreateBuild(BuildEntity entity)
	{
		if (entity.m_UnitController == null)
		{
			WorldManager.Instance.CreateObject(entity);
			if (entity.m_UnitController == null && Debuger.EnableLog)
			{
				Debuger.Log("xxx");
			}
		}
	}

	public void EnterBuildModel(Vector3 midPos)
	{
		if (!isModel)
		{
			isModel = true;
			if (_Camera == null)
			{
				_Camera = Object.Instantiate(new GameObject()).AddComponent<CinemachineVirtualCamera>();
				_Camera.gameObject.name = "Build_CM vcam1";
			}
			_Camera.SetActivate(active: true);
			PlayerController.Instance.m_AllowPlayerAction = false;
			_MidPos = midPos;
			ResetPos();
			MPEventArgs args = new MPEventArgs(MPETypes.EnterBuild);
			MPEventManager.Instance.AddNewEvent(args);
		}
	}

	public void DestroyPrefab()
	{
		if (_Prefab != null)
		{
			Object.Destroy(_Prefab.gameObject);
		}
		_Prefab = null;
	}

	public void ExitBuildModel()
	{
		isModel = false;
		_Camera.SetActivate(active: false);
		PlayerController.Instance.m_AllowPlayerAction = true;
		DestroyPrefab();
		MPEventArgs args = new MPEventArgs(MPETypes.LeaveBuild);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public void ChangeDelModeState(bool isDelMode)
	{
		_DelModel = isDelMode;
		if (_DelModel)
		{
			AppGame.Instance.SetMouseCursor(BuildView.Instance._MouseCursor, inMidCenter: true);
			DestroyPrefab();
		}
		else
		{
			AppGame.Instance.SetMouseCursor(null);
		}
		MPEventArgs args = new MPEventArgs(MPETypes.BuildModeSwitch);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public void ResetPos()
	{
		m_CameraAngleX = 90f;
		m_CameraAngleY = 0f;
		_Camera.transform.position = _MidPos + Vector3.up * 15f;
		_Camera.transform.localEulerAngles = new Vector3(m_CameraAngleX, m_CameraAngleY, 0f);
	}

	public bool CheckMaterials(BuildPrototype _data)
	{
		MenPaiAttriType attritype = (MenPaiAttriType)_data.attritype;
		bool num = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(_data.itemid) >= _data.count;
		bool flag = _data.attrinum == 0 || WorldManager.Instance.m_PlayerEntity.GetMenPai().AttriManager.GetCurAttri(attritype) >= _data.attrinum;
		return num && flag;
	}

	public void ReduceMaterials()
	{
		Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(_CurData.itemid);
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem, _CurData.count);
		MenPaiAttriType attritype = (MenPaiAttriType)_CurData.attritype;
		WorldManager.Instance.m_PlayerEntity.GetMenPai().AttriManager.ModifyAttri(attritype, -_CurData.attrinum);
	}

	public void SetModel(BuildPrototype _data)
	{
		_CurData = _data;
		DestroyPrefab();
		if (_data != null)
		{
			string path = "Prefab/Build/" + _CurData.path;
			AssetObjectRefHolder assetObjectRefHolder = ResourceManager.Instance.SyncLoadAssetExt("Prefab/prefabs_merger", path);
			_Prefab = Object.Instantiate(assetObjectRefHolder.gameObject).GetComponent<BuildInfo>();
			_Prefab.gameObject.name = Path.GetFileNameWithoutExtension(path);
			_Prefab.SetActivate(active: false);
			_Prefab.OnInit(_CurData, BuildState.Virtual);
			_Prefab.assetObjectRef = assetObjectRefHolder.assetObjectRef;
			MPEventArgs args = new MPEventArgs(MPETypes.Build_Swtich);
			MPEventManager.Instance.AddNewEvent(args);
		}
	}

	public bool CanCreate(BuildPrototype _Data)
	{
		if (!Singleton<BuildManager>.Instance.CheckMaterials(_Data))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.buildcondition);
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.GetBuildDir().TryGetValue(_Data.id, out var value);
		int num = value?.Count ?? 0;
		if (_Data.maxcreatecount != -1 && num >= _Data.maxcreatecount)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.reachbuildmax);
			return false;
		}
		return true;
	}

	public void CancelModel()
	{
		DestroyPrefab();
		_CurData = null;
	}

	public void EnterBuildView()
	{
		_IsBuildView = true;
		if (AppGame.Instance.m_MobileTest)
		{
			isMobileCreate = false;
		}
		(MainUILayer.Instance.FindOrElsePushForm("BuildView") as BuildView).OnOpen();
	}

	public void ExitBuildView()
	{
		_IsBuildView = false;
		BuildView.Instance?.OnClickClose();
		MenPaiView.Instance.OnExtiBuildView();
		if (_SelectBuild != null)
		{
			_SelectBuild.DelRayCast(red: false);
		}
		ChangeDelModeState(isDelMode: false);
		DestroyPrefab();
	}
}
