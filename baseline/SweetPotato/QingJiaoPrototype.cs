using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class QingJiaoPrototype
{
	public static Dictionary<int, QingJiaoPrototype> mTemplateList = new Dictionary<int, QingJiaoPrototype>();

	public int id;

	public int type;

	public int attritype;

	public int haoganLevel;

	public string shenfenLevel;

	public string skillQuality;

	public int costQingfen;

	public int zhidianGroup;

	public List<int> shenfenLevels = new List<int>();

	public List<int> skillQualitys = new List<int>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			QingJiaoPrototype qingJiaoPrototype = new QingJiaoPrototype();
			int num = 0;
			int.TryParse(array[num++], out qingJiaoPrototype.id);
			int.TryParse(array[num++], out qingJiaoPrototype.type);
			int.TryParse(array[num++], out qingJiaoPrototype.attritype);
			int.TryParse(array[num++], out qingJiaoPrototype.haoganLevel);
			qingJiaoPrototype.shenfenLevel = StringPool.InternZero(array[num++]);
			qingJiaoPrototype.skillQuality = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out qingJiaoPrototype.costQingfen);
			int.TryParse(array[num++], out qingJiaoPrototype.zhidianGroup);
			mTemplateList[qingJiaoPrototype.id] = qingJiaoPrototype;
			qingJiaoPrototype.Parse();
		}
	}

	private void Parse()
	{
		if (!string.IsNullOrEmpty(shenfenLevel))
		{
			shenfenLevels = (from e in shenfenLevel.Split("|")
				select int.Parse(e)).ToList();
		}
		if (!string.IsNullOrEmpty(skillQuality))
		{
			skillQualitys = (from e in skillQuality.Split("|")
				select int.Parse(e)).ToList();
		}
	}

	public static string GetTableName()
	{
		return "qingjiao_prototype";
	}

	public static QingJiaoPrototype GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
