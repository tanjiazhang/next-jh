using System.Collections.Generic;
using System.Linq;

namespace ModSpace;

public class SpellEffect : UIItemData
{
	public static Dictionary<long, SpellEffect> mTemplateList = new Dictionary<long, SpellEffect>();

	public static int virtualSpellEffectId = 1000000000;

	public int id;

	public string name;

	public int effectType;

	public int effectSubType;

	public int effectTargetType;

	public int matchType;

	public int duration;

	public int amplitude;

	public string sfxSound;

	public string sfxbuff;

	public string sfxMissile;

	public int sfxMissileSpeed;

	public string sfxMissileHit;

	public int buffType;

	public float effectRange;

	public float effectAngle;

	public int odds;

	public long auraTriggerOccasion;

	public int auraTriggerCoolDown;

	public int triggerOnExpire;

	public int calType;

	public int calType2;

	public int calType3;

	public int baseValue;

	public int baseValue2;

	public int baseValue3;

	public int miscValue;

	public string miscValue2;

	public int miscValue3;

	public int waiDamage;

	public int neiDamage;

	public int extraDamage;

	public string buffname;

	public string buffdescription;

	public string bufficon;

	public int affectedPianXiang;

	public int affectedTaolu;

	public int overlapTypeGroup;

	public int quality;

	public string sfxHit;

	public int damageBonus;

	public int overlapType;

	public int maxCount;

	public int effectGroup;

	public string hurtAnim;

	public int attribute;

	public int affectedGroup;

	public string containerEffect;

	public float impulseForce;

	public float dunZhenTime;

	public string effectCond;

	public string socketInfo;

	public int virtualProEffectId;

	public int isExportMod;

	public SpellEffect ShallowCopy()
	{
		return (SpellEffect)MemberwiseClone();
	}

	public bool hasAttribute(uint attr)
	{
		return (attribute & attr) > 0;
	}

	public static void ClearData()
	{
		List<long> list = mTemplateList.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= 1000000000)
			{
				mTemplateList.Remove(list[i]);
			}
		}
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		return name;
	}

	public static SpellEffect GetInfoById(long id)
	{
		if (id != 0L && mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id != 0L && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("SpellEffect中没有配置id:{0}的buff", id);
		}
		return null;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			SpellEffect spellEffect = new SpellEffect();
			int num = 0;
			int.TryParse(array[num++], out spellEffect.id);
			if (modId == 0)
			{
				num++;
			}
			spellEffect.name = array[num++];
			int.TryParse(array[num++], out spellEffect.effectType);
			int.TryParse(array[num++], out spellEffect.effectSubType);
			int.TryParse(array[num++], out spellEffect.effectTargetType);
			int.TryParse(array[num++], out spellEffect.matchType);
			int.TryParse(array[num++], out spellEffect.duration);
			int.TryParse(array[num++], out spellEffect.amplitude);
			spellEffect.sfxSound = array[num++];
			spellEffect.sfxbuff = array[num++];
			spellEffect.sfxMissile = array[num++];
			int.TryParse(array[num++], out spellEffect.sfxMissileSpeed);
			spellEffect.sfxMissileHit = array[num++];
			int.TryParse(array[num++], out spellEffect.buffType);
			float.TryParse(array[num++], out spellEffect.effectRange);
			float.TryParse(array[num++], out spellEffect.effectAngle);
			int.TryParse(array[num++], out spellEffect.odds);
			long.TryParse(array[num++], out spellEffect.auraTriggerOccasion);
			int.TryParse(array[num++], out spellEffect.auraTriggerCoolDown);
			int.TryParse(array[num++], out spellEffect.triggerOnExpire);
			int.TryParse(array[num++], out spellEffect.calType);
			int.TryParse(array[num++], out spellEffect.calType2);
			int.TryParse(array[num++], out spellEffect.calType3);
			int.TryParse(array[num++], out spellEffect.baseValue);
			int.TryParse(array[num++], out spellEffect.baseValue2);
			int.TryParse(array[num++], out spellEffect.baseValue3);
			int.TryParse(array[num++], out spellEffect.miscValue);
			spellEffect.miscValue2 = array[num++];
			int.TryParse(array[num++], out spellEffect.miscValue3);
			int.TryParse(array[num++], out spellEffect.waiDamage);
			int.TryParse(array[num++], out spellEffect.neiDamage);
			int.TryParse(array[num++], out spellEffect.extraDamage);
			spellEffect.buffname = array[num++];
			spellEffect.buffdescription = array[num++];
			spellEffect.bufficon = array[num++];
			int.TryParse(array[num++], out spellEffect.affectedPianXiang);
			int.TryParse(array[num++], out spellEffect.affectedTaolu);
			int.TryParse(array[num++], out spellEffect.overlapTypeGroup);
			int.TryParse(array[num++], out spellEffect.quality);
			spellEffect.sfxHit = array[num++];
			int.TryParse(array[num++], out spellEffect.damageBonus);
			int.TryParse(array[num++], out spellEffect.overlapType);
			int.TryParse(array[num++], out spellEffect.maxCount);
			int.TryParse(array[num++], out spellEffect.effectGroup);
			spellEffect.hurtAnim = array[num++];
			int.TryParse(array[num++], out spellEffect.attribute);
			int.TryParse(array[num++], out spellEffect.affectedGroup);
			spellEffect.containerEffect = array[num++];
			float.TryParse(array[num++], out spellEffect.impulseForce);
			float.TryParse(array[num++], out spellEffect.dunZhenTime);
			spellEffect.effectCond = array[num++];
			spellEffect.socketInfo = array[num++];
			if (num < array.Length)
			{
				int.TryParse(array[num++], out spellEffect.isExportMod);
			}
			if (modId > 0 || spellEffect.isExportMod == 1)
			{
				mTemplateList[spellEffect.id] = spellEffect;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "spelleffect";
	}

	public static string GetNameStr(long spellEffectId, bool mbUseQualityColor = true)
	{
		if (mTemplateList.TryGetValue(spellEffectId, out var value) && value.buffname != null && value.buffname != "0" && value.buffname != "")
		{
			if (mbUseQualityColor)
			{
				return string.Format(Tools.GetQualityColorStr(value.quality), value.buffname);
			}
			return value.buffname;
		}
		return "";
	}

	public static string GetDescStr(long spellEffectId)
	{
		if (mTemplateList.TryGetValue(spellEffectId, out var value) && value.buffdescription != null && value.buffdescription != "0" && value.buffdescription != "")
		{
			return value.buffdescription;
		}
		return "";
	}

	public bool IsZiDan()
	{
		if (effectSubType == 25 || effectSubType == 26)
		{
			return true;
		}
		return false;
	}
}
