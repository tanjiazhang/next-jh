using System.Collections.Generic;

public class PatchInfo
{
	public int preVersion_;

	public int version_;

	public long size_;

	public string path_;

	public List<DownloadFileInfo> files_;

	public PatchInfo()
	{
		files_ = new List<DownloadFileInfo>();
	}
}
