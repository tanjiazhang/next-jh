using System.Collections.Generic;

namespace SweetPotato;

public class JingMai_ZhouTianEffect
{
	public static Dictionary<long, JingMai_ZhouTianEffect> templateDict = new Dictionary<long, JingMai_ZhouTianEffect>();

	public long id;

	public string zhu_1;

	public string zhu_2;

	public string zhu_3;

	public string zhu_4;

	public string fu;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			JingMai_ZhouTianEffect jingMai_ZhouTianEffect = new JingMai_ZhouTianEffect();
			int num = 0;
			long.TryParse(array[num++], out jingMai_ZhouTianEffect.id);
			jingMai_ZhouTianEffect.zhu_1 = array[num++];
			jingMai_ZhouTianEffect.zhu_2 = array[num++];
			jingMai_ZhouTianEffect.zhu_3 = array[num++];
			jingMai_ZhouTianEffect.zhu_4 = array[num++];
			jingMai_ZhouTianEffect.fu = array[num++];
			templateDict[jingMai_ZhouTianEffect.id] = jingMai_ZhouTianEffect;
		}
	}

	public static string GetTableName()
	{
		return "jingmai_zhoutian_effect";
	}

	public static List<string> GetEffectStrByType(long id, bool isMain)
	{
		List<string> list = new List<string>();
		if (templateDict.TryGetValue(id, out var value))
		{
			if (isMain)
			{
				if (!value.zhu_1.Equals(string.Empty))
				{
					list.Add(value.zhu_1);
				}
				if (!value.zhu_2.Equals(string.Empty))
				{
					list.Add(value.zhu_2);
				}
				if (!value.zhu_3.Equals(string.Empty))
				{
					list.Add(value.zhu_3);
				}
				if (!value.zhu_4.Equals(string.Empty))
				{
					list.Add(value.zhu_4);
				}
			}
			else if (!value.fu.Equals(string.Empty))
			{
				list.Add(value.fu);
			}
			return list;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"周天效果表{GetTableName()}中没有对{id}心法进行配置");
		}
		return list;
	}

	public static List<long> GetEffectIdList(List<long> xinFaIdList)
	{
		List<long> list = new List<long>();
		for (int i = 0; i < xinFaIdList.Count; i++)
		{
			if (xinFaIdList[i] == 0L)
			{
				continue;
			}
			if (templateDict.TryGetValue(xinFaIdList[i], out var value))
			{
				long num = 0L;
				if (i == 0)
				{
					foreach (string item in GetEffectStrByType(xinFaIdList[i], isMain: true))
					{
						num = long.Parse(item.Split("|")[0]);
						if (num != 0L)
						{
							list.Add(num);
						}
					}
				}
				else
				{
					num = long.Parse(value.fu.Split("|")[0]);
					if (num != 0L)
					{
						list.Add(num);
					}
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"{GetTableName()}表中没有配置{xinFaIdList[i]}的效果");
			}
		}
		return list;
	}
}
