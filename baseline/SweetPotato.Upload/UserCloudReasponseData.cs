using System;

namespace SweetPotato.Upload;

[Serializable]
public class UserCloudReasponseData
{
	public int errcode;

	public UserCloudAccount[] accounts;
}
