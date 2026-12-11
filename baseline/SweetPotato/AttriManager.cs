using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class AttriManager
{
	public static List<int> rdmNpcJingjieXiuWeiLimit = new List<int>
	{
		0, 12320, 26400, 42240, 59840, 79200, 100320, 123200, 147840, 177760,
		212960, 253440, 299200, 350240
	};

	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	public Dictionary<short, int> m_valueResult = new Dictionary<short, int>();

	public Dictionary<byte, Dictionary<short, int>> m_value = new Dictionary<byte, Dictionary<short, int>>();

	public static Dictionary<int, int> hsljLimitAttris = new Dictionary<int, int>
	{
		{ 0, 3118248 },
		{ 1, 21905 },
		{ 4, 1199 },
		{ 5, 1199 },
		{ 6, 1199 },
		{ 7, 1045 },
		{ 8, 1043 },
		{ 9, 1189 },
		{ 10, 481 },
		{ 11, 481 },
		{ 20, 7903 },
		{ 21, 7491 },
		{ 22, 13564 },
		{ 23, 13562 },
		{ 24, 5016 },
		{ 25, 4895 },
		{ 26, 2470 },
		{ 27, 2479 },
		{ 28, 2728 },
		{ 29, 2728 },
		{ 30, 2728 },
		{ 31, 2728 },
		{ 32, 2728 },
		{ 74, 3726 },
		{ 75, 3485 },
		{ 76, 59 }
	};

	public Dictionary<int, int> m_valueBase;

	public int gongliRate;

	public int m_AttriDirty;

	public bool m_RecoverHpMp;

	private static int[] checkPct = new int[11]
	{
		1000, 1020, 1021, 1022, 1023, 1024, 1025, 1026, 1027, 1074,
		1075
	};

	private static readonly ProfilerMarker sInitLoad = new ProfilerMarker("AttriManager.InitLoad");

	private static readonly ProfilerMarker sGetAttriResult = new ProfilerMarker("GetAttriResult");

	private static List<AttriType>[] typeList = new List<AttriType>[6]
	{
		new List<AttriType>
		{
			AttriType.FuQi,
			AttriType.RongMao,
			AttriType.KouCai,
			AttriType.ShangDao,
			AttriType.DanShi,
			AttriType.XiuYang,
			AttriType.JianRen,
			AttriType.HaoShuang
		},
		new List<AttriType>
		{
			AttriType.FuQi,
			AttriType.RongMao,
			AttriType.KouCai,
			AttriType.ShangDao,
			AttriType.DanShi,
			AttriType.XiuYang,
			AttriType.JianRen,
			AttriType.HaoShuang
		},
		new List<AttriType>
		{
			AttriType.LianQi,
			AttriType.LianDan,
			AttriType.QiaoShou,
			AttriType.FengRen,
			AttriType.NiangJiu,
			AttriType.PenRen
		},
		new List<AttriType>
		{
			AttriType.QinYi,
			AttriType.QiYi,
			AttriType.ShuFa,
			AttriType.HuaDao,
			AttriType.JiuLiang,
			AttriType.ChuiDiao
		},
		new List<AttriType>
		{
			AttriType.DaoFa,
			AttriType.JianShu,
			AttriType.BoJi,
			AttriType.QiangGun,
			AttriType.BinXue,
			AttriType.GuiXue
		},
		new List<AttriType>
		{
			AttriType.DaoXue,
			AttriType.FoXue,
			AttriType.RuXue,
			AttriType.MoXue,
			AttriType.MoFaXue,
			AttriType.NongXue
		}
	};

	private static readonly ProfilerMarker sModAttriField = new ProfilerMarker("ModAttriField");

	private static readonly ProfilerMarker s_ModAttriField_Consumable = new ProfilerMarker("ModAttriField.GainConsume");

	private static readonly ProfilerMarker s_ModAttriField_PingJing = new ProfilerMarker("ModAttriField.PingJingCheck");

	private static readonly ProfilerMarker s_ModAttriField_ShowMsg = new ProfilerMarker("ModAttriField.ShowMsg");

	private static readonly ProfilerMarker s_ModAttriField_PlayerLogic = new ProfilerMarker("ModAttriField.PlayerLogic");

	private static readonly ProfilerMarker s_ModAttriField_PlayerLogic_TeJi = new ProfilerMarker("ModAttriField.PlayerLogic.TeJi");

	private static readonly ProfilerMarker s_ModAttriField_UIRefresh = new ProfilerMarker("ModAttriField.UIRefresh");

	private static readonly ProfilerMarker sReCalAttri = new ProfilerMarker("ReCalAttri");

	private static readonly ProfilerMarker sReCalAttriValueResult = new ProfilerMarker("ReCalAttri.ValueResult");

	public Dictionary<short, int> m_valueResultTempBeforceTransf = new Dictionary<short, int>();

	private static readonly ProfilerMarker sReCalAttriEquip = new ProfilerMarker("ReCalAttriEquip");

	private static readonly ProfilerMarker sReCalAttriBuff = new ProfilerMarker("ReCalAttriBuff");

	private static readonly ProfilerMarker sReCalAttrJingjie = new ProfilerMarker("ReCalAttriBuff");

	private static readonly ProfilerMarker sReCalAttrJingmai = new ProfilerMarker("ReCalAttrJingmai");

	private static readonly ProfilerMarker sReCalAttrJingmaiPlayer = new ProfilerMarker("ReCalAttrJingmai.Player");

	private static readonly ProfilerMarker sReCalAttrJingmaiAttrMap = new ProfilerMarker("ReCalAttrJingmai.AttrMap");

	private static readonly ProfilerMarker sReCalAttrMiJi = new ProfilerMarker("ReCalAttrMiJi");

	private static readonly ProfilerMarker sReCalAttrWordEntry = new ProfilerMarker("ReCalAttrWordEntry");

	private static readonly ProfilerMarker sReCalAttrNpcDynamic = new ProfilerMarker("ReCalAttrNpcDynamic");

	private static readonly ProfilerMarker sReCalAttrTeJi = new ProfilerMarker("ReCalAttriBuff");

	private static readonly ProfilerMarker sReCalAttrLianZhao = new ProfilerMarker("ReCalAttrLianZhao");

	public AttriManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
	}

	public void Clear()
	{
		m_valueResult.Clear();
		m_value.Clear();
		m_valueBase?.Clear();
		gongliRate = 0;
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_UnitEntity.IsNormalNpc() && !m_UnitEntity.isTeamFlag)
		{
			return;
		}
		if (m_UnitEntity.m_bInitLoad)
		{
			if (m_value.ContainsKey(0) && m_value[0].Count() > 0)
			{
				data.WritePropertyJson("m_valueBase", m_value[0]);
			}
		}
		else if (m_valueBase != null)
		{
			data.WritePropertyJson("m_valueBase", m_valueBase);
		}
		if (gongliRate != 0)
		{
			data.WriteProperty("gongliRate", gongliRate);
		}
	}

	public void Load(JsonData data)
	{
		if (m_UnitEntity.IsNormalNpc() && !m_UnitEntity.isTeamFlag)
		{
			return;
		}
		if (data.ContainsKey("m_valueBase"))
		{
			m_valueBase = JsonMapper.ToObject<Dictionary<int, int>>(data["m_valueBase"].ToString());
			int[] array = checkPct;
			foreach (int key in array)
			{
				m_valueBase.TryGetValue(key, out var value);
				if (value < -30)
				{
					m_valueBase[key] = -30;
				}
			}
		}
		if (data.ContainsKey("gongliRate"))
		{
			gongliRate = int.Parse(data["gongliRate"].ToString());
		}
	}

	public void InitLoad(bool mbClear = true)
	{
		using (sInitLoad.Auto())
		{
			if (m_valueBase == null)
			{
				return;
			}
			foreach (KeyValuePair<int, int> item in m_valueBase)
			{
				if (item.Value != 0)
				{
					SetAttriField((AttriType)item.Key, item.Value);
				}
			}
			if (mbClear)
			{
				m_valueBase.Clear();
				m_valueBase.TrimExcess();
			}
		}
	}

	private bool CheckUpPingJing(AttriType attritype, int value)
	{
		if (m_UnitEntity != null && WorldManager.Instance.m_PlayerEntity != null && m_UnitEntity.guid != WorldManager.Instance.m_PlayerEntity.guid)
		{
			return false;
		}
		if ((attritype >= AttriType.DaoFa && attritype <= AttriType.QiangGun) || (attritype >= AttriType.DaoXue && attritype <= AttriType.ChuiDiao) || attritype == AttriType.BuKuai)
		{
			int skillLevel = Tools.GetSkillLevel(value);
			int skillLevel2 = Tools.GetSkillLevel(value + 1);
			if (skillLevel < skillLevel2 && WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntLevel(attritype) > skillLevel)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalStringArray.m_AttrName[(int)attritype] + LocalString.pinjing);
				return true;
			}
		}
		return false;
	}

	public int GetAttriResult(AttriType attritype, bool reCal = true, int customType = 0)
	{
		using (sGetAttriResult.Auto())
		{
			if (m_AttriDirty != 0 && reCal)
			{
				ReCalAttri(customType);
			}
			int value = 0;
			m_valueResult.TryGetValue((short)attritype, out value);
			if (CheckUpPingJing(attritype, value))
			{
				ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, attritype, 1);
				value++;
			}
			int num = 0;
			if (WorldManager.Instance.m_AttriTypeLimit != null && (int)attritype < WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit.Length)
			{
				num = WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit[(int)attritype];
			}
			if (num > 0)
			{
				return Mathf.Min(value, num);
			}
			return value;
		}
	}

	public int GetRenGeAttri()
	{
		int num = 0;
		for (int i = 0; i < typeList[0].Count; i++)
		{
			num += GetAttriResult(typeList[0][i]);
		}
		return num;
	}

	public int GetMenPaiAttri(MenPaiAttriType type)
	{
		int num = 0;
		List<AttriType> list = null;
		switch (type)
		{
		case MenPaiAttriType.商业:
			list = typeList[1];
			break;
		case MenPaiAttriType.农业:
		case MenPaiAttriType.人数:
		case MenPaiAttriType.巧匠:
			list = typeList[2];
			break;
		case MenPaiAttriType.繁荣:
		case MenPaiAttriType.矿业:
		case MenPaiAttriType.技业:
			list = typeList[3];
			break;
		case MenPaiAttriType.安定:
			list = typeList[4];
			break;
		case MenPaiAttriType.名声:
		case MenPaiAttriType.天工:
			list = typeList[5];
			break;
		}
		for (int i = 0; i < list?.Count; i++)
		{
			num += GetAttriResult(list[i]);
		}
		return num;
	}

	public int GetAttriResultAndWordAttri(AttriType attritype, SpellPrototype spellPrototype)
	{
		if (attritype >= AttriType.ATT_COUNT)
		{
			return 0;
		}
		int num = 0;
		if (m_AttriDirty != 0)
		{
			ReCalAttri();
		}
		int value = 0;
		m_valueResult.TryGetValue((short)((short)attritype + 1000), out value);
		int value2 = 0;
		m_valueResult.TryGetValue((short)attritype, out value2);
		int num2 = (int)((float)value2 / ((float)(100 + value) / 100f));
		int hideAttriInAttack = m_UnitEntity.m_WordEntryManager.GetHideAttriInAttack(attritype, spellPrototype);
		int hideAttriInAttack2 = m_UnitEntity.m_WordEntryManager.GetHideAttriInAttack(attritype + 1000, spellPrototype);
		num = num2 + hideAttriInAttack;
		num = (int)((float)num * (1f + (float)(value + hideAttriInAttack2) / 100f));
		int num3 = 0;
		if (WorldManager.Instance.m_AttriTypeLimit != null && (int)attritype < WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit.Length && attritype >= AttriType.HpMax)
		{
			num3 = WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit[(int)attritype];
		}
		if (num3 > 0)
		{
			num = Mathf.Min(num, num3);
		}
		return num;
	}

	public void SetAttriField(AttriType attritype, int value, int minValue = -1, int maxValue = -1, bool setDirty = false)
	{
		if (minValue != -1 && value > maxValue)
		{
			value = maxValue;
		}
		if (maxValue != -1 && value < minValue)
		{
			value = minValue;
		}
		Dictionary<short, int> value2 = null;
		if (!m_value.TryGetValue(0, out value2))
		{
			value2 = new Dictionary<short, int>();
			m_value.Add(0, value2);
		}
		if (m_valueResult.ContainsKey((short)attritype))
		{
			m_valueResult[(short)attritype] = value;
		}
		else
		{
			m_valueResult.Add((short)attritype, value);
		}
		if (value2.ContainsKey((short)attritype))
		{
			value2[(short)attritype] = value;
		}
		else
		{
			value2.Add((short)attritype, value);
		}
		if (value == 0)
		{
			m_valueResult.Remove((short)attritype);
			value2.Remove((short)attritype);
		}
		if (setDirty)
		{
			SetDirty();
		}
	}

	public bool IsNeedPopMsg(AttriType attritype)
	{
		if (attritype == AttriType.FieldHp || attritype == AttriType.FieldMp || attritype == AttriType.FieldJingLi || attritype == AttriType.FieldQingGong || attritype == AttriType.HpMax || attritype == AttriType.MpMax || attritype == AttriType.JingliMax || attritype == AttriType.QingGongMax)
		{
			return false;
		}
		return true;
	}

	public void AddAttriField(AttriType attritype, int value, bool isBuyOrSell = false)
	{
		int change = value;
		float num = 0f;
		float num2 = 0f;
		if (attritype == AttriType.ShangDao || attritype == AttriType.KouCai)
		{
			if (isBuyOrSell)
			{
				num = 8.6315f;
				num2 = -16.263f;
				change = CalculateGrowthValue(value, num, num2);
			}
			else
			{
				num = 4.6667f;
				num2 = -8.3333f;
				change = CalculateGrowthValue(value, num, num2);
			}
		}
		if (GetAttriResult(attritype) < 500 || attritype == AttriType.RongMao)
		{
			ModAttriField(attritype, change, mbShowMsg: true, -1, 500);
			if (GetAttriResult(attritype) > 500)
			{
				SetAttriField(attritype, 500);
			}
		}
	}

	public int CheckRongMao()
	{
		int num = 0;
		List<Item> equipedItemList = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedItemList();
		Item item = null;
		for (int i = 0; i < equipedItemList.Count; i++)
		{
			if (equipedItemList[i] != null || equipedItemList[i] != item)
			{
				item = equipedItemList[i];
				num += CalculateGrowthValue(item.GetSellPrice(), 62.876f, -231.504f);
			}
		}
		if (num > GetAttriResult(AttriType.RongMao))
		{
			return GetAttriResult(AttriType.RongMao) + num;
		}
		return 0;
	}

	public int CalculateGrowthValue(float itemPrice, float A_Value, float B_Value)
	{
		if (itemPrice <= 0f)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("物品价格不能为0或负数，将返回最低成长值 1.");
			}
			return 1;
		}
		float num = Mathf.Log10(itemPrice);
		int b = Mathf.RoundToInt(A_Value * num + B_Value);
		return Mathf.Max(1, b);
	}

	public int ModAttriField(AttriType attritype, int change, bool mbShowMsg = true, int minValue = -1, int maxValue = -1, bool checkTeJi = true, bool calGainConsume = true, bool mbIgnorePingJing = false, bool mbSetDirty = true, bool fromDaZuo = false)
	{
		int change2 = change;
		if (attritype == AttriType.GanWu || attritype == AttriType.Money || attritype == AttriType.XiuWei)
		{
			mbSetDirty = false;
		}
		using (sModAttriField.Auto())
		{
			if (change == 0)
			{
				return change;
			}
			if (attritype == AttriType.XiuWei || attritype == AttriType.Money || attritype == AttriType.GanWu || attritype == AttriType.RongMao)
			{
				minValue = 0;
			}
			using (s_ModAttriField_Consumable.Auto())
			{
				if (calGainConsume)
				{
					if (change > 0)
					{
						m_UnitEntity.m_UnitController?.GetAttriGainAdditionRand((int)attritype, ref change);
					}
					else
					{
						m_UnitEntity.m_UnitController?.GetAttriConsumeReduceRand((int)attritype, ref change);
					}
				}
			}
			using (s_ModAttriField_PingJing.Auto())
			{
				if (false && !mbIgnorePingJing && !WorldManager.Instance.m_PlayerEntity.m_JoinTeamIdList.Contains(m_UnitEntity.guid) && ((attritype >= AttriType.DaoFa && attritype <= AttriType.QiangGun) || (attritype >= AttriType.DaoXue && attritype <= AttriType.ChuiDiao) || attritype == AttriType.BuKuai))
				{
					int attriResult = GetAttriResult(attritype);
					int skillLevel = Tools.GetSkillLevel(attriResult);
					int attriResult2 = GetAttriResult((AttriType)((short)attritype + 1000));
					int skillLevel2 = Tools.GetSkillLevel(attriResult + (int)((float)change * ((float)(100 + attriResult2) / 100f)));
					if (skillLevel < skillLevel2)
					{
						if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
						{
							if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntLevel(attritype) <= skillLevel)
							{
								CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.pingjinidentity2, LocalStringArray.m_AttrName[(int)attritype]));
								change = (int)((float)(Tools.LVL_GRADE[skillLevel] - attriResult) / ((float)(100 + attriResult2) / 100f));
								if (change <= 0)
								{
									return change;
								}
							}
						}
						else
						{
							change = (int)((float)(Tools.LVL_GRADE[skillLevel] - attriResult) / ((float)(100 + attriResult2) / 100f));
							if (change <= 0)
							{
								return change;
							}
						}
					}
				}
				if ((attritype >= AttriType.DaoFa && attritype <= AttriType.QiangGun) || (attritype >= AttriType.DaoXue && attritype <= AttriType.ChuiDiao) || attritype == AttriType.BuKuai)
				{
					int attriResult3 = GetAttriResult(attritype, reCal: false);
					if (attriResult3 >= 1000)
					{
						change = -(attriResult3 - 1000);
					}
				}
				if (attritype == AttriType.DaoDe)
				{
					int value = 0;
					m_valueResult.TryGetValue((short)attritype, out value);
					if (value >= 100)
					{
						m_valueResult[(short)attritype] = 100;
						if (change > 0)
						{
							change = 0;
						}
					}
				}
			}
			bool flag = WorldManager.Instance.IsPlayer(m_UnitEntity.guid);
			using (s_ModAttriField_ShowMsg.Auto())
			{
				if (mbShowMsg && flag && IsNeedPopMsg(attritype) && LocalStringArray.m_AttrName.Length > (int)attritype)
				{
					if (change >= 0)
					{
						string msg = $"{LocalStringArray.m_AttrName[(int)attritype]} x {change}";
						HintUILayer.Instance.PopGetItemMsg(msg, "<color=#2EDFA3>" + LocalString.get + "</color>");
					}
					else if (change < 0)
					{
						string msg2 = $"{LocalStringArray.m_AttrName[(int)attritype]} x {-change}";
						HintUILayer.Instance.PopGetItemMsg(msg2, "<color=#e25757>" + LocalString.kouchu + "</color>");
					}
				}
			}
			ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, attritype, change, minValue, maxValue);
			if (m_valueResult.ContainsKey((short)attritype))
			{
				long num = (long)m_valueResult[(short)attritype] + (long)change;
				if (num > int.MaxValue)
				{
					m_valueResult[(short)attritype] = int.MaxValue;
				}
				else
				{
					m_valueResult[(short)attritype] = (int)num;
				}
			}
			else
			{
				m_valueResult.Add((short)attritype, change);
			}
			if (mbSetDirty)
			{
				SetDirty();
			}
			using (s_ModAttriField_PlayerLogic.Auto())
			{
				if (flag)
				{
					if (!Singleton<HuaShanLunJianManager>.Instance.IsBattle)
					{
						WorldManager.Instance?.m_PlayerEntity?.m_Quest?.DispatchQiYuConditionCheck(NewConditionType.NPCATTRI);
					}
					WorldManager.Instance?.m_PlayerEntity?.m_StuntManager.OnAttriChange();
					using (s_ModAttriField_PlayerLogic_TeJi.Auto())
					{
						if (checkTeJi && change > 0 && m_UnitEntity is PlayerEntity playerEntity && (attritype == AttriType.GanWu || attritype == AttriType.XiuWei))
						{
							int attriResult4 = GetAttriResult(AttriType.RuXue);
							if (0 + Mathf.RoundToInt(10000f * playerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.GanWuXiuWeiGetCountAdd, attriResult4)) > Random.Range(0, 10000) || CheckDouble())
							{
								change += ModAttriField(attritype, change2, mbShowMsg, minValue, maxValue, checkTeJi: false);
							}
						}
					}
					switch (attritype)
					{
					case AttriType.DaoFa:
					case AttriType.JianShu:
					case AttriType.BoJi:
					case AttriType.QiangGun:
					case AttriType.Anqi:
					case AttriType.DaoDe:
						WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_NPCATTRI);
						WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_IsPlayerJoinedCurrentNpcMenPai);
						break;
					}
				}
			}
			using (s_ModAttriField_UIRefresh.Auto())
			{
				if (flag && (attritype == AttriType.XiuWei || attritype == AttriType.Money || attritype == AttriType.GanWu || attritype == AttriType.FieldJingLi))
				{
					MonoSingleton<PlayerStatusUI>.Instance?.RefreshText();
				}
			}
			return change;
		}
	}

	public bool CheckDouble()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(10301L) && Tools.GetGameTimeHour(PlayerQuest.mainQuestTimeSecond) / 2 == 3)
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(10302L))
		{
			int gameTimeMonth = Tools.GetGameTimeMonth(PlayerQuest.mainQuestTimeSecond);
			int gameTimeDay = Tools.GetGameTimeDay(PlayerQuest.mainQuestTimeSecond);
			if ((gameTimeMonth > 6 || gameTimeDay >= 10) && (gameTimeMonth <= 7 || gameTimeDay < 20))
			{
				return true;
			}
		}
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(10303L))
		{
			int gameTimeMonth2 = Tools.GetGameTimeMonth(PlayerQuest.mainQuestTimeSecond);
			int gameTimeDay2 = Tools.GetGameTimeDay(PlayerQuest.mainQuestTimeSecond);
			if ((gameTimeMonth2 >= 11 && gameTimeDay2 >= 20) || (gameTimeMonth2 == 0 && gameTimeDay2 < 20))
			{
				return true;
			}
		}
		return false;
	}

	public void ModAttri(ATTRI_SOURCE_TYPE sourcetype, AttriType attritype, int change, int minValue = -1, int maxValue = -1)
	{
		if (change == 0)
		{
			return;
		}
		Dictionary<short, int> value = null;
		if (!m_value.TryGetValue((byte)sourcetype, out value))
		{
			value = new Dictionary<short, int>();
			m_value.Add((byte)sourcetype, value);
		}
		if (value.ContainsKey((short)attritype))
		{
			long num = (long)value[(short)attritype] + (long)change;
			if (num > int.MaxValue)
			{
				value[(short)attritype] = int.MaxValue;
			}
			else
			{
				value[(short)attritype] = (int)num;
			}
		}
		else
		{
			value.Add((short)attritype, change);
		}
		if (minValue != -1 && value[(short)attritype] < minValue)
		{
			value[(short)attritype] = minValue;
		}
		if (maxValue != -1 && m_value[(byte)sourcetype][(short)attritype] > maxValue)
		{
			value[(short)attritype] = maxValue;
		}
	}

	private void ReCalAttri(int customType = 0)
	{
		using (sReCalAttri.Auto())
		{
			int value = 0;
			m_valueResult.TryGetValue(0, out value);
			int value2 = 0;
			m_valueResult.TryGetValue(1, out value2);
			m_valueResult.TryGetValue(48, out var value3);
			m_valueResult.Clear();
			ReCalAttriBase();
			ReCalAttriEquip();
			ReCalAttriBuff();
			ReCalAttrJingjie();
			ReCalAttrTeJi();
			ReCalAttrWordEntry();
			ReCalAttrJingmai(value3);
			ReCalAttrMiJi();
			ReCalAttrNpcDynamic();
			ReCalAttrLianZhao();
			using (sReCalAttriValueResult.Auto())
			{
				foreach (KeyValuePair<byte, Dictionary<short, int>> item in m_value)
				{
					foreach (KeyValuePair<short, int> item2 in item.Value)
					{
						if ((item2.Key >= 0 && item2.Key < 95) || (item2.Key >= 1000 && item2.Key < 1095))
						{
							if (m_valueResult.ContainsKey(item2.Key))
							{
								m_valueResult[item2.Key] += item2.Value;
							}
							else
							{
								m_valueResult.Add(item2.Key, item2.Value);
							}
						}
					}
				}
				for (short num = 0; num < 95; num++)
				{
					if (m_valueResult.ContainsKey(num))
					{
						if (m_valueResult.ContainsKey((short)(num + 1000)))
						{
							float num2 = (float)(100 + m_valueResult[(short)(num + 1000)]) / 100f;
							num2 = ((num2 < 0f) ? 0f : num2);
							m_valueResult[num] = (int)((float)m_valueResult[num] * num2);
						}
						if (gongliRate != 0)
						{
							switch ((AttriType)num)
							{
							case AttriType.HpMax:
							case AttriType.MpMax:
							case AttriType.YuanQi:
							case AttriType.GenGu:
							case AttriType.JinGu:
							case AttriType.NeiXi:
							case AttriType.TiPo:
							case AttriType.JingShen:
							case AttriType.ShenFa:
							case AttriType.ZhuanZhu:
							case AttriType.WaiAttack:
							case AttriType.NeiAttack:
							case AttriType.WaiDefence:
							case AttriType.NeiDefence:
							case AttriType.ZhuXin:
							case AttriType.YuXin:
							case AttriType.YaoHai:
							case AttriType.HuaJie:
							case AttriType.Yin:
							case AttriType.Yang:
							case AttriType.Gang:
							case AttriType.Rou:
							case AttriType.Du:
							case AttriType.Hit:
							case AttriType.Dodge:
								m_valueResult[num] = (int)((float)m_valueResult[num] * ((float)(100 + gongliRate) / 100f));
								break;
							}
						}
					}
				}
				if (m_UnitEntity != null && m_UnitEntity.guid == 1)
				{
					m_valueResultTempBeforceTransf.Clear();
					foreach (KeyValuePair<short, int> item3 in m_valueResult)
					{
						if (!m_valueResultTempBeforceTransf.ContainsKey(item3.Key))
						{
							m_valueResultTempBeforceTransf.Add(item3.Key, item3.Value);
						}
					}
				}
				Tools.TransfromAttriDic(ref m_valueResult);
				if (m_UnitEntity != null)
				{
					if (m_UnitEntity.isHSLJNpc)
					{
						foreach (KeyValuePair<int, int> hsljLimitAttri in hsljLimitAttris)
						{
							if (m_valueResult.ContainsKey((short)hsljLimitAttri.Key))
							{
								m_valueResult[(short)hsljLimitAttri.Key] = Mathf.Min(hsljLimitAttri.Value, m_valueResult[(short)hsljLimitAttri.Key]);
							}
						}
					}
					else
					{
						LimitAttri();
					}
				}
				m_AttriDirty = 0;
				if (m_valueResult.ContainsKey(2) && m_valueResult.ContainsKey(0) && m_valueResult.ContainsKey(3) && m_valueResult.ContainsKey(1) && m_valueResult.ContainsKey(83) && m_valueResult.ContainsKey(84))
				{
					if (m_valueResult[2] > m_valueResult[0])
					{
						m_valueResult[2] = m_valueResult[0];
					}
					if (m_valueResult[3] > m_valueResult[1])
					{
						m_valueResult[3] = m_valueResult[1];
					}
					if (m_valueResult[83] > m_valueResult[84])
					{
						m_valueResult[83] = m_valueResult[84];
					}
				}
				if (m_RecoverHpMp)
				{
					int attriResult = GetAttriResult(AttriType.HpMax);
					int attriResult2 = GetAttriResult(AttriType.MpMax);
					ModAttriField(AttriType.FieldHp, attriResult - value, mbShowMsg: false, 0, attriResult);
					ModAttriField(AttriType.FieldMp, attriResult2 - value2, mbShowMsg: false, 0, attriResult2);
					m_RecoverHpMp = false;
				}
			}
		}
	}

	private void LimitAttri()
	{
		if (!(WorldManager.Instance.m_AttriTypeLimit != null))
		{
			return;
		}
		for (int i = 0; i < WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit.Length; i++)
		{
			if (m_valueResult.ContainsKey((short)i))
			{
				int num = WorldManager.Instance.m_AttriTypeLimit.attriTypeLimit[i];
				if (num > 0)
				{
					m_valueResult[(short)i] = Mathf.Min(m_valueResult[(short)i], num);
				}
			}
		}
	}

	public void RecoverHpMp()
	{
		SetAttriField(AttriType.FieldHp, GetAttriResult(AttriType.HpMax));
		SetAttriField(AttriType.FieldMp, GetAttriResult(AttriType.MpMax));
	}

	public void ResetFieldFull(bool canRecoveryJingli = true)
	{
		SetAttriField(AttriType.FieldHp, GetAttriResult(AttriType.HpMax));
		SetAttriField(AttriType.FieldMp, GetAttriResult(AttriType.MpMax));
		if (canRecoveryJingli)
		{
			SetAttriField(AttriType.FieldJingLi, GetAttriResult(AttriType.JingliMax));
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			SetAttriField(AttriType.FieldQingGong, GetAttriResult(AttriType.QingGongMax));
		}
	}

	public void SetFeildWhenMaxReduce()
	{
		if (GetAttriResult(AttriType.FieldHp) > GetAttriResult(AttriType.HpMax))
		{
			SetAttriField(AttriType.FieldHp, GetAttriResult(AttriType.HpMax));
		}
		if (GetAttriResult(AttriType.FieldMp) > GetAttriResult(AttriType.MpMax))
		{
			SetAttriField(AttriType.FieldMp, GetAttriResult(AttriType.MpMax));
		}
		if (GetAttriResult(AttriType.FieldJingLi) > GetAttriResult(AttriType.JingliMax))
		{
			SetAttriField(AttriType.FieldJingLi, GetAttriResult(AttriType.JingliMax));
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && GetAttriResult(AttriType.FieldQingGong) > GetAttriResult(AttriType.QingGongMax))
		{
			SetAttriField(AttriType.FieldQingGong, GetAttriResult(AttriType.QingGongMax));
		}
	}

	public void ReCalAttriBase()
	{
	}

	public void ReCalAttriEquip()
	{
		using (sReCalAttriEquip.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_itemStorage == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(1, out value))
			{
				value.Clear();
			}
			for (int i = 0; i < 12; i++)
			{
				Item item = m_UnitEntity.m_itemStorage.GetItem(i);
				if (item == null)
				{
					continue;
				}
				ItemEquip equip = item.GetEquip();
				foreach (KeyValuePair<int, int> item2 in item.m_BaseAttri)
				{
					int num = Tools.IntensifyValue(item2.Value, item.m_Intensify);
					if (m_UnitEntity is PlayerEntity playerEntity && equip != null && equip.partTypeId == 1)
					{
						if (equip.subTypeId == 1)
						{
							int attriResult = playerEntity.m_AttriManager.GetAttriResult(AttriType.DaoFa, reCal: false);
							float stuntEffectValue = playerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpDaoEquipShuXing, attriResult);
							num += Mathf.RoundToInt(stuntEffectValue * (float)num);
						}
						else if (equip.subTypeId == 0)
						{
							int attriResult2 = playerEntity.m_AttriManager.GetAttriResult(AttriType.JianShu, reCal: false);
							float stuntEffectValue2 = playerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpJianEquipShuXing, attriResult2);
							num += Mathf.RoundToInt(stuntEffectValue2 * (float)num);
						}
						else if (equip.subTypeId == 2)
						{
							int attriResult3 = playerEntity.m_AttriManager.GetAttriResult(AttriType.QiangGun, reCal: false);
							float stuntEffectValue3 = playerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpQiangEquipShuXing, attriResult3);
							num += Mathf.RoundToInt(stuntEffectValue3 * (float)num);
						}
						else if (equip.subTypeId == 3)
						{
							int attriResult4 = playerEntity.m_AttriManager.GetAttriResult(AttriType.BoJi, reCal: false);
							float stuntEffectValue4 = playerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpQuanEquipShuXing, attriResult4);
							num += Mathf.RoundToInt(stuntEffectValue4 * (float)num);
						}
					}
					ModAttri(ATTRI_SOURCE_TYPE.NST_EQUIP, (AttriType)item2.Key, num);
				}
				foreach (KeyValuePair<int, int> item3 in item.m_RandomAttri)
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_EQUIP, (AttriType)item3.Key, item3.Value);
				}
			}
		}
	}

	public void ReCalAttriBuff()
	{
		using (sReCalAttriBuff.Auto())
		{
			if (m_UnitEntity == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(2, out value))
			{
				value.Clear();
			}
			UnitController unitController = m_UnitEntity.m_UnitController;
			if (!(unitController != null))
			{
				return;
			}
			foreach (SpellAura applyedAura in unitController.m_ApplyedAuras)
			{
				if (applyedAura.HasFlag(0))
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_BUFF, (AttriType)applyedAura.m_SpellEffect.baseValue2, applyedAura.m_nDmgBonus * applyedAura.m_nStackCount);
				}
				if (applyedAura.HasFlag(16))
				{
					for (int i = 0; i < applyedAura.m_ParamList.Count; i++)
					{
						ModAttri(ATTRI_SOURCE_TYPE.NST_BUFF, (AttriType)applyedAura.m_ParamList[i], applyedAura.m_nDmgBonus);
					}
				}
			}
		}
	}

	public void ReCalAttrJingjie()
	{
		using (sReCalAttrJingjie.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_JingJieGraphMgr == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(4, out value))
			{
				value.Clear();
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				foreach (int item in m_UnitEntity.m_JingJieGraphMgr.m_DirActiveNode)
				{
					foreach (NodeAttriItemData item2 in m_UnitEntity.m_JingJieGraphMgr.GetAttri(item, mbNeedCreateNew: false))
					{
						ModAttri(ATTRI_SOURCE_TYPE.NST_JINGJIE, item2.attriType, item2.value);
					}
				}
				return;
			}
			foreach (NodeAttriItemData attri in m_UnitEntity.m_JingJieGraphMgr.m_AttriList)
			{
				ModAttri(ATTRI_SOURCE_TYPE.NST_JINGJIE, attri.attriType, attri.value);
			}
		}
	}

	public void ReCalAttrJingmai(int oldMofaxue = 0)
	{
		using (sReCalAttrJingmai.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_JingMaiGraphMgr == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(5, out value))
			{
				value.Clear();
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				using (sReCalAttrJingmaiPlayer.Auto())
				{
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeNormal != null)
					{
						foreach (int item in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeNormal)
						{
							if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item))
							{
								m_UnitEntity.m_JingMaiGraphMgr.GetAttri(item, dictionary, mbNeedCreateNew: false, oldMofaxue);
							}
						}
					}
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null)
					{
						foreach (int item2 in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang)
						{
							if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item2) && m_UnitEntity.m_JingMaiGraphMgr.m_DirEquipedNodeWuZang.Contains(item2))
							{
								m_UnitEntity.m_JingMaiGraphMgr.GetAttri(item2, dictionary, mbNeedCreateNew: false, oldMofaxue);
							}
						}
					}
				}
			}
			else if (m_UnitEntity.m_JingMaiGraphMgr.m_AttriList != null)
			{
				foreach (NodeAttriItemData attri in m_UnitEntity.m_JingMaiGraphMgr.m_AttriList)
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_JINGMAI, attri.attriType, attri.value);
				}
			}
			if (TeamManager.Instance.IsPlayerTeamID(m_UnitEntity.m_TeamId))
			{
				foreach (KeyValuePair<int, int> item3 in m_UnitEntity.m_JingMaiGraphMgr.m_ExtraAttriPointUseDict)
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_JINGMAI, (AttriType)item3.Key, item3.Value);
				}
			}
			using (sReCalAttrJingmaiAttrMap.Auto())
			{
				foreach (KeyValuePair<int, int> item4 in dictionary)
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_JINGMAI, (AttriType)item4.Key, item4.Value);
				}
			}
		}
	}

	public void ReCalAttrMiJi()
	{
		using (sReCalAttrMiJi.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_SpellManager == null || m_UnitEntity.m_MiJiMgr == null || m_UnitEntity.m_MiJiMgr.m_graphMgr == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(3, out value))
			{
				value.Clear();
			}
			List<long> equipSpell = m_UnitEntity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, m_UnitEntity.m_SpellManager.curTaoluType);
			if (equipSpell.Count <= 0)
			{
				return;
			}
			long xinfaId = equipSpell[0];
			foreach (NodeAttriItemData item in m_UnitEntity.m_MiJiMgr.m_graphMgr.GetAttri(xinfaId))
			{
				ModAttri(ATTRI_SOURCE_TYPE.NST_MIJI, item.attriType, item.value);
			}
		}
	}

	private void ReCalAttrWordEntry()
	{
		using (sReCalAttrWordEntry.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_WordEntryManager == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(7, out value))
			{
				value.Clear();
			}
			foreach (KeyValuePair<int, int> item in m_UnitEntity.m_WordEntryManager.m_AttriFromWordEntry)
			{
				ModAttri(ATTRI_SOURCE_TYPE.NST_WORDENTRY, (AttriType)item.Key, item.Value);
			}
		}
	}

	public void ReCalAttrNpcDynamic()
	{
		using (sReCalAttrNpcDynamic.Auto())
		{
			if (m_UnitEntity != null)
			{
				Dictionary<short, int> value = null;
				if (m_value.TryGetValue(9, out value))
				{
					value.Clear();
				}
			}
		}
	}

	public void ReCalAttrTeJi()
	{
		using (sReCalAttrTeJi.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_StuntManager == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(8, out value))
			{
				value.Clear();
			}
			foreach (KeyValuePair<int, StuntCustomEffect> stuntEffect in m_UnitEntity.m_StuntManager.m_StuntEffects)
			{
				StuntCustomEffect value2 = stuntEffect.Value;
				if (value2 == null)
				{
					continue;
				}
				if (value2.type == 0)
				{
					AttriType subtype = (AttriType)value2.subtype;
					int num = 0;
					if (m_value.ContainsKey(0) && m_value[0].ContainsKey((short)subtype))
					{
						num = m_value[0][(short)subtype];
					}
					float num2 = (float)value2.value1 * 0.01f * (float)(num + value2.value2) / (float)value2.value3;
					if (num2 > (float)value2.value1 * 0.01f)
					{
						num2 = (float)value2.value1 * 0.01f;
					}
					int change = Mathf.RoundToInt((float)num * num2);
					ModAttri(ATTRI_SOURCE_TYPE.NST_TEJI, subtype, change);
				}
				else
				{
					if (value2.type != 3 || value2.addattris.Count <= 0)
					{
						continue;
					}
					foreach (List<int> addattri in value2.addattris)
					{
						int num3 = addattri[0];
						int num4 = addattri[1];
						int num5 = 0;
						if (m_value.ContainsKey(0) && m_value[0].ContainsKey((short)num3))
						{
							num5 = m_value[0][(short)num3];
						}
						float num6 = (float)value2.value1 * 0.01f * (float)(num5 + value2.value2) / (float)value2.value3;
						if (num6 > (float)value2.value1 * 0.01f)
						{
							num6 = (float)value2.value1 * 0.01f;
						}
						int num7 = 0;
						if (m_value.ContainsKey(0) && m_value[0].ContainsKey((short)num4))
						{
							num7 = m_value[0][(short)num4];
						}
						int change2 = Mathf.CeilToInt((float)num7 * num6);
						ModAttri(ATTRI_SOURCE_TYPE.NST_TEJI, (AttriType)num4, change2);
					}
				}
			}
		}
	}

	public void ReCalAttrLianZhao()
	{
		using (sReCalAttrLianZhao.Auto())
		{
			if (m_UnitEntity == null || m_UnitEntity.m_LianZhaoGraphMgr == null || m_UnitEntity.m_SpellManager == null)
			{
				return;
			}
			Dictionary<short, int> value = null;
			if (m_value.TryGetValue(10, out value))
			{
				value.Clear();
			}
			LianZhaoGraphMgr lianZhaoGraphMgr = m_UnitEntity.m_LianZhaoGraphMgr;
			SpellManager spellManager = m_UnitEntity.m_SpellManager;
			foreach (int item in lianZhaoGraphMgr.GetEquipLianZhao(spellManager.curTaoluType))
			{
				foreach (NodeAttriItemData item2 in lianZhaoGraphMgr.GetAttri(item, mbXiLian: false, mbNeedCreateNew: false))
				{
					ModAttri(ATTRI_SOURCE_TYPE.NST_LianZhao, item2.attriType, item2.value);
				}
			}
		}
	}

	public void SetDirty(int source = -2049, bool recoverHpMp = false)
	{
		m_AttriDirty |= source;
		m_RecoverHpMp = recoverHpMp;
	}

	public void GetAttriPoint(AttriType attri, int point)
	{
		if (m_UnitEntity != null)
		{
			Tools.CalculateArtistryValue(ref point);
			ModAttriField(attri, point);
		}
	}

	public void BornRandomAttri(PlayerPrototype playerPrototype)
	{
		new Dictionary<int, int[]>();
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId(playerPrototype.attrId);
		if (infoListByGroupId != null)
		{
			for (int i = 0; i < infoListByGroupId.Count; i++)
			{
				AttriType attriType = (AttriType)infoListByGroupId[i].attriType;
				int minRandom = infoListByGroupId[i].minRandom;
				int maxExclusive = infoListByGroupId[i].maxRandom + 1;
				int value = Random.Range(minRandom, maxExclusive);
				SetAttriField(attriType, value);
			}
		}
	}

	public void SetXiuWeiByJingjie()
	{
		int jingjieGangLevel = m_UnitEntity.jingjieGangLevel;
		if (GetAttriResult(AttriType.XiuWei) != 0 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("随机Npc,guid:{0}属性配置错误，导致初始修为在设置之前就不为0", m_UnitEntity.guid);
		}
		ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, AttriType.XiuWei, rdmNpcJingjieXiuWeiLimit[jingjieGangLevel]);
	}

	public int CheckPingJingRealModValue(AttriType attritype, int change)
	{
		int result = change;
		if ((attritype >= AttriType.DaoFa && attritype <= AttriType.QiangGun) || (attritype >= AttriType.DaoXue && attritype <= AttriType.ChuiDiao) || attritype == AttriType.BuYeJingPoint)
		{
			int attriResult = GetAttriResult(attritype);
			int skillLevel = Tools.GetSkillLevel(attriResult);
			int skillLevel2 = Tools.GetSkillLevel(attriResult + change);
			if (skillLevel < skillLevel2)
			{
				result = Tools.LVL_GRADE[skillLevel] - attriResult;
			}
		}
		return result;
	}

	public int GetFirstPingJingAttri(int pingjingValue, int gmModValue = 0)
	{
		int num = -1;
		for (int i = 34; i <= 37; i++)
		{
			if (GetAttriResult((AttriType)i) + gmModValue == pingjingValue)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			for (int j = 42; j <= 63; j++)
			{
				if (GetAttriResult((AttriType)j) + gmModValue == pingjingValue)
				{
					num = j;
					break;
				}
			}
		}
		if (num == -1 && GetAttriResult(AttriType.BuYeJingPoint) + gmModValue == pingjingValue)
		{
			num = 91;
		}
		return num;
	}

	public void RefreshHpMpQingGongAttri(bool mbInit)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (mbInit)
		{
			num = GetAttriResult(AttriType.HpMax) - GetAttriResult(AttriType.FieldHp);
			num2 = GetAttriResult(AttriType.MpMax) - GetAttriResult(AttriType.FieldMp);
			num3 = GetAttriResult(AttriType.QingGongMax) - GetAttriResult(AttriType.FieldQingGong);
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
		SetDirty();
		if (mbInit)
		{
			int value = GetAttriResult(AttriType.HpMax) - num;
			int value2 = GetAttriResult(AttriType.MpMax) - num2;
			int value3 = GetAttriResult(AttriType.QingGongMax) - num3;
			int attriResult = GetAttriResult(AttriType.HpMax);
			int attriResult2 = GetAttriResult(AttriType.MpMax);
			if (attriResult != 0)
			{
				SetAttriField(AttriType.FieldHp, value, 0, GetAttriResult(AttriType.HpMax));
			}
			if (attriResult2 != 0)
			{
				SetAttriField(AttriType.FieldMp, value2, 0, GetAttriResult(AttriType.MpMax));
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, value3, 0, GetAttriResult(AttriType.QingGongMax));
			}
		}
	}

	public string GetAttriResultDes(AttriType attriType)
	{
		string text = "";
		int value = 0;
		int value2 = 0;
		foreach (KeyValuePair<byte, Dictionary<short, int>> item in m_value)
		{
			if (item.Value != null && (item.Value.TryGetValue((short)attriType, out value) || item.Value.TryGetValue((short)(attriType + 1000), out value2)))
			{
				string text2 = "";
				switch (item.Key)
				{
				case 0:
					text2 = LocalString.jichu;
					break;
				case 1:
					text2 = LocalString.tags_zhuangbei;
					break;
				case 2:
					text2 = LocalString.ZHUANG_TAI;
					break;
				case 3:
					text2 = LocalString.title_miji;
					break;
				case 4:
					text2 = LocalString.jingjie;
					break;
				case 5:
					text2 = LocalString.jingmai;
					break;
				case 7:
					text2 = LocalString.citiao;
					break;
				case 8:
					text2 = LocalString.teji;
					break;
				case 10:
					text2 = LocalString.lianzhao;
					break;
				}
				text = text + text2 + ((value != 0) ? value.ToString("+0;-0") : (value2.ToString("+0;-0") + "%")) + ",";
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, AttributeAdditionInfo> mTemplate in AttributeAdditionInfo.mTemplateList)
		{
			if (m_valueResultTempBeforceTransf.ContainsKey((short)mTemplate.Value.attType) && mTemplate.Value.influenceAtt == (int)attriType)
			{
				num += m_valueResultTempBeforceTransf[(short)mTemplate.Value.attType] * mTemplate.Value.additionValue / 100;
			}
		}
		if (num > 0)
		{
			text = text + $"{LocalString.tags_other}+{num}" + ",";
		}
		return text.Substring(0, text.Length - 1);
	}
}
