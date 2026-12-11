using System.Collections.Generic;
using SweetPotato;

public class stBunbleDir
{
	public static List<stBunbleDir> mTemplateList = new List<stBunbleDir>();

	public uint minid;

	public uint maxid;

	public string path;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			stBunbleDir stBunbleDir2 = new stBunbleDir();
			int num = 0;
			uint.TryParse(array[num++], out stBunbleDir2.minid);
			uint.TryParse(array[num++], out stBunbleDir2.maxid);
			stBunbleDir2.path = StringPool.InternZero(array[num++]);
			mTemplateList.Add(stBunbleDir2);
		}
	}

	public static string GetTableName()
	{
		return "bundle_dir";
	}
}
