using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class AreaTriggerObject : LocatableController
{
	public static int m_triggerId = 0;

	private Areatrigger m_AreaTrigger;

	private HashSet<long> m_inTriggerSet = new HashSet<long>();

	public AutomatScript m_AutomatComponent;

	private BoxCollider _boxCollider;

	private Bounds _boxColliderBounds;

	private bool _CanTrigger;

	private bool bInit;

	private static readonly ProfilerMarker areaTrigger = new ProfilerMarker("areaTrigger");

	public static bool pauseTriggerUpdate = false;

	private AreaTriggerEntity m_Entity => m_entity as AreaTriggerEntity;

	public void InitFromEntity()
	{
		if (WorldManager.Instance.HasEntity(m_AreaTrigger.id))
		{
			m_entity = WorldManager.Instance.FindEntityInDir(m_AreaTrigger.id);
		}
		else
		{
			m_entity = new AreaTriggerEntity();
			m_Entity.m_EntityType = EntityType.P_TRIGGER;
			m_Entity.tempid = m_AreaTrigger.id;
			m_Entity.count = m_AreaTrigger.triggerCount;
		}
		m_Entity.m_Controller = this;
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		m_MeshComponent.LoadMesh((uint)m_AreaTrigger.displayerId);
		if (m_Entity == null || m_Entity.m_NeedSaveScript == null || m_Entity.m_NeedSaveScript.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in m_Entity.m_NeedSaveScript.Where((KeyValuePair<int, string> e) => !string.IsNullOrEmpty(e.Value)))
		{
			AutomatScriptManager.Instance.ExeScript((uint)item.Key, m_Entity, AutomatScript.ScriptType.ST_TRIGGER)?.JumpState(item.Value);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_AutomatComponent != null)
		{
			m_AutomatComponent.OnDestroy();
			m_AutomatComponent = null;
		}
	}

	public void _onPlayerEnter()
	{
		if (m_triggerId == m_AreaTrigger.id)
		{
			m_triggerId = 0;
			m_inTriggerSet.Add(WorldManager.Instance.m_PlayerEntity.guid);
			return;
		}
		m_inTriggerSet.Add(WorldManager.Instance.m_PlayerEntity.guid);
		if (m_AreaTrigger.script_in != 0L && AutomatScriptManager.Instance != null)
		{
			AutomatScriptManager.Instance.ExeScript(m_AreaTrigger.script_in, m_Entity, AutomatScript.ScriptType.ST_TRIGGER);
		}
		if (Tools.IsStrAvailable(m_AreaTrigger.bgm))
		{
			string[] array = m_AreaTrigger.bgm.Split('|');
			AudioController.PlayMusic(array[0]);
			if (array.Length == 2)
			{
				GameSaving.Instance.specialMapMusic = array[0];
			}
			else
			{
				GameSaving.Instance.specialMapMusic = "";
			}
		}
	}

	public void _onPlayerLeave()
	{
		if (m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			m_inTriggerSet.Remove(WorldManager.Instance.m_PlayerEntity.guid);
			if (m_AreaTrigger.script_out != 0L && AutomatScriptManager.Instance != null)
			{
				AutomatScriptManager.Instance.ExeScript(m_AreaTrigger.script_out, m_Entity, AutomatScript.ScriptType.ST_TRIGGER);
			}
		}
	}

	public bool _TriggerCondition(Vector3 pos)
	{
		switch ((Areatrigger.TriggerType)m_AreaTrigger.triggertype)
		{
		case Areatrigger.TriggerType.TRIGGER_BOX:
		{
			Bounds bounds = new Bounds
			{
				center = new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y, base.gameObject.transform.position.z),
				size = new Vector3(m_AreaTrigger.radiusx, m_AreaTrigger.radiusy, m_AreaTrigger.radiusz)
			};
			return bounds.Contains(new Vector3(pos.x, pos.y, pos.z));
		}
		case Areatrigger.TriggerType.TRIGGER_SPHERE:
		{
			Vector3 vector = pos - base.gameObject.transform.position;
			return new Vector3(vector.x, vector.y, vector.z).sqrMagnitude < m_AreaTrigger.radiusx * m_AreaTrigger.radiusx;
		}
		default:
			return false;
		}
	}

	public virtual void OnPreExitMapInstance(bool bSave)
	{
	}

	public virtual void OnInteractFinish(PlayerController pInteractPlayer)
	{
	}

	public override void ManagedUpdate()
	{
		if (pauseTriggerUpdate)
		{
			return;
		}
		using (areaTrigger.Auto())
		{
			_CanTrigger = false;
			if (AppGame.Instance == null || PlayerController.Instance == null || !bInit || WorldManager.Instance.m_bLoadingScene || AutomatScriptManager.Instance.IsExePostFuctionScript() || !WorldManager.Instance.postScriptExecuted)
			{
				return;
			}
			base.ManagedUpdate();
			if (m_AreaTrigger.triggerCount != 0 && m_Entity.count <= 0)
			{
				base.gameObject.SetActive(value: false);
			}
			else
			{
				if (!PlayerController.Instance.m_MeshComponent.IsLoadComplete())
				{
					return;
				}
				_CanTrigger = true;
				if (m_AreaTrigger.triggertype == 2)
				{
					return;
				}
				if (_TriggerCondition(PlayerController.Instance.transform.position))
				{
					if (!m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
					{
						_onPlayerEnter();
					}
				}
				else if (m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
				{
					_onPlayerLeave();
				}
			}
		}
	}

	public bool Init(Areatrigger trigger)
	{
		m_inTriggerSet.Clear();
		m_AreaTrigger = trigger;
		InitFromEntity();
		Vector3 position = new Vector3(m_AreaTrigger.x, m_AreaTrigger.y, m_AreaTrigger.z);
		base.gameObject.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, m_AreaTrigger.o, 0f));
		m_Entity.isActive = m_AreaTrigger.isactive == 1;
		m_AutomatComponent = new AutomatScript(m_Entity);
		_boxCollider = this.GetOrAddComponent<BoxCollider>();
		_boxCollider.center = Vector3.zero;
		_boxCollider.size = new Vector3(m_AreaTrigger.radiusx, m_AreaTrigger.radiusy, m_AreaTrigger.radiusz);
		_boxColliderBounds = _boxCollider.bounds;
		_boxCollider.isTrigger = true;
		_boxCollider.enabled = false;
		if (m_AreaTrigger.triggertype == 2)
		{
			_boxCollider.enabled = true;
		}
		bInit = true;
		return true;
	}

	public void SubtractCount()
	{
		m_Entity.count--;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_CanTrigger && other.transform.GetComponent<PlayerController>() != null && !m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			_onPlayerEnter();
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (_CanTrigger && other.transform.GetComponent<PlayerController>() != null && !m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			_onPlayerEnter();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (_CanTrigger && other.transform.GetComponent<PlayerController>() != null && m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			_onPlayerLeave();
		}
	}
}
