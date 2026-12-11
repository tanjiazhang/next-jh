using LitJson;

public class DownloadFileInfo
{
	public string name_;

	public string type_;

	public long size_;

	public string srcMd5_;

	public string destMd5_;

	public string md5_;

	public string path_;

	public DownloadPriority priority_;

	public int group_;

	public bool hadPatch_;

	public bool skip_;

	public void fromJsonObj(JsonData jsonObj)
	{
		name_ = (string)jsonObj["name"];
		type_ = (string)jsonObj["type"];
		size_ = (long)jsonObj["size"];
		if (jsonObj["srcmd5"] != null && jsonObj["srcmd5"] != null && jsonObj["srcmd5"].IsString)
		{
			srcMd5_ = (string)jsonObj["srcmd5"];
		}
		if (jsonObj.ContainsKey("destmd5") && jsonObj["destmd5"] != null && jsonObj["destmd5"].IsString)
		{
			destMd5_ = (string)jsonObj["destmd5"];
		}
		if (jsonObj.ContainsKey("md5") && jsonObj["md5"] != null && jsonObj["md5"].IsString)
		{
			md5_ = (string)jsonObj["md5"];
		}
		if (jsonObj.ContainsKey("path") && jsonObj["path"] != null && jsonObj["path"].IsString)
		{
			path_ = (string)jsonObj["path"];
		}
		priority_ = DownloadPriority.DownloadPriorityCore;
		if (jsonObj.ContainsKey("priority") && jsonObj["priority"] != null)
		{
			int num = (int)jsonObj["priority"];
			priority_ = (DownloadPriority)num;
		}
		group_ = 0;
		if (jsonObj.ContainsKey("group") && jsonObj["group"] != null)
		{
			group_ = (int)jsonObj["group"];
		}
		if (jsonObj.ContainsKey("hadPatch") && jsonObj["hadPatch"] != null)
		{
			hadPatch_ = (bool)jsonObj["hadPatch"];
		}
		if (jsonObj.ContainsKey("skip") && jsonObj["skip"] != null)
		{
			skip_ = (bool)jsonObj["skip"];
		}
	}

	public JsonData toJsonObj()
	{
		return new JsonData
		{
			["name"] = name_,
			["type"] = type_,
			["size"] = size_,
			["srcmd5"] = srcMd5_,
			["destmd5"] = destMd5_,
			["md5"] = md5_,
			["path"] = path_,
			["hadPatch"] = hadPatch_,
			["skip"] = skip_,
			["priority"] = (int)priority_,
			["group"] = group_
		};
	}
}
