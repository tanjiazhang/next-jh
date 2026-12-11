using UnityEngine;

namespace SweetPotato;

public class WordEntryItem : UIItemData
{
	public long id;

	public int wvalue;

	public bool needhidevalue_NOS;

	public AssisantType assisantType_NOS = AssisantType.NONE;

	public WordEntryItem Copy()
	{
		return new WordEntryItem
		{
			id = id,
			wvalue = wvalue,
			needhidevalue_NOS = needhidevalue_NOS
		};
	}

	public int Quality_NOS()
	{
		return WordEntryLooter.Instance.GetWordQuality(id);
	}

	public string Name_NOS()
	{
		return WordEntryLooter.Instance.GetWordName(id);
	}

	public int GetCiTioNengLi()
	{
		int num = Quality_NOS();
		if (num < Tools.WORD_NENGLI.Length)
		{
			return Tools.WORD_NENGLI[num];
		}
		return 0;
	}

	public string Description_NOS(bool mbHideValue = false)
	{
		return WordEntryLooter.Instance.GetWordDes(id, Mathf.Abs(wvalue), mbHideValue);
	}

	public string Description_NOSNew(bool mbHideValue = false)
	{
		return WordEntryLooter.Instance.GetWordDesNew(id, Mathf.Abs(wvalue), mbHideValue);
	}

	public Sprite WordQualitySprite_NOS()
	{
		return Tools.GetIconSprite(IconType.IT_QUALITYWROD, Quality_NOS().ToString());
	}

	public WordEntryItem()
	{
	}

	public WordEntryItem(long tid, int tvalue)
	{
		id = tid;
		wvalue = tvalue;
	}
}
