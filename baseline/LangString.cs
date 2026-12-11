using System.Collections.Generic;
using SweetPotato;

public class LangString
{
	public Dictionary<uint, LangString> mTemplateList = new Dictionary<uint, LangString>();

	public uint id;

	public string mName;

	public virtual void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			LangString langString = new LangString();
			int num = 0;
			uint.TryParse(array[num++], out langString.id);
			langString.mName = StringPool.InternZero(array[num++]);
			mTemplateList[langString.id] = langString;
		}
	}

	public virtual string GetTableName()
	{
		return "";
	}
}
