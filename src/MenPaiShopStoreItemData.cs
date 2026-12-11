using LitJson;
using SweetPotato;

public class MenPaiShopStoreItemData : UIItemData
{
	public ShopProto shopProto;

	public Item item;

	public long shopProtoID;

	public int count;

	public int quality;

	public int level;

	public MenPaiShopStoreItemData()
	{
	}

	public MenPaiShopStoreItemData(ShopProto proto)
	{
		shopProtoID = proto.id;
		shopProto = ShopProto.GetInfoById(shopProtoID);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(shopProto.itemid);
		quality = BaseProbability.GetProbabilityById(itemPrototype.quality);
		level = BaseProbability.GetProbabilityById(itemPrototype.levelPro);
		item = new Item();
		item.Create(itemPrototype);
		item.CreateData(quality, level);
		count = proto.itemcount;
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("shopProtoID", shopProtoID);
		jsonData.WriteProperty("count", count);
		jsonData.WriteProperty("quality", quality);
		jsonData.WriteProperty("level", level);
		if (item != null)
		{
			JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("itemdata");
			jsonWriterWrap.WriteObjectStart();
			item?.Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
	}

	public void Load(JsonData jsonData)
	{
		shopProtoID = (int)jsonData["shopProtoID"];
		count = (int)jsonData["count"];
		quality = (int)jsonData["quality"];
		level = (int)jsonData["level"];
		item = new Item();
		if (jsonData.ContainsKey("itemdata"))
		{
			item.Load(jsonData["itemdata"]);
		}
		shopProto = ShopProto.GetInfoById(shopProtoID);
	}
}
