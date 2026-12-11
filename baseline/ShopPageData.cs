using System.Collections.Generic;
using SweetPotato;

public class ShopPageData : UIItemData
{
	public int index;

	private List<UIItemData> shopDatas;

	public List<UIItemData> ShopDatas => shopDatas;

	public void SetItemData(List<UIItemData> datas)
	{
		shopDatas = new List<UIItemData>();
		for (int i = 0; i < datas.Count; i++)
		{
			shopDatas.Add(datas[i]);
		}
	}
}
