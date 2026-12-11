using System.Collections.Generic;
using LitJson;

public class localDownloadInfo
{
	public int version_;

	public List<string> addCheckpoints_;

	public HashSet<string> delCheckpoints_;

	public List<string> hasCheckpoints_;

	public localDownloadInfo()
	{
		addCheckpoints_ = new List<string>();
		delCheckpoints_ = new HashSet<string>();
		hasCheckpoints_ = new List<string>();
	}

	private string toString()
	{
		string text = new string("");
		text = text + "version:" + version_ + "\n";
		text += "addCheckpoints_:";
		foreach (string item in addCheckpoints_)
		{
			text = text + item + " ";
		}
		text += "\n";
		text += "delCheckpoints_:";
		foreach (string item2 in delCheckpoints_)
		{
			text = text + item2 + " ";
		}
		text += "\n";
		text += "hasCheckpoints_:";
		foreach (string item3 in hasCheckpoints_)
		{
			text = text + item3 + " ";
		}
		return text + "\n";
	}

	public bool inHasCheckpoints(string checkpoint)
	{
		return hasCheckpoints_.Contains(checkpoint);
	}

	public bool inAddCheckpoints(string checkpoint)
	{
		return addCheckpoints_.Contains(checkpoint);
	}

	public void addHasCheckpoints(string checkpoint)
	{
		if (!hasCheckpoints_.Contains(checkpoint))
		{
			hasCheckpoints_.Add(checkpoint);
		}
	}

	private void removeHasCheckpoints(string checkpoint)
	{
		hasCheckpoints_.Remove(checkpoint);
	}

	public void removeAddCheckpoints(string checkpoint)
	{
		addCheckpoints_.Remove(checkpoint);
	}

	public void addAddCheckpoints(string checkpoint)
	{
		if (!addCheckpoints_.Contains(checkpoint))
		{
			addCheckpoints_.Add(checkpoint);
		}
	}

	public JsonData toJsonObj()
	{
		JsonData jsonData = new JsonData();
		jsonData["version"] = version_;
		JsonData value = JsonMapper.ToJson(addCheckpoints_);
		jsonData["addCheckpoints"] = value;
		if (delCheckpoints_.Count > 0)
		{
			jsonData["delCheckpoints"] = JsonMapper.ToJson(delCheckpoints_);
		}
		if (hasCheckpoints_.Count > 0)
		{
			jsonData["hasCheckpoints"] = JsonMapper.ToJson(hasCheckpoints_);
		}
		return jsonData;
	}

	public void fromJsonObj(JsonData jsonObj)
	{
		version_ = (int)jsonObj["version"];
		addCheckpoints_ = JsonMapper.ToObject<List<string>>(jsonObj["addCheckpoints"].ToString());
		delCheckpoints_ = JsonMapper.ToObject<HashSet<string>>(jsonObj["delCheckpoints"].ToString());
		hasCheckpoints_ = JsonMapper.ToObject<List<string>>(jsonObj["hasCheckpoints"].ToString());
	}
}
