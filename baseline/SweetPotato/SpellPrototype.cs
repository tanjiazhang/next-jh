using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class SpellPrototype
{
	public class TrailSfx
	{
		public string prefab;

		public string start;

		public string end;

		public float delay;

		public float time;

		public static TrailSfx[] Parse(string str)
		{
			List<TrailSfx> list = new List<TrailSfx>();
			string[] array = str.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 5 && float.TryParse(array2[3], out var result) && float.TryParse(array2[4], out var result2))
				{
					TrailSfx trailSfx = new TrailSfx();
					trailSfx.delay = result;
					trailSfx.time = result2;
					trailSfx.prefab = array2[0];
					trailSfx.start = array2[1];
					trailSfx.end = array2[2];
					list.Add(trailSfx);
				}
			}
			return list.ToArray();
		}
	}

	public static Dictionary<long, SpellPrototype> mTemplateList = new Dictionary<long, SpellPrototype>();

	public static int xinfaEffectTiaoXiCount = 3;

	public static int xinfaEffectTeJiCount = 4;

	public static int virtualSpellId = 100000000;

	public long id;

	public int nextid;

	public string name;

	public int designType;

	public long desc;

	public string icon;

	public int totalTime;

	public int spellType;

	public int spellRealType;

	public string spellChargeAnim;

	public string spellChargeSfx;

	public long rangdesc;

	public int chargeTime;

	public string hintSfx;

	public string spellcastAnim;

	public string spellcastSfx;

	public string spellshake;

	public int miscType;

	public int miscValue;

	public int miscValue2;

	public int miscValue3;

	public int costZhenQi;

	public long[] effectValue = new long[10];

	public int[] delayTime = new int[10];

	public int soundDelay;

	public string sound;

	public string physicsEffect;

	public int attribute;

	public int spellGroupType;

	public int coolDown;

	public int taoluType;

	public int wordType;

	public TrailSfx[] trailSfx;

	public int needGanWu;

	public int quality;

	public int attackFrameStart;

	public int attackFrameEnd;

	public string grassEffect;

	public int pianxiang;

	public int targetType;

	public float effectRange;

	public float effectAngle;

	public string xinfaFormulaAttri;

	public int xinfaSpell;

	public int xinfaChangeSuceessRate;

	public int wordentrygroup;

	public int condJingmai;

	public string condJingMaiNode;

	public int condWuZang;

	public string condNeedItem;

	public string condNeedAttri;

	public int qianli;

	public int equipaddzhenli;

	public int effectValue0StartIndex;

	public long parentSpellProtoId;

	public int[] equipcondtion;

	public float postCastDelay;

	public string xiLianBuff;

	public int listenerSpellId;

	public AnswerConditions qualityCondition;

	public int overrideQuality;

	public List<int> xiLianBuffs = new List<int>();

	public int m_Quality => GetQuality();

	public int m_QianLi => GetQianLi();

	public int ModId => DataMgr.GetModId(id);

	public static bool IsModReserve(long id)
	{
		return id >= 50000000;
	}

	public SpellPrototype ShallowCopy()
	{
		SpellPrototype spellPrototype = (SpellPrototype)MemberwiseClone();
		spellPrototype.effectValue = new long[10];
		spellPrototype.delayTime = new int[10];
		for (int i = 0; i < 10; i++)
		{
			spellPrototype.effectValue[i] = effectValue[i];
			spellPrototype.delayTime[i] = delayTime[i];
		}
		return spellPrototype;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		new List<int>();
		if (array.Length == 0)
		{
			return;
		}
		SpellPrototype spellPrototype = new SpellPrototype();
		int num = 0;
		long.TryParse(array[num++], out spellPrototype.id);
		int.TryParse(array[num++], out spellPrototype.nextid);
		spellPrototype.name = array[num++];
		num++;
		int.TryParse(array[num++], out spellPrototype.designType);
		long.TryParse(array[num++], out spellPrototype.desc);
		spellPrototype.icon = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.totalTime);
		int.TryParse(array[num++], out spellPrototype.spellType);
		int.TryParse(array[num++], out spellPrototype.spellRealType);
		spellPrototype.spellChargeAnim = StringPool.InternZero(array[num++]);
		spellPrototype.spellChargeSfx = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out spellPrototype.rangdesc);
		int.TryParse(array[num++], out spellPrototype.chargeTime);
		spellPrototype.hintSfx = StringPool.InternZero(array[num++]);
		spellPrototype.spellcastAnim = StringPool.InternZero(array[num++]);
		spellPrototype.spellcastSfx = StringPool.InternZero(array[num++]);
		spellPrototype.spellshake = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.miscType);
		int.TryParse(array[num++], out spellPrototype.miscValue);
		int.TryParse(array[num++], out spellPrototype.miscValue2);
		int.TryParse(array[num++], out spellPrototype.miscValue3);
		int.TryParse(array[num++], out spellPrototype.costZhenQi);
		bool flag = false;
		for (byte b = 0; b < spellPrototype.effectValue.Length; b++)
		{
			string text = StringPool.InternZero(array[num++]);
			long.TryParse(text, out spellPrototype.effectValue[b]);
			if (!flag && !Tools.IsStrAvailable(text))
			{
				spellPrototype.effectValue0StartIndex = b;
				flag = true;
			}
		}
		for (int i = 0; i < spellPrototype.delayTime.Length; i++)
		{
			int.TryParse(array[num++], out spellPrototype.delayTime[i]);
		}
		int.TryParse(array[num++], out spellPrototype.soundDelay);
		spellPrototype.sound = StringPool.InternZero(array[num++]);
		spellPrototype.physicsEffect = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.attribute);
		int.TryParse(array[num++], out spellPrototype.spellGroupType);
		int.TryParse(array[num++], out spellPrototype.coolDown);
		int.TryParse(array[num++], out spellPrototype.taoluType);
		int.TryParse(array[num++], out spellPrototype.wordType);
		spellPrototype.trailSfx = TrailSfx.Parse(array[num++]);
		int.TryParse(array[num++], out spellPrototype.needGanWu);
		int.TryParse(array[num++], out spellPrototype.quality);
		int.TryParse(array[num++], out spellPrototype.attackFrameStart);
		int.TryParse(array[num++], out spellPrototype.attackFrameEnd);
		spellPrototype.grassEffect = StringPool.InternZero(array[num++]);
		num++;
		num++;
		int.TryParse(array[num++], out spellPrototype.pianxiang);
		int.TryParse(array[num++], out spellPrototype.targetType);
		float.TryParse(array[num++], out spellPrototype.effectRange);
		float.TryParse(array[num++], out spellPrototype.effectAngle);
		spellPrototype.xinfaFormulaAttri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.xinfaSpell);
		if (spellPrototype.spellType == 2 && spellPrototype.xinfaSpell == 0 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("心法的运功都存在，xinfaSpell填写为0错误，spellPro：{0}", spellPrototype.id);
		}
		int.TryParse(array[num++], out spellPrototype.xinfaChangeSuceessRate);
		int.TryParse(array[num++], out spellPrototype.wordentrygroup);
		int.TryParse(array[num++], out spellPrototype.condJingmai);
		spellPrototype.condJingMaiNode = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.condWuZang);
		spellPrototype.condNeedItem = StringPool.InternZero(array[num++]);
		spellPrototype.condNeedAttri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.qianli);
		int.TryParse(array[num++], out spellPrototype.equipaddzhenli);
		spellPrototype.equipcondtion = Tools.SplitToIntArray(array[num++], '|');
		float.TryParse(array[num++], out spellPrototype.postCastDelay);
		spellPrototype.xiLianBuff = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out spellPrototype.listenerSpellId);
		spellPrototype.qualityCondition = AnswerManager.ParseAnswers(array[num++], 0);
		int.TryParse(array[num++], out spellPrototype.overrideQuality);
		num++;
		if (Tools.IsStrAvailable(spellPrototype.xiLianBuff))
		{
			spellPrototype.xiLianBuffs.Clear();
			string[] array2 = spellPrototype.xiLianBuff.Split("|");
			for (int j = 0; j < array2.Length; j++)
			{
				int item = int.Parse(array2[j]);
				spellPrototype.xiLianBuffs.Add(item);
			}
		}
		DataMgr.ConditionMakeInt64(modId, ref spellPrototype.id, IsModReserve);
		mTemplateList[spellPrototype.id] = spellPrototype;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void CheakConfigError()
	{
		foreach (KeyValuePair<long, SpellPrototype> mTemplate in mTemplateList)
		{
			SpellPrototype value = mTemplate.Value;
			long[] array = value.effectValue;
			foreach (long num in array)
			{
				if (num != 0L && SpellEffect.GetInfoById(num) == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("SpellPrototype表id:{0}中的effectId:{1}在SpellEffect表没有配置", value.id, num);
				}
			}
		}
	}

	public static void Save(JsonWriterWrap data)
	{
		data.WriteProperty("virtualSpellId", virtualSpellId);
	}

	public static void Load(JsonData data)
	{
		if (data.Keys.Contains("virtualSpellId"))
		{
			virtualSpellId = int.Parse(data["virtualSpellId"].ToString());
		}
	}

	public static void ClearData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, SpellPrototype> mTemplate in mTemplateList)
		{
			if (IsVirtualSpell(mTemplate.Key))
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}

	public static bool IsVirtualSpell(long spellId)
	{
		if (spellId >= 100000000)
		{
			return DataMgr.GetModId(spellId) == 0;
		}
		return false;
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}

	public int GetQianLi()
	{
		int result = qianli;
		if (qualityCondition != null && AnswerViewNew.IsMatchAnswerExtraConditions(qualityCondition))
		{
			result = overrideQuality;
		}
		return result;
	}

	public int GetQuality()
	{
		int result = quality;
		if (qualityCondition != null && AnswerViewNew.IsMatchAnswerExtraConditions(qualityCondition))
		{
			result = overrideQuality;
		}
		return result;
	}

	public static void AddVirturlSpellPrototypePlayerSteal(NpcEntity npcEntity, VirtualSpellPlayerSteal virtualSpell)
	{
		if (mTemplateList.ContainsKey(virtualSpell.spellId))
		{
			return;
		}
		NpcSpellDynamic info = NpcSpellDynamic.GetInfo(virtualSpell.npcSpellDynamicId);
		if (info == null)
		{
			return;
		}
		SpellPrototype spellProtype = GetSpellProtype(info.protoSpellId);
		if (spellProtype == null)
		{
			return;
		}
		SpellPrototype spellPrototype = spellProtype.ShallowCopy();
		spellPrototype.id = virtualSpell.spellId;
		spellPrototype.xinfaSpell = virtualSpell.xinfaSpellId;
		spellPrototype.taoluType = virtualSpell.taoluType;
		spellPrototype.pianxiang = virtualSpell.pianxiang;
		spellPrototype.name = virtualSpell.spellName;
		spellPrototype.quality = virtualSpell.spellJingJie;
		spellPrototype.parentSpellProtoId = spellProtype.id;
		for (int i = 0; i < virtualSpell.effectList.Count; i++)
		{
			if (virtualSpell.effectList[i].effectId != 0)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(virtualSpell.effectList[i].effectProtoId);
				SpellEffect spellEffect = infoById.ShallowCopy();
				spellEffect.id = virtualSpell.effectList[i].effectId;
				spellEffect.effectAngle = virtualSpell.effectList[i].angle;
				spellEffect.effectRange = virtualSpell.effectList[i].range;
				spellEffect.virtualProEffectId = infoById.id;
				SpellEffect.mTemplateList[spellEffect.id] = spellEffect;
				if (spellProtype.effectValue0StartIndex + i < 10)
				{
					spellPrototype.effectValue[spellProtype.effectValue0StartIndex + i] = spellEffect.id;
				}
			}
		}
		if (mTemplateList.ContainsKey(spellPrototype.id))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("AddVirturlSpellPrototype.id：{0}出现重复，guid:{1}", spellPrototype.id, npcEntity.guid);
			}
		}
		else
		{
			mTemplateList.Add(spellPrototype.id, spellPrototype);
		}
	}

	public static void AddVirturlSpellPrototype(NpcEntity npcEntity, VirtualSpell virtualSpell)
	{
		if (mTemplateList.ContainsKey(virtualSpell.spellId))
		{
			return;
		}
		NpcSpellDynamic info = NpcSpellDynamic.GetInfo(virtualSpell.npcSpellDynamicId);
		if (info == null)
		{
			return;
		}
		SpellPrototype spellProtype = GetSpellProtype(info.protoSpellId);
		if (spellProtype == null)
		{
			return;
		}
		SpellPrototype spellPrototype = spellProtype.ShallowCopy();
		spellPrototype.listenerSpellId = 0;
		spellPrototype.id = virtualSpell.spellId;
		spellPrototype.xinfaSpell = virtualSpell.xinfaSpellId;
		spellPrototype.taoluType = (int)npcEntity.m_SpellManager.curTaoluType;
		spellPrototype.pianxiang = (int)npcEntity.GetMaxPianXiangState();
		spellPrototype.name = virtualSpell.spellName;
		spellPrototype.quality = virtualSpell.spellJingJie_NOS;
		spellPrototype.parentSpellProtoId = spellProtype.id;
		for (int i = 0; i < virtualSpell.effectList?.Count; i++)
		{
			if (virtualSpell.effectList[i].effectId != 0)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(virtualSpell.effectList[i].effectProtoId);
				SpellEffect spellEffect = infoById.ShallowCopy();
				spellEffect.id = virtualSpell.effectList[i].effectId;
				spellEffect.effectAngle = virtualSpell.effectList[i].angle;
				spellEffect.effectRange = virtualSpell.effectList[i].range;
				spellEffect.virtualProEffectId = infoById.id;
				SpellEffect.mTemplateList[spellEffect.id] = spellEffect;
				if (spellProtype.effectValue0StartIndex + i < 10)
				{
					spellPrototype.effectValue[spellProtype.effectValue0StartIndex + i] = spellEffect.id;
				}
			}
		}
		if (mTemplateList.ContainsKey(spellPrototype.id))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("AddVirturlSpellPrototype.id：{0}出现重复，guid:{1}", spellPrototype.id, npcEntity.guid);
			}
		}
		else
		{
			mTemplateList.Add(spellPrototype.id, spellPrototype);
		}
	}

	public static void RemoveVirturlSpellPrototype(VirtualSpell virtualSpell)
	{
		for (int i = 0; i < virtualSpell.effectList?.Count; i++)
		{
			if (virtualSpell.effectList[i].effectId != 0 && SpellEffect.mTemplateList.ContainsKey(virtualSpell.effectList[i].effectId))
			{
				SpellEffect.mTemplateList.Remove(virtualSpell.effectList[i].effectId);
			}
		}
		if (mTemplateList.ContainsKey(virtualSpell.spellId))
		{
			mTemplateList.Remove(virtualSpell.spellId);
		}
	}

	public static SpellPrototype GetSpellProtype(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetCost(long spellId, long guid)
	{
		int num = 0;
		SpellPrototype spellProtype = GetSpellProtype(spellId);
		if (spellProtype != null)
		{
			num = spellProtype.costZhenQi;
			if (WorldManager.Instance.GetEntity(guid) is NpcEntity { m_SpellManager: not null } npcEntity)
			{
				SpellInfo savedSpellInfo = npcEntity.m_SpellManager.GetSavedSpellInfo(spellId);
				if (savedSpellInfo != null)
				{
					float num2 = (float)spellProtype.costZhenQi * ((float)savedSpellInfo.costZhenQiRatio_NOS / 10000f);
					if (WorldManager.Instance.IsPlayer(npcEntity.guid))
					{
						int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.QinYi);
						float num3 = (float)attriResult * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.ZhenQiXiaoHaoReduce, attriResult);
						num2 -= num3;
					}
					if (num2 <= 0f)
					{
						num2 = 0f;
					}
					if (num2 != 0f)
					{
						num = Mathf.Abs(Mathf.RoundToInt(num));
					}
				}
			}
		}
		return num;
	}

	public int GetCoolDown(UnitController unitController)
	{
		int num = coolDown;
		if (unitController != null)
		{
			if (WorldManager.Instance.IsPlayer(unitController.guid))
			{
				Dictionary<int, List<int>> value = new Dictionary<int, List<int>>();
				if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.m_DirSpellEffect.TryGetValue(id, out value))
				{
					foreach (KeyValuePair<int, List<int>> item in value)
					{
						SpellEffect.mTemplateList.TryGetValue(item.Key, out var value2);
						if (value2 != null && value2.effectType == 0 && value2.effectSubType == 22)
						{
							num -= value2.baseValue;
						}
					}
				}
			}
			for (int i = 0; i < 10; i++)
			{
				if (effectValue[i] != 0L)
				{
					SpellEffect.mTemplateList.TryGetValue(effectValue[i], out var value3);
					if (value3 != null && value3.effectType == 0 && value3.effectSubType == 22)
					{
						num -= value3.baseValue;
					}
				}
			}
			int hideAttriInAttack = unitController.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_MOD_COOLDOWN_TIME, this);
			int hideAttriInAttack2 = unitController.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1202, this);
			num = (num + hideAttriInAttack * 1000) * (100 + hideAttriInAttack2) / 100;
			if (num < 0)
			{
				num = 0;
			}
		}
		return num;
	}

	public bool hasAttribute(uint attr, UnitController caster = null)
	{
		long value = attribute;
		caster?.GetModifiedValue(this, 13, ref value);
		return (value & attr) > 0;
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "spellprotype", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value.name = array[num++];
				long.TryParse(array[num++], out value.desc);
				long.TryParse(array[num++], out value.rangdesc);
			}
		}
	}

	public static string GetNameStr(SpellPrototype spellProtype, bool mbUseQualityColor = true, bool mbShowSpellJingJie = false)
	{
		if (spellProtype != null)
		{
			string text = spellProtype.name;
			if (long.TryParse(text, out var result))
			{
				text = Stringlang.GetStr(result);
			}
			else if (text.Contains("|"))
			{
				string text2 = "";
				string[] array = text.Split("|");
				for (int i = 0; i < array.Length; i++)
				{
					if (long.TryParse(array[i], out var result2))
					{
						text2 = ((result2 >= 0) ? (text2 + Stringlang.GetStr(result2)) : (text2 + Singleton<LocalMgr>.Instance.GetStr((int)(-result2))));
					}
				}
				text = text2;
			}
			if (Tools.IsStrAvailable(text))
			{
				string text3 = "";
				if (!mbShowSpellJingJie)
				{
					int num = (text.Contains("（") ? text.IndexOf('（') : text.IndexOf('('));
					text3 = ((num == -1) ? text : text.Substring(0, num));
				}
				else
				{
					text3 = text;
				}
				if (mbUseQualityColor)
				{
					return string.Format(Tools.GetQualityColorStr(spellProtype.m_Quality), text3);
				}
				return text3;
			}
		}
		return "";
	}

	public static string GetNameStr(long spellProtypeId, bool mbUseQualityColor = true, bool mbShowSpellJingJie = false)
	{
		return GetNameStr(GetSpellProtype(spellProtypeId), mbUseQualityColor, mbShowSpellJingJie);
	}

	public static string GetDescStr(long spellProtypeId)
	{
		SpellPrototype spellProtype = GetSpellProtype(spellProtypeId);
		string result = "";
		if (spellProtype != null)
		{
			result = Stringlang.GetStr(spellProtype.desc);
		}
		return result;
	}

	public static string GetRangeDescStr(long spellProtypeId)
	{
		string result = "";
		SpellPrototype spellProtype = GetSpellProtype(spellProtypeId);
		if (spellProtype != null)
		{
			result = Stringlang.GetStr(spellProtype.rangdesc);
		}
		return result;
	}

	public static void GetNeiGongWaiGongWeiLi(long spellProtypeId, ref int waiGongWeiLi, ref int neiGongWeiLi)
	{
		SpellPrototype spellProtype = GetSpellProtype(spellProtypeId);
		if (spellProtype == null)
		{
			return;
		}
		long[] array = spellProtype.effectValue;
		for (int i = 0; i < array.Length; i++)
		{
			SpellEffect infoById = SpellEffect.GetInfoById(array[i]);
			if (infoById != null && infoById.effectType == 0 && (infoById.effectSubType == 1 || infoById.effectSubType == 23))
			{
				waiGongWeiLi += infoById.waiDamage;
				neiGongWeiLi += infoById.neiDamage;
			}
		}
	}

	public bool CanManuallyEquip()
	{
		if (listenerSpellId == 0)
		{
			return true;
		}
		ListenerSpellData listenerSpellData = ListenerSpellData.GetListenerSpellData(listenerSpellId);
		if (listenerSpellData == null)
		{
			return true;
		}
		return listenerSpellData.canManuallyEquip == 0;
	}
}
