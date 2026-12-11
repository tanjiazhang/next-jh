using System.Collections.Generic;

public class MenPaiSoldier
{
	public static Dictionary<int, MenPaiSoldier> mTemplateList = new Dictionary<int, MenPaiSoldier>();

	public static Dictionary<int, List<int>> firstNodeDir = new Dictionary<int, List<int>>();

	public int id;

	public int type;

	public int level;

	public int npcid;

	public AnswerConditions[] condition;

	public int previous;

	public long des;

	public int lockMoney;

	public int money;

	public int stone;

	public int food;

	public int expenditem;

	public List<MenPaiSoldier> nodeList = new List<MenPaiSoldier>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiSoldier menPaiSoldier = new MenPaiSoldier();
			int num = 0;
			int.TryParse(array[num++], out menPaiSoldier.id);
			int.TryParse(array[num++], out menPaiSoldier.type);
			int.TryParse(array[num++], out menPaiSoldier.level);
			int.TryParse(array[num++], out menPaiSoldier.npcid);
			menPaiSoldier.condition = GameManualData.ParseCondition(array[num++]);
			int.TryParse(array[num++], out menPaiSoldier.previous);
			long.TryParse(array[num++], out menPaiSoldier.des);
			int.TryParse(array[num++], out menPaiSoldier.lockMoney);
			int.TryParse(array[num++], out menPaiSoldier.money);
			int.TryParse(array[num++], out menPaiSoldier.stone);
			int.TryParse(array[num++], out menPaiSoldier.food);
			int.TryParse(array[num++], out menPaiSoldier.expenditem);
			mTemplateList.Add(menPaiSoldier.id, menPaiSoldier);
		}
	}

	public static string GetTableName()
	{
		return "menpaisoldier";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.des);
			}
		}
	}

	public static MenPaiSoldier GetInfoById(int _index)
	{
		mTemplateList.TryGetValue(_index, out var value);
		return value;
	}

	public static void InitPreviousNode()
	{
		if (firstNodeDir.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, MenPaiSoldier> mTemplate in mTemplateList)
		{
			MenPaiSoldier value = mTemplate.Value;
			if (value.previous != 0)
			{
				GetInfoById(value.previous)?.nodeList.Add(value);
				continue;
			}
			if (!firstNodeDir.ContainsKey(value.type))
			{
				firstNodeDir.Add(value.type, new List<int>());
			}
			firstNodeDir[value.type].Add(value.id);
		}
	}

	public static bool UnLockSoldier(int _Id)
	{
		MenPaiSoldier infoById = GetInfoById(_Id);
		if (infoById.previous != 0 && !IsActiveNode(infoById.previous))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.precond);
			return false;
		}
		if (!CheckLock(_Id))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conduncomplete);
			return false;
		}
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.locksuccess);
		MenPaiView.Instance.ModAttri(MenPaiAttriType.资金, -infoById.lockMoney);
		return true;
	}

	public static bool CheckLock(int _Id)
	{
		return AnswerViewNew.IsMatchMultCondition(GetInfoById(_Id).condition, null);
	}

	public static bool IsActiveNode(int _Id)
	{
		return false;
	}

	public static int GetOneFirstSoldierByType(int _Index)
	{
		if (firstNodeDir.TryGetValue(_Index, out var value) && value.Count > 0)
		{
			return value[0];
		}
		return 0;
	}
}
