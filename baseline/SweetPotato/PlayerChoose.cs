using System.Collections.Generic;

namespace SweetPotato;

public class PlayerChoose
{
	public enum FunctionType
	{
		CT_ROLE,
		CT_ATTRI,
		CT_BUFF,
		CT_SPELL,
		CT_XINFA,
		CT_TALENT,
		CT_TITLE,
		CT_FLAG
	}

	public static Dictionary<int, PlayerChoose> mTemplate = new Dictionary<int, PlayerChoose>();

	public static Dictionary<int, List<PlayerChoose>> mTemplateList = new Dictionary<int, List<PlayerChoose>>();

	public static Dictionary<int, long> groupDescList = new Dictionary<int, long>();

	public int id;

	public int groupId;

	public long groupDesc;

	public long answerDesc;

	public int functionType;

	public string function;

	public static List<PlayerChoose> GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetGroupDescById(int id)
	{
		if (groupDescList.TryGetValue(id, out var value))
		{
			return Stringlang.GetStr(value);
		}
		return "";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			PlayerChoose playerChoose = new PlayerChoose();
			int num = 0;
			int.TryParse(array[num++], out playerChoose.id);
			int.TryParse(array[num++], out playerChoose.groupId);
			long.TryParse(array[num++], out playerChoose.groupDesc);
			long.TryParse(array[num++], out playerChoose.answerDesc);
			int.TryParse(array[num++], out playerChoose.functionType);
			playerChoose.function = StringPool.InternZero(array[num++]);
			if (!groupDescList.TryGetValue(playerChoose.groupId, out var _))
			{
				groupDescList[playerChoose.groupId] = playerChoose.groupDesc;
			}
			if (!mTemplateList.TryGetValue(playerChoose.groupId, out var value2))
			{
				value2 = new List<PlayerChoose>();
				mTemplateList[playerChoose.groupId] = value2;
			}
			mTemplateList[playerChoose.groupId].Add(playerChoose);
			mTemplate[playerChoose.id] = playerChoose;
		}
	}

	public static string GetTableName()
	{
		return "playerchoose";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		int num = 0;
		int.TryParse(array[num++], out var result);
		if (mTemplate.TryGetValue(result, out var value))
		{
			long.TryParse(array[num++], out value.groupDesc);
			long.TryParse(array[num++], out value.answerDesc);
			if (groupDescList.TryGetValue(value.groupId, out var _))
			{
				groupDescList[value.groupId] = value.groupDesc;
			}
		}
	}
}
