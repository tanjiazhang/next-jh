using System.Collections.Generic;
using LitJson;

public struct LocalPathVersion
{
	public int version_;

	public int remoteVersion_;

	public bool isStartPatch_;

	public long downSize_;

	public List<localFileInfo> fileList_;

	public List<string> downfileList_;

	public void reset()
	{
		downSize_ = 0L;
		version_ = 0;
		remoteVersion_ = 0;
		isStartPatch_ = false;
		if (fileList_ == null)
		{
			fileList_ = new List<localFileInfo>();
		}
		if (downfileList_ == null)
		{
			downfileList_ = new List<string>();
		}
		downfileList_.Clear();
		fileList_.Clear();
	}

	public void removeFileName(string name)
	{
		int num = fileList_.FindIndex((localFileInfo value) => value.name == name);
		if (num != -1)
		{
			fileList_.RemoveAt(num);
		}
	}

	public void addFileName(string name, string md5)
	{
		removeFileName(name);
		localFileInfo item = new localFileInfo
		{
			name = name,
			md5 = md5
		};
		fileList_.Add(item);
	}

	public JsonData toJsonObj()
	{
		return new JsonData
		{
			["version"] = version_,
			["remoteVersion"] = remoteVersion_,
			["isStartPatch"] = isStartPatch_,
			["size"] = downSize_,
			["fileList"] = JsonMapper.ToJson(fileList_),
			["downList"] = JsonMapper.ToJson(downfileList_)
		};
	}

	public void fromJsonObj(JsonData jsonObj)
	{
		version_ = (int)jsonObj["version"];
		remoteVersion_ = (int)jsonObj["remoteVersion"];
		isStartPatch_ = (bool)jsonObj["isStartPatch"];
		if (jsonObj.ContainsKey("size"))
		{
			downSize_ = (long)jsonObj["size"];
		}
		fileList_ = JsonMapper.ToObject<List<localFileInfo>>(jsonObj["fileList"].ToString());
		if (jsonObj.ContainsKey("downList"))
		{
			downfileList_ = JsonMapper.ToObject<List<string>>(jsonObj["downList"].ToString());
		}
	}
}
