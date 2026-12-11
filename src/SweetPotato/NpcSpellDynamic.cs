using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcSpellDynamic
{
	public static Dictionary<int, NpcSpellDynamic> mTemplateList = new Dictionary<int, NpcSpellDynamic>();

	public static Dictionary<int, NpcSpellDynamic> mTemplateXinfaYunGong = new Dictionary<int, NpcSpellDynamic>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>> mTemplateGroupZhaoShi = new Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>> mTemplateGroupAoYi = new Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateGroupOnlyTaoluZhaoShi = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateGroupOnlyTaoluAoYi = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateGroupOnlyPianxiangAoYi = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateGroupAoYiFinial = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateZhaoShi = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateAoYi = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateOnlyTaoluZhaoShi = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateOnlyTaoluAoYi = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateOnlyPianxiangAoYi = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, List<NpcSpellDynamic>> mTemplateAoYiFinial = new Dictionary<int, List<NpcSpellDynamic>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>> mTemplateGroupXinfa = new Dictionary<int, Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateGroupOnlyTaoluXinfa = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateGroupTongYongXinfa = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateGroupTongYongXinfaFinial = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>> mTemplateXinfa = new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateOnlyTaoluXinfa = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>> mTemplateTongYongXinfa = new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>();

	public static Dictionary<int, List<NpcSpellDynamic>> mTemplateTongYongXinfaFinial = new Dictionary<int, List<NpcSpellDynamic>>();

	public int id;

	public int protoSpellId;

	public int[] groupId;

	public int spelltype;

	public int taolutype;

	public int pianxiang;

	private string jingjie;

	public int effectShape;

	public float effectRange;

	public float effectAngle;

	private string effectcount;

	public string effectcountMax;

	private string effect;

	private int effectcountXinfaSpell;

	private string effectXinfaSpell;

	public int[] wordentry;

	public int effectCountTiaoXi;

	public int effectCountTeJi;

	public int effectCountMaxTiaoXi;

	public int effectCountMaxTeJi;

	public List<int> effectIdListTiaoXi = new List<int>();

	public List<int> effectIdListTeJi = new List<int>();

	public List<int> effectIdListXinfaSpell = new List<int>();

	public static string GetTableName()
	{
		return "npc_spell_dynamic";
	}

	public static NpcSpellDynamic GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcSpellDynamic中id是null:{0}", id);
		}
		return null;
	}

	public static void CheakConfigError()
	{
		foreach (KeyValuePair<int, NpcSpellDynamic> mTemplate in mTemplateList)
		{
			NpcSpellDynamic value = mTemplate.Value;
			if (SpellPrototype.GetSpellProtype(value.protoSpellId) == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic表id:{0}中的protoSpellId:{1}在SpellPrototype表没有配置", value.id, value.protoSpellId);
				}
				continue;
			}
			foreach (int item in value.effectIdListTiaoXi)
			{
				if (SpellEffect.GetInfoById(item) == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic表id:{0}中的effectId:{1}在SpellEffect表没有配置", value.id, item);
				}
			}
			foreach (int item2 in value.effectIdListTeJi)
			{
				if (SpellEffect.GetInfoById(item2) == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic表id:{0}中的effectId:{1}在SpellEffect表没有配置", value.id, item2);
				}
			}
			foreach (int item3 in value.effectIdListXinfaSpell)
			{
				if (SpellEffect.GetInfoById(item3) == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic表id:{0}中的effectId:{1}在SpellEffect表没有配置", value.id, item3);
				}
			}
		}
	}

	public static void Init()
	{
		mTemplateZhaoShi.Clear();
		mTemplateAoYi.Clear();
		mTemplateOnlyTaoluZhaoShi.Clear();
		mTemplateXinfa.Clear();
		mTemplateOnlyPianxiangAoYi.Clear();
		mTemplateTongYongXinfa.Clear();
		mTemplateXinfaYunGong.Clear();
		mTemplateGroupAoYi.Clear();
		mTemplateGroupOnlyTaoluZhaoShi.Clear();
		mTemplateGroupOnlyTaoluAoYi.Clear();
		mTemplateGroupOnlyPianxiangAoYi.Clear();
		mTemplateGroupAoYiFinial.Clear();
		mTemplateGroupXinfa.Clear();
		mTemplateGroupOnlyTaoluXinfa.Clear();
		mTemplateGroupTongYongXinfa.Clear();
		mTemplateGroupTongYongXinfaFinial.Clear();
		mTemplateTongYongXinfaFinial.Clear();
		for (int i = 0; i < 5; i++)
		{
			if (!mTemplateZhaoShi.ContainsKey(i))
			{
				mTemplateZhaoShi.Add(i, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
				for (int j = 0; j < 5; j++)
				{
					if (!mTemplateZhaoShi[i].ContainsKey(j))
					{
						mTemplateZhaoShi[i].Add(j, new Dictionary<int, List<NpcSpellDynamic>>());
					}
				}
			}
			if (!mTemplateAoYi.ContainsKey(i))
			{
				mTemplateAoYi.Add(i, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
				for (int k = 0; k < 5; k++)
				{
					if (!mTemplateAoYi[i].ContainsKey(k))
					{
						mTemplateAoYi[i].Add(k, new Dictionary<int, List<NpcSpellDynamic>>());
					}
				}
			}
			if (!mTemplateOnlyTaoluZhaoShi.ContainsKey(i))
			{
				mTemplateOnlyTaoluZhaoShi.Add(i, new Dictionary<int, List<NpcSpellDynamic>>());
			}
			if (!mTemplateOnlyTaoluAoYi.ContainsKey(i))
			{
				mTemplateOnlyTaoluAoYi.Add(i, new Dictionary<int, List<NpcSpellDynamic>>());
			}
			if (!mTemplateXinfa.ContainsKey(i))
			{
				mTemplateXinfa.Add(i, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
				for (int l = 0; l < 5; l++)
				{
					if (!mTemplateXinfa[i].ContainsKey(l))
					{
						mTemplateXinfa[i].Add(l, new Dictionary<int, List<NpcSpellDynamic>>());
					}
				}
			}
			if (!mTemplateOnlyTaoluXinfa.ContainsKey(i))
			{
				mTemplateOnlyTaoluXinfa.Add(i, new Dictionary<int, List<NpcSpellDynamic>>());
			}
		}
		for (int m = 0; m < 5; m++)
		{
			if (!mTemplateOnlyPianxiangAoYi.ContainsKey(m))
			{
				mTemplateOnlyPianxiangAoYi.Add(m, new Dictionary<int, List<NpcSpellDynamic>>());
			}
			if (!mTemplateTongYongXinfa.ContainsKey(m))
			{
				mTemplateTongYongXinfa.Add(m, new Dictionary<int, List<NpcSpellDynamic>>());
			}
		}
		foreach (KeyValuePair<int, NpcSpellDynamic> mTemplate in mTemplateList)
		{
			NpcSpellDynamic value = mTemplate.Value;
			List<int> jingjieList = GetJingjieList(value);
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(mTemplate.Value.protoSpellId);
			if (spellProtype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic表Id{0}中的技能模板：{1}不存在", mTemplate.Key, mTemplate.Value.protoSpellId);
				}
				continue;
			}
			if (spellProtype.taoluType != mTemplate.Value.taolutype && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcSpellDynamic表Id{0}中的taolu与技能模板的taolu不一样", mTemplate.Key);
			}
			if (spellProtype.pianxiang != mTemplate.Value.pianxiang && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcSpellDynamic表Id{0}中的pianxiang与技能模板的pianxiang不一样", mTemplate.Key);
			}
			if (spellProtype.spellType != mTemplate.Value.spelltype && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcSpellDynamic表Id{0}中的spelltype与技能模板的spelltype不一样", mTemplate.Key);
			}
			if (value.spelltype == 3)
			{
				if (!mTemplateXinfaYunGong.ContainsKey(value.protoSpellId))
				{
					mTemplateXinfaYunGong.Add(value.protoSpellId, value);
				}
				continue;
			}
			if (value.groupId != null && value.groupId.Length >= 1)
			{
				int[] array = value.groupId;
				foreach (int num in array)
				{
					if (num == 0)
					{
						continue;
					}
					if (!mTemplateGroupZhaoShi.ContainsKey(num))
					{
						mTemplateGroupZhaoShi.Add(num, new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>());
						for (int num2 = 0; num2 < 5; num2++)
						{
							if (mTemplateGroupZhaoShi[num].ContainsKey(num2))
							{
								continue;
							}
							mTemplateGroupZhaoShi[num].Add(num2, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
							for (int num3 = 0; num3 < 5; num3++)
							{
								if (!mTemplateGroupZhaoShi[num][num2].ContainsKey(num3))
								{
									mTemplateGroupZhaoShi[num][num2].Add(num3, new Dictionary<int, List<NpcSpellDynamic>>());
								}
							}
						}
					}
					if (!mTemplateGroupAoYi.ContainsKey(num))
					{
						mTemplateGroupAoYi.Add(num, new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>());
						for (int num4 = 0; num4 < 5; num4++)
						{
							if (mTemplateGroupAoYi[num].ContainsKey(num4))
							{
								continue;
							}
							mTemplateGroupAoYi[num].Add(num4, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
							for (int num5 = 0; num5 < 5; num5++)
							{
								if (!mTemplateGroupAoYi[num][num4].ContainsKey(num5))
								{
									mTemplateGroupAoYi[num][num4].Add(num5, new Dictionary<int, List<NpcSpellDynamic>>());
								}
							}
						}
					}
					if (!mTemplateGroupOnlyTaoluZhaoShi.ContainsKey(num))
					{
						mTemplateGroupOnlyTaoluZhaoShi.Add(num, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
						for (int num6 = 0; num6 < 5; num6++)
						{
							if (!mTemplateGroupOnlyTaoluZhaoShi[num].ContainsKey(num6))
							{
								mTemplateGroupOnlyTaoluZhaoShi[num].Add(num6, new Dictionary<int, List<NpcSpellDynamic>>());
							}
						}
					}
					if (!mTemplateGroupOnlyTaoluAoYi.ContainsKey(num))
					{
						mTemplateGroupOnlyTaoluAoYi.Add(num, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
						for (int num7 = 0; num7 < 5; num7++)
						{
							if (!mTemplateGroupOnlyTaoluAoYi[num].ContainsKey(num7))
							{
								mTemplateGroupOnlyTaoluAoYi[num].Add(num7, new Dictionary<int, List<NpcSpellDynamic>>());
							}
						}
					}
					if (!mTemplateGroupOnlyPianxiangAoYi.ContainsKey(num))
					{
						mTemplateGroupOnlyPianxiangAoYi.Add(num, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
						for (int num8 = 0; num8 < 5; num8++)
						{
							if (!mTemplateGroupOnlyPianxiangAoYi[num].ContainsKey(num8))
							{
								mTemplateGroupOnlyPianxiangAoYi[num].Add(num8, new Dictionary<int, List<NpcSpellDynamic>>());
							}
						}
					}
					if (!mTemplateGroupAoYiFinial.ContainsKey(num))
					{
						mTemplateGroupAoYiFinial.Add(num, new Dictionary<int, List<NpcSpellDynamic>>());
					}
					if (!mTemplateGroupXinfa.ContainsKey(num))
					{
						mTemplateGroupXinfa.Add(num, new Dictionary<int, Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>>());
						for (int num9 = 0; num9 < 5; num9++)
						{
							if (mTemplateGroupXinfa[num].ContainsKey(num9))
							{
								continue;
							}
							mTemplateGroupXinfa[num].Add(num9, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
							for (int num10 = 0; num10 < 5; num10++)
							{
								if (!mTemplateGroupXinfa[num][num9].ContainsKey(num10))
								{
									mTemplateGroupXinfa[num][num9].Add(num10, new Dictionary<int, List<NpcSpellDynamic>>());
								}
							}
						}
					}
					if (!mTemplateGroupOnlyTaoluXinfa.ContainsKey(num))
					{
						mTemplateGroupOnlyTaoluXinfa.Add(num, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
						for (int num11 = 0; num11 < 5; num11++)
						{
							if (!mTemplateGroupOnlyTaoluXinfa[num].ContainsKey(num11))
							{
								mTemplateGroupOnlyTaoluXinfa[num].Add(num11, new Dictionary<int, List<NpcSpellDynamic>>());
							}
						}
					}
					if (!mTemplateGroupTongYongXinfa.ContainsKey(num))
					{
						mTemplateGroupTongYongXinfa.Add(num, new Dictionary<int, Dictionary<int, List<NpcSpellDynamic>>>());
						for (int num12 = 0; num12 < 5; num12++)
						{
							if (!mTemplateGroupTongYongXinfa[num].ContainsKey(num12))
							{
								mTemplateGroupTongYongXinfa[num].Add(num12, new Dictionary<int, List<NpcSpellDynamic>>());
							}
						}
					}
					if (!mTemplateGroupTongYongXinfaFinial.ContainsKey(num))
					{
						mTemplateGroupTongYongXinfaFinial.Add(num, new Dictionary<int, List<NpcSpellDynamic>>());
					}
					switch ((TAOLU_TYPE)value.taolutype)
					{
					case TAOLU_TYPE.TAOLU_NULL:
						if (spellProtype.pianxiang == -1)
						{
							switch ((SpellType)value.spelltype)
							{
							case SpellType.ST_ZHAOSHI:
								if (Debuger.EnableLog)
								{
									Debuger.LogErrorFormat("主动技能必须配置套路，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
								}
								break;
							case SpellType.ST_AOYI:
								foreach (int item in jingjieList)
								{
									if (!mTemplateGroupAoYiFinial[num].ContainsKey(item))
									{
										mTemplateGroupAoYiFinial[num].Add(item, new List<NpcSpellDynamic>());
									}
									mTemplateGroupAoYiFinial[num][item].Add(value);
								}
								break;
							case SpellType.ST_GONGTI:
								if (Debuger.EnableLog)
								{
									Debuger.LogErrorFormat("心法套路不存在的时候，套路类型是4，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
								}
								break;
							}
							continue;
						}
						switch ((SpellType)value.spelltype)
						{
						case SpellType.ST_ZHAOSHI:
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("主动技能必须配置套路，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
							}
							break;
						case SpellType.ST_AOYI:
							foreach (int item2 in jingjieList)
							{
								if (!mTemplateGroupOnlyPianxiangAoYi[num][value.pianxiang].ContainsKey(item2))
								{
									mTemplateGroupOnlyPianxiangAoYi[num][value.pianxiang].Add(item2, new List<NpcSpellDynamic>());
								}
								mTemplateGroupOnlyPianxiangAoYi[num][value.pianxiang][item2].Add(value);
							}
							break;
						case SpellType.ST_GONGTI:
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("心法套路不存在的时候，套路类型是4，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
							}
							break;
						}
						continue;
					case TAOLU_TYPE.TAOLU_TONGYONG:
						if (spellProtype.pianxiang == -1)
						{
							switch ((SpellType)value.spelltype)
							{
							case SpellType.ST_ZHAOSHI:
								if (Debuger.EnableLog)
								{
									Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
								}
								break;
							case SpellType.ST_AOYI:
								if (Debuger.EnableLog)
								{
									Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
								}
								break;
							case SpellType.ST_GONGTI:
								foreach (int item3 in jingjieList)
								{
									if (!mTemplateGroupTongYongXinfaFinial[num].ContainsKey(item3))
									{
										mTemplateGroupTongYongXinfaFinial[num].Add(item3, new List<NpcSpellDynamic>());
									}
									mTemplateGroupTongYongXinfaFinial[num][item3].Add(value);
								}
								break;
							}
							continue;
						}
						switch ((SpellType)value.spelltype)
						{
						case SpellType.ST_ZHAOSHI:
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
							}
							break;
						case SpellType.ST_AOYI:
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
							}
							break;
						case SpellType.ST_GONGTI:
							foreach (int item4 in jingjieList)
							{
								if (!mTemplateGroupTongYongXinfa[num][value.pianxiang].ContainsKey(item4))
								{
									mTemplateGroupTongYongXinfa[num][value.pianxiang].Add(item4, new List<NpcSpellDynamic>());
								}
								mTemplateGroupTongYongXinfa[num][value.pianxiang][item4].Add(value);
							}
							break;
						}
						continue;
					}
					if (spellProtype.pianxiang == -1)
					{
						switch ((SpellType)value.spelltype)
						{
						case SpellType.ST_ZHAOSHI:
							foreach (int item5 in jingjieList)
							{
								if (!mTemplateGroupOnlyTaoluZhaoShi[num][value.taolutype].ContainsKey(item5))
								{
									mTemplateGroupOnlyTaoluZhaoShi[num][value.taolutype].Add(item5, new List<NpcSpellDynamic>());
								}
								mTemplateGroupOnlyTaoluZhaoShi[num][value.taolutype][item5].Add(value);
							}
							break;
						case SpellType.ST_AOYI:
							foreach (int item6 in jingjieList)
							{
								if (!mTemplateGroupOnlyTaoluAoYi[num][value.taolutype].ContainsKey(item6))
								{
									mTemplateGroupOnlyTaoluAoYi[num][value.taolutype].Add(item6, new List<NpcSpellDynamic>());
								}
								mTemplateGroupOnlyTaoluAoYi[num][value.taolutype][item6].Add(value);
							}
							break;
						case SpellType.ST_GONGTI:
							foreach (int item7 in jingjieList)
							{
								if (!mTemplateGroupOnlyTaoluXinfa[num][value.taolutype].ContainsKey(item7))
								{
									mTemplateGroupOnlyTaoluXinfa[num][value.taolutype].Add(item7, new List<NpcSpellDynamic>());
								}
								mTemplateGroupOnlyTaoluXinfa[num][value.taolutype][item7].Add(value);
							}
							break;
						}
						continue;
					}
					switch ((SpellType)value.spelltype)
					{
					case SpellType.ST_ZHAOSHI:
						foreach (int item8 in jingjieList)
						{
							if (!mTemplateGroupZhaoShi[num][value.taolutype][value.pianxiang].ContainsKey(item8))
							{
								mTemplateGroupZhaoShi[num][value.taolutype][value.pianxiang].Add(item8, new List<NpcSpellDynamic>());
							}
							mTemplateGroupZhaoShi[num][value.taolutype][value.pianxiang][item8].Add(value);
						}
						break;
					case SpellType.ST_AOYI:
						foreach (int item9 in jingjieList)
						{
							if (!mTemplateGroupAoYi[num][value.taolutype][value.pianxiang].ContainsKey(item9))
							{
								mTemplateGroupAoYi[num][value.taolutype][value.pianxiang].Add(item9, new List<NpcSpellDynamic>());
							}
							mTemplateGroupAoYi[num][value.taolutype][value.pianxiang][item9].Add(value);
						}
						break;
					case SpellType.ST_GONGTI:
						foreach (int item10 in jingjieList)
						{
							if (!mTemplateGroupXinfa[num][value.taolutype][value.pianxiang].ContainsKey(item10))
							{
								mTemplateGroupXinfa[num][value.taolutype][value.pianxiang].Add(item10, new List<NpcSpellDynamic>());
							}
							mTemplateGroupXinfa[num][value.taolutype][value.pianxiang][item10].Add(value);
						}
						break;
					}
				}
				continue;
			}
			switch ((TAOLU_TYPE)value.taolutype)
			{
			case TAOLU_TYPE.TAOLU_NULL:
				if (spellProtype.pianxiang == -1)
				{
					switch ((SpellType)value.spelltype)
					{
					case SpellType.ST_ZHAOSHI:
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("主动技能必须配置套路，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
						}
						break;
					case SpellType.ST_AOYI:
						foreach (int item11 in jingjieList)
						{
							if (!mTemplateAoYiFinial.ContainsKey(item11))
							{
								mTemplateAoYiFinial.Add(item11, new List<NpcSpellDynamic>());
							}
							mTemplateAoYiFinial[item11].Add(value);
						}
						break;
					case SpellType.ST_GONGTI:
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("心法套路不存在的时候，套路类型是4，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
						}
						break;
					}
					continue;
				}
				switch ((SpellType)value.spelltype)
				{
				case SpellType.ST_ZHAOSHI:
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("主动技能必须配置套路，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
					}
					break;
				case SpellType.ST_AOYI:
					foreach (int item12 in jingjieList)
					{
						if (!mTemplateOnlyPianxiangAoYi[value.pianxiang].ContainsKey(item12))
						{
							mTemplateOnlyPianxiangAoYi[value.pianxiang].Add(item12, new List<NpcSpellDynamic>());
						}
						mTemplateOnlyPianxiangAoYi[value.pianxiang][item12].Add(value);
					}
					break;
				case SpellType.ST_GONGTI:
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("心法套路不存在的时候，套路类型是4，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
					}
					break;
				}
				continue;
			case TAOLU_TYPE.TAOLU_TONGYONG:
				if (spellProtype.pianxiang == -1)
				{
					switch ((SpellType)value.spelltype)
					{
					case SpellType.ST_ZHAOSHI:
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
						}
						break;
					case SpellType.ST_AOYI:
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
						}
						break;
					case SpellType.ST_GONGTI:
						foreach (int item13 in jingjieList)
						{
							if (!mTemplateTongYongXinfaFinial.ContainsKey(item13))
							{
								mTemplateTongYongXinfaFinial.Add(item13, new List<NpcSpellDynamic>());
							}
							mTemplateTongYongXinfaFinial[item13].Add(value);
						}
						break;
					}
					continue;
				}
				switch ((SpellType)value.spelltype)
				{
				case SpellType.ST_ZHAOSHI:
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
					}
					break;
				case SpellType.ST_AOYI:
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("套路类型是4，只可能是心法类型，NpcSpellDynamic表Id{0}中的配置错误", mTemplate.Key);
					}
					break;
				case SpellType.ST_GONGTI:
					foreach (int item14 in jingjieList)
					{
						if (!mTemplateTongYongXinfa[value.pianxiang].ContainsKey(item14))
						{
							mTemplateTongYongXinfa[value.pianxiang].Add(item14, new List<NpcSpellDynamic>());
						}
						mTemplateTongYongXinfa[value.pianxiang][item14].Add(value);
					}
					break;
				}
				continue;
			}
			if (spellProtype.pianxiang == -1)
			{
				switch ((SpellType)value.spelltype)
				{
				case SpellType.ST_ZHAOSHI:
					foreach (int item15 in jingjieList)
					{
						if (!mTemplateOnlyTaoluZhaoShi[value.taolutype].ContainsKey(item15))
						{
							mTemplateOnlyTaoluZhaoShi[value.taolutype].Add(item15, new List<NpcSpellDynamic>());
						}
						mTemplateOnlyTaoluZhaoShi[value.taolutype][item15].Add(value);
					}
					break;
				case SpellType.ST_AOYI:
					foreach (int item16 in jingjieList)
					{
						if (!mTemplateOnlyTaoluAoYi[value.taolutype].ContainsKey(item16))
						{
							mTemplateOnlyTaoluAoYi[value.taolutype].Add(item16, new List<NpcSpellDynamic>());
						}
						mTemplateOnlyTaoluAoYi[value.taolutype][item16].Add(value);
					}
					break;
				case SpellType.ST_GONGTI:
					foreach (int item17 in jingjieList)
					{
						if (!mTemplateOnlyTaoluXinfa[value.taolutype].ContainsKey(item17))
						{
							mTemplateOnlyTaoluXinfa[value.taolutype].Add(item17, new List<NpcSpellDynamic>());
						}
						mTemplateOnlyTaoluXinfa[value.taolutype][item17].Add(value);
					}
					break;
				}
				continue;
			}
			switch ((SpellType)value.spelltype)
			{
			case SpellType.ST_ZHAOSHI:
				foreach (int item18 in jingjieList)
				{
					if (!mTemplateZhaoShi[value.taolutype][value.pianxiang].ContainsKey(item18))
					{
						mTemplateZhaoShi[value.taolutype][value.pianxiang].Add(item18, new List<NpcSpellDynamic>());
					}
					mTemplateZhaoShi[value.taolutype][value.pianxiang][item18].Add(value);
				}
				break;
			case SpellType.ST_AOYI:
				foreach (int item19 in jingjieList)
				{
					if (!mTemplateAoYi[value.taolutype][value.pianxiang].ContainsKey(item19))
					{
						mTemplateAoYi[value.taolutype][value.pianxiang].Add(item19, new List<NpcSpellDynamic>());
					}
					mTemplateAoYi[value.taolutype][value.pianxiang][item19].Add(value);
				}
				break;
			case SpellType.ST_GONGTI:
				foreach (int item20 in jingjieList)
				{
					if (!mTemplateXinfa[value.taolutype][value.pianxiang].ContainsKey(item20))
					{
						mTemplateXinfa[value.taolutype][value.pianxiang].Add(item20, new List<NpcSpellDynamic>());
					}
					mTemplateXinfa[value.taolutype][value.pianxiang][item20].Add(value);
				}
				break;
			}
		}
	}

	public static List<int> GetJingjieList(NpcSpellDynamic _DataInfo)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(_DataInfo.jingjie) && !string.IsNullOrWhiteSpace(_DataInfo.jingjie) && _DataInfo.jingjie != "")
		{
			string[] array = _DataInfo.jingjie.Split('|');
			foreach (string s in array)
			{
				list.Add(int.Parse(s));
			}
		}
		return list;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcSpellDynamic npcSpellDynamic = new NpcSpellDynamic();
		int num = 0;
		int.TryParse(array[num++], out npcSpellDynamic.id);
		int.TryParse(array[num++], out npcSpellDynamic.protoSpellId);
		npcSpellDynamic.groupId = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out npcSpellDynamic.spelltype);
		int.TryParse(array[num++], out npcSpellDynamic.taolutype);
		int.TryParse(array[num++], out npcSpellDynamic.pianxiang);
		npcSpellDynamic.jingjie = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out npcSpellDynamic.effectShape);
		float.TryParse(array[num++], out npcSpellDynamic.effectRange);
		float.TryParse(array[num++], out npcSpellDynamic.effectAngle);
		npcSpellDynamic.effectcount = array[num++];
		if (Tools.IsStrAvailable(npcSpellDynamic.effectcount))
		{
			string[] array2 = npcSpellDynamic.effectcount.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				if (i == 0)
				{
					npcSpellDynamic.effectCountTiaoXi = int.Parse(array2[i]);
				}
				else
				{
					npcSpellDynamic.effectCountTeJi = int.Parse(array2[i]);
				}
			}
		}
		npcSpellDynamic.effectcountMax = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(npcSpellDynamic.effectcountMax))
		{
			string[] array3 = npcSpellDynamic.effectcountMax.Split('&');
			for (int j = 0; j < array3.Length; j++)
			{
				if (j == 0)
				{
					npcSpellDynamic.effectCountMaxTiaoXi = int.Parse(array3[j]);
					if (npcSpellDynamic.spelltype == 2 && npcSpellDynamic.effectCountMaxTiaoXi > 3 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("NpcSpellDynamic.id：{0}的心法调息个数不能超过3个，配置错误", npcSpellDynamic.id);
					}
				}
				else
				{
					npcSpellDynamic.effectCountMaxTeJi = int.Parse(array3[j]);
					if (npcSpellDynamic.spelltype == 2 && npcSpellDynamic.effectCountMaxTeJi > 4 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("NpcSpellDynamic.id：{0}的心法特技个数不能超过4个，配置错误", npcSpellDynamic.id);
					}
				}
			}
		}
		if (npcSpellDynamic.spelltype != 3 && !Tools.IsStrAvailable(npcSpellDynamic.effectcountMax) && npcSpellDynamic.id != 455 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcSpellDynamic.id：{0}的effectcountMax==0，配置错误", npcSpellDynamic.id);
		}
		npcSpellDynamic.effect = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(npcSpellDynamic.effect))
		{
			string[] array4 = npcSpellDynamic.effect.Split('&');
			for (int k = 0; k < array4.Length; k++)
			{
				string[] array5 = array4[k].Split('|');
				foreach (string s in array5)
				{
					if (k == 0)
					{
						npcSpellDynamic.effectIdListTiaoXi.Add(int.Parse(s));
					}
					else
					{
						npcSpellDynamic.effectIdListTeJi.Add(int.Parse(s));
					}
				}
			}
		}
		if (npcSpellDynamic.spelltype == 2)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			foreach (int item in npcSpellDynamic.effectIdListTiaoXi)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(item);
				if (infoById == null)
				{
					continue;
				}
				switch (infoById.quality)
				{
				case 1:
					list.Add(item);
					continue;
				case 2:
					list2.Add(item);
					continue;
				case 3:
					list3.Add(item);
					continue;
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic:{0}中配置的调息buff，spellEffectl{1},quality填写错误", npcSpellDynamic.id, infoById.id);
				}
			}
			if (list.Count == 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcSpellDynamic:{0}中配置的调息buff，没有1段，配置错误", npcSpellDynamic.id);
				}
			}
			else if (list2.Count == 0 && list3.Count != 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcSpellDynamic:{0}中配置的调息buff，连2段都没有，却有3段，配置错误", npcSpellDynamic.id);
			}
		}
		if (npcSpellDynamic.spelltype != 3 && npcSpellDynamic.effectIdListTiaoXi.Count == 0 && npcSpellDynamic.id != 455 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcSpellDynamic.id：{0}的buff个数为0，配置错误", npcSpellDynamic.id);
		}
		int.TryParse(array[num++], out npcSpellDynamic.effectcountXinfaSpell);
		npcSpellDynamic.effectXinfaSpell = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(npcSpellDynamic.effectXinfaSpell))
		{
			string[] array5 = npcSpellDynamic.effectXinfaSpell.Split('|');
			foreach (string s2 in array5)
			{
				npcSpellDynamic.effectIdListXinfaSpell.Add(int.Parse(s2));
			}
		}
		npcSpellDynamic.wordentry = Tools.SplitToIntArray(array[num++], '|');
		mTemplateList[npcSpellDynamic.id] = npcSpellDynamic;
	}

	public static void InitNpcSpell(NpcEntity npcEntity)
	{
		int leftCount = 1;
		int slotIndex = 0;
		List<NpcSpellDynamic> spellDynamic = GetSpellDynamic(npcEntity, SpellType.ST_GONGTI, ref leftCount, slotIndex);
		if (spellDynamic.Count != 1)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("随机Npc角色：{0}，proGuid:{1},偏向：{2}，套路{3}，境界等级：{4}没有筛选到心法,因此后续技能也无法筛选", npcEntity.guid, npcEntity.protoGuid, npcEntity.GetMaxPianXiangState(), npcEntity.m_SpellManager.curTaoluType, npcEntity.jingjieGangLevel);
			}
			return;
		}
		NpcSpellDynamic npcSpellDynamic = spellDynamic[0];
		if (npcSpellDynamic != null)
		{
			int num = 0;
			int num2 = 0;
			int jingjieGangLevel = npcEntity.jingjieGangLevel;
			if (jingjieGangLevel <= 4)
			{
				num = Random.Range(2, 5);
				num2 = Random.Range(0, 2);
			}
			else if (jingjieGangLevel <= 8)
			{
				num = Random.Range(3, 7);
				num2 = Random.Range(0, 3);
			}
			else
			{
				num = Random.Range(4, 9);
				num2 = Random.Range(0, 4);
			}
			int num3 = num;
			int slotIndex2 = 0;
			int slotIndex3 = 0;
			GetSpellDynamic(npcEntity, SpellType.ST_ZHAOSHI, ref num, slotIndex2, npcSpellDynamic.groupId);
			GetSpellDynamic(npcEntity, SpellType.ST_AOYI, ref num2, slotIndex3, npcSpellDynamic.groupId);
			if (num3 == num && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("随机Npc角色：{0}，proGuid:{1},偏向：{2}，套路{3}，境界等级：{4},筛选的心法dynamicId:{5},心法groupId:{6}没有筛选主动技能", npcEntity.guid, npcEntity.protoGuid, npcEntity.GetMaxPianXiangState(), npcEntity.m_SpellManager.curTaoluType, jingjieGangLevel, npcSpellDynamic.id, npcSpellDynamic.groupId);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("角色没有筛选到心法");
		}
	}

	private static List<NpcSpellDynamic> GetSpellDynamic(NpcEntity npcEntity, SpellType spellType, ref int leftCount, int slotIndex, int[] groupIdstr = null, bool mbUseHigherNpcJingJieLevel = false, List<int> oldNpcSpellDynamicList = null)
	{
		List<NpcSpellDynamic> result = new List<NpcSpellDynamic>();
		int num = npcEntity.jingjieGangLevel;
		if (mbUseHigherNpcJingJieLevel)
		{
			num++;
			num = Mathf.Min(num, 13);
		}
		TAOLU_TYPE curTaoluType = npcEntity.m_SpellManager.curTaoluType;
		int maxPianXiangState = (int)npcEntity.GetMaxPianXiangState();
		switch (spellType)
		{
		case SpellType.ST_ZHAOSHI:
			if (groupIdstr != null && groupIdstr.Length != 0)
			{
				int[] array = groupIdstr;
				foreach (int key in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupZhaoShi.ContainsKey(key) && mTemplateGroupZhaoShi[key].ContainsKey((int)curTaoluType) && mTemplateGroupZhaoShi[key][(int)curTaoluType].ContainsKey(maxPianXiangState))
					{
						GetList(npcEntity, mTemplateGroupZhaoShi[key][(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
				array = groupIdstr;
				foreach (int key2 in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupOnlyTaoluZhaoShi.ContainsKey(key2) && mTemplateGroupOnlyTaoluZhaoShi[key2].ContainsKey((int)curTaoluType))
					{
						GetList(npcEntity, mTemplateGroupOnlyTaoluZhaoShi[key2][(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
			}
			if (leftCount > 0)
			{
				GetList(npcEntity, mTemplateZhaoShi[(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				if (leftCount > 0)
				{
					GetList(npcEntity, mTemplateOnlyTaoluZhaoShi[(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
			}
			break;
		case SpellType.ST_AOYI:
			if (groupIdstr != null && groupIdstr.Length != 0)
			{
				int[] array = groupIdstr;
				foreach (int key3 in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupAoYi.ContainsKey(key3) && mTemplateGroupAoYi[key3].ContainsKey((int)curTaoluType) && mTemplateGroupAoYi[key3][(int)curTaoluType].ContainsKey(maxPianXiangState))
					{
						GetList(npcEntity, mTemplateGroupAoYi[key3][(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
				array = groupIdstr;
				foreach (int key4 in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupOnlyTaoluAoYi.ContainsKey(key4) && mTemplateGroupOnlyTaoluAoYi[key4].ContainsKey((int)curTaoluType))
					{
						GetList(npcEntity, mTemplateGroupOnlyTaoluAoYi[key4][(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
				array = groupIdstr;
				foreach (int key5 in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupOnlyPianxiangAoYi.ContainsKey(key5) && mTemplateGroupOnlyPianxiangAoYi[key5].ContainsKey((int)curTaoluType))
					{
						GetList(npcEntity, mTemplateGroupOnlyPianxiangAoYi[key5][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
				array = groupIdstr;
				foreach (int key6 in array)
				{
					if (leftCount <= 0)
					{
						break;
					}
					if (mTemplateGroupAoYiFinial.ContainsKey(key6))
					{
						GetList(npcEntity, mTemplateGroupAoYiFinial[key6], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
			}
			if (leftCount > 0)
			{
				GetList(npcEntity, mTemplateAoYi[(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				if (leftCount > 0)
				{
					GetList(npcEntity, mTemplateOnlyTaoluAoYi[(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0)
				{
					GetList(npcEntity, mTemplateOnlyPianxiangAoYi[maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0)
				{
					GetList(npcEntity, mTemplateAoYiFinial, num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
			}
			break;
		case SpellType.ST_GONGTI:
		{
			int num2 = NpcSpellDynamicGroup.GetGroupId(npcEntity.sectid, npcEntity.genreid);
			if (num2 != 0)
			{
				if (mTemplateGroupXinfa.ContainsKey(num2) && mTemplateGroupXinfa[num2].ContainsKey((int)curTaoluType) && mTemplateGroupXinfa[num2][(int)curTaoluType].ContainsKey(maxPianXiangState))
				{
					result = GetList(npcEntity, mTemplateGroupXinfa[num2][(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0 && mTemplateGroupOnlyTaoluXinfa.ContainsKey(num2) && mTemplateGroupOnlyTaoluXinfa[num2].ContainsKey((int)curTaoluType))
				{
					result = GetList(npcEntity, mTemplateGroupOnlyTaoluXinfa[num2][(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0 && mTemplateGroupTongYongXinfa.ContainsKey(num2) && mTemplateGroupTongYongXinfa[num2].ContainsKey((int)curTaoluType))
				{
					result = GetList(npcEntity, mTemplateGroupTongYongXinfa[num2][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0 && mTemplateGroupTongYongXinfaFinial.ContainsKey(num2))
				{
					result = GetList(npcEntity, mTemplateGroupTongYongXinfaFinial[num2], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
			}
			if (leftCount > 0 || num2 == 0)
			{
				result = GetList(npcEntity, mTemplateXinfa[(int)curTaoluType][maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				if (leftCount > 0)
				{
					result = GetList(npcEntity, mTemplateOnlyTaoluXinfa[(int)curTaoluType], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0)
				{
					result = GetList(npcEntity, mTemplateTongYongXinfa[maxPianXiangState], num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
				if (leftCount > 0)
				{
					result = GetList(npcEntity, mTemplateTongYongXinfaFinial, num, ref leftCount, ref slotIndex, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				}
			}
			break;
		}
		}
		return result;
	}

	public static bool GetOneNewSpellDynamic(NpcEntity npcEntity, SpellType spellType, int slotIndex, bool mbUseHigherNpcJingJieLevel, List<int> oldNpcSpellDynamicList)
	{
		int leftCount = 1;
		if (npcEntity != null && npcEntity.m_SpellManager != null)
		{
			switch (spellType)
			{
			case SpellType.ST_ZHAOSHI:
			case SpellType.ST_AOYI:
			{
				VirtualSpell virtualSpell = null;
				for (int i = 0; i < npcEntity.m_SpellManager.virtualSpells.Count; i++)
				{
					VirtualSpell virtualSpell2 = npcEntity.m_SpellManager.virtualSpells[i];
					if (virtualSpell2 != null)
					{
						NpcSpellDynamic info = GetInfo(virtualSpell2.npcSpellDynamicId);
						if (info != null && info.spelltype == 2)
						{
							virtualSpell = npcEntity.m_SpellManager.virtualSpells[i];
							break;
						}
					}
				}
				if (virtualSpell != null)
				{
					NpcSpellDynamic info2 = GetInfo(virtualSpell.npcSpellDynamicId);
					if (info2 != null)
					{
						GetSpellDynamic(npcEntity, spellType, ref leftCount, slotIndex, info2.groupId, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
					}
				}
				break;
			}
			case SpellType.ST_GONGTI:
				GetSpellDynamic(npcEntity, spellType, ref leftCount, slotIndex, null, mbUseHigherNpcJingJieLevel, oldNpcSpellDynamicList);
				break;
			}
		}
		return leftCount == 0;
	}

	private static List<NpcSpellDynamic> GetList(NpcEntity npcEntity, Dictionary<int, List<NpcSpellDynamic>> sorucejingjieDir, int jingjieLevel, ref int leftCount, ref int slotIndex, bool mbUseLowerJingJieLevel = true, List<int> oldNpcSpellDynamicList = null)
	{
		List<NpcSpellDynamic> list = new List<NpcSpellDynamic>();
		if (leftCount <= 0)
		{
			return list;
		}
		int num = jingjieLevel;
		while (num >= 0 && (mbUseLowerJingJieLevel || num >= jingjieLevel))
		{
			if (sorucejingjieDir.ContainsKey(num) && sorucejingjieDir[num].Count > 0)
			{
				int num2 = ((leftCount >= sorucejingjieDir[num].Count) ? sorucejingjieDir[num].Count : leftCount);
				List<NpcSpellDynamic> list2 = new List<NpcSpellDynamic>();
				foreach (NpcSpellDynamic item in sorucejingjieDir[num])
				{
					if (oldNpcSpellDynamicList != null)
					{
						if (!oldNpcSpellDynamicList.Contains(item.id))
						{
							list2.Add(item);
						}
					}
					else
					{
						list2.Add(item);
					}
				}
				if (list2.Count > 0)
				{
					for (int i = 0; i < num2; i++)
					{
						int index = Random.Range(0, list2.Count);
						if (list.Contains(list2[index]))
						{
							list2.RemoveAt(index);
							continue;
						}
						if (SpellPrototype.GetSpellProtype(list2[index].protoSpellId) != null)
						{
							list.Add(list2[index]);
							CreateVirtualSpellPrototype(npcEntity, list2[index], slotIndex);
							slotIndex++;
							leftCount--;
						}
						list2.RemoveAt(index);
					}
				}
				if (leftCount == 0)
				{
					break;
				}
			}
			num--;
		}
		return list;
	}

	public static void RefreshSpellName(NpcEntity npcEntity, VirtualSpell virtualSpell)
	{
		if (npcEntity == null || virtualSpell == null)
		{
			return;
		}
		NpcSpellDynamic info = GetInfo(virtualSpell.npcSpellDynamicId);
		if (info == null)
		{
			return;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(info.protoSpellId);
		if (spellProtype == null)
		{
			return;
		}
		long spellDynamicName = NpcSpellDynamicName.GetSpellDynamicName(info.spelltype, npcEntity.sectid);
		List<long> list = new List<long>();
		list.Add(spellDynamicName);
		if (!npcEntity.IsBaiXingType() && spellProtype.spellType == 0)
		{
			switch (npcEntity.GetMaxPianXiangState())
			{
			case PIANXIANG_STATE.PV_YANG:
			{
				LocalStringType[] array5 = new LocalStringType[8]
				{
					LocalStringType.spellName_Yang_1,
					LocalStringType.spellName_Yang_2,
					LocalStringType.spellName_Yang_3,
					LocalStringType.spellName_Yang_4,
					LocalStringType.spellName_Yang_5,
					LocalStringType.spellName_Yang_6,
					LocalStringType.spellName_Yang_7,
					LocalStringType.spellName_Yang_8
				};
				int num5 = Random.Range(0, array5.Length);
				list.Add(0L - (long)array5[num5]);
				break;
			}
			case PIANXIANG_STATE.PV_YIN:
			{
				LocalStringType[] array4 = new LocalStringType[8]
				{
					LocalStringType.spellName_Yin_1,
					LocalStringType.spellName_Yin_2,
					LocalStringType.spellName_Yin_3,
					LocalStringType.spellName_Yin_4,
					LocalStringType.spellName_Yin_5,
					LocalStringType.spellName_Yin_6,
					LocalStringType.spellName_Yin_7,
					LocalStringType.spellName_Yin_8
				};
				int num4 = Random.Range(0, array4.Length);
				list.Add(0L - (long)array4[num4]);
				break;
			}
			case PIANXIANG_STATE.PV_ROU:
			{
				LocalStringType[] array3 = new LocalStringType[8]
				{
					LocalStringType.spellName_Rou_1,
					LocalStringType.spellName_Rou_2,
					LocalStringType.spellName_Rou_3,
					LocalStringType.spellName_Rou_4,
					LocalStringType.spellName_Rou_5,
					LocalStringType.spellName_Rou_6,
					LocalStringType.spellName_Rou_7,
					LocalStringType.spellName_Rou_8
				};
				int num3 = Random.Range(0, array3.Length);
				list.Add(0L - (long)array3[num3]);
				break;
			}
			case PIANXIANG_STATE.PV_GANG:
			{
				LocalStringType[] array2 = new LocalStringType[8]
				{
					LocalStringType.spellName_Gang_1,
					LocalStringType.spellName_Gang_2,
					LocalStringType.spellName_Gang_3,
					LocalStringType.spellName_Gang_4,
					LocalStringType.spellName_Gang_5,
					LocalStringType.spellName_Gang_6,
					LocalStringType.spellName_Gang_7,
					LocalStringType.spellName_Gang_8
				};
				int num2 = Random.Range(0, array2.Length);
				list.Add(0L - (long)array2[num2]);
				break;
			}
			case PIANXIANG_STATE.PV_DU:
			{
				LocalStringType[] array = new LocalStringType[8]
				{
					LocalStringType.spellName_Du_1,
					LocalStringType.spellName_Du_2,
					LocalStringType.spellName_Du_3,
					LocalStringType.spellName_Du_4,
					LocalStringType.spellName_Du_5,
					LocalStringType.spellName_Du_6,
					LocalStringType.spellName_Du_7,
					LocalStringType.spellName_Du_8
				};
				int num = Random.Range(0, array.Length);
				list.Add(0L - (long)array[num]);
				break;
			}
			default:
				list.Add(0L);
				break;
			}
		}
		else
		{
			list.Add(0L);
		}
		if (long.TryParse(spellProtype.name, out var result))
		{
			list.Add(result);
		}
		if (!npcEntity.IsBaiXingType() && spellProtype.spellType == 0)
		{
			switch (npcEntity.m_SpellManager.curTaoluType)
			{
			case TAOLU_TYPE.TAOLU_JIAN:
				list.Add(-2266L);
				break;
			case TAOLU_TYPE.TAOLU_DAO:
			{
				LocalStringType[] array8 = new LocalStringType[3]
				{
					LocalStringType.spellName_2,
					LocalStringType.spellName_3,
					LocalStringType.spellName_4
				};
				int num8 = Random.Range(0, array8.Length);
				list.Add(0L - (long)array8[num8]);
				break;
			}
			case TAOLU_TYPE.TAOLU_QIANG:
			{
				LocalStringType[] array7 = new LocalStringType[3]
				{
					LocalStringType.spellName_5,
					LocalStringType.spellName_6,
					LocalStringType.spellName_7
				};
				int num7 = Random.Range(0, array7.Length);
				list.Add(0L - (long)array7[num7]);
				break;
			}
			case TAOLU_TYPE.TAOLU_QUAN:
			{
				LocalStringType[] array6 = new LocalStringType[2]
				{
					LocalStringType.spellName_8,
					LocalStringType.spellName_9
				};
				int num6 = Random.Range(0, array6.Length);
				list.Add(0L - (long)array6[num6]);
				break;
			}
			default:
				list.Add(0L);
				break;
			}
		}
		else
		{
			list.Add(0L);
		}
		switch ((SpellJingJie)virtualSpell.spellJingJie_NOS)
		{
		case SpellJingJie.ES_RUMEN:
			list.Add(-2275L);
			break;
		case SpellJingJie.ES_SHULIAN:
			list.Add(-2276L);
			break;
		case SpellJingJie.ES_JINGTONG:
			list.Add(-2277L);
			break;
		case SpellJingJie.ES_HUAJING:
			list.Add(-2278L);
			break;
		default:
			list.Add(0L);
			break;
		}
		virtualSpell.spellName = string.Join('|', list);
	}

	public static void RefreshSpellJingJie(VirtualSpell virtualSpell)
	{
		NpcSpellDynamic info = GetInfo(virtualSpell.npcSpellDynamicId);
		if (info == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		if (info.spelltype != 2)
		{
			if (virtualSpell.effectList != null)
			{
				foreach (VirtualEffect effect in virtualSpell.effectList)
				{
					if (effect != null && effect.effectId != 0)
					{
						num++;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < 3 && i < virtualSpell.effectList?.Count; i++)
			{
				if (virtualSpell.effectList[i] != null && virtualSpell.effectList[i].effectId != 0)
				{
					num++;
				}
			}
			for (int j = 3; j < virtualSpell.effectList?.Count; j++)
			{
				if (virtualSpell.effectList[j] != null && virtualSpell.effectList[j].effectId != 0)
				{
					num2++;
				}
			}
		}
		if (info.effectCountMaxTiaoXi + info.effectCountMaxTeJi > 0)
		{
			float num3 = (float)(num + num2) / (float)(info.effectCountMaxTiaoXi + info.effectCountMaxTeJi);
			if (num3 <= 0.3f)
			{
				virtualSpell.spellJingJie_NOS = 1;
			}
			else if (num3 <= 0.6f)
			{
				virtualSpell.spellJingJie_NOS = 2;
			}
			else if (num3 <= 0.9f)
			{
				virtualSpell.spellJingJie_NOS = 3;
			}
			else
			{
				virtualSpell.spellJingJie_NOS = 4;
			}
		}
		else
		{
			virtualSpell.spellJingJie_NOS = 0;
		}
	}

	public static void RefreshSpellCiTiao(NpcEntity npcEntity, VirtualSpell virtualSpell)
	{
		if (!npcEntity.IsRandomNpc())
		{
			return;
		}
		NpcSpellDynamic info = GetInfo(virtualSpell.npcSpellDynamicId);
		if (info == null)
		{
			return;
		}
		RefreshSpellJingJie(virtualSpell);
		if (virtualSpell.m_WordEntryList_NOS == null)
		{
			virtualSpell.m_WordEntryList_NOS = new List<WordEntryItem>();
		}
		virtualSpell.m_WordEntryList_NOS.Clear();
		if (info.wordentry == null)
		{
			return;
		}
		int[] array = info.wordentry;
		for (int i = 0; i < virtualSpell.spellJingJie_NOS && i < array.Length; i++)
		{
			int num = array[i];
			List<WordEntryItem> list = WordEntryLooter.Instance.LootEntryByGroup(npcEntity, num, 1, WordEntryLooter.CreateHighWordEntryType.None, -1L);
			if (list.Count != 0)
			{
				virtualSpell.m_WordEntryList_NOS.Add(list[0]);
			}
		}
	}

	public static VirtualEffect CreateOneVirtualEffect(int effectProtoId, NpcSpellDynamic npcSpellDynamic)
	{
		return new VirtualEffect
		{
			effectId = SpellEffect.virtualSpellEffectId++,
			effectProtoId = effectProtoId,
			shape = npcSpellDynamic.effectShape,
			range = npcSpellDynamic.effectRange,
			angle = npcSpellDynamic.effectAngle
		};
	}

	private static void CreateVirtualSpellPrototype(NpcEntity npcEntity, NpcSpellDynamic npcSpellDynamic, int slotIndex)
	{
		List<VirtualEffect> list = new List<VirtualEffect>();
		List<int> list2 = new List<int>();
		list2.AddRange(npcSpellDynamic.effectIdListTiaoXi);
		int num = Mathf.Min(npcSpellDynamic.effectCountTiaoXi, list2.Count);
		int num2 = 0;
		int num3 = 0;
		if (npcSpellDynamic.spelltype != 2)
		{
			for (int i = 0; i < num; i++)
			{
				int index = Random.Range(0, list2.Count);
				VirtualEffect item = CreateOneVirtualEffect(list2[index], npcSpellDynamic);
				list.Add(item);
				list2.RemoveAt(index);
			}
			num2 = list.Count;
		}
		else
		{
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			List<int> list5 = new List<int>();
			foreach (int item7 in list2)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(item7);
				if (infoById != null)
				{
					switch (infoById.quality)
					{
					case 1:
						list3.Add(item7);
						break;
					case 2:
						list4.Add(item7);
						break;
					case 3:
						list5.Add(item7);
						break;
					}
				}
			}
			if (list3.Count > 0)
			{
				int index2 = Random.Range(0, list3.Count);
				VirtualEffect item2 = CreateOneVirtualEffect(list3[index2], npcSpellDynamic);
				list.Add(item2);
			}
			if (list4.Count > 0)
			{
				int index3 = Random.Range(0, list4.Count);
				VirtualEffect item3 = CreateOneVirtualEffect(list4[index3], npcSpellDynamic);
				list.Add(item3);
			}
			if (list5.Count > 0)
			{
				int index4 = Random.Range(0, list5.Count);
				VirtualEffect item4 = CreateOneVirtualEffect(list5[index4], npcSpellDynamic);
				list.Add(item4);
			}
			num2 = list.Count;
			for (int j = 0; j < 3 - num2; j++)
			{
				VirtualEffect virtualEffect = new VirtualEffect();
				virtualEffect.effectId = 0;
				list.Add(virtualEffect);
			}
			List<int> list6 = new List<int>();
			list6.AddRange(npcSpellDynamic.effectIdListTeJi);
			num = Mathf.Min(npcSpellDynamic.effectCountTeJi, list6.Count);
			for (int k = 0; k < num; k++)
			{
				int index5 = Random.Range(0, list6.Count);
				VirtualEffect item5 = CreateOneVirtualEffect(list6[index5], npcSpellDynamic);
				list.Add(item5);
				num3++;
				list6.RemoveAt(index5);
			}
		}
		VirtualSpell virtualSpell = new VirtualSpell();
		virtualSpell.spellId = ++SpellPrototype.virtualSpellId;
		virtualSpell.npcSpellDynamicId = npcSpellDynamic.id;
		virtualSpell.effectList = list;
		virtualSpell.slotIndex = slotIndex;
		RefreshSpellCiTiao(npcEntity, virtualSpell);
		RefreshSpellName(npcEntity, virtualSpell);
		if (npcSpellDynamic.spelltype == 2)
		{
			virtualSpell.xinfaSpellId = ++SpellPrototype.virtualSpellId;
		}
		SpellPrototype.AddVirturlSpellPrototype(npcEntity, virtualSpell);
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(virtualSpell.spellId);
		if (!npcEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, slotIndex, virtualSpell.spellId))
		{
			SpellPrototype.RemoveVirturlSpellPrototype(virtualSpell);
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("guid:{0},npcSpellDynamic:{0},slot:{1}装备失败", npcEntity.guid, npcSpellDynamic.id, slotIndex);
			}
		}
		else
		{
			npcEntity.m_SpellManager.virtualSpells.Add(virtualSpell);
		}
		if (npcSpellDynamic.spelltype != 2)
		{
			return;
		}
		SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(npcSpellDynamic.protoSpellId);
		if (spellProtype2 != null && mTemplateXinfaYunGong.ContainsKey(spellProtype2.xinfaSpell))
		{
			NpcSpellDynamic npcSpellDynamic2 = mTemplateXinfaYunGong[spellProtype2.xinfaSpell];
			List<VirtualEffect> list7 = new List<VirtualEffect>();
			List<int> list8 = new List<int>();
			list8.AddRange(npcSpellDynamic2.effectIdListXinfaSpell);
			for (int l = 0; l < npcSpellDynamic2.effectcountXinfaSpell; l++)
			{
				int index6 = Random.Range(0, list8.Count);
				VirtualEffect item6 = CreateOneVirtualEffect(list8[index6], npcSpellDynamic2);
				list7.Add(item6);
				list8.RemoveAt(index6);
			}
			VirtualSpell virtualSpell2 = new VirtualSpell();
			virtualSpell2.spellId = virtualSpell.xinfaSpellId;
			virtualSpell2.npcSpellDynamicId = npcSpellDynamic2.id;
			virtualSpell2.effectList = list7;
			SpellPrototype.AddVirturlSpellPrototype(npcEntity, virtualSpell2);
		}
	}
}
