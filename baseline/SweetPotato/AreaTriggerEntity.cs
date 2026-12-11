using LitJson;

namespace SweetPotato;

public class AreaTriggerEntity : UnitEntity
{
	public long tempid;

	public int count;

	public override void Load(JsonData data)
	{
		LoadUnitEntity(data);
		LoadEntity(data);
	}

	public virtual void InitLoad()
	{
	}

	public override void Save(JsonWriterWrap data)
	{
		SaveUnitEntity(data);
		SaveEntity(data);
	}

	public void LoadEntity(JsonData data)
	{
		tempid = (int)data["tempid"];
		count = (int)data["count"];
	}

	public void SaveEntity(JsonWriterWrap subData)
	{
		subData.WriteProperty("tempid", tempid);
		subData.WriteProperty("count", count);
	}
}
