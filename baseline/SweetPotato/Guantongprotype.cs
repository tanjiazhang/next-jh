using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class Guantongprotype
{
	public static Dictionary<int, List<Guantongprotype>> xinfaCountTemplateListDir = new Dictionary<int, List<Guantongprotype>>();

	public int id;

	public string condition;

	public string effectStr;

	public List<long> effectIdList = new List<long>();

	public List<long> xinfaIdList = new List<long>();

	private static List<List<long>> end = new List<List<long>>();

	public static void CreateFromCsvRow(string[] array)
	{
		new List<int>();
		if (array.Length == 0)
		{
			return;
		}
		Guantongprotype guantongprotype = new Guantongprotype();
		int num = 0;
		int.TryParse(array[num++], out guantongprotype.id);
		guantongprotype.condition = StringPool.InternZero(array[num++]);
		guantongprotype.effectStr = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(guantongprotype.condition))
		{
			string[] array2 = guantongprotype.condition.Split('&');
			foreach (string s in array2)
			{
				guantongprotype.xinfaIdList.Add(int.Parse(s));
			}
			if (guantongprotype.xinfaIdList.Count >= 2)
			{
				if (!xinfaCountTemplateListDir.ContainsKey(guantongprotype.xinfaIdList.Count))
				{
					xinfaCountTemplateListDir.Add(guantongprotype.xinfaIdList.Count, new List<Guantongprotype>());
				}
				xinfaCountTemplateListDir[guantongprotype.xinfaIdList.Count].Add(guantongprotype);
			}
		}
		if (Tools.IsStrAvailable(guantongprotype.effectStr))
		{
			string[] array2 = guantongprotype.effectStr.Split('&');
			foreach (string s2 in array2)
			{
				guantongprotype.effectIdList.Add(int.Parse(s2));
			}
		}
	}

	public static List<long> GetEffectIdList(List<long> xinfaIdList)
	{
		List<long> list = new List<long>();
		for (int num = xinfaIdList.Count - 1; num >= 0; num--)
		{
			if (xinfaIdList[num] == 0L)
			{
				xinfaIdList.RemoveAt(num);
			}
		}
		if (xinfaIdList.Count >= 2)
		{
			bool flag = false;
			foreach (Guantongprotype item in xinfaCountTemplateListDir[xinfaIdList.Count])
			{
				List<long> list2 = item.xinfaIdList;
				if (list2.Count == xinfaIdList.Count && list2.Intersect(xinfaIdList).Count() == xinfaIdList.Count)
				{
					list.AddRange(item.effectIdList);
					flag = true;
					break;
				}
			}
			if (!flag && xinfaIdList.Count > 2)
			{
				if (!flag && xinfaIdList.Count == 4)
				{
					end.Clear();
					Combination(xinfaIdList, new List<long>(), 3);
					foreach (List<long> item2 in end)
					{
						foreach (Guantongprotype item3 in xinfaCountTemplateListDir[3])
						{
							List<long> list3 = item3.xinfaIdList;
							if (list3.Count == item2.Count && list3.Intersect(item2).Count() == item2.Count)
							{
								flag = true;
								list.AddRange(item3.effectIdList);
							}
						}
					}
					end.Clear();
				}
				if (!flag)
				{
					end.Clear();
					Combination(xinfaIdList, new List<long>(), 2);
					foreach (List<long> item4 in end)
					{
						foreach (Guantongprotype item5 in xinfaCountTemplateListDir[2])
						{
							List<long> list4 = item5.xinfaIdList;
							if (list4.Count == item4.Count && list4.Intersect(item4).Count() == item4.Count)
							{
								flag = true;
								list.AddRange(item5.effectIdList);
							}
						}
					}
					end.Clear();
				}
			}
		}
		return list;
	}

	private static void Combination(List<long> list, List<long> current, int length)
	{
		if (current.Count == length)
		{
			end.Add(current);
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			List<long> list2 = new List<long>(current);
			list2.Add(list[i]);
			Combination(list.Skip(i + 1).ToList(), list2, length);
		}
	}

	public static string GetTableName()
	{
		return "guantong_prototype";
	}
}
