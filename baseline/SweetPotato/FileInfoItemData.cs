using LitJson;

namespace SweetPotato;

public class FileInfoItemData : UIItemData
{
	public bool bNull;

	public string name;

	public string icon;

	public string saveTime;

	public float gameTime;

	public string filename;

	public int saveFileVersion;

	public bool bAutoFile;

	public GameSaving.GAME_DIFF gameDiff;

	public int dlcVersion;

	public float posX;

	public float posZ;

	public string m_JsonDataStr = "";

	public JsonData m_JsonData;

	public string uploadCompressedBase64;

	public string maintaskName;

	public int modelId;

	public GameSaving.GAME_TYPE gameType;

	public int characterLine;

	public FileInfoItemData()
	{
	}

	public FileInfoItemData(FileInfoItemData fi)
	{
		bNull = fi.bNull;
		maintaskName = fi.maintaskName;
		name = fi.name;
		icon = fi.icon;
		saveTime = fi.saveTime;
		gameTime = fi.gameTime;
		filename = fi.filename;
	}
}
