using LitJson;
using SweetPotato;

public class JingYuZhuInfo
{
	public bool isRandomNpc;

	public long npcId;

	public long posId;

	public long spawnPointId;

	public bool isStolen;

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("npcId", npcId);
		jsonData.WriteProperty("isRandomNpc", isRandomNpc);
		jsonData.WriteProperty("posId", posId);
		jsonData.WriteProperty("spawnPointId", spawnPointId);
		jsonData.WriteProperty("isStolen", isStolen);
	}

	public void Load(JsonData jsonData)
	{
		if (jsonData.ContainsKey("npcId"))
		{
			npcId = (int)jsonData["npcId"];
		}
		if (jsonData.ContainsKey("isRandomNpc"))
		{
			isRandomNpc = (bool)jsonData["isRandomNpc"];
		}
		if (jsonData.ContainsKey("posId"))
		{
			posId = (int)jsonData["posId"];
		}
		if (jsonData.ContainsKey("spawnPointId"))
		{
			spawnPointId = (int)jsonData["spawnPointId"];
		}
		if (jsonData.ContainsKey("isStolen"))
		{
			isStolen = (bool)jsonData["isStolen"];
		}
	}
}
