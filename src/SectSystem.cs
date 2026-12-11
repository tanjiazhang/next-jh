using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;

public class SectSystem : Singleton<SectSystem>
{
	public Dictionary<int, List<long>> m_SectMember = new Dictionary<int, List<long>>();

	public static Dictionary<int, long> m_SectNpc = new Dictionary<int, long>();

	public void ModifySectMember(int sectid, NpcEntity entity, bool showMsg = true)
	{
		if (entity == null)
		{
			return;
		}
		if (!m_SectMember.ContainsKey(sectid))
		{
			m_SectMember.Add(sectid, new List<long>());
		}
		int sectid2 = entity.sectid;
		if (sectid != sectid2)
		{
			if (!m_SectMember.ContainsKey(sectid2))
			{
				m_SectMember.Add(sectid2, new List<long>());
			}
			if (m_SectMember[sectid2].Contains(entity.guid))
			{
				m_SectMember[sectid2].Remove(entity.guid);
			}
			entity.RefreshExtralAttr(isAdd: false);
			entity.sectid = sectid;
			entity.RefreshExtralAttr(isAdd: true);
			entity.m_AttriManager.SetDirty();
		}
		if (!m_SectMember[sectid].Contains(entity.guid))
		{
			m_SectMember[sectid].Add(entity.guid);
		}
		if (!WorldManager.Instance.IsPlayer(entity.guid))
		{
			return;
		}
		if (sectid2 != sectid)
		{
			if (sectid2 == 0)
			{
				DebugManager.ExDebugLogWarningFormat("主角加入{0}, 江湖纷争由此开始！", MenPai.GetInfoById(sectid));
			}
			else if (sectid == 0)
			{
				DebugManager.ExDebugLogWarningFormat("主角退出{0}, 终是厌倦江湖，成为江湖散人！", MenPai.GetInfoById(sectid2));
			}
			else
			{
				DebugManager.ExDebugLogWarningFormat("主角退出{0}，加入{1}", MenPai.GetInfoById(sectid2), MenPai.GetInfoById(sectid));
			}
			ModifySectEnemyFriendHaoganToPlayer(sectid, jion: false, showMsg);
		}
		ModifySectEnemyFriendHaoganToPlayer(sectid, jion: true, showMsg);
	}

	private void ModifySectEnemyFriendHaoganToPlayer(int sectid, bool jion, bool showMsg = true)
	{
		int num = RelationShipManager.FRIEND_HAOGAN_VALUE / 2;
		num = (jion ? num : (-num));
		if (MenPai.m_SectRelationEnemy.TryGetValue(sectid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (m_SectMember.TryGetValue(value[i], out var value2))
				{
					for (int j = 0; j < value2.Count; j++)
					{
						RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, value2[j], -num, modifyDirectly: false, showMsg);
					}
				}
			}
		}
		if (!MenPai.m_SectRelationFriend.TryGetValue(sectid, out var value3))
		{
			return;
		}
		for (int k = 0; k < value3.Count; k++)
		{
			if (m_SectMember.TryGetValue(value3[k], out var value4))
			{
				for (int l = 0; l < value4.Count; l++)
				{
					RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, value4[l], num, modifyDirectly: false, showMsg);
				}
			}
		}
	}

	private void ModifySectHaoganAfterEntityInitWhenFirstGame()
	{
		long guid = WorldManager.Instance.m_PlayerEntity.guid;
		int sectid = WorldManager.Instance.m_PlayerEntity.sectid;
		List<long> value2;
		if (MenPai.m_SectRelationEnemy.TryGetValue(sectid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (m_SectMember.TryGetValue(value[i], out value2))
				{
					RelationShipManager.Instance.ModifyHaoganValue(guid, value2[i], RelationShipManager.ENEMY_HAOGAN_VALUE / 2, modifyDirectly: false, showmsg: false);
				}
			}
		}
		if (!MenPai.m_SectRelationFriend.TryGetValue(sectid, out value))
		{
			return;
		}
		for (int j = 0; j < value.Count; j++)
		{
			if (m_SectMember.TryGetValue(value[j], out value2))
			{
				RelationShipManager.Instance.ModifyHaoganValue(guid, value2[j], RelationShipManager.FRIEND_HAOGAN_VALUE / 2, modifyDirectly: false, showmsg: false);
			}
		}
	}

	public void AddSectMemberToSectSystemWhenFirstGame()
	{
		foreach (UnitEntity value in WorldManager.Instance.GetEntityDir().Values)
		{
			if (value is NpcEntity && value.guid != WorldManager.Instance.m_PlayerEntity.guid)
			{
				NpcEntity npcEntity = value as NpcEntity;
				ModifySectMember(npcEntity.sectid, npcEntity, showMsg: false);
			}
		}
		ModifySectHaoganAfterEntityInitWhenFirstGame();
	}

	public int GetSectHaoganToPlayer(int sectid)
	{
		return Singleton<MenPaiManager>.Instance.GetMenPaiEntity(sectid)?.GetMenPaiHaoGan(1L) ?? 0;
	}

	public void ModifySetctHaoganToPlayer(int sectid, int value)
	{
		if (Singleton<MenPaiManager>.Instance.GetMenPaiEntity(sectid) != null)
		{
			Singleton<MenPaiManager>.Instance.NpcAddMenPaiHaoGan(PlayerController.Instance.guid, sectid, value);
		}
	}

	public int GetEntitySectID(long guid)
	{
		if (WorldManager.Instance.IsPlayer(guid))
		{
			return WorldManager.Instance.m_PlayerEntity.sectid;
		}
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			return npcEntity.sectid;
		}
		return 0;
	}

	public string GetEntitySectName(long guid)
	{
		int entitySectID = GetEntitySectID(guid);
		MenPai infoById = MenPai.GetInfoById(entitySectID);
		if (infoById != null && entitySectID > 0)
		{
			return infoById.name;
		}
		return "无";
	}

	public string GetSectName(int sectId)
	{
		MenPai infoById = MenPai.GetInfoById(sectId);
		if (infoById != null && sectId > 0)
		{
			return infoById.name;
		}
		return "无";
	}

	public List<long> GetEnemySectMember(long guid)
	{
		int entitySectID = GetEntitySectID(guid);
		List<long> list = new List<long>();
		string[] array = MenPai.GetInfoById(entitySectID).didui.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var result) || !m_SectMember.TryGetValue(result, out var value))
			{
				continue;
			}
			for (int j = 0; j < value.Count; j++)
			{
				if (!list.Contains(value[j]))
				{
					list.Add(value[j]);
				}
			}
		}
		return list;
	}

	public List<int> GetEnemySectIds(long guid)
	{
		int entitySectID = GetEntitySectID(guid);
		List<int> list = new List<int>();
		string[] array = MenPai.GetInfoById(entitySectID).didui.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public List<ushort> GetEntityFeiHaoYouSectIds(long guid)
	{
		int entitySectID = GetEntitySectID(guid);
		new List<ushort>();
		MenPai infoById = MenPai.GetInfoById(entitySectID);
		List<int> haoyouIds = (from e in infoById.haoyou.Split("|")
			select int.Parse(e)).ToList();
		return (from e in MenPai.mTemplateList
			where !string.IsNullOrEmpty(e.Value.name) && !haoyouIds.Contains(e.Value.sectid)
			select e.Value.sectid).ToList();
	}

	public List<long> GetSectMember(int sectid)
	{
		if (m_SectMember.TryGetValue(sectid, out var value))
		{
			return value;
		}
		return new List<long>();
	}

	public void CheckNpcExist(int sectid)
	{
		List<long> sectMember = GetSectMember(sectid);
		if (sectMember.Count <= 0)
		{
			return;
		}
		for (int num = sectMember.Count - 1; num >= 0; num--)
		{
			if (WorldManager.Instance.GetEntity(sectMember[num]) == null)
			{
				sectMember.RemoveAt(num);
			}
		}
	}

	public void Save(JsonWriterWrap json)
	{
		json.WritePropertyJson("m_SectMember", m_SectMember);
	}

	public void Load(JsonData json)
	{
		if (json.ContainsKey("m_SectMember"))
		{
			m_SectMember = JsonMapper.ToObject<Dictionary<int, List<long>>>(json["m_SectMember"].ToString());
		}
	}

	public void MovePlayerHaoGanToMenPaiEntity()
	{
		foreach (KeyValuePair<int, long> item in m_SectNpc)
		{
			if (GetSectHaoganToPlayer(item.Key) != 0)
			{
				RelationShipManager.Instance.ModifyHaoganValue(1L, item.Value, 0);
			}
		}
	}
}
