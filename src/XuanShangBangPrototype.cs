using System.Collections.Concurrent;
using System.Collections.Generic;

public class XuanShangBangPrototype
{
	public readonly int id;

	public readonly int npcId;

	public readonly int xuanshangId;

	public readonly int paiBieId;

	public static Dictionary<int, XuanShangBangPrototype> mTemplateList = new Dictionary<int, XuanShangBangPrototype>();

	public static Dictionary<long, List<XuanShangBangPrototype>> mTemplateListByNpcId = new Dictionary<long, List<XuanShangBangPrototype>>();

	public static ConcurrentDictionary<long, XuanShangBangPaiBieData> m_XuangShangDataWithPaiBie = new ConcurrentDictionary<long, XuanShangBangPaiBieData>();

	public XuanShangBangPrototype(int id, int npcId, int xuanshangId, int paiBieId)
	{
		this.id = id;
		this.npcId = npcId;
		this.xuanshangId = xuanshangId;
		this.paiBieId = paiBieId;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is XuanShangBangPrototype xuanShangBangPrototype))
		{
			return false;
		}
		return id == xuanShangBangPrototype.id;
	}

	public bool Equals(XuanShangBangPrototype other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (this == other)
		{
			return true;
		}
		return id == other.id;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode();
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			int.TryParse(array[num++], out var result2);
			int.TryParse(array[num++], out var result3);
			int.TryParse(array[num++], out var result4);
			XuanShangBangPrototype dataInfo = new XuanShangBangPrototype(result, result2, result3, result4);
			mTemplateList[dataInfo.id] = dataInfo;
			if (!mTemplateListByNpcId.ContainsKey(dataInfo.npcId))
			{
				mTemplateListByNpcId[dataInfo.npcId] = new List<XuanShangBangPrototype>();
			}
			mTemplateListByNpcId[dataInfo.npcId].Add(dataInfo);
			SerializeXuanShangPaiBie(in dataInfo);
		}
	}

	public static void SerializeXuanShangPaiBie(in XuanShangBangPrototype dataInfo)
	{
		XuanShangBangPaiBieData value;
		if (!m_XuangShangDataWithPaiBie.ContainsKey(dataInfo.npcId))
		{
			value = default(XuanShangBangPaiBieData);
			value.m_NpcXuanShangWithPaiBie = new ConcurrentDictionary<int, List<XuanShangBangPrototype>>();
			value.m_NpcXuanShangWithPaiBie.TryAdd(dataInfo.paiBieId, new List<XuanShangBangPrototype>());
			value.m_NpcXuanShangWithPaiBie[dataInfo.paiBieId].Add(dataInfo);
			m_XuangShangDataWithPaiBie.TryAdd(dataInfo.npcId, value);
			return;
		}
		m_XuangShangDataWithPaiBie.TryGetValue(dataInfo.npcId, out value);
		if (!value.m_NpcXuanShangWithPaiBie.ContainsKey(dataInfo.paiBieId))
		{
			value.m_NpcXuanShangWithPaiBie.TryAdd(dataInfo.paiBieId, new List<XuanShangBangPrototype>());
			value.m_NpcXuanShangWithPaiBie[dataInfo.paiBieId].Add(dataInfo);
		}
		else
		{
			value.m_NpcXuanShangWithPaiBie.TryGetValue(dataInfo.paiBieId, out var value2);
			value2.Add(dataInfo);
		}
	}

	public static string GetTableName()
	{
		return "entrust_xuanshang_bang_prototype";
	}
}
