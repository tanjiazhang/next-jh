using LitJson;
using SweetPotato;

public class ListingItemDealData : UIItemData
{
	public string itemName;

	public DealType dealType;

	public int price;

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("itemName", itemName);
		jsonData.WriteProperty("dealType", (int)dealType);
		jsonData.WriteProperty("price", price);
	}

	public void Load(JsonData jsonData)
	{
		if (jsonData.ContainsKey("itemName"))
		{
			itemName = jsonData["itemName"].ToString();
		}
		if (jsonData.ContainsKey("dealType"))
		{
			dealType = (DealType)(int)jsonData["dealType"];
		}
		if (jsonData.ContainsKey("price"))
		{
			price = (int)jsonData["price"];
		}
	}
}
