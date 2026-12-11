using System.Collections.Generic;

namespace SweetPotato;

public class NpcAttriDynamic
{
	public class JingMailData
	{
		public JingMaiDataType jingmaiType;

		public int[] jingmaiValue;
	}

	public enum JingMaiDataType
	{
		RandomJingMaiTiao = 1,
		JingMaiTiao,
		JingMaiNode
	}

	public static Dictionary<long, NpcAttriDynamic> mTemplateList = new Dictionary<long, NpcAttriDynamic>();

	public static Dictionary<long, NpcAttriDynamic> mTemplateListSpecialNpc = new Dictionary<long, NpcAttriDynamic>();

	public static Dictionary<short, Dictionary<sbyte, Dictionary<sbyte, NpcAttriDynamic>>> Dir = new Dictionary<short, Dictionary<sbyte, Dictionary<sbyte, NpcAttriDynamic>>>();

	public long id;

	public long npcProtoId;

	public short menpaiId;

	public sbyte liupai;

	public sbyte jingjielevel;

	public short dynamicInt;

	public sbyte attrrijingjie;

	public JingMailData jingmaiNormal;

	public JingMailData jingmaiWuZang;

	private KeyValuePair[] extral;

	public sbyte characterlineFlag;

	private KeyValuePair[] baseVal;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 2000000;

	private static Dictionary<AttriType, int> extralValueDir = new Dictionary<AttriType, int>();

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "npc_attri_dynamic", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void Clear()
	{
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcAttriDynamic npcAttriDynamic = new NpcAttriDynamic();
		int num = 0;
		long.TryParse(array[num++], out npcAttriDynamic.id);
		DataMgr.ConditionMakeInt64(modId, ref npcAttriDynamic.id, IsModReserve);
		long.TryParse(array[num++], out npcAttriDynamic.npcProtoId);
		DataMgr.ConditionMakeInt64(modId, ref npcAttriDynamic.npcProtoId, NpcPrototype.IsModReserve);
		short.TryParse(array[num++], out npcAttriDynamic.menpaiId);
		sbyte.TryParse(array[num++], out npcAttriDynamic.liupai);
		sbyte.TryParse(array[num++], out npcAttriDynamic.jingjielevel);
		short.TryParse(array[num++], out npcAttriDynamic.dynamicInt);
		sbyte.TryParse(array[num++], out npcAttriDynamic.attrrijingjie);
		npcAttriDynamic.jingmaiNormal = ParseJingmai(array[num++]);
		npcAttriDynamic.jingmaiWuZang = ParseJingmai(array[num++]);
		npcAttriDynamic.extral = ParseExtral(array[num++]);
		string text = StringPool.InternZero(array[num++]);
		npcAttriDynamic.characterlineFlag = 0;
		string[] array2 = text.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				npcAttriDynamic.characterlineFlag |= result;
			}
		}
		if (!AppGame.Instance.stripCharacterLineData || npcAttriDynamic.characterlineFlag == 0 || (npcAttriDynamic.characterlineFlag & WorldManager.Instance.GetCharacterLine()) != 0)
		{
			if (num < array.Length)
			{
				npcAttriDynamic.baseVal = ParseExtral(array[num++]);
			}
			AddPrototype(npcAttriDynamic);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateListSpecialNpc);
	}

	public static void AddPrototype(NpcAttriDynamic item)
	{
		mTemplateList[item.id] = item;
		if (item.npcProtoId != 0L)
		{
			if (!mTemplateListSpecialNpc.ContainsKey(item.npcProtoId))
			{
				mTemplateListSpecialNpc.Add(item.npcProtoId, item);
			}
		}
		else if (item.menpaiId != 0)
		{
			if (!Dir.ContainsKey(item.menpaiId))
			{
				Dir.Add(item.menpaiId, new Dictionary<sbyte, Dictionary<sbyte, NpcAttriDynamic>>());
			}
			if (!Dir[item.menpaiId].ContainsKey(item.liupai))
			{
				Dir[item.menpaiId].Add(item.liupai, new Dictionary<sbyte, NpcAttriDynamic>());
			}
			if (!Dir[item.menpaiId][item.liupai].ContainsKey(item.jingjielevel))
			{
				Dir[item.menpaiId][item.liupai].Add(item.jingjielevel, item);
			}
			else
			{
				Dir[item.menpaiId][item.liupai][item.jingjielevel] = item;
			}
		}
	}

	public static void ClearData()
	{
		List<NpcAttriDynamic> list = new List<NpcAttriDynamic>();
		foreach (KeyValuePair<long, NpcAttriDynamic> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Value);
			}
		}
		DataMgr.Clear(typeof(NpcAttriDynamic));
		foreach (NpcAttriDynamic item in list)
		{
			AddPrototype(item);
		}
	}

	private static JingMailData ParseJingmai(string target)
	{
		if (Tools.IsStrAvailable(target))
		{
			string[] array = target.Split('|');
			if (array.Length == 2)
			{
				JingMailData jingMailData = new JingMailData();
				int result = 0;
				int.TryParse(array[0], out result);
				jingMailData.jingmaiType = (JingMaiDataType)result;
				jingMailData.jingmaiValue = Tools.SplitToIntArray(array[1], '&');
				return jingMailData;
			}
		}
		return null;
	}

	public static KeyValuePair[] ParseExtral(string target)
	{
		if (Tools.IsStrAvailable(target))
		{
			string[] array = target.Split('&');
			if (array.Length != 0)
			{
				KeyValuePair[] array2 = new KeyValuePair[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					string[] array3 = array[i].Split("|");
					KeyValuePair keyValuePair = new KeyValuePair();
					int.TryParse(array3[0], out keyValuePair.key);
					int.TryParse(array3[1], out keyValuePair.value);
					array2[i] = keyValuePair;
				}
				return array2;
			}
		}
		return null;
	}

	public static Dictionary<AttriType, int> GetExtralValueDir(NpcAttriDynamic npcAttr, NpcEntity npcEntity = null)
	{
		extralValueDir.Clear();
		if (npcAttr == null)
		{
			return extralValueDir;
		}
		KeyValuePair[] array = npcAttr?.extral;
		KeyValuePair[] array2 = npcAttr?.baseVal;
		KeyValuePair[] array3 = null;
		if (npcEntity != null && npcEntity.m_SpellManager != null)
		{
			array3 = NpcAttriDynamicExtralTemplete.GetExtral((int)npcEntity.m_SpellManager.curTaoluType, npcEntity.jingjieGangLevel);
		}
		if (array != null)
		{
			KeyValuePair[] array4 = array;
			foreach (KeyValuePair keyValuePair in array4)
			{
				AttriType key = (AttriType)keyValuePair.key;
				int num = (int)((float)npcAttr.dynamicInt / 10000f * (float)keyValuePair.value);
				if (!extralValueDir.ContainsKey(key))
				{
					extralValueDir.Add(key, num);
				}
				else
				{
					extralValueDir[key] += num;
				}
			}
		}
		if (array2 != null)
		{
			KeyValuePair[] array4 = array2;
			foreach (KeyValuePair keyValuePair2 in array4)
			{
				AttriType key2 = (AttriType)keyValuePair2.key;
				if (!extralValueDir.ContainsKey(key2))
				{
					extralValueDir.Add(key2, keyValuePair2.value);
				}
				else
				{
					extralValueDir[key2] += keyValuePair2.value;
				}
			}
		}
		if (array3 != null)
		{
			KeyValuePair[] array4 = array3;
			foreach (KeyValuePair keyValuePair3 in array4)
			{
				AttriType key3 = (AttriType)keyValuePair3.key;
				int num2 = (int)((float)npcAttr.dynamicInt / 10000f * (float)keyValuePair3.value);
				if (!extralValueDir.ContainsKey(key3))
				{
					extralValueDir.Add(key3, num2);
				}
				else
				{
					extralValueDir[key3] += num2;
				}
			}
		}
		return extralValueDir;
	}

	public static NpcAttriDynamic GetInfo(NpcEntity npcEntity = null)
	{
		NpcAttriDynamic value = null;
		if (npcEntity != null && !mTemplateListSpecialNpc.TryGetValue(npcEntity.protoGuid, out value))
		{
			MenPaiRdm infoById = MenPaiRdm.GetInfoById(npcEntity.genreid);
			if (infoById != null)
			{
				short key = (short)npcEntity.sectid;
				if (Dir.TryGetValue(key, out var value2) && value2.TryGetValue(infoById.genre, out var value3) && !value3.TryGetValue(npcEntity.jingjieGangLevel, out value))
				{
				}
			}
			else if (npcEntity.genreid != 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("menpairdm不存在genreid为{0}的数据,npcEntity:{1}", npcEntity.genreid, npcEntity.guid);
			}
		}
		return value;
	}

	public static NpcAttriDynamic GetInfoSpecial(NpcEntity npcEntity = null)
	{
		NpcAttriDynamic result = null;
		if (npcEntity != null && mTemplateListSpecialNpc.ContainsKey(npcEntity.protoGuid))
		{
			result = mTemplateListSpecialNpc[npcEntity.protoGuid];
		}
		return result;
	}
}
