using System.Collections.Generic;

namespace SweetPotato;

public class RTTCamData
{
	public static Dictionary<int, RTTCamData> mTemplateList = new Dictionary<int, RTTCamData>();

	public int id;

	public float x;

	public float y;

	public float z;

	public float rx;

	public float ry;

	public float rz;

	public int filedView;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RTTCamData rTTCamData = new RTTCamData();
			int num = 0;
			int.TryParse(array[num++], out rTTCamData.id);
			float.TryParse(array[num++], out rTTCamData.x);
			float.TryParse(array[num++], out rTTCamData.y);
			float.TryParse(array[num++], out rTTCamData.z);
			float.TryParse(array[num++], out rTTCamData.rx);
			float.TryParse(array[num++], out rTTCamData.ry);
			float.TryParse(array[num++], out rTTCamData.rz);
			int.TryParse(array[num++], out rTTCamData.filedView);
			mTemplateList[rTTCamData.id] = rTTCamData;
		}
	}

	public static string GetTableName()
	{
		return "rttcamdata";
	}

	public static RTTCamData GetCamData(int npcMouldid)
	{
		RTTCamData value = null;
		if (mTemplateList.TryGetValue(npcMouldid, out value))
		{
			return value;
		}
		mTemplateList.TryGetValue(0, out value);
		return value;
	}
}
