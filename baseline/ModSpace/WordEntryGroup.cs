using System.Collections.Generic;

namespace ModSpace;

public class WordEntryGroup : UIItemData
{
	public List<WordEntry> list = new List<WordEntry>();

	public long id;

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		List<string> list = new List<string>();
		foreach (WordEntry item in this.list)
		{
			list.Add($"{item.GetName()}:{item.rate},{item.min},{item.max}");
		}
		return string.Join(" ", list);
	}
}
