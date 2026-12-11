using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class ConditionPrototype : UIItemData
{
	public static Dictionary<long, ConditionPrototype> mTemplateList = new Dictionary<long, ConditionPrototype>();

	public static Dictionary<long, List<ConditionPrototype>> QuestConditionProtoGroups = new Dictionary<long, List<ConditionPrototype>>();

	public static Dictionary<int, List<string>> AchievedConditionTatgets = new Dictionary<int, List<string>>();

	public static List<long> achievedconditions = new List<long>();

	public static List<long> canShowDynamicConds = new List<long>();

	public static List<long> closedDynamicConds = new List<long>();

	public HashSet<long> refQuests = new HashSet<long>();

	private static Dictionary<long, bool> mTemplateList_isDoingAchivedDialogue = new Dictionary<long, bool>();

	public long id;

	public conditiontype type;

	public bool necessary;

	private string conditionStr;

	public long groupid;

	public long desc;

	private long dialogid;

	public List<long> lastCondIdList = new List<long>();

	private long script;

	public int[] uncompletedialog;

	public Dictionary<long, int> deleteItemDic = new Dictionary<long, int>();

	public Vector3 sourcePos;

	public Dictionary<long, int> addItemDic = new Dictionary<long, int>();

	public long lootgroupId;

	public string modattri;

	public AttriMod attris;

	public int conditionShowAnimId;

	public string desc1;

	public AnswerConditions[] showCondition;

	public int qiyuForceFinish;

	public int notShowWinOrKillFinishedAnim;

	public int autoShiQu;

	public bool kunnanTiShi;

	public int actionOrder;

	public long conditionscriptid;

	public string[] scriptParam = new string[11];

	public int m_NewConditionTag;

	public List<NewCondDef> m_NewConditions = new List<NewCondDef>();

	public int m_NewCondCheckType;

	private bool isDoingAnim;

	private bool isWaitKunnanXuanZe;

	private bool kunnanxuanzeResult;

	private bool waitLeavePos;

	public ConditionProtoData conditionData;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 10200000;

	private static readonly ProfilerMarker sUpdateNewAchievedState = new ProfilerMarker("UpdateNewAchievedState");

	public static UnitEntity m_NewCondCheckUnitEntity;

	private List<Action<int>> actions = new List<Action<int>>();

	private static readonly ProfilerMarker sCheckAchievedState = new ProfilerMarker("CheckAchievedState");

	private Dictionary<long, int> m_NpcPlayedAnimIndex = new Dictionary<long, int>();

	public int ModId => DataMgr.GetModId(id);

	public Vector3 GetTargetPos()
	{
		Vector3 result = Vector3.zero;
		switch (type)
		{
		case conditiontype.talkedtonpc:
		case conditiontype.hasitem:
		case conditiontype.finishedquest:
		case conditiontype.useitem:
		case conditiontype.learnskill:
		case conditiontype.qiyuCondition:
			result = GetSourcePos();
			break;
		case conditiontype.follow:
		{
			UnitController unit3 = WorldManager.Instance.GetUnit(conditionData.followData.NpcId);
			result = ((!(unit3 != null)) ? WorldManager.Instance.GetUnitPosition(conditionData.followData.NpcId) : unit3.Position);
			break;
		}
		case conditiontype.talktonpc:
		{
			UnitController unit2 = WorldManager.Instance.GetUnit(conditionData.npcIdData.npcId);
			result = ((!(unit2 != null)) ? WorldManager.Instance.GetUnitPosition(conditionData.npcIdData.npcId) : unit2.Position);
			break;
		}
		case conditiontype.kill:
		case conditiontype.killedCreature:
		case conditiontype.protect:
		case conditiontype.win:
		{
			List<long> npcIds = conditionData.npcIdsData.npcIds;
			foreach (long item in npcIds)
			{
				UnitController unit = WorldManager.Instance.GetUnit(item);
				if (unit != null)
				{
					result = unit.Position;
					break;
				}
				result = WorldManager.Instance.GetUnitPosition(item);
			}
			if (result.magnitude == 0f && npcIds.Count > 0)
			{
				NpcPrototype npcPrototype = NpcPrototype.mTemplateList[npcIds.First()];
				result.Set(npcPrototype.x, npcPrototype.y, npcPrototype.z);
			}
			break;
		}
		case conditiontype.onposition:
		case conditiontype.gotoposition:
			result = conditionData.targetNpcDisData.pos;
			break;
		}
		return result;
	}

	public void ParseModAttri()
	{
		if (!string.IsNullOrEmpty(modattri))
		{
			int[] array = Tools.SplitToIntArray(modattri, '|');
			if (array != null && array.Length == 2)
			{
				attris = new AttriMod();
				_ = modattri.Split("|")[1];
				attris.attri = (AttriType)array[0];
				attris.value = array[1];
			}
		}
	}

	public void ParseCondition()
	{
		if (type == conditiontype.onposition || type == conditiontype.gotoposition)
		{
			conditionData.targetNpcDisData = new TargetNpcDis();
			string[] array = conditionStr.Split(',');
			if (array.Length >= 3)
			{
				conditionData.targetNpcDisData.pos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				conditionData.targetNpcDisData.Dis = 3f;
				if (array.Length >= 4)
				{
					conditionData.targetNpcDisData.Dis = float.Parse(array[3]);
				}
				if (array.Length == 5)
				{
					conditionData.targetNpcDisData.NpcId = int.Parse(array[4]);
					DataMgr.ConditionMakeInt64(ModId, ref conditionData.targetNpcDisData.NpcId, NpcPrototype.IsModReserve);
				}
			}
		}
		else if (type == conditiontype.talkedtonpc)
		{
			conditionData.talkIdsData = new TalkedIdsData();
			string[] array2 = conditionStr.Split('|');
			for (int i = 0; i < array2.Length; i++)
			{
				long item = long.Parse(array2[i]);
				DataMgr.ConditionMakeInt64(ModId, ref item, Dialoguelist.IsModReserve);
				conditionData.talkIdsData.talkIds.Add(item);
			}
		}
		else if (type == conditiontype.talktonpc)
		{
			conditionData.npcIdData = new NpcIdData();
			long.TryParse(conditionStr, out var result);
			DataMgr.ConditionMakeInt64(ModId, ref result, NpcPrototype.IsModReserve);
			conditionData.npcIdData.npcId = result;
		}
		else if (type == conditiontype.follow)
		{
			conditionData.followData = new FollowData();
			string[] array3 = conditionStr.Split(',');
			conditionData.followData.NpcId = int.Parse(array3[0]);
			DataMgr.ConditionMakeInt64(ModId, ref conditionData.targetNpcDisData.NpcId, NpcPrototype.IsModReserve);
			conditionData.followData.DisMin = float.Parse(array3[1]);
			conditionData.followData.DisMax = float.Parse(array3[2]);
		}
		else if (type == conditiontype.hasitem)
		{
			conditionData.hasItemsData = new HasItemsData();
			string[] array2 = conditionStr.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					long itemId = long.Parse(array4[0]);
					int count = int.Parse(array4[1]);
					DataMgr.ConditionMakeInt64(ModId, ref itemId, ItemPrototype.IsModReserve);
					HasItemData hasItemData = new HasItemData();
					hasItemData.itemId = itemId;
					hasItemData.count = count;
					conditionData.hasItemsData.items.Add(hasItemData);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成需要的物品字符串配置格式错误,ConditionPrototype.Id:{0}", id);
				}
			}
		}
		else if (type == conditiontype.win || type == conditiontype.kill)
		{
			conditionData.npcIdsData = new NpcIdsData();
			int[] array5 = Tools.SplitToIntArray(conditionStr, '|');
			for (int i = 0; i < array5.Length; i++)
			{
				long item2 = array5[i];
				DataMgr.ConditionMakeInt64(ModId, ref item2, NpcPrototype.IsModReserve);
				conditionData.npcIdsData.npcIds.Add(item2);
			}
		}
		else if (type == conditiontype.finishedquest)
		{
			conditionData.questIdData = new QuestIdData();
			List<long> list = Tools.String2IntList64(conditionStr);
			for (int j = 0; j < list.Count; j++)
			{
				long item3 = list[j];
				DataMgr.ConditionMakeInt64(ModId, ref item3, QuestPrototype.IsModReserve);
				conditionData.questIdData.questIds.Add(item3);
			}
		}
		else if (type == conditiontype.CheckTimeAchived)
		{
			conditionData.waittime = new WaitTimeData();
			int.TryParse(conditionStr, out conditionData.waittime.waittime);
		}
		else if (type == conditiontype.CheckPlayerMakeItem)
		{
			conditionData.itemIdData = new ItemIdData();
			long.TryParse(conditionStr, out conditionData.itemIdData.itemId);
			DataMgr.ConditionMakeInt64(ModId, ref conditionData.itemIdData.itemId, ItemPrototype.IsModReserve);
		}
	}

	public static void OnLoadFinish()
	{
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in QuestPrototype.mTemplateList)
		{
			List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(mTemplate.Value.finish_condition_groupid);
			if (infoListByGroup == null)
			{
				continue;
			}
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (!item.refQuests.Contains(mTemplate.Key))
				{
					item.refQuests.Add(mTemplate.Key);
				}
			}
		}
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ConditionPrototype conditionPrototype = new ConditionPrototype();
		int num = 0;
		long.TryParse(array[num++], out conditionPrototype.id);
		Enum.TryParse<conditiontype>(array[num++], out conditionPrototype.type);
		int result = 0;
		int.TryParse(array[num++], out result);
		conditionPrototype.necessary = result == 1;
		conditionPrototype.conditionStr = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out conditionPrototype.groupid);
		DataMgr.ConditionMakeInt64(modId, ref conditionPrototype.groupid, QuestPrototype.IsModReserve);
		long.TryParse(array[num++], out conditionPrototype.desc);
		if (modId == 0)
		{
			num++;
		}
		long.TryParse(array[num++], out conditionPrototype.dialogid);
		DataMgr.ConditionMakeInt64(modId, ref conditionPrototype.dialogid, Dialoguelist.IsModReserve);
		string[] array2 = array[num++].Split('|');
		foreach (string s in array2)
		{
			int result2 = 0;
			if (int.TryParse(s, out result2) && result2 != 0)
			{
				conditionPrototype.lastCondIdList.Add(DataMgr.MakeInt64(modId, result2));
			}
		}
		long.TryParse(array[num++], out conditionPrototype.script);
		DataMgr.MakeInt64(modId, ref conditionPrototype.script);
		conditionPrototype.uncompletedialog = Tools.SplitToIntArray(array[num++], '|');
		string text = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(text))
		{
			conditionPrototype.deleteItemDic = new Dictionary<long, int>();
			array2 = text.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					long key = long.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!conditionPrototype.deleteItemDic.ContainsKey(key))
					{
						conditionPrototype.deleteItemDic.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成扣除的物品字符串配置格式错误,ConditionPrototype.Id:{0}", conditionPrototype.id);
				}
			}
		}
		conditionPrototype.ParseSourcePos(array[num++]);
		string text2 = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(text2))
		{
			conditionPrototype.addItemDic = new Dictionary<long, int>();
			array2 = text2.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					int num2 = int.Parse(array4[0]);
					int value2 = int.Parse(array4[1]);
					if (!conditionPrototype.addItemDic.ContainsKey(num2))
					{
						conditionPrototype.addItemDic.Add(num2, value2);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成添加的物品字符串配置格式错误,ConditionPrototype.Id:{0}", conditionPrototype.id);
				}
			}
		}
		long.TryParse(array[num++], out conditionPrototype.lootgroupId);
		conditionPrototype.modattri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out conditionPrototype.conditionShowAnimId);
		conditionPrototype.desc1 = StringPool.InternZero(array[num++]);
		conditionPrototype.showCondition = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out conditionPrototype.qiyuForceFinish);
		int.TryParse(array[num++], out conditionPrototype.notShowWinOrKillFinishedAnim);
		int.TryParse(array[num++], out conditionPrototype.autoShiQu);
		result = 0;
		int.TryParse(array[num++], out result);
		conditionPrototype.kunnanTiShi = result == 1;
		int.TryParse(array[num++], out conditionPrototype.actionOrder);
		long.TryParse(array[num++], out conditionPrototype.conditionscriptid);
		DataMgr.MakeInt64(modId, ref conditionPrototype.conditionscriptid);
		for (int j = 0; j < 11; j++)
		{
			conditionPrototype.scriptParam[j] = StringPool.InternZero(array[num++]);
		}
		DataMgr.MakeInt64(modId, ref conditionPrototype.id);
		mTemplateList.Add(conditionPrototype.id, conditionPrototype);
		DataMgr.MakeInt64(modId, ref conditionPrototype.groupid);
		if (conditionPrototype.groupid != 0L)
		{
			if (!QuestConditionProtoGroups.ContainsKey(conditionPrototype.groupid))
			{
				QuestConditionProtoGroups.Add(conditionPrototype.groupid, new List<ConditionPrototype>());
			}
			QuestConditionProtoGroups[conditionPrototype.groupid].Add(conditionPrototype);
		}
		conditionPrototype.ParseNewCondition();
		conditionPrototype.ParseCondition();
		conditionPrototype.ParseModAttri();
	}

	public void ParseSourcePos(string str)
	{
		if (Tools.IsStrAvailable(str))
		{
			if (str.Contains(","))
			{
				string[] array = str.Split(",");
				sourcePos.x = float.Parse(array[0]);
				sourcePos.y = float.Parse(array[1]);
				sourcePos.z = float.Parse(array[2]);
			}
			else
			{
				int num = int.Parse(str);
				sourcePos.x = num >> 16;
				sourcePos.y = float.MaxValue;
				sourcePos.z = num % 65536;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(QuestConditionProtoGroups);
	}

	public string GetScriptParam(string id)
	{
		return id switch
		{
			"_1" => scriptParam[0], 
			"_2" => scriptParam[1], 
			"_3" => scriptParam[2], 
			"_4" => scriptParam[3], 
			"_5" => scriptParam[4], 
			"_6" => scriptParam[5], 
			"_7" => scriptParam[6], 
			"_8" => scriptParam[7], 
			"_9" => scriptParam[8], 
			"_10" => scriptParam[9], 
			"_11" => scriptParam[10], 
			_ => "", 
		};
	}

	private void ParseNewCondition()
	{
		if (!Tools.IsStrAvailable(conditionStr) || type != conditiontype.qiyuCondition)
		{
			return;
		}
		string[] array = conditionStr.Split("&");
		if (array.Length < 2)
		{
			return;
		}
		m_NewConditionTag = byte.Parse(array[0]);
		string[] array2 = array[1].Split(";");
		List<int> list = new List<int>();
		string[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			string text = array3[i];
			NewCondDef newCondDef = new NewCondDef();
			newCondDef.m_Negation = text.EndsWith("!");
			if (newCondDef.m_Negation)
			{
				text = text.Substring(0, text.Length - 1);
			}
			string[] array4 = text.Split("|");
			if (array4.Length != 0)
			{
				newCondDef.m_NewConditionType = GetNewConditionType(int.Parse(array4[0]));
				List<string> param = array4.ToList();
				newCondDef.ParseParam(param);
				newCondDef.ModId = ModId;
				if (!list.Contains((int)newCondDef.m_NewConditionType))
				{
					list.Add((int)newCondDef.m_NewConditionType);
				}
				m_NewConditions.Add(newCondDef);
			}
		}
		m_NewCondCheckType = list.Sum();
	}

	public static NewConditionType GetNewConditionType(int originType)
	{
		return (AnswerViewNew.ExtraConditonType)originType switch
		{
			AnswerViewNew.ExtraConditonType.ECT_Item => NewConditionType.Item, 
			AnswerViewNew.ExtraConditonType.ECT_AutoChat => NewConditionType.AutoChat, 
			AnswerViewNew.ExtraConditonType.ECT_ISBEATSOMENPC => NewConditionType.IsBeatSomeNPC, 
			AnswerViewNew.ExtraConditonType.ECT_IsBubbleChatHappened => NewConditionType.IsBubbleChatHappened, 
			AnswerViewNew.ExtraConditonType.ECT_PlayerToTargetHorizontalDistance => NewConditionType.PlayerToTargetHorizontalDistance, 
			AnswerViewNew.ExtraConditonType.ECT_HasXianLiaoGuoStringLangId => NewConditionType.HasXianLiaoGuoStringLangId, 
			AnswerViewNew.ExtraConditonType.ECT_FirstQiYuXiaoXiGet => NewConditionType.FirstQiYuXiaoXiGet, 
			AnswerViewNew.ExtraConditonType.ECT_FirstXianShuoXiaoXiGet => NewConditionType.FirstXianShuoXiaoXiGet, 
			AnswerViewNew.ExtraConditonType.ECT_IsNpcAutoChatFinished => NewConditionType.IsNpcAutoChatFinished, 
			AnswerViewNew.ExtraConditonType.ECT_NpcJiaoHuGuo => NewConditionType.NpcJiaoHuGuo, 
			AnswerViewNew.ExtraConditonType.ECT_MailFinish => NewConditionType.MailFinish, 
			AnswerViewNew.ExtraConditonType.ECT_DemolishObject => NewConditionType.DemolishObject, 
			AnswerViewNew.ExtraConditonType.ECT_PlayerAttackCount => NewConditionType.PlayerAttackCount, 
			AnswerViewNew.ExtraConditonType.ECT_PlayerWeaponType => NewConditionType.PlayerWeaponType, 
			AnswerViewNew.ExtraConditonType.ECT_NPCATTRI => NewConditionType.NPCATTRI, 
			AnswerViewNew.ExtraConditonType.ECT_KillNpcCount => NewConditionType.KillNpcCount, 
			AnswerViewNew.ExtraConditonType.ECT_UnitAddBuff => NewConditionType.UnitAddBuff, 
			_ => NewConditionType.None, 
		};
	}

	public Vector3 GetSourcePos()
	{
		Vector3 vector = sourcePos;
		if (vector == Vector3.zero || vector.y != float.MaxValue)
		{
			return vector;
		}
		vector = Vector3.zero;
		int num = ((int)sourcePos.x << 16) | (int)sourcePos.z;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null)
		{
			vector = unit.Position;
		}
		else if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
		{
			vector = npcEntity.savePos;
		}
		else
		{
			NpcPrototype npcPrototype = NpcPrototype.mTemplateList[num];
			vector.Set(npcPrototype.x, npcPrototype.y, npcPrototype.z);
		}
		return vector;
	}

	public bool UpdateNewAchievedState()
	{
		if (PlayerController.Instance == null)
		{
			return false;
		}
		if (!IsActive())
		{
			return false;
		}
		if (IsAchievedIngoreScript())
		{
			return true;
		}
		if (deleteItemDic != null && deleteItemDic.Count > 0)
		{
			foreach (long key in deleteItemDic.Keys)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(key) < deleteItemDic[key])
				{
					return false;
				}
			}
		}
		bool flag = true;
		using (sUpdateNewAchievedState.Auto())
		{
			foreach (NewCondDef newCondition in m_NewConditions)
			{
				flag = CheckOneNewCondDef(newCondition);
				if (m_NewConditionTag == 1)
				{
					if (flag)
					{
						break;
					}
				}
				else if (m_NewConditionTag == 0 && !flag)
				{
					break;
				}
			}
		}
		if (flag)
		{
			OnAchieved();
		}
		return flag;
	}

	public static bool CheckOneNewCondDef(NewCondDef newCondDef)
	{
		bool flag = true;
		switch (newCondDef.m_NewConditionType)
		{
		case NewConditionType.Item:
		{
			long itemid = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref itemid, ItemPrototype.IsModReserve);
			int param2 = newCondDef.param1;
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemid) < param2)
			{
				flag = false;
			}
			break;
		}
		case NewConditionType.AutoChat:
			if (newCondDef.param0 != -1)
			{
				long talkid2 = newCondDef.param0;
				DataMgr.ConditionMakeInt64(newCondDef.ModId, ref talkid2, Dialoguelist.IsModReserve);
				switch ((AnswerViewNew.HappenType)newCondDef.param1)
				{
				case AnswerViewNew.HappenType.HT_Pending:
					if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(talkid2))
					{
						flag = false;
					}
					break;
				case AnswerViewNew.HappenType.HT_Happened:
					if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(talkid2))
					{
						flag = false;
					}
					break;
				}
			}
			else
			{
				flag = false;
			}
			break;
		case NewConditionType.IsBeatSomeNPC:
		{
			int param8 = newCondDef.param1;
			long item2 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref item2, NpcPrototype.IsModReserve);
			switch (param8)
			{
			case 0:
				if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(item2))
				{
					flag = false;
				}
				break;
			case 1:
				if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(item2))
				{
					flag = false;
				}
				break;
			default:
				flag = false;
				break;
			}
			break;
		}
		case NewConditionType.IsBubbleChatHappened:
		{
			long key = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref key, Dialoguelist.IsModReserve);
			bool flag2 = newCondDef.param1 == 1;
			if (!Dialoguelist.mTemplateList.ContainsKey(key))
			{
				flag = false;
				break;
			}
			long groupId = Dialoguelist.mTemplateList[key].groupId;
			if (flag2 != Singleton<NpcBubbleChatRegulator>.Instance.ChatHasHappened(groupId))
			{
				flag = false;
			}
			break;
		}
		case NewConditionType.PlayerToTargetHorizontalDistance:
		{
			long guid2 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref guid2, NpcPrototype.IsModReserve);
			float num4 = (float)newCondDef.param1 / 100f;
			Vector3 unitPosition = WorldManager.Instance.GetUnitPosition(guid2);
			unitPosition.y = 0f;
			Vector3 position = PlayerController.Instance.Position;
			position.y = 0f;
			if (Vector3.Distance(unitPosition, position) > num4)
			{
				flag = false;
			}
			break;
		}
		case NewConditionType.HasXianLiaoGuoStringLangId:
		{
			long item = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref item, Stringlang.IsModReserve);
			if (!WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Contains(item))
			{
				flag = false;
			}
			break;
		}
		case NewConditionType.FirstQiYuXiaoXiGet:
			flag = WorldManager.Instance.m_PlayerEntity.m_Quest.m_QiyuConditionNotifyedXiaoxi.Count > 0;
			break;
		case NewConditionType.FirstXianShuoXiaoXiGet:
			flag = false;
			break;
		case NewConditionType.IsNpcAutoChatFinished:
		{
			long item3 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref item3, Dialoguelist.IsModReserve);
			flag = WorldManager.Instance.m_PlayerEntity.m_NpcAutoChatFinishDialogIds.Contains(item3);
			break;
		}
		case NewConditionType.NpcJiaoHuGuo:
		{
			long item5 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref item5, NpcPrototype.IsModReserve);
			bool flag3 = false;
			if (newCondDef.param1 == 1)
			{
				flag3 = true;
			}
			flag = (WorldManager.Instance.m_PlayerEntity.m_JaoHuGuoNpcIds.Contains(item5) ? true : false);
			if (flag3)
			{
				WorldManager.Instance.m_PlayerEntity.m_JaoHuGuoNpcIds.Remove(item5);
			}
			break;
		}
		case NewConditionType.MailFinish:
		{
			long npcGuid = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref npcGuid, NpcPrototype.IsModReserve);
			int param10 = newCondDef.param1;
			if (newCondDef.param2 == 1)
			{
				return WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcMailfish(npcGuid, param10);
			}
			return !WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcMailfish(npcGuid, param10);
		}
		case NewConditionType.AutoChat2:
			switch ((ConditionCheck.SocialType)newCondDef.param0)
			{
			case ConditionCheck.SocialType.ST_TalkDialog:
			{
				long talkid = newCondDef.param1;
				DataMgr.ConditionMakeInt64(newCondDef.ModId, ref talkid, Dialoguelist.IsModReserve);
				flag = ((WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(newCondDef.param1) || WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(talkid)) ? true : false);
				break;
			}
			case ConditionCheck.SocialType.ST_HaoGan:
			{
				long targetguid = newCondDef.param1;
				DataMgr.ConditionMakeInt64(newCondDef.ModId, ref targetguid, NpcPrototype.IsModReserve);
				int param12 = newCondDef.param2;
				flag = ((RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, targetguid) >= param12) ? true : false);
				break;
			}
			case ConditionCheck.SocialType.ST_QingFen:
			{
				long targetNpcGuid = newCondDef.param1;
				DataMgr.ConditionMakeInt64(newCondDef.ModId, ref targetNpcGuid, NpcPrototype.IsModReserve);
				int param11 = newCondDef.param2;
				flag = ((RelationShipManager.Instance.GetQingFenValue(targetNpcGuid) >= param11) ? true : false);
				break;
			}
			default:
				flag = false;
				break;
			}
			break;
		case NewConditionType.DemolishObject:
		{
			int param7 = newCondDef.param0;
			flag = (WorldManager.Instance.m_PlayerEntity.m_DesdroyedObject.Contains(param7) ? true : false);
			break;
		}
		case NewConditionType.PlayerAttackCount:
		{
			int param3 = newCondDef.param0;
			flag = ((PlayerController.Instance.m_Entity.m_AttackCount >= param3) ? true : false);
			break;
		}
		case NewConditionType.PlayerWeaponType:
		{
			flag = false;
			int param16 = newCondDef.param0;
			Item item4 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(0);
			if (item4 == null)
			{
				if (param16 == 3)
				{
					flag = true;
				}
			}
			else if (item4.GetEquip() != null && item4.GetEquip().subTypeId == param16)
			{
				flag = true;
			}
			break;
		}
		case NewConditionType.NPCATTRI:
		{
			flag = false;
			long guid3 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref guid3, NpcPrototype.IsModReserve);
			int param13 = newCondDef.param1;
			int param14 = newCondDef.param2;
			string op = newCondDef.op;
			if (WorldManager.Instance.GetEntity(guid3) is NpcEntity npcEntity2)
			{
				int attriResult = npcEntity2.m_AttriManager.GetAttriResult((AttriType)param13);
				switch (op)
				{
				case "==":
					flag = attriResult == param14;
					break;
				case ">":
					flag = attriResult > param14;
					break;
				case "<":
					flag = attriResult < param14;
					break;
				case ">=":
					flag = attriResult >= param14;
					break;
				case "<=":
					flag = attriResult <= param14;
					break;
				}
			}
			break;
		}
		case NewConditionType.LunDaoWithNpc:
		{
			flag = false;
			long key4 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref key4, NpcPrototype.IsModReserve);
			int param9 = newCondDef.param1;
			flag = ((WorldManager.Instance.m_PlayerEntity.m_LunDaoWithNpc.ContainsKey(key4) && WorldManager.Instance.m_PlayerEntity.m_LunDaoWithNpc[key4] == param9) ? true : false);
			break;
		}
		case NewConditionType.ZhengSongNpcItem:
		{
			flag = false;
			long key3 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref key3, NpcPrototype.IsModReserve);
			long num = newCondDef.param1;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref num, ItemPrototype.IsModReserve);
			int param6 = newCondDef.param2;
			int num2 = 0;
			int num3 = 0;
			if (newCondDef.param3 != -1)
			{
				num2 = newCondDef.param3;
				num3 = newCondDef.param4;
			}
			if (!WorldManager.Instance.m_PlayerEntity.m_NpcZhengSongItems.TryGetValue(key3, out var value2))
			{
				break;
			}
			flag = false;
			foreach (NpcZhengSongItemInfo item6 in value2)
			{
				if (item6.m_ItemId == num && item6.m_Level >= num2 && item6.m_Quality >= num3 && item6.m_Count >= param6)
				{
					flag = true;
					break;
				}
			}
			break;
		}
		case NewConditionType.UsedItem:
		{
			flag = false;
			long key5 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref key5, ItemPrototype.IsModReserve);
			int param15 = newCondDef.param1;
			int value4;
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null)
			{
				if (LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount() != null && LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount().TryGetValue(key5, out var value3) && param15 >= value3)
				{
					flag = true;
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.TryGetValue(key5, out value4) && param15 >= value4)
			{
				flag = true;
			}
			break;
		}
		case NewConditionType.XiaQiSuccess:
			flag = false;
			if (newCondDef.param0 <= WorldManager.Instance.m_PlayerEntity.m_XiaQiSuccessCount)
			{
				flag = true;
			}
			break;
		case NewConditionType.DiaoYuCount:
			flag = false;
			if (newCondDef.param0 <= WorldManager.Instance.m_PlayerEntity.m_DiaoYuCount)
			{
				flag = true;
			}
			break;
		case NewConditionType.FinishEntrust:
		{
			flag = false;
			long entrustId = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref entrustId, EntrustPrototype.IsModReserve);
			if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdFinished(entrustId) || Singleton<EntrustGlobalManager>.Instance.IsEntrustIdClosed(entrustId))
			{
				flag = true;
			}
			break;
		}
		case NewConditionType.HavePingJing:
			flag = false;
			if (m_NewCondCheckUnitEntity != null && m_NewCondCheckUnitEntity is NpcEntity { m_AttriManager: not null } npcEntity)
			{
				flag = npcEntity.HavePingJing();
			}
			break;
		case NewConditionType.SpawnPointCount:
		{
			flag = false;
			long key2 = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref key2, SpawnPointPrototype.IsModReserve);
			int param5 = newCondDef.param1;
			if (WorldManager.Instance.m_PlayerEntity.m_KilledSpwanNpcCount.TryGetValue(key2, out var value) && value >= param5)
			{
				flag = true;
			}
			break;
		}
		case NewConditionType.KillNpcCount:
		{
			flag = false;
			int param4 = newCondDef.param0;
			if (WorldManager.Instance.m_PlayerEntity.m_KilledNpcCount >= param4)
			{
				flag = true;
			}
			break;
		}
		case NewConditionType.UnitAddBuff:
		{
			flag = false;
			long guid = newCondDef.param0;
			DataMgr.ConditionMakeInt64(newCondDef.ModId, ref guid, NpcPrototype.IsModReserve);
			int param = newCondDef.param1;
			UnitEntity entity = WorldManager.Instance.GetEntity(guid);
			if (entity != null && entity.m_Controller != null && entity.m_Controller as UnitController != null && (entity.m_Controller as UnitController).HasSpellAuraById(param))
			{
				flag = true;
			}
			break;
		}
		default:
			flag = false;
			break;
		}
		if (newCondDef.m_Negation)
		{
			flag = !flag;
		}
		return flag;
	}

	public static ConditionPrototype GetInfoById(long id)
	{
		ConditionPrototype value = null;
		mTemplateList.TryGetValue(id, out value);
		return value;
	}

	public static List<ConditionPrototype> GetInfoListByGroup(long groupId)
	{
		if (QuestConditionProtoGroups.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return null;
	}

	public static void ClearMeiPaiQuestData(long groupid)
	{
		List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			item.ProcessMeiPaiData();
		}
	}

	public static bool IsGroupAchieved(long groupid)
	{
		if (groupid <= 0)
		{
			return true;
		}
		List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(groupid);
		if (infoListByGroup == null)
		{
			return true;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.necessary && item.IsCanShow() && !item.IsAchieved())
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsQiYuGroupAchieved(long groupid)
	{
		if (groupid <= 0)
		{
			return true;
		}
		List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(groupid);
		bool result = true;
		if (infoListByGroup != null)
		{
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (item.necessary && item.IsCanShow())
				{
					if (!item.IsAchieved())
					{
						result = false;
					}
					if (item.qiyuForceFinish == 1 && item.IsAchieved())
					{
						return true;
					}
				}
			}
		}
		return result;
	}

	public bool IsActive()
	{
		foreach (long lastCondId in lastCondIdList)
		{
			ConditionPrototype infoById = GetInfoById(lastCondId);
			if (infoById == null)
			{
				return false;
			}
			if (infoById.IsCanShow() && !infoById.IsAchieved())
			{
				return false;
			}
		}
		return true;
	}

	public bool NeedShowMapPart()
	{
		if (!IsActiveIgnoreScript())
		{
			return false;
		}
		if (!IsCanShow())
		{
			return false;
		}
		if (IsAchievedIngoreScript())
		{
			return false;
		}
		return true;
	}

	public bool IsActiveIgnoreScript()
	{
		foreach (long lastCondId in lastCondIdList)
		{
			ConditionPrototype infoById = GetInfoById(lastCondId);
			if (infoById == null)
			{
				return false;
			}
			if (infoById.IsCanShow() && !infoById.IsAchievedIngoreScript())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAchieved()
	{
		bool result = achievedconditions.Contains(id) && !AutomatScriptManager.Instance.IsExeScript(script) && !isDoingAnim;
		if (dialogid != 0L && mTemplateList_isDoingAchivedDialogue.TryGetValue(id, out var value) && value)
		{
			result = false;
		}
		return result;
	}

	public void ProcessMeiPaiData()
	{
		achievedconditions.Remove(id);
		List<long> list = null;
		switch (type)
		{
		case conditiontype.talktonpc:
			list = new List<long>();
			list.Add(conditionData.npcIdData.npcId);
			break;
		case conditiontype.kill:
		case conditiontype.win:
			list = conditionData.npcIdsData.npcIds;
			break;
		}
		if (list == null)
		{
			return;
		}
		foreach (long item in list)
		{
			WorldManager.Instance.RemoveEntity(item, force: true);
			EntityFactory.CreateEntity(item, item);
		}
		WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByKill.Remove(id);
		WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByWin.Remove(id);
	}

	public bool IsAchievedIngoreScript()
	{
		return achievedconditions.Contains(id);
	}

	public bool IsDynamicCond()
	{
		if (showCondition != null)
		{
			return showCondition.Length != 0;
		}
		return false;
	}

	public static void Check()
	{
		foreach (KeyValuePair<long, ConditionPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.type == conditiontype.talktonpc)
			{
				Dialoguelist infoById = Dialoguelist.GetInfoById(mTemplate.Value.dialogid);
				NpcPrototype infoById2 = NpcPrototype.GetInfoById(mTemplate.Value.conditionData.npcIdData.npcId);
				if (infoById != null && infoById2 != null && infoById2.nameId != infoById.nameid && Debuger.EnableLog)
				{
					Debuger.Log("xxxxxxxxxxxxxxxxxx " + mTemplate.Value.id + " " + Stringlang.GetStr(infoById2.nameId) + " VS " + Stringlang.GetStr(infoById.nameid));
				}
			}
		}
	}

	public bool IsCanShow()
	{
		if (!IsDynamicCond())
		{
			return true;
		}
		if (closedDynamicConds.Contains(id))
		{
			return false;
		}
		foreach (long lastCondId in lastCondIdList)
		{
			ConditionPrototype infoById = GetInfoById(lastCondId);
			if (infoById != null && infoById.IsDynamicCond() && (!canShowDynamicConds.Contains(lastCondId) || closedDynamicConds.Contains(infoById.id)))
			{
				return false;
			}
		}
		return canShowDynamicConds.Contains(id);
	}

	public bool CheckCanShow()
	{
		if (!IsDynamicCond())
		{
			return true;
		}
		if (closedDynamicConds.Contains(id))
		{
			return false;
		}
		if (canShowDynamicConds.Contains(id))
		{
			return true;
		}
		if (AnswerViewNew.IsMatchMultCondition(showCondition, null))
		{
			if (!canShowDynamicConds.Contains(id))
			{
				canShowDynamicConds.Add(id);
				if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Quest != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_Quest.RefreshAcceptedQuestAttackTarget();
				}
			}
			return true;
		}
		return false;
	}

	public bool IsDoingAnim()
	{
		return isDoingAnim;
	}

	public void OnAchieved(bool isForce = false)
	{
		if (IsAchievedIngoreScript())
		{
			return;
		}
		achievedconditions.Add(id);
		if (WorldManager.Instance.m_PlayerEntity != null && !WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme.ContainsKey(id))
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme[id] = PlayerQuest.mainQuestTimeSecond;
		}
		foreach (long lastCondId in lastCondIdList)
		{
			ConditionPrototype infoById = GetInfoById(lastCondId);
			if (infoById != null && infoById.IsDynamicCond() && !infoById.IsCanShow() && !closedDynamicConds.Contains(lastCondId))
			{
				closedDynamicConds.Add(lastCondId);
			}
		}
		if (isForce)
		{
			DoOnAchiveActions(isForce);
		}
		else if (conditionShowAnimId > 0 || type == conditiontype.win || type == conditiontype.kill)
		{
			isDoingAnim = true;
			OnAchiveConditionShowAnim();
		}
		else
		{
			DoOnAchiveActions();
		}
	}

	private void OnAchiveConditionShowAnim()
	{
		AppGame.Instance.StartCoroutine(DoConditionShowAnim());
	}

	private IEnumerator DoConditionShowAnim()
	{
		WorldManager.Instance.m_IsConditionAnim = true;
		ConditionShowAnimPrototype.mTemplateList.TryGetValue(conditionShowAnimId, out var value);
		Sequence sequence = null;
		if (value != null)
		{
			switch (value.type)
			{
			case 1:
			{
				int result2 = 0;
				if (!int.TryParse(conditionStr, out result2))
				{
					break;
				}
				NpcController npcController2 = WorldManager.Instance.GetController(result2) as NpcController;
				if (npcController2 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("没有找到npcId:{0} 的NpcController", result2);
					}
					break;
				}
				_ = value.chatNpcAnimSetList;
				List<string> list = Stringlang.GetStr(value.animOptions1).Split("|").ToList();
				float blackScreenFadeTime = 1f;
				float blackScreenTime = 0.6f;
				string blackShowText = "";
				if (list.Count >= 1)
				{
					float.TryParse(list[0], out blackScreenFadeTime);
				}
				if (list.Count >= 2)
				{
					float.TryParse(list[1], out blackScreenTime);
				}
				if (list.Count >= 3)
				{
					blackShowText = list[2];
				}
				Vector3 movePos = npcController2.Position + npcController2.transform.forward;
				movePos = MoveComponent.GetPositionOnNavMesh(movePos);
				PlayerController.Instance.m_bBanMoveByScript = true;
				PlayerController.Instance.m_CanCastSpell = false;
				PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
				sequence.AppendCallback(delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText(blackScreenTime, blackShowText, blackScreenFadeTime);
					CameraControllerNew.Instance.SetLockDistance(isLock: true);
					(from e in WorldManager.Instance.GetEntityDir()
						where e.Value != null && e.Value is NpcEntity && (e.Value as NpcEntity).m_CompareWithPlayer
						select (NpcEntity)e.Value into e
						where e.m_UnitController != null
						select e).Select(delegate(NpcEntity e)
					{
						(e.m_UnitController as NpcController).LeaveCompare();
						return e;
					}).ToList();
				}).AppendInterval(blackScreenFadeTime).AppendCallback(delegate
				{
				})
					.AppendInterval(0.2f)
					.AppendCallback(delegate
					{
						if (PlayerController.Instance.m_IsInSightCombat)
						{
							PlayerController.Instance.SetInSightCombat(set: false);
							PlayerController.Instance.m_AnimationComponent.RePlayCurAnim(0.99f);
						}
						PlayerController.Instance.SetPosition(movePos);
						PlayerController.Instance.FaceTarget(npcController2.Position);
						CameraControllerNew.Instance.RotateToLookNpcPos(npcController2.Position);
					})
					.AppendInterval(blackScreenFadeTime + blackScreenTime)
					.AppendCallback(delegate
					{
						CameraControllerNew.Instance.SetLockDistance(isLock: false);
					});
				sequence.PlayForward();
				while (sequence != null && sequence.IsPlaying())
				{
					yield return new WaitForEndOfFrame();
				}
				MPEventManager instance3 = MPEventManager.Instance;
				instance3.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance3.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandle));
				MPEventManager instance4 = MPEventManager.Instance;
				instance4.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance4.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandle));
				PlayerController.Instance.m_bBanMoveByScript = false;
				PlayerController.Instance.m_CanCastSpell = true;
				break;
			}
			case 2:
			{
				int result = 0;
				if (!int.TryParse(conditionStr, out result))
				{
					break;
				}
				NpcController npcController = WorldManager.Instance.GetController(result) as NpcController;
				if (npcController == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("没有找到npcId:{0} 的NpcController", result);
					}
					break;
				}
				PlayerController.Instance.m_bBanMoveByScript = true;
				PlayerController.Instance.m_CanCastSpell = false;
				PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				foreach (string item in Stringlang.GetStr(value.animOptions1).Split(",").ToList())
				{
					string s = result.ToString();
					string str = item;
					NpcAutoChatView obj = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_AUTO_CHAT, "NpcAutoChatView") as NpcAutoChatView;
					obj.ShowAutoDialogByNpcStr(int.Parse(s), str, 4f);
					obj.SetScrollViewPos(new Vector2(-750f, 0f));
				}
				Vector3 pos = npcController.Position + npcController.transform.forward;
				pos = MoveComponent.GetPositionOnNavMesh(pos);
				_ = PlayerController.Instance;
				PlayerController.Instance.m_bBanMoveByScript = true;
				PlayerController.Instance.m_CanCastSpell = false;
				PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				PlayerController.Instance.AutoFindWay(pos, 0.1f, 0f, delegate
				{
					PlayerController.Instance.FaceTarget(npcController.Position);
					PlayerController.Instance.m_bBanMoveByScript = false;
					PlayerController.Instance.m_CanCastSpell = true;
				});
				while ((sequence != null && sequence.IsPlaying()) || PlayerController.Instance.m_MoveComponent.ispathfinding)
				{
					yield return new WaitForEndOfFrame();
				}
				yield return new WaitForSeconds(0.5f);
				MPEventManager instance = MPEventManager.Instance;
				instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandle));
				MPEventManager instance2 = MPEventManager.Instance;
				instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandle));
				PlayerController.Instance.m_bBanMoveByScript = false;
				PlayerController.Instance.m_CanCastSpell = true;
				break;
			}
			}
		}
		else if (notShowWinOrKillFinishedAnim == 0)
		{
			if (type == conditiontype.win)
			{
				List<long> targets = conditionData.npcIdsData.npcIds;
				float blackScreenFadeTime2 = 1f;
				float blackScreenTime2 = 0.6f;
				string blackShowText2 = "";
				sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
				sequence.AppendCallback(delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText(blackScreenTime2, blackShowText2, blackScreenFadeTime2);
					CameraControllerNew.Instance.SetLockDistance(isLock: true);
				}).AppendInterval(blackScreenFadeTime2 + 0.2f).AppendCallback(delegate
				{
					if (targets.Count > 0)
					{
						NpcController npcController3 = null;
						foreach (long item2 in targets)
						{
							NpcController npc2 = WorldManager.Instance.GetNpc(item2);
							if (npc2 != null)
							{
								npc2.ExitFight();
								if (npcController3 == null)
								{
									npcController3 = npc2;
								}
							}
						}
						if (PlayerController.Instance.m_IsInSightCombat)
						{
							PlayerController.Instance.SetInSightCombat(set: false);
							PlayerController.Instance.m_AnimationComponent.RePlayCurAnim(0.99f);
						}
						PlayerController.Instance.SetPosition(npcController3.Position + npcController3.transform.forward);
						PlayerController.Instance.FaceTarget(npcController3.Position);
					}
				})
					.AppendInterval(blackScreenFadeTime2 + blackScreenTime2)
					.AppendCallback(delegate
					{
						CameraControllerNew.Instance.SetLockDistance(isLock: false);
					});
				sequence.PlayForward();
				while (sequence != null && sequence.IsPlaying())
				{
					yield return new WaitForEndOfFrame();
				}
			}
			else if (type == conditiontype.kill)
			{
				List<long> targets2 = conditionData.npcIdsData.npcIds;
				float blackScreenFadeTime3 = 1f;
				float blackScreenTime3 = 0.6f;
				string blackShowText3 = "";
				sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
				sequence.AppendCallback(delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText(blackScreenTime3, blackShowText3, blackScreenFadeTime3);
					CameraControllerNew.Instance.SetLockDistance(isLock: true);
				}).AppendInterval(blackScreenFadeTime3 + 0.2f).AppendCallback(delegate
				{
					if (targets2.Count > 0)
					{
						NpcController npcController3 = null;
						foreach (long item3 in targets2)
						{
							NpcController npc2 = WorldManager.Instance.GetNpc(item3);
							if (npc2 != null)
							{
								npc2.ExitFight();
								if (npcController3 == null)
								{
									npcController3 = npc2;
								}
							}
						}
						if (PlayerController.Instance.m_IsInSightCombat)
						{
							PlayerController.Instance.SetInSightCombat(set: false);
							PlayerController.Instance.m_AnimationComponent.RePlayCurAnim(0.99f);
						}
						if (npcController3 != null && npcController3.m_NpcEntity != null)
						{
							PlayerController.Instance.SetPosition(npcController3.m_NpcEntity.m_EnterFighgPos + npcController3.transform.forward);
							PlayerController.Instance.FaceTarget(npcController3.m_NpcEntity.m_EnterFighgPos);
						}
					}
				})
					.AppendInterval(blackScreenFadeTime3 + blackScreenTime3)
					.AppendCallback(delegate
					{
						CameraControllerNew.Instance.SetLockDistance(isLock: false);
					});
				sequence.PlayForward();
				while (sequence != null && sequence.IsPlaying())
				{
					yield return new WaitForEndOfFrame();
				}
			}
		}
		else if (notShowWinOrKillFinishedAnim == 1 && (type == conditiontype.win || type == conditiontype.kill))
		{
			foreach (long npcId in conditionData.npcIdsData.npcIds)
			{
				NpcController npc = WorldManager.Instance.GetNpc(npcId);
				if (npc != null)
				{
					npc.m_ExitFightNotResetPos = true;
				}
			}
		}
		while (sequence != null && sequence.IsPlaying())
		{
			yield return new WaitForEndOfFrame();
		}
		isDoingAnim = false;
		WorldManager.Instance.m_IsConditionAnim = false;
		DoOnAchiveActions();
	}

	private void FinishedAction(int i)
	{
		if (i < actions.Count)
		{
			actions[i](i);
		}
	}

	private void DoOnAchiveActions(bool isForce = false)
	{
		if (deleteItemDic != null)
		{
			foreach (long key in deleteItemDic.Keys)
			{
				WorldManager.Instance?.m_PlayerEntity?.m_itemStorage?.RemoveItem(key, deleteItemDic[key]);
			}
		}
		if (addItemDic != null)
		{
			foreach (long key2 in addItemDic.Keys)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(key2, addItemDic[key2]);
			}
		}
		long num = lootgroupId;
		if (num > 0)
		{
			LootMgr.Instance.LootItemsByGroupId(num);
		}
		_ = modattri;
		if (attris != null && attris.value != 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(attris.attri, attris.value);
		}
		if (dialogid != 0L && script != 0L && !isForce)
		{
			actions.Clear();
			Action<int> item = delegate(int order)
			{
				long num4 = script;
				DataMgr.ConditionMakeInt64(ModId, ref num4, ClientScriptsDef.IsModReserve);
				AutomatScript automatScript3 = AutomatScriptManager.Instance.ExeScript(num4, PlayerController.Instance.m_Entity, AutomatScript.ScriptType.ST_CONDITION);
				automatScript3.ConditionProto = this;
				automatScript3.onExitAction = delegate
				{
					FinishedAction(order + 1);
				};
			};
			Action<int> item2 = delegate(int order)
			{
				mTemplateList_isDoingAchivedDialogue[id] = true;
				NpcChatView obj2 = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				obj2.ShowNpcTalk(npcid: (type == conditiontype.talktonpc) ? conditionData.npcIdData.npcId : 0, dialogId: dialogid, showInteract: false, useNpcName: false, isJuQing: true);
				obj2.OnDialogClose = delegate
				{
					mTemplateList_isDoingAchivedDialogue[id] = false;
					FinishedAction(order + 1);
				};
			};
			if (actionOrder == 1)
			{
				actions.Add(item);
				actions.Add(item2);
			}
			else
			{
				actions.Add(item2);
				actions.Add(item);
			}
			FinishedAction(0);
		}
		else if (dialogid != 0L)
		{
			mTemplateList_isDoingAchivedDialogue[id] = true;
			NpcChatView obj = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			obj.ShowNpcTalk(npcid: (type == conditiontype.talktonpc) ? conditionData.npcIdData.npcId : 0, dialogId: dialogid, showInteract: false, useNpcName: false, isJuQing: true);
			obj.OnDialogClose = delegate
			{
				mTemplateList_isDoingAchivedDialogue[id] = false;
			};
		}
		else if (script != 0L && !isForce)
		{
			long num2 = script;
			DataMgr.ConditionMakeInt64(ModId, ref num2, ClientScriptsDef.IsModReserve);
			AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(num2, PlayerController.Instance.m_Entity, AutomatScript.ScriptType.ST_CONDITION);
			if (automatScript == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"script isn't running,id={num2}");
				}
			}
			else
			{
				automatScript.ConditionProto = this;
			}
		}
		if (conditionscriptid != 0L)
		{
			long num3 = conditionscriptid;
			DataMgr.ConditionMakeInt64(ModId, ref num3, ClientScriptsDef.IsModReserve);
			AutomatScript automatScript2 = AutomatScriptManager.Instance.ExeScript(num3, PlayerController.Instance.m_Entity, AutomatScript.ScriptType.ST_CONDITION);
			if (automatScript2 == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"script isn't running,id={num3}");
				}
			}
			else
			{
				automatScript2.ConditionProto = this;
			}
		}
		if (autoShiQu == 1 && PlayerController.Instance != null)
		{
			PlayerController.Instance?.ShiQuWuPing();
		}
		MPEventArgs e = new MPEventArgs(MPETypes.AchiveCondition);
		e.Params.Add(id);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public bool CheckAchievedState(bool skipActiveCheck = false, bool skipIsAchived = false)
	{
		using (sCheckAchievedState.Auto())
		{
			bool result = UpdateAchievedState(skipActiveCheck, skipIsAchived);
			if (skipIsAchived)
			{
				return result;
			}
			return IsAchieved();
		}
	}

	public bool UpdateAchievedState(bool skipActiveCheck = false, bool skipIsAchived = false)
	{
		if (PlayerController.Instance == null)
		{
			return false;
		}
		if (!IsActive() && !skipActiveCheck)
		{
			return false;
		}
		if (IsAchievedIngoreScript() && !skipIsAchived)
		{
			return true;
		}
		bool flag = false;
		if (deleteItemDic != null)
		{
			foreach (long key in deleteItemDic.Keys)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(key) < deleteItemDic[key])
				{
					return false;
				}
			}
		}
		switch (type)
		{
		case conditiontype.hasitem:
			flag = true;
			if (conditionData.hasItemsData.items == null)
			{
				break;
			}
			foreach (HasItemData item in conditionData.hasItemsData.items)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.itemId) < item.count)
				{
					flag = false;
					break;
				}
			}
			break;
		case conditiontype.finishedquest:
		{
			bool flag2 = true;
			foreach (long questId in conditionData.questIdData.questIds)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(questId))
				{
					flag2 = false;
				}
			}
			flag = flag2;
			break;
		}
		case conditiontype.talkedtonpc:
			flag = true;
			foreach (long talkId in conditionData.talkIdsData.talkIds)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(talkId))
				{
					flag = false;
				}
			}
			break;
		case conditiontype.win:
		{
			List<long> npcIds2 = conditionData.npcIdsData.npcIds;
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByWin.ContainsKey(id))
			{
				List<long> baseList2 = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByWin[id];
				flag = Tools.IsListContained(npcIds2, baseList2);
			}
			break;
		}
		case conditiontype.kill:
		{
			List<long> npcIds = conditionData.npcIdsData.npcIds;
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByKill.ContainsKey(id))
			{
				List<long> baseList = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestByKill[id];
				flag = Tools.IsListContained(npcIds, baseList);
			}
			break;
		}
		case conditiontype.onposition:
			flag = ((conditionData.targetNpcDisData.NpcId == 0L) ? (Vector3.Distance(conditionData.targetNpcDisData.pos, PlayerController.Instance.transform.position) < conditionData.targetNpcDisData.Dis) : (Vector3.Distance(conditionData.targetNpcDisData.pos, WorldManager.Instance.m_Dir[conditionData.targetNpcDisData.NpcId].transform.position) < conditionData.targetNpcDisData.Dis));
			break;
		case conditiontype.gotoposition:
			flag = ((conditionData.targetNpcDisData.NpcId == 0L) ? (Vector3.Distance(conditionData.targetNpcDisData.pos, PlayerController.Instance.transform.position) < conditionData.targetNpcDisData.Dis) : (Vector3.Distance(conditionData.targetNpcDisData.pos, WorldManager.Instance.m_Dir[conditionData.targetNpcDisData.NpcId].transform.position) < conditionData.targetNpcDisData.Dis));
			if (flag)
			{
				if (isWaitKunnanXuanZe || waitLeavePos)
				{
					flag = false;
				}
				else if (kunnanxuanzeResult)
				{
					flag = true;
					isWaitKunnanXuanZe = false;
					kunnanxuanzeResult = false;
					waitLeavePos = false;
				}
				else if (kunnanTiShi)
				{
					flag = false;
					isWaitKunnanXuanZe = true;
					kunnanxuanzeResult = false;
					waitLeavePos = false;
					MessageBox.Instance.ShowWeiXian(null, delegate
					{
						isWaitKunnanXuanZe = false;
						kunnanxuanzeResult = true;
					}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
					{
						isWaitKunnanXuanZe = false;
						kunnanxuanzeResult = false;
						waitLeavePos = true;
					});
				}
			}
			else
			{
				waitLeavePos = false;
			}
			break;
		case conditiontype.follow:
		{
			long npcId = conditionData.followData.NpcId;
			float disMin = conditionData.followData.DisMin;
			float disMax = conditionData.followData.DisMax;
			if (WorldManager.Instance.m_Dir.TryGetValue(npcId, out var value))
			{
				flag = Vector3.Distance(value.Position, PlayerController.Instance.Position) < disMax && Vector3.Distance(value.Position, PlayerController.Instance.Position) > disMin;
			}
			break;
		}
		case conditiontype.talktonpc:
		{
			if (conditionShowAnimId == 0)
			{
				break;
			}
			long npcId2 = conditionData.npcIdData.npcId;
			NpcController npcController = WorldManager.Instance.GetController(npcId2) as NpcController;
			if (npcController != null)
			{
				flag = (Vector3.Distance(npcController.Position, PlayerController.Instance.Position) <= 4f && Mathf.Abs(npcController.Position.y - PlayerController.Instance.Position.y) <= 0.3f) || Vector3.Distance(npcController.Position, PlayerController.Instance.Position) <= 1f;
			}
			if (flag)
			{
				if (isWaitKunnanXuanZe || waitLeavePos)
				{
					flag = false;
				}
				else if (kunnanxuanzeResult)
				{
					flag = true;
				}
				else if (kunnanTiShi)
				{
					flag = false;
					isWaitKunnanXuanZe = true;
					kunnanxuanzeResult = false;
					waitLeavePos = false;
					MessageBox.Instance.ShowWeiXian(null, delegate
					{
						isWaitKunnanXuanZe = false;
						kunnanxuanzeResult = true;
					}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
					{
						isWaitKunnanXuanZe = false;
						kunnanxuanzeResult = false;
						waitLeavePos = true;
					});
				}
			}
			else
			{
				waitLeavePos = false;
			}
			break;
		}
		case conditiontype.qiyuCondition:
			if (AnswerViewNew.IsMatchMultCondition(conditionStr, null))
			{
				flag = true;
			}
			break;
		case conditiontype.CheckUnitJingJie:
			flag = CheckUnitJingJie(conditionStr);
			break;
		case conditiontype.CheckPlayerMakeItem:
			flag = CheckPlayerMakeItem();
			break;
		case conditiontype.CheckTimeAchived:
			flag = CheckTimeAchived();
			break;
		}
		if (flag)
		{
			OnAchieved();
		}
		return flag;
	}

	private bool CheckTimeAchived()
	{
		if (PlayerQuest.mainQuestTimeSecond >= (double)(conditionData.waittime.waittime * 60))
		{
			return true;
		}
		return false;
	}

	private bool CheckPlayerMakeItem()
	{
		long itemId = conditionData.itemIdData.itemId;
		if (WorldManager.Instance.m_PlayerEntity.livingMakedItems.TryGetValue(itemId, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}

	private bool CheckUnitJingJie(string condition)
	{
		if (string.IsNullOrEmpty(condition))
		{
			return false;
		}
		string[] array = condition.Split("|");
		if (array.Length < 3)
		{
			return false;
		}
		long guid = long.Parse(array[0]);
		DataMgr.ConditionMakeInt64(ModId, ref guid, NpcPrototype.IsModReserve);
		string text = array[1];
		int num = int.Parse(array[2]);
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return false;
		}
		int jingjieGangLevel = npcEntity.jingjieGangLevel;
		return text switch
		{
			"==" => jingjieGangLevel == num, 
			">" => jingjieGangLevel > num, 
			"<" => jingjieGangLevel < num, 
			">=" => jingjieGangLevel >= num, 
			"<=" => jingjieGangLevel <= num, 
			_ => false, 
		};
	}

	public void ForceAchieve()
	{
		OnAchieved(isForce: true);
		if (WorldManager.Instance.m_PlayerEntity != null && !WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme.ContainsKey(id))
		{
			WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme[id] = PlayerQuest.mainQuestTimeSecond;
		}
	}

	public static void UpdateConditionGroupState(long groupid)
	{
		List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (item.IsCanShow())
			{
				item.UpdateAchievedState();
			}
		}
	}

	public static void UpdateNotShowConditionGroupState(long groupid)
	{
		List<ConditionPrototype> infoListByGroup = GetInfoListByGroup(groupid);
		if (infoListByGroup == null)
		{
			return;
		}
		bool flag = false;
		foreach (ConditionPrototype item in infoListByGroup)
		{
			if (!item.IsCanShow() && item.CheckCanShow())
			{
				flag = true;
			}
		}
		if (flag)
		{
			(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView)?.RefreshQuest();
		}
	}

	private bool OnEventHandle(MPEventArgs mpEventArgs)
	{
		switch (mpEventArgs.Type)
		{
		case MPETypes.ON_DO_NEXT_CHAT:
		{
			if (mpEventArgs.Params.Count < 2 || !(mpEventArgs.Params[0] is NpcChatView) || !(mpEventArgs.Params[1] is Dialoguelist))
			{
				break;
			}
			NpcChatView npcChatView = mpEventArgs.Params[0] as NpcChatView;
			Dialoguelist dialoguelist = mpEventArgs.Params[1] as Dialoguelist;
			if (!ConditionShowAnimPrototype.mTemplateList.TryGetValue(conditionShowAnimId, out var value))
			{
				break;
			}
			List<long> chatNpcAnimSetList = value.chatNpcAnimSetList;
			int num = value.type;
			if ((uint)(num - 1) > 1u)
			{
				break;
			}
			if (npcChatView.npcid > 0)
			{
				PlayNpcChatAnim(npcChatView.npcid, chatNpcAnimSetList);
			}
			else if (dialoguelist.moduleId > 0)
			{
				long num2 = 0L;
				if (type == conditiontype.talktonpc)
				{
					num2 = conditionData.npcIdData.npcId;
				}
				else if (type == conditiontype.talkedtonpc)
				{
					num2 = ((conditionData.npcIdsData.npcIds.Count > 0) ? conditionData.npcIdsData.npcIds[0] : 0);
				}
				if (WorldManager.Instance.GetEntity(num2) is NpcEntity { m_NpcPrototype: not null } npcEntity && npcEntity.m_NpcPrototype.baseId == dialoguelist.moduleId && npcEntity.m_UnitController != null)
				{
					PlayNpcChatAnim(num2, chatNpcAnimSetList);
				}
			}
			else if (dialoguelist.moduleId == 0)
			{
				PlayNpcChatAnim(PlayerController.Instance.guid, chatNpcAnimSetList);
			}
			break;
		}
		case MPETypes.ON_NPCCHATVIEW_OPEN:
			CameraControllerNew.Instance.SetLockDistance(isLock: true);
			break;
		case MPETypes.ON_NPCCHATVIEW_CLOSE:
		{
			CameraControllerNew.Instance.SetLockDistance(isLock: false);
			m_NpcPlayedAnimIndex.Clear();
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandle));
			break;
		}
		}
		return true;
	}

	private void PlayNpcChatAnim(long talkNpcId, List<long> chatNpcAnimSet)
	{
		if (chatNpcAnimSet.Count <= 0)
		{
			return;
		}
		Dictionary<long, List<string>> dictionary = (from e in chatNpcAnimSet.Select(delegate(long e)
			{
				ConditionNpcAnimPrototype.mTemplateList.TryGetValue(e, out var value3);
				return value3;
			})
			where e != null
			select e).ToDictionary((ConditionNpcAnimPrototype e) => e.npcId, (ConditionNpcAnimPrototype e) => e.chatAnimList);
		if (talkNpcId == PlayerController.Instance.guid)
		{
			if ((PlayerController.Instance.m_AnimationComponent.IsFinishedCurAnim() || PlayerController.Instance.m_AnimationComponent.IsAnimName("idle")) && dictionary.TryGetValue(talkNpcId, out var value) && value.Count > 0)
			{
				if (!m_NpcPlayedAnimIndex.ContainsKey(talkNpcId))
				{
					m_NpcPlayedAnimIndex[talkNpcId] = 0;
				}
				int num = m_NpcPlayedAnimIndex[talkNpcId];
				if (num >= value.Count)
				{
					num = 0;
					m_NpcPlayedAnimIndex[talkNpcId] = 0;
				}
				string text = value[num];
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("NPC: {0} play animation: {1}", talkNpcId, text);
				}
				PlayerController.Instance.m_AnimationComponent.SetAnimFinishPlayIdle();
				PlayerController.Instance.m_AnimationComponent.PlayAnim(text);
				num++;
				m_NpcPlayedAnimIndex[talkNpcId] = num;
			}
			return;
		}
		NpcController npcController = WorldManager.Instance.GetController(talkNpcId) as NpcController;
		List<string> value2;
		if (npcController == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("没有找到npcId:{0} 的NpcController", talkNpcId);
			}
		}
		else if ((npcController.m_AnimationComponent.IsFinishedCurAnim() || npcController.m_AnimationComponent.IsAnimName("idle")) && dictionary.TryGetValue(talkNpcId, out value2) && value2.Count > 0)
		{
			if (!m_NpcPlayedAnimIndex.ContainsKey(talkNpcId))
			{
				m_NpcPlayedAnimIndex[talkNpcId] = 0;
			}
			int num2 = m_NpcPlayedAnimIndex[talkNpcId];
			if (num2 >= value2.Count)
			{
				num2 = 0;
				m_NpcPlayedAnimIndex[talkNpcId] = 0;
			}
			string text2 = value2[num2];
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("NPC: {0} play animation: {1}", talkNpcId, text2);
			}
			npcController.m_AnimationComponent.SetAnimFinishPlayIdle();
			npcController.m_AnimationComponent.PlayAnim(text2);
			num2++;
			m_NpcPlayedAnimIndex[talkNpcId] = num2;
		}
	}

	public static void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("achievedconditions", achievedconditions);
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("AchievedConditionTatgets");
		jsonWriterWrap.WriteObjectStart();
		foreach (KeyValuePair<int, List<string>> achievedConditionTatget in AchievedConditionTatgets)
		{
			jsonWriterWrap.WritePropertyJson(achievedConditionTatget.Key.ToString(), achievedConditionTatget.Value);
		}
		jsonWriterWrap.WriteEndObject();
		data.WritePropertyJson("achievedShowConditions", canShowDynamicConds);
		data.WritePropertyJson("closedDynamicConds", closedDynamicConds);
	}

	public static void Load(JsonData data)
	{
		achievedconditions = JsonMapper.ToObject<List<long>>(data["achievedconditions"].ToString());
		JsonData jsonData = data["AchievedConditionTatgets"];
		AchievedConditionTatgets.Clear();
		foreach (string key in jsonData.Keys)
		{
			if (!(key == "keys"))
			{
				AchievedConditionTatgets.Add(int.Parse(key), JsonMapper.ToObject<List<string>>(data["AchievedConditionTatgets"][key].ToString()));
			}
		}
		if (data.ContainsKey("achievedShowConditions"))
		{
			canShowDynamicConds = JsonMapper.ToObject<List<long>>(data["achievedShowConditions"].ToString());
		}
		if (data.ContainsKey("closedDynamicConds"))
		{
			closedDynamicConds = JsonMapper.ToObject<List<long>>(data["closedDynamicConds"].ToString());
		}
	}

	public static void Clear()
	{
		achievedconditions.Clear();
		AchievedConditionTatgets.Clear();
		canShowDynamicConds.Clear();
		closedDynamicConds.Clear();
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "condition_group", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.desc);
			}
		}
	}
}
