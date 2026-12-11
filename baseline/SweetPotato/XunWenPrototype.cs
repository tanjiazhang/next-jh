using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class XunWenPrototype
{
	public static Dictionary<long, XunWenPrototype> mTemplateList = new Dictionary<long, XunWenPrototype>();

	public long id;

	public string menpaiId;

	public string identity;

	public string level;

	public long name;

	public long stringdes1;

	public long stringdes2;

	public long stringdes3;

	public long stringdes4;

	public AnswerConditions[] condition;

	public string shuxingids;

	public List<int> menpaiIds = new List<int>();

	public List<int> identityIds = new List<int>();

	public List<int> levels = new List<int>();

	public int ModId => DataMgr.GetModId(id);

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			XunWenPrototype xunWenPrototype = new XunWenPrototype();
			int num = 0;
			long.TryParse(array[num++], out xunWenPrototype.id);
			xunWenPrototype.menpaiId = StringPool.InternZero(array[num++]);
			xunWenPrototype.identity = StringPool.InternZero(array[num++]);
			xunWenPrototype.level = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out xunWenPrototype.name);
			long.TryParse(array[num++], out xunWenPrototype.stringdes1);
			long.TryParse(array[num++], out xunWenPrototype.stringdes2);
			long.TryParse(array[num++], out xunWenPrototype.stringdes3);
			long.TryParse(array[num++], out xunWenPrototype.stringdes4);
			xunWenPrototype.condition = GameManualData.ParseCondition(array[num++]);
			xunWenPrototype.shuxingids = StringPool.InternZero(array[num++]);
			mTemplateList[xunWenPrototype.id] = xunWenPrototype;
			xunWenPrototype.Parse();
		}
	}

	private void Parse()
	{
		if (!string.IsNullOrEmpty(menpaiId))
		{
			menpaiIds = (from e in menpaiId.Split("|")
				select int.Parse(e)).ToList();
		}
		if (!string.IsNullOrEmpty(identity))
		{
			identityIds = (from e in identity.Split("|")
				select int.Parse(e)).ToList();
		}
		if (!string.IsNullOrEmpty(level))
		{
			levels = (from e in level.Split("|")
				select int.Parse(e)).ToList();
		}
	}

	public List<Dialoguelist> GetDialoguelist()
	{
		List<Dialoguelist> list = new List<Dialoguelist>();
		if (!string.IsNullOrEmpty(Stringlang.GetStr(stringdes1)))
		{
			list.Add(ToDlg(Stringlang.GetStr(stringdes1)));
		}
		if (!string.IsNullOrEmpty(Stringlang.GetStr(stringdes2)))
		{
			list.Add(ToDlg(Stringlang.GetStr(stringdes2)));
		}
		if (!string.IsNullOrEmpty(Stringlang.GetStr(stringdes3)))
		{
			list.Add(ToDlg(Stringlang.GetStr(stringdes3)));
		}
		if (!string.IsNullOrEmpty(Stringlang.GetStr(stringdes4)))
		{
			list.Add(ToDlg(Stringlang.GetStr(stringdes4)));
		}
		return list;
	}

	private Dialoguelist ToDlg(string strDes)
	{
		return new Dialoguelist
		{
			id = Dialoguelist.virtualDialogueId++,
			chattype = 0,
			chatsubtype = Dialoguelist.ChatSubType.talkRight,
			chatString = strDes,
			moduleId = -1
		};
	}

	public static string GetTableName()
	{
		return "xunwen_prototype";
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
				long.TryParse(array[num++], out value.stringdes1);
				long.TryParse(array[num++], out value.stringdes2);
				long.TryParse(array[num++], out value.stringdes3);
				long.TryParse(array[num++], out value.stringdes4);
			}
		}
	}

	public static XunWenPrototype GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
