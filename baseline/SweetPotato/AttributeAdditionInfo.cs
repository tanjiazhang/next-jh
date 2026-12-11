using System.Collections.Generic;

namespace SweetPotato;

public class AttributeAdditionInfo
{
	public static Dictionary<int, AttributeAdditionInfo> mTemplateList = new Dictionary<int, AttributeAdditionInfo>();

	public int id;

	public int attType;

	public int influenceAtt;

	public int additionType;

	public int additionValue;

	public static AttributeAdditionInfo GetAttributeAdditionInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			AttributeAdditionInfo attributeAdditionInfo = new AttributeAdditionInfo();
			int num = 0;
			int.TryParse(array[num++], out attributeAdditionInfo.id);
			int.TryParse(array[num++], out attributeAdditionInfo.attType);
			int.TryParse(array[num++], out attributeAdditionInfo.influenceAtt);
			int.TryParse(array[num++], out attributeAdditionInfo.additionType);
			int.TryParse(array[num++], out attributeAdditionInfo.additionValue);
			mTemplateList[attributeAdditionInfo.id] = attributeAdditionInfo;
		}
	}

	public static string GetTableName()
	{
		return "attribute_addition" + (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : "");
	}
}
