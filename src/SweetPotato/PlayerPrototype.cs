using System.Collections.Generic;
using System.Linq;

namespace SweetPotato;

public class PlayerPrototype
{
	public static Dictionary<int, PlayerPrototype> mTemplateList = new Dictionary<int, PlayerPrototype>();

	private static Dictionary<int, PlayerPrototype> mTemplateListByGroupId = new Dictionary<int, PlayerPrototype>();

	public int id;

	public int ModelID;

	public int nameId;

	public int menpaiType;

	public int titleId;

	public string headicon;

	public string headflyIcon;

	public int clothesId;

	public int attrId;

	public int des;

	public int battleScript;

	public int randomId;

	public int initLevel;

	public string initEquip;

	public int sex;

	public int pickupDis;

	public int pickupDisSqr;

	public int groupId;

	public string talentGroupIds;

	public int needLock;

	public string initSkillJian;

	public string initSkillDao;

	public string initSkillQiang;

	public string initSkillQuan;

	public string initSkillAnQi;

	public int playerNameId;

	public int taoluSpellId;

	public int DesId2;

	public int DesId3;

	public int talentIdXianTian;

	public int attriPoint;

	public int tianfuPoint;

	public string[] modelItemList;

	public int initscript;

	public List<int> m_talentGroupIds = new List<int>();

	public List<int> m_skillList = new List<int>();

	public static PlayerPrototype GetPlayerInfoById(int id)
	{
		if (!mTemplateList.TryGetValue(id, out var value))
		{
			return null;
		}
		return GetPlayerInfoByGroupId(value.groupId);
	}

	public static PlayerPrototype GetPlayerInfoByGroupId(int id)
	{
		if (mTemplateListByGroupId.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<PlayerPrototype> GetAll()
	{
		return mTemplateList.Values.ToList();
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		PlayerPrototype playerPrototype = new PlayerPrototype();
		int num = 0;
		int.TryParse(array[num++], out playerPrototype.id);
		int.TryParse(array[num++], out playerPrototype.ModelID);
		int.TryParse(array[num++], out playerPrototype.nameId);
		int.TryParse(array[num++], out playerPrototype.menpaiType);
		int.TryParse(array[num++], out playerPrototype.titleId);
		playerPrototype.headicon = StringPool.InternZero(array[num++]);
		playerPrototype.headflyIcon = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out playerPrototype.clothesId);
		int.TryParse(array[num++], out playerPrototype.attrId);
		int.TryParse(array[num++], out playerPrototype.des);
		int.TryParse(array[num++], out playerPrototype.battleScript);
		int.TryParse(array[num++], out playerPrototype.randomId);
		int.TryParse(array[num++], out playerPrototype.initLevel);
		playerPrototype.initEquip = StringPool.InternZero(array[num++]);
		string text = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(text))
		{
			string[] array2 = text.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				playerPrototype.m_skillList.Add(int.Parse(array2[i]));
			}
		}
		int.TryParse(array[num++], out playerPrototype.sex);
		int.TryParse(array[num++], out playerPrototype.pickupDis);
		int.TryParse(array[num++], out playerPrototype.groupId);
		playerPrototype.talentGroupIds = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out playerPrototype.needLock);
		playerPrototype.initSkillJian = StringPool.InternZero(array[num++]);
		playerPrototype.initSkillDao = StringPool.InternZero(array[num++]);
		playerPrototype.initSkillQiang = StringPool.InternZero(array[num++]);
		playerPrototype.initSkillQuan = StringPool.InternZero(array[num++]);
		playerPrototype.initSkillAnQi = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out playerPrototype.playerNameId);
		int.TryParse(array[num++], out playerPrototype.taoluSpellId);
		int.TryParse(array[num++], out playerPrototype.DesId2);
		int.TryParse(array[num++], out playerPrototype.DesId3);
		int.TryParse(array[num++], out playerPrototype.talentIdXianTian);
		int.TryParse(array[num++], out playerPrototype.attriPoint);
		int.TryParse(array[num++], out playerPrototype.tianfuPoint);
		playerPrototype.modelItemList = StringPool.InternZero(array[num++]).Split("|");
		int.TryParse(array[num++], out playerPrototype.initscript);
		mTemplateList[playerPrototype.id] = playerPrototype;
		mTemplateListByGroupId[playerPrototype.groupId] = playerPrototype;
		playerPrototype.pickupDisSqr = playerPrototype.pickupDis * playerPrototype.pickupDis;
		if (!Tools.IsStrAvailable(playerPrototype.talentGroupIds))
		{
			return;
		}
		string[] array3 = playerPrototype.talentGroupIds.Split("|");
		for (int j = 0; j < array3.Length; j++)
		{
			if (int.TryParse(array3[j], out var result))
			{
				playerPrototype.m_talentGroupIds.Add(result);
			}
		}
	}

	public static string GetTableName()
	{
		return "player_prototype";
	}

	public static List<int> GetPlayerTalentIds(int id)
	{
		if (!mTemplateList.TryGetValue(id, out var value))
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int talentGroupId in value.m_talentGroupIds)
		{
			list.AddRange(from e in Talentprotype.GetByGroupId(talentGroupId)
				select e.id);
		}
		return list;
	}

	public static string GetMenpaiStr(int playerId)
	{
		if (mTemplateList.TryGetValue(playerId, out var value))
		{
			return Stringlang.GetStr(value.menpaiType);
		}
		return "";
	}

	public static string GetTitleStr(int playerId)
	{
		if (mTemplateList.TryGetValue(playerId, out var value))
		{
			return Stringlang.GetStr(value.titleId);
		}
		return "";
	}
}
