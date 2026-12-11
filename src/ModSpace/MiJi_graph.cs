using System.Collections.Generic;

namespace ModSpace;

public class MiJi_graph : UIItemData
{
	public static Dictionary<long, MiJi_graph> mTemplateList = new Dictionary<long, MiJi_graph>();

	public static Dictionary<long, List<MiJi_graph>> mTemplateGroupList = new Dictionary<long, List<MiJi_graph>>();

	public long id;

	public long startNodeGroup;

	public long endNodeGroup;

	public string startPos;

	public string endPos;

	public long groupId;

	public static bool IsModReserve(long id)
	{
		return true;
	}

	public override long GetId()
	{
		return id;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			MiJi_graph miJi_graph = new MiJi_graph();
			int num = 0;
			long.TryParse(array[num++], out miJi_graph.id);
			long.TryParse(array[num++], out miJi_graph.startNodeGroup);
			long.TryParse(array[num++], out miJi_graph.endNodeGroup);
			miJi_graph.startPos = array[num++];
			miJi_graph.endPos = array[num++];
			long.TryParse(array[num++], out miJi_graph.groupId);
			mTemplateList[miJi_graph.id] = miJi_graph;
			AddGroupProto(miJi_graph);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "miji_graph";
	}

	public string ToStringDB()
	{
		return string.Join("#", id, startNodeGroup, endNodeGroup, startPos, endPos, groupId) + "#";
	}

	private static int AddGroupProto(MiJi_graph entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new List<MiJi_graph>();
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.Add(entry);
		return value.Count;
	}

	public static void CreateByItemPrototytpe(MiJiPage mijiPage)
	{
		string[] array = new string[3] { "-50|-75", "110|-170", "260|-75" };
		string[] array2 = new string[3] { "110|-170", "260|-75", "420|-120" };
		for (int i = 0; i < 3; i++)
		{
			MiJi_graph miJi_graph = new MiJi_graph();
			miJi_graph.id = mijiPage.misvalue * 10 + i;
			miJi_graph.groupId = mijiPage.misvalue;
			miJi_graph.startNodeGroup = miJi_graph.id;
			miJi_graph.endNodeGroup = miJi_graph.id + 1;
			miJi_graph.startPos = array[i];
			miJi_graph.endPos = array2[i];
			mTemplateList.Add(miJi_graph.id, miJi_graph);
			AddGroupProto(miJi_graph);
		}
	}

	public static void ClearData()
	{
		mTemplateList.Clear();
		mTemplateGroupList.Clear();
	}
}
