using Excalibur;
using LitJson;

public class ShotcutJsonLoadHelper : Singleton<ShotcutJsonLoadHelper>
{
	public long[][] manager;

	public void Load(JsonData jsonData)
	{
		if (!jsonData.Keys.Contains("shotcut"))
		{
			return;
		}
		manager = new long[ShotcutExecuter.Page][];
		for (int i = 0; i < manager.Length; i++)
		{
			manager[i] = new long[ShotcutExecuter.CtnPerPage];
		}
		for (int j = 0; j < manager.Length; j++)
		{
			for (int k = 0; k < manager[j].Length; k++)
			{
				manager[j][k] = int.Parse(jsonData["shotcut"][j.ToString()][k.ToString()].ToString());
			}
		}
	}
}
