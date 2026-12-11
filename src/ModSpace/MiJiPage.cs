using System;
using System.Collections.Generic;

namespace ModSpace;

public class MiJiPage : UIItemData
{
	public static Dictionary<long, MiJiPage> mTemplateList = new Dictionary<long, MiJiPage>();

	public static Dictionary<long, List<MiJiPage>> mTemplateGroupList = new Dictionary<long, List<MiJiPage>>();

	public static int ModReserveId = 500000;

	[MyCustom(LocalStringType.modreflect_mijip_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	public long groupId;

	public int pageId;

	public int type;

	[MyCustom(LocalStringType.modreflect_mijip_mis_name, LocalStringType.None, InputGroupType.SpellProtoGroup, "", false)]
	public long misvalue;

	[MyCustom(LocalStringType.modreflect_mijip_node_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<MiJi_node> miJi_Nodes = new List<MiJi_node>();

	public static bool IsModReserve(long id)
	{
		return id >= 500000;
	}

	public MiJiPage()
	{
		for (int i = 0; i < 4; i++)
		{
			miJi_Nodes.Add(new MiJi_node());
		}
	}

	public override long GetId()
	{
		return id;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			MiJiPage miJiPage = new MiJiPage();
			int num = 0;
			long.TryParse(array[num++], out miJiPage.id);
			long.TryParse(array[num++], out miJiPage.groupId);
			int.TryParse(array[num++], out miJiPage.pageId);
			int.TryParse(array[num++], out miJiPage.type);
			long.TryParse(array[num++], out miJiPage.misvalue);
			mTemplateList.Add(miJiPage.id, miJiPage);
			AddGroupProto(miJiPage);
			ModReserveId = Math.Max(ModReserveId, (int)miJiPage.id);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	private static int AddGroupProto(MiJiPage entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new List<MiJiPage>();
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.Add(entry);
		return value.Count;
	}

	public static string GetTableName()
	{
		return "miji_page";
	}

	public string ToStringDB()
	{
		return string.Join("#", id, groupId, pageId, type, misvalue) + "#";
	}

	public static void ClearData()
	{
		ModReserveId = 500000;
		mTemplateList.Clear();
		mTemplateGroupList.Clear();
	}

	public static void CreateByItemPrototytpe(ItemPrototype itemProto)
	{
		foreach (MiJiPage miji in itemProto.mijis)
		{
			miji.id = ++ModReserveId;
			if (miji.misvalue != 0L)
			{
				miji.misvalue = SpellPrototype.CreateMirrorPrototype(miji.misvalue);
			}
			miji.groupId = itemProto.itemId;
			AddGroupProto(miji);
			MiJi_graph.CreateByItemPrototytpe(miji);
			MiJi_node.CreateItem(miji);
			mTemplateList.Add(miji.id, miji);
		}
	}

	public void LoadFinished()
	{
		for (int i = 0; i < 4; i++)
		{
			long key = misvalue * 10 + i;
			if (MiJi_node.mTemplateGroupList.TryGetValue(key, out var value) && value.Count > 0)
			{
				miJi_Nodes[i] = value[0];
			}
		}
	}
}
