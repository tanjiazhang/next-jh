using System.Collections.Generic;

public class RandomQuestion
{
	public uint Id;

	public ushort attriType;

	public uint groupid;

	public long question;

	public long answer1;

	public long answer2;

	public long answer3;

	public long answer4;

	public static Dictionary<uint, RandomQuestion> mTemplateList = new Dictionary<uint, RandomQuestion>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RandomQuestion randomQuestion = new RandomQuestion();
			int num = 0;
			uint.TryParse(array[num++], out randomQuestion.Id);
			ushort.TryParse(array[num++], out randomQuestion.attriType);
			uint.TryParse(array[num++], out randomQuestion.groupid);
			long.TryParse(array[num++], out randomQuestion.question);
			long.TryParse(array[num++], out randomQuestion.answer1);
			long.TryParse(array[num++], out randomQuestion.answer2);
			long.TryParse(array[num++], out randomQuestion.answer3);
			long.TryParse(array[num++], out randomQuestion.answer4);
			mTemplateList.Add(randomQuestion.Id, randomQuestion);
		}
	}

	public static string GetTableName()
	{
		return "randomquestion";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			uint.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.question);
				long.TryParse(array[num++], out value.answer1);
				long.TryParse(array[num++], out value.answer2);
				long.TryParse(array[num++], out value.answer3);
				long.TryParse(array[num++], out value.answer4);
			}
		}
	}
}
