using System.Collections.Generic;
using LitJson;

namespace SweetPotato;

public class SpellEffect
{
	public static Dictionary<long, SpellEffect> mTemplateList = new Dictionary<long, SpellEffect>();

	public static int virtualSpellEffectId = 1000000000;

	public int id;

	public long name;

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

	public long buffname;

	public long buffdescription;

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

	public SpellEffect ShallowCopy()
	{
		return (SpellEffect)MemberwiseClone();
	}

	public bool hasAttribute(uint attr)
	{
		return (attribute & attr) > 0;
	}

	public static void Save(JsonWriterWrap data)
	{
		data.WriteProperty("virtualSpellEffectId", virtualSpellEffectId);
	}

	public static void Load(JsonData data)
	{
		if (data.Keys.Contains("virtualSpellEffectId"))
		{
			virtualSpellEffectId = int.Parse(data["virtualSpellEffectId"].ToString());
		}
	}

	public static void ClearData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, SpellEffect> mTemplate in mTemplateList)
		{
			if (mTemplate.Key >= 1000000000)
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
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

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			SpellEffect spellEffect = new SpellEffect();
			int num = 0;
			int.TryParse(array[num++], out spellEffect.id);
			long.TryParse(array[num++], out spellEffect.name);
			num++;
			int.TryParse(array[num++], out spellEffect.effectType);
			int.TryParse(array[num++], out spellEffect.effectSubType);
			int.TryParse(array[num++], out spellEffect.effectTargetType);
			int.TryParse(array[num++], out spellEffect.matchType);
			int.TryParse(array[num++], out spellEffect.duration);
			int.TryParse(array[num++], out spellEffect.amplitude);
			spellEffect.sfxSound = StringPool.InternZero(array[num++]);
			spellEffect.sfxbuff = StringPool.InternZero(array[num++]);
			spellEffect.sfxMissile = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out spellEffect.sfxMissileSpeed);
			spellEffect.sfxMissileHit = StringPool.InternZero(array[num++]);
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
			spellEffect.miscValue2 = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out spellEffect.miscValue3);
			int.TryParse(array[num++], out spellEffect.waiDamage);
			int.TryParse(array[num++], out spellEffect.neiDamage);
			int.TryParse(array[num++], out spellEffect.extraDamage);
			long.TryParse(array[num++], out spellEffect.buffname);
			long.TryParse(array[num++], out spellEffect.buffdescription);
			spellEffect.bufficon = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out spellEffect.affectedPianXiang);
			int.TryParse(array[num++], out spellEffect.affectedTaolu);
			int.TryParse(array[num++], out spellEffect.overlapTypeGroup);
			int.TryParse(array[num++], out spellEffect.quality);
			spellEffect.sfxHit = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out spellEffect.damageBonus);
			int.TryParse(array[num++], out spellEffect.overlapType);
			int.TryParse(array[num++], out spellEffect.maxCount);
			int.TryParse(array[num++], out spellEffect.effectGroup);
			spellEffect.hurtAnim = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out spellEffect.attribute);
			int.TryParse(array[num++], out spellEffect.affectedGroup);
			spellEffect.containerEffect = StringPool.InternZero(array[num++]);
			float.TryParse(array[num++], out spellEffect.impulseForce);
			float.TryParse(array[num++], out spellEffect.dunZhenTime);
			spellEffect.effectCond = StringPool.InternZero(array[num++]);
			spellEffect.socketInfo = StringPool.InternZero(array[num++]);
			num++;
			mTemplateList[spellEffect.id] = spellEffect;
		}
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "spelleffect", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.buffname);
				long.TryParse(array[num++], out value.buffdescription);
			}
		}
	}

	public static bool IsEditAble(int spellEffectId)
	{
		if (mTemplateList.TryGetValue(spellEffectId, out var _))
		{
			return true;
		}
		return false;
	}

	public static string GetNameStr(long spellEffectId, bool mbUseQualityColor = true)
	{
		if (mTemplateList.TryGetValue(spellEffectId, out var value))
		{
			string str = Stringlang.GetStr(value.buffname);
			if (!string.IsNullOrEmpty(str) && str != "0")
			{
				if (mbUseQualityColor)
				{
					return string.Format(Tools.GetQualityColorStr(value.quality), str);
				}
				return str;
			}
		}
		return "";
	}

	public static string GetDescStr(long spellEffectId)
	{
		if (mTemplateList.TryGetValue(spellEffectId, out var value))
		{
			string str = Stringlang.GetStr(value.buffdescription);
			if (!string.IsNullOrEmpty(str) && str != "0")
			{
				return str;
			}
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
