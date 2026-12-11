using System.Collections.Generic;

namespace SweetPotato;

public class ClientScriptsDef
{
	public static Dictionary<long, ClientScriptsDef> mTemplateList = new Dictionary<long, ClientScriptsDef>();

	public long m_nScriptId;

	public string m_strScriptFileName;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 10000000;

	public int ModId => DataMgr.GetModId(m_nScriptId);

	public static void LoadCSV(int modid, string[] array)
	{
		if (array.Length != 0)
		{
			ClientScriptsDef clientScriptsDef = new ClientScriptsDef();
			int num = 0;
			long.TryParse(array[num++], out clientScriptsDef.m_nScriptId);
			clientScriptsDef.m_strScriptFileName = StringPool.InternZero(array[num++]);
			DataMgr.MakeInt64(modid, ref clientScriptsDef.m_nScriptId);
			mTemplateList[clientScriptsDef.m_nScriptId] = clientScriptsDef;
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "scriptsclient";
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}
}
