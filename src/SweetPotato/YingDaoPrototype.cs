using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class YingDaoPrototype
{
	public int id;

	public long des;

	public long des2;

	public string spritePath;

	public AnswerConditions[] showCondition;

	public float showTime;

	public int nextId;

	public string keys;

	public float showTime1;

	public static Dictionary<int, YingDaoPrototype> mTemplateList = new Dictionary<int, YingDaoPrototype>();

	public List<KeyCode> m_KeyCodes = new List<KeyCode>();

	public static string GetTableName()
	{
		return "yingdao_prototype";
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
				long.TryParse(array[num++], out value.des2);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		YingDaoPrototype yingDaoPrototype = new YingDaoPrototype();
		int num = 0;
		int.TryParse(array[num++], out yingDaoPrototype.id);
		long.TryParse(array[num++], out yingDaoPrototype.des);
		yingDaoPrototype.spritePath = array[num++];
		yingDaoPrototype.showCondition = GameManualData.ParseCondition(array[num++]);
		float.TryParse(array[num++], out yingDaoPrototype.showTime);
		int.TryParse(array[num++], out yingDaoPrototype.nextId);
		yingDaoPrototype.keys = array[num++];
		float.TryParse(array[num++], out yingDaoPrototype.showTime1);
		long.TryParse(array[num++], out yingDaoPrototype.des2);
		mTemplateList[yingDaoPrototype.id] = yingDaoPrototype;
		if (Tools.IsStrAvailable(yingDaoPrototype.keys))
		{
			yingDaoPrototype.m_KeyCodes = (from e in yingDaoPrototype.keys.Split("|")
				select Enum.TryParse(typeof(KeyCode), e, ignoreCase: true, out var result) ? ((KeyCode)result) : KeyCode.None into e
				where e != KeyCode.None
				select e).ToList();
		}
	}

	public static void CheckYingDaoView()
	{
		foreach (KeyValuePair<int, YingDaoPrototype> mTemplate in mTemplateList)
		{
			if ((!(WorldManager.Instance != null) || WorldManager.Instance.m_PlayerEntity == null || !WorldManager.Instance.m_PlayerEntity.m_ShowedYingDaoIds.Contains(mTemplate.Key)) && mTemplate.Value.showCondition != null && AnswerViewNew.IsMatchMultCondition(mTemplate.Value.showCondition, null) && !AppGame.Instance.m_MobileTest && mTemplate.Key <= 100)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.YingDaoView, "YingDaoView") as YingDaoView).ShowYingDaoTip(mTemplate.Key);
			}
		}
	}

	public string GetDesStr()
	{
		string str = Stringlang.GetStr(des);
		if (long.TryParse(str, out var result))
		{
			str = Stringlang.GetStr(result);
		}
		return DataManager.GetOrigStringLangByStr(str);
	}
}
