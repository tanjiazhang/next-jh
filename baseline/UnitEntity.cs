using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LitJson;
using SweetPotato;
using UnityEngine;

public class UnitEntity
{
	[Flags]
	protected enum NpcFlags : ulong
	{
		None = 0uL,
		InitLoad = 1uL,
		Dead = 2uL,
		CanDead = 4uL,
		LockHp = 8uL,
		HideVictimSfx = 0x10uL,
		HideHpBarByScript = 0x20uL,
		ForceQingJiao = 0x40uL,
		ForceBiDou = 0x80uL,
		ForceZhiDian = 0x100uL,
		NeedSave = 0x200uL,
		PathFinding = 0x400uL,
		InTheInteract = 0x800uL,
		IsKill = 0x1000uL,
		CanInteract = 0x2000uL,
		CompareWithPlayer = 0x4000uL,
		TiaoZhanByPlayer = 0x8000uL,
		RobbedByPlayer = 0x10000uL,
		Revenge = 0x20000uL,
		CanRevenge = 0x40000uL,
		RevengeChangeHaogan = 0x80000uL,
		IsWanZhongGongJiLe = 0x100000uL,
		Following = 0x200000uL,
		EnterChat = 0x400000uL,
		HaveMale = 0x800000uL,
		HaveShiTu = 0x1000000uL,
		MastCanQieCuo = 0x2000000uL,
		MastCanJueDou = 0x4000000uL,
		CannotJueDou = 0x8000000uL,
		CanJoinGrowDeadEvent = 0x10000000uL,
		NotChangeHaogan = 0x20000000uL,
		NotChangeDaode = 0x40000000uL,
		InitCantBeAttack = 0x80000000uL,
		NeedUpdateUnitheadMatk = 0x100000000uL,
		IsTeamFlag = 0x200000000uL,
		IsHSLJNpc = 0x400000000uL,
		IsPlayerTemplate = 0x800000000uL,
		InitComponent = 0x1000000000uL,
		IsZMDBNpc = 0x2000000000uL,
		NeedRandomRefresh = 0x4000000000uL,
		saveMoving = 0x8000000000uL,
		isActive = 0x10000000000uL,
		mbSaveMapPos = 0x20000000000uL,
		m_bNeedSave = 0x40000000000uL
	}

	protected NpcFlags _flags;

	[MemoryInclude(false)]
	public SpawnPointChild spawnPointChild;

	public EntityType m_EntityType = EntityType.P_NPC;

	public long guid;

	[MemoryInclude(false)]
	public LocatableController m_Controller;

	public int saveMapid = 1;

	public Vector3 _savePos = Vector3.zero;

	public float m_DistanceSqr2Player;

	public float m_DistanceUpdateTime;

	public bool activeByScript;

	public float saveAngleY;

	public int m_LoadDis = WorldManager.Instance.loaddis;

	public int m_RemoveDis = WorldManager.Instance.removedis;

	public int m_nLastBlockIndex = -100000;

	public int m_nBlockIndex = -100000;

	public Dictionary<int, string> m_NeedSaveScript = new Dictionary<int, string>();

	public bool mbSaveMapPos
	{
		get
		{
			return GetFlag(NpcFlags.mbSaveMapPos);
		}
		set
		{
			SetFlag(NpcFlags.mbSaveMapPos, value);
		}
	}

	public bool isActive
	{
		get
		{
			return GetFlag(NpcFlags.isActive);
		}
		set
		{
			SetFlag(NpcFlags.isActive, value);
			if (value)
			{
				return;
			}
			if (guid == 1)
			{
				Debuger.LogError("主角被隐藏！");
			}
			if (!WorldManager.Instance.m_Dir.TryGetValue(guid, out var value2))
			{
				return;
			}
			if (value2 != null)
			{
				value2.Sync();
				NpcController npcController = value2 as NpcController;
				if (npcController != null && !npcController.m_MoveComponent.IsNavStop())
				{
					npcController.m_MoveComponent.StopAndSetDes();
				}
			}
			WorldManager.Instance.AddWillRemoveUnitId(guid);
		}
	}

	public Vector3 savePos
	{
		get
		{
			if (mbSaveMapPos)
			{
				return _savePos;
			}
			Vector3 vector = Vector3.zero;
			switch (m_EntityType)
			{
			case EntityType.P_NPC:
				if (this is NpcEntity { m_NpcPrototype: not null } npcEntity)
				{
					vector = ((npcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX) ? ((npcEntity.spawnPointChild == null) ? new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z) : new Vector3(npcEntity.spawnPointChild.x, npcEntity.spawnPointChild.y, npcEntity.spawnPointChild.z)) : new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z));
				}
				break;
			case EntityType.P_TELEPORT:
			{
				teleport_spot infoById2 = teleport_spot.GetInfoById(guid);
				if (infoById2 != null)
				{
					vector = new Vector3(infoById2.x, infoById2.y, infoById2.z);
				}
				break;
			}
			case EntityType.P_TRIGGER:
			{
				Areatrigger infoById = Areatrigger.GetInfoById(guid);
				if (infoById != null)
				{
					vector = new Vector3(infoById.x, infoById.y, infoById.z);
				}
				break;
			}
			}
			if (_savePos != vector)
			{
				_savePos = vector;
				UpdateBlockIndex();
			}
			return _savePos;
		}
		set
		{
			mbSaveMapPos = true;
			_savePos = value;
			UpdateBlockIndex();
		}
	}

	public bool m_bNeedSave
	{
		get
		{
			return GetFlag(NpcFlags.m_bNeedSave);
		}
		set
		{
			SetFlag(NpcFlags.m_bNeedSave, value);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected bool GetFlag(NpcFlags f)
	{
		return (_flags & f) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void SetFlag(NpcFlags f, bool v)
	{
		if (v)
		{
			_flags |= f;
		}
		else
		{
			_flags &= ~f;
		}
	}

	public virtual void Save(JsonWriterWrap subJsonData)
	{
		SaveUnitEntity(subJsonData);
	}

	public void SetUnitEntityActive(bool active)
	{
		isActive = active;
		if (m_Controller != null)
		{
			m_Controller.SetObjectActive(active);
		}
	}

	public UnitEntity()
	{
		isActive = true;
		m_bNeedSave = true;
	}

	~UnitEntity()
	{
	}

	public virtual bool IsNeedSave()
	{
		return m_bNeedSave;
	}

	public void SaveUnitEntity(JsonWriterWrap subJsonData)
	{
		subJsonData.WriteProperty("guid", guid);
		if (m_EntityType != EntityType.P_NPC)
		{
			subJsonData.WriteProperty("type", (int)m_EntityType);
		}
		subJsonData.WriteProperty("isActive", isActive);
		if (activeByScript)
		{
			subJsonData.WriteProperty("activeByScript", v: true);
		}
		if (mbSaveMapPos)
		{
			subJsonData.WriteProperty("mbSaveMapPos", mbSaveMapPos);
			if (saveMapid != 1)
			{
				subJsonData.WriteProperty("saveMapid", saveMapid);
			}
			subJsonData.WriteProperty("savePosx", savePos.x.ToString("F1"));
			subJsonData.WriteProperty("savePosy", savePos.y.ToString("F1"));
			subJsonData.WriteProperty("savePosz", savePos.z.ToString("F1"));
			if (saveAngleY != 0f)
			{
				subJsonData.WriteProperty("saveAngleY", saveAngleY.ToString("F1"));
			}
		}
		if (m_NeedSaveScript.Count() <= 0)
		{
			return;
		}
		foreach (int item in m_NeedSaveScript.Keys.ToList())
		{
			int id = item;
			AutomatScript script = AutomatScriptManager.Instance.GetScript((uint)id, this);
			if (script == null)
			{
				m_NeedSaveScript[item] = "";
			}
			else
			{
				m_NeedSaveScript[item] = script.GetCurrentStateName();
			}
		}
		subJsonData.WritePropertyJson("m_NeedSaveScript", m_NeedSaveScript);
	}

	public virtual void Remove(bool bSaveDeadEntity = true)
	{
	}

	public virtual void Load(JsonData jsonData)
	{
		LoadUnitEntity(jsonData);
	}

	public void UpdateBlockIndex()
	{
		m_nLastBlockIndex = m_nBlockIndex;
		m_nBlockIndex = Tools.GetBlockIndexByPos(_savePos);
		if (WorldManager.Instance.HasEntity(guid) && m_nBlockIndex != m_nLastBlockIndex)
		{
			WorldManager.Instance.ChangeEntityBlock(this);
		}
	}

	public void UpdateBlockIndex(Vector3 pos)
	{
		m_nLastBlockIndex = m_nBlockIndex;
		m_nBlockIndex = Tools.GetBlockIndexByPos(pos);
		if (WorldManager.Instance.HasEntity(guid) && m_nBlockIndex != m_nLastBlockIndex)
		{
			WorldManager.Instance.ChangeEntityBlock(this);
		}
	}

	public void LoadUnitEntity(JsonData jsonData)
	{
		guid = (long)jsonData["guid"];
		if (jsonData.ContainsKey("type"))
		{
			m_EntityType = (EntityType)(int)jsonData["type"];
		}
		if (jsonData.ContainsKey("isActive"))
		{
			isActive = (bool)jsonData["isActive"];
		}
		if (jsonData.ContainsKey("activeByScript"))
		{
			activeByScript = true;
		}
		if (jsonData.ContainsKey("mbSaveMapPos"))
		{
			mbSaveMapPos = (bool)jsonData["mbSaveMapPos"];
			if (jsonData.ContainsKey("saveMapid"))
			{
				saveMapid = (int)jsonData["saveMapid"];
			}
			savePos = new Vector3(float.Parse(jsonData["savePosx"].ToString()), float.Parse(jsonData["savePosy"].ToString()), float.Parse(jsonData["savePosz"].ToString()));
			if (jsonData.ContainsKey("saveAngleY"))
			{
				saveAngleY = float.Parse(jsonData["saveAngleY"].ToString());
			}
		}
		if (jsonData.ContainsKey("m_NeedSaveScript"))
		{
			m_NeedSaveScript = JsonMapper.ToObject<Dictionary<int, string>>(jsonData["m_NeedSaveScript"].ToString());
		}
	}
}
