using System.Collections.Generic;

namespace ModSpace;

public class ModelData : UIItemData
{
	public ulong id;

	public ulong authorId;

	public string modelIcon;

	public string modelName;

	public string modelDesc;

	public List<string> modelTags;

	public ulong hotNum;

	public ulong subNum;

	public ulong createTime;

	public ulong lastUpdateTime;

	public uint voteUp;

	public uint voteDown;

	public string otherDetails;

	public string path;

	public bool isNative;
}
