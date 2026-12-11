using System;
using UnityEngine;

namespace SweetPotato;

public class LocatableController : MonoBehaviour
{
	private long xxxx;

	public FashionComponent m_FashionComponent;

	public MeshComponent m_MeshComponent;

	public UnitHead m_UnitHead;

	public UnitEntity m_entity;

	public Vector3 m_DirToPlayer;

	public float m_DistanceSqr2Player;

	public float m_DistanceUpdateTime;

	public Vector3 m_DelayPosition;

	public int m_Index = -1;

	protected Transform MTransform;

	public int m_UpdateInternalCount;

	public float m_NextCheckTime;

	public NPC_DIS_TYPE m_DisType;

	public bool m_CullMeshShow = true;

	public bool m_ForceShow;

	public bool needshowbtn;

	private int timecount;

	public int layerBaseLayer;

	private bool isRenderHideLayer;

	public long guid
	{
		get
		{
			return xxxx;
		}
		set
		{
			if (value == 10000000 && Debuger.EnableLog)
			{
				Debuger.Log("xxxxxxxxxxxxxxx");
			}
			xxxx = value;
		}
	}

	public Vector3 Position => base.transform.position;

	public Vector3 PhyPos => Tools.GetPhyPos(Position);

	public Vector3 Direction => base.transform.forward;

	public Quaternion Rotation
	{
		get
		{
			return base.transform.rotation;
		}
		set
		{
			base.gameObject.transform.rotation = value;
		}
	}

	public virtual void Init(UnitEntity entity)
	{
		m_entity = entity;
		guid = entity.guid;
	}

	public virtual void Sync()
	{
		if (m_entity != null && m_entity.mbSaveMapPos)
		{
			m_entity.saveMapid = WorldManager.Instance.m_CurMapinfo.id;
			if (m_entity.savePos != base.transform.position)
			{
				MainView.instance?.m_MapPart?.m_MarkPosChangedNpcIds.Add(guid);
			}
			m_entity.savePos = base.transform.position;
			m_entity.saveAngleY = base.transform.eulerAngles.y;
		}
	}

	public virtual void SetObjectActive(bool active)
	{
	}

	protected virtual void Awake()
	{
		m_FashionComponent = Tools.ExtAddComp<FashionComponent>(base.gameObject);
		m_FashionComponent.m_locatableController = this;
		m_MeshComponent = Tools.ExtAddComp<MeshComponent>(base.gameObject);
		m_MeshComponent.m_locatableController = this;
		MTransform = base.transform;
		layerBaseLayer = LayerManager.layerDefault;
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDestroy()
	{
		Rotation = Quaternion.identity;
		base.gameObject.transform.position = Vector3.zero;
		m_entity = null;
		if (m_UnitHead != null && (bool)m_UnitHead.parent)
		{
			UnitHead.PushPool(m_UnitHead.parent);
			m_UnitHead.parent = null;
		}
	}

	public virtual void ConfigComponent()
	{
	}

	public bool UpdateInternalCount()
	{
		if (AppGame.Instance.optimizeNpcUpdateInternal)
		{
			if (m_UpdateInternalCount > 0)
			{
				m_UpdateInternalCount--;
			}
			else if (m_DistanceSqr2Player < 100f)
			{
				m_UpdateInternalCount = 0;
			}
			else
			{
				m_UpdateInternalCount = (int)m_DistanceSqr2Player / 10;
			}
		}
		else
		{
			m_UpdateInternalCount = 0;
		}
		if (AppGame.Instance.optimizeNpcFarHide && Time.time > m_NextCheckTime)
		{
			NPC_DIS_TYPE disType = m_DisType;
			if (m_DistanceSqr2Player > 500f)
			{
				m_DisType = NPC_DIS_TYPE.NDT_FAR;
			}
			else if (m_DistanceSqr2Player < (float)GetMinShowDistant())
			{
				m_DisType = NPC_DIS_TYPE.NDT_NEAR;
			}
			else
			{
				m_DisType = NPC_DIS_TYPE.NDT_MIDDLE;
			}
			if (disType != m_DisType || m_ForceShow)
			{
				UpdateMeshShow();
			}
			m_NextCheckTime = Time.time + 1f;
		}
		return true;
	}

	private int GetMinShowDistant()
	{
		return GameSaving.Instance.npcloadDis switch
		{
			0 => 200, 
			1 => 300, 
			2 => 500, 
			_ => 200, 
		};
	}

	public void CullMeshShow(bool enable)
	{
		m_CullMeshShow = enable;
		UpdateMeshShow();
	}

	public virtual bool UpdateMeshShow()
	{
		bool flag = m_CullMeshShow || m_ForceShow;
		if (flag && !m_ForceShow && ((PlayerController.Instance.m_IsInCombat && m_DisType == NPC_DIS_TYPE.NDT_FAR) || (!PlayerController.Instance.m_IsInCombat && m_DisType != NPC_DIS_TYPE.NDT_NEAR)))
		{
			flag = false;
		}
		if (flag != m_MeshComponent.m_MeshObject.gameObject.activeSelf)
		{
			m_MeshComponent.m_MeshObject.gameObject.SetActive(flag);
			m_UnitHead?.parent.gameObject.SetActive(flag);
			return flag;
		}
		return false;
	}

	public bool IsInRange(LocatableController target, float rangeMax, Transform anchor = null, Vector3? anchorPos = null)
	{
		return IsInRange(target, 0f, rangeMax, anchor, anchorPos);
	}

	public bool IsInRange(LocatableController target, float rangeMin, float rangeMax, Transform anchor = null, Vector3? anchorPos = null)
	{
		if (target == null)
		{
			return false;
		}
		Vector3 zero = Vector3.zero;
		zero = ((anchor != null) ? anchor.position : ((!anchorPos.HasValue) ? base.transform.position : anchorPos.Value));
		float magnitude = (target.transform.position - zero).magnitude;
		if (rangeMin <= magnitude)
		{
			return magnitude <= rangeMax;
		}
		return false;
	}

	public bool IsFacingDir(LocatableController target, Vector3 facedir, float angle = 90f)
	{
		Vector3 rhs = facedir;
		Vector3 lhs = target.transform.position - (base.transform.position - base.transform.forward * 0.1f);
		rhs.y = 0f;
		lhs.y = 0f;
		if ((double)lhs.magnitude < 0.1)
		{
			return true;
		}
		rhs.Normalize();
		lhs.Normalize();
		float num = Vector3.Dot(lhs, rhs);
		if (num >= 0.999f)
		{
			num = 0.999f;
		}
		if ((double)angle == 90.0)
		{
			return num > 0f;
		}
		return Mathf.Abs(Mathf.Acos(num) * 180f / MathF.PI) < angle;
	}

	public long GetGuid()
	{
		return guid;
	}

	public virtual void LoadWeaponComplete(UnityEngine.Object obj)
	{
	}

	public virtual void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
	}

	public virtual void SetPosition(Vector3 pos, bool findFhy = true, bool savePos = false, bool filterHigher = true)
	{
		if (findFhy)
		{
			pos = Tools.GetPhyPos(pos, filterHigher);
		}
		m_entity?.UpdateBlockIndex();
		base.gameObject.transform.position = pos;
		if (m_entity != null)
		{
			MainView.instance?.m_MapPart?.m_MarkPosChangedNpcIds.Add(m_entity.guid);
		}
		if (AppGame.Instance.optimizeNpcCull && m_Index != -1)
		{
			WorldManager.Instance.SetSpherePosition(base.transform.position, m_Index);
		}
	}

	public void Sync2Entity()
	{
		if (m_entity.mbSaveMapPos)
		{
			m_entity.savePos = base.transform.position;
			m_entity.saveAngleY = base.transform.eulerAngles.y;
		}
	}

	public virtual void ManagedUpdate()
	{
	}

	public bool IsFacing(LocatableController target, float angle)
	{
		Vector3 vector = target.transform.localPosition - base.transform.position;
		vector.y = 0f;
		float num = Vector3.Dot(vector.normalized, base.transform.localEulerAngles);
		double num2 = (double)angle * 0.0001;
		if ((double)Math.Abs(angle - 90f) <= num2)
		{
			return num > 0f;
		}
		return Math.Abs(Math.Acos(num) * 180.0 / Math.PI) < (double)angle;
	}

	public void SetTarget(int targetID)
	{
	}

	public int GetBaseLayer()
	{
		if (isRenderHideLayer)
		{
			return LayerManager.layerUnActive;
		}
		return layerBaseLayer;
	}

	public virtual bool CanHideLayer()
	{
		return true;
	}

	public void HideBaseLayer(bool isHide)
	{
		if (isRenderHideLayer != isHide && CanHideLayer())
		{
			isRenderHideLayer = isHide;
			if (isRenderHideLayer)
			{
				UnityHelper.SetGameObjectLayer(base.gameObject, GetBaseLayer());
			}
			else
			{
				ConfigureBaseLayer();
			}
		}
	}

	public virtual void ConfigureBaseLayer()
	{
		UnityHelper.SetGameObjectLayer(base.gameObject, GetBaseLayer());
	}
}
