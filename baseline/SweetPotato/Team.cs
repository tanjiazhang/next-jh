using System.Collections;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class Team
{
	public List<long> allHeroinIdList = new List<long>();

	private bool mbManualDefined;

	private List<long> m_AllManualPlayerList = new List<long>();

	public int m_questFollowNpc;

	private long m_followNpc;

	private List<long> m_MainPlayers = new List<long>();

	private List<long> m_NormalPlayers = new List<long>();

	private List<long> m_FollowNpcs = new List<long>();

	private float m_LastUpdateTime;

	public Team(long ownid)
	{
		AddMainPlayer(ownid);
	}

	public void ManageUpdate()
	{
		if (Time.time - m_LastUpdateTime > 1f)
		{
			m_LastUpdateTime = Time.time;
			ResetFollowPlayerNpc();
		}
	}

	public void ResetFollowPlayerNpc()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		Vector3 position = PlayerController.Instance.Position;
		foreach (long followNpc in m_FollowNpcs)
		{
			if (WorldManager.Instance.GetEntity(followNpc) is NpcEntity npcEntity)
			{
				if (npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_DistanceSqr2Player >= 100f)
				{
					npcEntity.m_UnitController.SetPosition(position);
				}
				else if (Vector3.Distance(npcEntity.savePos, position) > 10f)
				{
					npcEntity.savePos = position;
				}
			}
		}
	}

	public void AddFollowPlayerNpc(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return;
		}
		if (!m_FollowNpcs.Contains(guid))
		{
			m_FollowNpcs.Add(guid);
		}
		if (npcEntity.m_UnitController != null)
		{
			NpcController npcController = npcEntity.m_UnitController as NpcController;
			if (npcController != null)
			{
				npcController.FollowNpc(1L);
				if (npcEntity.IsAnimal())
				{
					Tools.ShowItemUsedPop(LocalString.xunhua);
				}
			}
		}
		else if (npcEntity.m_UnitController == null)
		{
			npcEntity.savePos = PlayerController.Instance.transform.position;
		}
	}

	public void RemoveFollowPlayerNpc(long guid, bool resetNpcToDBpos = true)
	{
		if (m_FollowNpcs.Contains(guid) && WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			npcEntity.FollowNpc(1L, follow: false);
			if (resetNpcToDBpos)
			{
				FollowerLeavePlayerAndSetPosToDbPos(guid);
			}
			m_FollowNpcs.Remove(guid);
		}
	}

	private void FollowerLeavePlayerAndSetPosToDbPos(long guid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		if (npcEntity == null)
		{
			return;
		}
		NpcPrototype npcPrototype = npcEntity.m_NpcPrototype;
		Vector3 dbpos = new Vector3(npcPrototype.x, npcPrototype.y, npcPrototype.z);
		if (npcEntity.m_UnitController != null)
		{
			npcEntity.m_UnitController.AutoFindWay(dbpos, 0f, 0f, delegate
			{
				npcEntity.m_UnitController?.SetPosition(dbpos, findFhy: false, savePos: true);
				npcEntity.savePos = dbpos;
			});
		}
		else
		{
			npcEntity.savePos = dbpos;
		}
	}

	public bool IsFollowPlayer(long guid)
	{
		if (m_FollowNpcs.Contains(guid))
		{
			return true;
		}
		return false;
	}

	public void WaitForCheckAndRemoveChongWu(HashSet<int> chongwuType)
	{
		if (chongwuType != null)
		{
			AppGame.Instance.StartCoroutine(WaitForCheckAndRemoveChongWuIE(chongwuType));
		}
	}

	private IEnumerator WaitForCheckAndRemoveChongWuIE(HashSet<int> chongwuType)
	{
		yield return null;
		yield return null;
		CheckAndRemoveChongWu(chongwuType);
	}

	public void CheckAndRemoveChongWu(HashSet<int> chongwuType)
	{
		List<long> list = new List<long>();
		foreach (long followNpc in m_FollowNpcs)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(followNpc) as NpcEntity;
			bool flag = true;
			if (npcEntity != null && npcEntity.IsChongWu() && chongwuType.Contains(npcEntity.m_NpcChongWuPrototype.chongWuSubType))
			{
				flag = false;
			}
			if (flag)
			{
				list.Add(followNpc);
			}
		}
		foreach (long item in list)
		{
			RemoveFollowPlayerNpc(item);
		}
	}

	public List<long> GetAllFollowers()
	{
		return m_FollowNpcs;
	}

	private void AddMainPlayer(long guid)
	{
		if (!m_MainPlayers.Contains(guid))
		{
			m_MainPlayers.Add(guid);
		}
		if (mbManualDefined && !m_AllManualPlayerList.Contains(guid))
		{
			m_AllManualPlayerList.Add(guid);
		}
	}

	private void RemoveMainPlayer(long guid)
	{
		if (m_MainPlayers.Contains(guid))
		{
			m_MainPlayers.Remove(guid);
			if (mbManualDefined && m_AllManualPlayerList.Contains(guid))
			{
				m_AllManualPlayerList.Remove(guid);
			}
		}
	}

	private void AddNormalPlayer(long guid)
	{
		if (!m_NormalPlayers.Contains(guid))
		{
			m_NormalPlayers.Add(guid);
		}
		if (mbManualDefined && !m_AllManualPlayerList.Contains(guid))
		{
			m_AllManualPlayerList.Add(guid);
		}
	}

	private void RemoveNormalPlayer(long guid)
	{
		if (m_NormalPlayers.Contains(guid))
		{
			m_NormalPlayers.Remove(guid);
			if (mbManualDefined && m_AllManualPlayerList.Contains(guid))
			{
				m_AllManualPlayerList.Remove(guid);
			}
		}
	}

	public List<long> GetPlayers()
	{
		List<long> list = new List<long>();
		if (mbManualDefined)
		{
			foreach (long allManualPlayer in m_AllManualPlayerList)
			{
				list.Add(allManualPlayer);
			}
		}
		else
		{
			foreach (long mainPlayer in m_MainPlayers)
			{
				list.Add(mainPlayer);
			}
			foreach (long normalPlayer in m_NormalPlayers)
			{
				list.Add(normalPlayer);
			}
		}
		return list;
	}

	public List<long> GetAllRelativeGuid()
	{
		List<long> players = GetPlayers();
		if (NpcPrototype.GetInfoById(m_questFollowNpc) != null && !players.Contains(m_questFollowNpc))
		{
			players.Add(m_questFollowNpc);
		}
		return players;
	}

	public bool CanBeExchangePre(long guid)
	{
		List<long> players = GetPlayers();
		if (players.Count <= 0)
		{
			return false;
		}
		return players.IndexOf(guid) > 0;
	}

	public bool ExchangePre(long guid)
	{
		if (!mbManualDefined)
		{
			m_AllManualPlayerList = GetPlayers();
			mbManualDefined = true;
		}
		if (!CanBeExchangePre(guid))
		{
			return false;
		}
		int num = m_AllManualPlayerList.IndexOf(guid);
		long value = m_AllManualPlayerList[num - 1];
		m_AllManualPlayerList[num - 1] = guid;
		m_AllManualPlayerList[num] = value;
		return true;
	}

	public bool CanBeExchangeNext(long guid)
	{
		List<long> players = GetPlayers();
		if (players.Count <= 0)
		{
			return false;
		}
		if (players.IndexOf(guid) >= 0)
		{
			return players.IndexOf(guid) < players.Count - 1;
		}
		return false;
	}

	public bool ExchangeNext(long guid)
	{
		if (!mbManualDefined)
		{
			m_AllManualPlayerList = GetPlayers();
			mbManualDefined = true;
		}
		if (!CanBeExchangeNext(guid))
		{
			return false;
		}
		int num = m_AllManualPlayerList.IndexOf(guid);
		long value = m_AllManualPlayerList[num + 1];
		m_AllManualPlayerList[num + 1] = guid;
		m_AllManualPlayerList[num] = value;
		return true;
	}

	private bool IsMainPlayer(long guid)
	{
		if (!WorldManager.Instance.IsPlayer(guid))
		{
			return allHeroinIdList.Contains(guid);
		}
		return true;
	}

	public long GetFollowNpc()
	{
		return m_followNpc;
	}

	public void ResetFollowPos()
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_questFollowNpc, needCreate: true);
		if ((bool)unit)
		{
			NpcController npcController = unit as NpcController;
			if (npcController != null && npcController.m_NpcFollowComponent != null)
			{
				npcController.m_NpcFollowComponent.CalFollowPos();
			}
		}
		unit = WorldManager.Instance.GetUnit(m_followNpc, needCreate: true);
		if ((bool)unit)
		{
			NpcController npcController2 = unit as NpcController;
			if (npcController2 != null && npcController2.m_NpcFollowComponent != null)
			{
				npcController2.m_NpcFollowComponent.CalFollowPos();
			}
		}
	}

	public void HideFollow()
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_followNpc);
		if (unit != null)
		{
			(unit as NpcController).SetObjectActive(active: false);
		}
		unit = WorldManager.Instance.GetUnit(m_questFollowNpc);
		if (unit != null)
		{
			(unit as NpcController).SetObjectActive(active: false);
		}
	}

	public void ShowFollow()
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_followNpc);
		if (unit != null)
		{
			NpcController npcController = unit as NpcController;
			unit.m_MeshComponent.SetObjectActive(state: true);
			if (npcController != null)
			{
				npcController.m_NpcFollowComponent.Follow();
				npcController.m_AnimationComponent.ReInit();
			}
		}
		unit = WorldManager.Instance.GetUnit(m_questFollowNpc);
		if (unit != null)
		{
			NpcController npcController2 = unit as NpcController;
			unit.m_MeshComponent.SetObjectActive(state: true);
			if (npcController2 != null)
			{
				npcController2.m_NpcFollowComponent.Follow();
				npcController2.m_AnimationComponent.ReInit();
			}
		}
	}

	public void PickQuestFollwNpc(int id)
	{
	}

	public void SetQuestFollowNpc(int id)
	{
	}

	public bool IsInTrail(long id)
	{
		if (id == 0L)
		{
			return false;
		}
		bool flag = false;
		if (IsMainPlayer(id))
		{
			flag = m_MainPlayers.Contains(id);
		}
		else
		{
			flag = m_NormalPlayers.Contains(id);
			if (id == m_questFollowNpc)
			{
				flag = true;
			}
		}
		return flag;
	}

	public bool AddPlayer(long id, bool mbLimitedByMax = true)
	{
		if (WorldManager.Instance.IsPlayer(id))
		{
			AddMainPlayer(id);
			return true;
		}
		if (NpcPrototype.GetInfoById(id) == null)
		{
			return false;
		}
		if (m_NormalPlayers.Contains(id) || m_MainPlayers.Contains(id))
		{
			return false;
		}
		if (IsMainPlayer(id))
		{
			AddMainPlayer(id);
		}
		else
		{
			AddNormalPlayer(id);
		}
		MiniMapTable.Instance.ShowLocatable(id, isShow: false);
		NpcController npcController = WorldManager.Instance.GetUnit(id, needCreate: true) as NpcController;
		if (npcController != null)
		{
			npcController.SetObjectActive(active: false);
		}
		if (m_followNpc == 0L)
		{
			Follow(id);
		}
		return true;
	}

	public int GetTeamMember()
	{
		return m_NormalPlayers.Count;
	}

	public void SetMoveDis(bool findway, Vector3 targetpos, float speed = 0f)
	{
	}

	public void MoveFollower(int id, bool findway, Vector3 targetpos, float speed = 0f)
	{
		if (speed == 0f)
		{
			speed = PlayerController.Instance.m_MoveComponent.speed;
		}
		_ = 3f;
		new List<Vector3>();
		if (WorldManager.Instance.m_Dir.TryGetValue(id, out var value))
		{
			NpcController npcController = value as NpcController;
			if (npcController != null)
			{
				Vector3 position = PlayerController.Instance.transform.position;
				npcController.AutoFindWay(position);
			}
		}
	}

	public void PauseFollow()
	{
		if (m_followNpc != 0L)
		{
			NpcController npc = WorldManager.Instance.GetNpc(m_followNpc);
			if (npc != null)
			{
				npc.SetObjectActive(active: false);
			}
		}
	}

	public void ResumeFollow()
	{
		if (m_followNpc != 0L && WorldManager.Instance.m_Dir.TryGetValue(m_followNpc, out var value))
		{
			value.m_MeshComponent.SetObjectActive(state: true);
		}
	}

	public void Follow(long id)
	{
		CancelNpcFollow();
		m_followNpc = id;
		ResetFollowPos();
		UnitController unit = WorldManager.Instance.GetUnit(id, needCreate: true);
		if ((bool)unit)
		{
			NpcController npcController = unit as NpcController;
			unit.m_MeshComponent.SetObjectActive(state: true);
			if (npcController != null)
			{
				npcController.m_NpcFollowComponent.Follow();
			}
		}
	}

	public void CancelNpcFollow()
	{
		if (m_followNpc != 0L)
		{
			NpcController npcController = WorldManager.Instance.GetUnit(m_followNpc, needCreate: true) as NpcController;
			if (npcController != null)
			{
				npcController.SetObjectActive(active: false);
				npcController.m_NpcFollowComponent.UnFollow();
			}
			m_followNpc = 0L;
		}
	}

	public void ShowFollowNpc(bool mbShow)
	{
		if (m_followNpc == 0L)
		{
			return;
		}
		NpcController npcController = WorldManager.Instance.GetUnit(m_followNpc, needCreate: true) as NpcController;
		if (!(npcController == null))
		{
			npcController.SetObjectActive(mbShow);
			if (mbShow)
			{
				npcController.m_AnimationComponent.ReInit();
			}
		}
	}

	public void ShowQuestFollowNpc(bool mbShow)
	{
		if (m_questFollowNpc == 0)
		{
			return;
		}
		NpcController npcController = WorldManager.Instance.GetUnit(m_questFollowNpc, needCreate: true) as NpcController;
		if (!(npcController == null))
		{
			npcController.SetObjectActive(mbShow);
			if (mbShow)
			{
				npcController.m_AnimationComponent.ReInit();
			}
		}
	}

	public bool HavePlayer(long id)
	{
		if (IsMainPlayer(id))
		{
			return m_MainPlayers.Contains(id);
		}
		return m_NormalPlayers.Contains(id);
	}

	public void RemovePlayer(long id)
	{
		if (IsMainPlayer(id))
		{
			RemoveMainPlayer(id);
		}
		else
		{
			RemoveNormalPlayer(id);
		}
		WorldManager.Instance.FindEntityInDir(id);
		NpcController npc = WorldManager.Instance.GetNpc(id);
		if (npc != null)
		{
			npc.SetObjectActive(active: true);
			npc.m_NpcFollowComponent?.UnFollow();
		}
		if (m_followNpc == id)
		{
			m_followNpc = 0L;
			ResetFollowPos();
		}
		if (WorldManager.Instance.IsHireNpc(id))
		{
			LocatableController controller = WorldManager.Instance.GetController(id);
			if (controller != null)
			{
				controller.m_MeshComponent.SetObjectActive(state: false);
			}
			WorldManager.Instance.m_Dir.Remove(id);
		}
		else if (npc != null && npc.m_Entity.saveMapid != WorldManager.Instance.m_CurMapinfo.id)
		{
			WorldManager.Instance.RemoveObject(id);
		}
	}

	public int GetTeamFightPower()
	{
		return 0;
	}

	public void Load(JsonData data)
	{
		m_MainPlayers.Clear();
		m_NormalPlayers.Clear();
		m_AllManualPlayerList.Clear();
		m_FollowNpcs.Clear();
		if (data.ContainsKey("m_Team"))
		{
			JsonData jsonData = data["m_Team"];
			if (jsonData.ContainsKey("m_MainPlayers"))
			{
				m_MainPlayers = JsonMapper.ToObject<List<long>>(jsonData["m_MainPlayers"].ToString());
			}
			if (jsonData.ContainsKey("m_NormalPlayers"))
			{
				m_NormalPlayers = JsonMapper.ToObject<List<long>>(jsonData["m_NormalPlayers"].ToString());
			}
			if (jsonData.ContainsKey("m_AllManualPlayerList"))
			{
				m_AllManualPlayerList = JsonMapper.ToObject<List<long>>(jsonData["m_AllManualPlayerList"].ToString());
			}
			if (jsonData.ContainsKey("m_FollowNpcs"))
			{
				m_FollowNpcs = JsonMapper.ToObject<List<long>>(jsonData["m_FollowNpcs"].ToString());
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_Team");
		jsonWriterWrap.WriteObjectStart();
		if (m_MainPlayers.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_MainPlayers", m_MainPlayers);
		}
		if (m_NormalPlayers.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_NormalPlayers", m_NormalPlayers);
		}
		if (m_AllManualPlayerList.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_AllManualPlayerList", m_AllManualPlayerList);
		}
		if (m_FollowNpcs.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_FollowNpcs", m_FollowNpcs);
		}
		jsonWriterWrap.WriteEndObject();
	}
}
