using System.Collections.Generic;

public class KeyList
{
	public enum KeyType
	{
		KT_ZHANDOU = 1,
		KT_YIDONG,
		KT_JIAOHU,
		KT_XITONG,
		COUNT
	}

	public enum InputType
	{
		IT_BACKUP,
		IT_ONEKEY,
		IT_TWOKEY,
		COUNT
	}

	public static Dictionary<int, KeyList> mTemplateList = new Dictionary<int, KeyList>();

	public int id;

	public int type;

	public long typeDes;

	public string key_first;

	public string key_second;

	public int intputKeyType;

	public int keyvalue;

	public long keydes;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			KeyList keyList = new KeyList();
			int.TryParse(array[num++], out keyList.id);
			int.TryParse(array[num++], out keyList.type);
			long.TryParse(array[num++], out keyList.typeDes);
			keyList.key_first = array[num++];
			keyList.key_second = array[num++];
			int.TryParse(array[num++], out keyList.intputKeyType);
			int.TryParse(array[num++], out keyList.keyvalue);
			long.TryParse(array[num++], out keyList.keydes);
			mTemplateList.Add(keyList.id, keyList);
		}
	}

	public static string GetTableName()
	{
		return "keylist";
	}

	public static KeyList GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
