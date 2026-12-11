using System.Collections.Generic;

public class XuanShangPrototype
{
	public int id;

	public int type;

	public int limitTime;

	public int star;

	public string consignorName;

	public string name;

	public string description;

	public int eventGroupid;

	public int acceptScript;

	public int finishScript;

	public int mapAreaGroupId;

	public string finishCondition;

	public int xuanshangAcceptDialog;

	public int xuanshangFinishDialog;

	public int xuanshangUnfinishDialog;

	public string xuanshangAcceptAction;

	public int rewardId;

	public static Dictionary<int, XuanShangPrototype> mTemplateList = new Dictionary<int, XuanShangPrototype>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			XuanShangPrototype xuanShangPrototype = new XuanShangPrototype();
			int num = 0;
			int.TryParse(array[num++], out xuanShangPrototype.id);
			int.TryParse(array[num++], out xuanShangPrototype.type);
			int.TryParse(array[num++], out xuanShangPrototype.limitTime);
			int.TryParse(array[num++], out xuanShangPrototype.star);
			xuanShangPrototype.consignorName = array[num++];
			xuanShangPrototype.name = array[num++];
			xuanShangPrototype.description = array[num++];
			int.TryParse(array[num++], out xuanShangPrototype.eventGroupid);
			int.TryParse(array[num++], out xuanShangPrototype.acceptScript);
			int.TryParse(array[num++], out xuanShangPrototype.finishScript);
			int.TryParse(array[num++], out xuanShangPrototype.mapAreaGroupId);
			xuanShangPrototype.finishCondition = array[num++];
			int.TryParse(array[num++], out xuanShangPrototype.xuanshangAcceptDialog);
			int.TryParse(array[num++], out xuanShangPrototype.xuanshangFinishDialog);
			int.TryParse(array[num++], out xuanShangPrototype.xuanshangUnfinishDialog);
			int.TryParse(array[num++], out xuanShangPrototype.rewardId);
			xuanShangPrototype.xuanshangAcceptAction = array[num++];
			mTemplateList[xuanShangPrototype.id] = xuanShangPrototype;
		}
	}

	public static string GetTableName()
	{
		return "entrust_xuanshang_prototype";
	}
}
