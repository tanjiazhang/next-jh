using System;
using System.Collections.Generic;

namespace ModSpace;

public class SpellPrototype : UIItemData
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

	public static int ModReserveId = 50000000;

	public long id;

	public int nextid;

	private string name;

	public int designType;

	public string desc;

	public string icon;

	public int totalTime;

	public int spellType;

	public int spellRealType;

	public string spellChargeAnim;

	public string spellChargeSfx;

	public string rangdesc;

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

	public int parentSpellProtoId;

	public int[] equipcondtion;

	public float postCastDelay;

	public string xiLianBuff;

	public int listenerSpellId;

	public int isExportMod;

	public List<int> xiLianBuffs = new List<int>();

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
		if (modId == 0)
		{
			num++;
		}
		spellPrototype.name = array[num++];
		int.TryParse(array[num++], out spellPrototype.designType);
		spellPrototype.desc = array[num++];
		spellPrototype.icon = array[num++];
		int.TryParse(array[num++], out spellPrototype.totalTime);
		int.TryParse(array[num++], out spellPrototype.spellType);
		int.TryParse(array[num++], out spellPrototype.spellRealType);
		spellPrototype.spellChargeAnim = array[num++];
		spellPrototype.spellChargeSfx = array[num++];
		spellPrototype.rangdesc = array[num++];
		int.TryParse(array[num++], out spellPrototype.chargeTime);
		spellPrototype.hintSfx = array[num++];
		spellPrototype.spellcastAnim = array[num++];
		spellPrototype.spellcastSfx = array[num++];
		spellPrototype.spellshake = array[num++];
		int.TryParse(array[num++], out spellPrototype.miscType);
		int.TryParse(array[num++], out spellPrototype.miscValue);
		int.TryParse(array[num++], out spellPrototype.miscValue2);
		int.TryParse(array[num++], out spellPrototype.miscValue3);
		int.TryParse(array[num++], out spellPrototype.costZhenQi);
		bool flag = false;
		for (byte b = 0; b < spellPrototype.effectValue.Length; b++)
		{
			string text = array[num++];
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
		spellPrototype.sound = array[num++];
		spellPrototype.physicsEffect = array[num++];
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
		spellPrototype.grassEffect = array[num++];
		num++;
		num++;
		int.TryParse(array[num++], out spellPrototype.pianxiang);
		int.TryParse(array[num++], out spellPrototype.targetType);
		float.TryParse(array[num++], out spellPrototype.effectRange);
		float.TryParse(array[num++], out spellPrototype.effectAngle);
		spellPrototype.xinfaFormulaAttri = array[num++];
		int.TryParse(array[num++], out spellPrototype.xinfaSpell);
		if (spellPrototype.spellType == 2 && spellPrototype.xinfaSpell == 0 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("心法的运功都存在，xinfaSpell填写为0错误，spellPro：{0}", spellPrototype.id);
		}
		int.TryParse(array[num++], out spellPrototype.xinfaChangeSuceessRate);
		int.TryParse(array[num++], out spellPrototype.wordentrygroup);
		int.TryParse(array[num++], out spellPrototype.condJingmai);
		spellPrototype.condJingMaiNode = array[num++];
		int.TryParse(array[num++], out spellPrototype.condWuZang);
		spellPrototype.condNeedItem = array[num++];
		spellPrototype.condNeedAttri = array[num++];
		int.TryParse(array[num++], out spellPrototype.qianli);
		int.TryParse(array[num++], out spellPrototype.equipaddzhenli);
		spellPrototype.equipcondtion = Tools.SplitToIntArray(array[num++], '|');
		float.TryParse(array[num++], out spellPrototype.postCastDelay);
		spellPrototype.xiLianBuff = array[num++];
		int.TryParse(array[num++], out spellPrototype.listenerSpellId);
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
		if (num < array.Length)
		{
			int.TryParse(array[num++], out spellPrototype.isExportMod);
		}
		if (modId > 0 || spellPrototype.isExportMod == 1)
		{
			mTemplateList[spellPrototype.id] = spellPrototype;
		}
		ModReserveId = Math.Max(ModReserveId, (int)spellPrototype.id);
	}

	public string ToStringDB()
	{
		string text = effectValue[0].ToString();
		for (byte b = 1; b < effectValue.Length; b++)
		{
			text = text + "#" + effectValue[b];
		}
		string text2 = delayTime[0].ToString();
		for (int i = 1; i < delayTime.Length; i++)
		{
			text2 = text2 + "#" + delayTime[i];
		}
		return string.Join("#", id, nextid, name, designType, desc, icon, totalTime, spellType, spellRealType, spellChargeAnim, spellChargeSfx, rangdesc, chargeTime, hintSfx, spellcastAnim, spellcastSfx, spellshake, miscType, miscValue, miscValue2, miscValue3, costZhenQi, text, text2, soundDelay, sound, physicsEffect, attribute, spellGroupType, coolDown, taoluType, wordType, trailSfx, needGanWu, quality, attackFrameStart, attackFrameEnd, grassEffect, "", "", pianxiang, targetType, effectRange, effectAngle, xinfaFormulaAttri, xinfaSpell, xinfaChangeSuceessRate, wordentrygroup, condJingmai, condJingMaiNode, condWuZang, condNeedItem, condNeedAttri, qianli, equipaddzhenli, equipcondtion, postCastDelay, xiLianBuff, listenerSpellId, isExportMod);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "spellprotype";
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		return name;
	}

	public override void SetName(string name)
	{
		this.name = name;
	}

	public static long CreateMirrorPrototype(long protoId)
	{
		if (protoId > 10000000)
		{
			protoId -= 10000000;
		}
		if (mTemplateList.TryGetValue(protoId, out var value))
		{
			value.ShallowCopy();
			value.id = protoId + 10000000;
			mTemplateList.Add(value.id, value);
			return value.id;
		}
		return protoId;
	}

	public static void CreateData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, SpellPrototype> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}
}
