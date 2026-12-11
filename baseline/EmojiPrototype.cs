using SweetPotato;

public class EmojiPrototype
{
	public int id;

	public long name;

	public string des;

	public int group;

	public static string GetTableName()
	{
		return "emoji";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (EmojiManager.mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			EmojiPrototype emojiPrototype = new EmojiPrototype();
			int num = 0;
			emojiPrototype.id = int.Parse(array[num++]);
			long.TryParse(array[num++], out emojiPrototype.name);
			emojiPrototype.des = StringPool.InternZero(array[num++]);
			emojiPrototype.group = int.Parse(array[num++]);
			EmojiManager.AddProto(emojiPrototype);
		}
	}
}
