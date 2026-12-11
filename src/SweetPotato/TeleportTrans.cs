using System.Collections.Generic;

namespace SweetPotato;

public class TeleportTrans : UIItemData
{
	public static Dictionary<int, TeleportTrans> mTemplateList = new Dictionary<int, TeleportTrans>();

	public static List<int> mNpcList = new List<int>();

	public int id;

	public int guid;

	public int teleportTarget;

	public long detination;

	public AnswerConditions paramTeleportStr;

	public AnswerConditions condition;

	public string cost;

	public string normal;

	public string selected;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			TeleportTrans teleportTrans = new TeleportTrans();
			int num = 0;
			int.TryParse(array[num++], out teleportTrans.id);
			int.TryParse(array[num++], out teleportTrans.guid);
			int.TryParse(array[num++], out teleportTrans.teleportTarget);
			long.TryParse(array[num++], out teleportTrans.detination);
			teleportTrans.paramTeleportStr = AnswerManager.ParseAnswers(array[num++], 0);
			teleportTrans.condition = AnswerManager.ParseAnswers(array[num++], 0);
			teleportTrans.cost = StringPool.InternZero(array[num++]);
			teleportTrans.normal = StringPool.InternZero(array[num++]);
			teleportTrans.selected = StringPool.InternZero(array[num++]);
			mTemplateList[teleportTrans.id] = teleportTrans;
			if (!mNpcList.Contains(teleportTrans.teleportTarget))
			{
				mNpcList.Add(teleportTrans.teleportTarget);
			}
		}
	}

	public static string GetTableName()
	{
		return "teleport_trans";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.detination);
			}
		}
	}

	public static TeleportTrans GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		DebugManager.ExDebugLogErrorFormat("teleport_trans不存在id为{0}的数据", id);
		return null;
	}

	public static List<int> GetTeleports(long guid)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TeleportTrans> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.guid != guid)
			{
				continue;
			}
			if (mTemplate.Value.condition != null)
			{
				if (AnswerViewNew.IsMatchAnswerExtraConditions(mTemplate.Value.condition))
				{
					list.Add(mTemplate.Key);
				}
			}
			else
			{
				list.Add(mTemplate.Key);
			}
		}
		return list;
	}
}
