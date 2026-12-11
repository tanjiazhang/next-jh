using System.IO;
using System.Text;
using UnityEngine;

public class ResourcePath
{
	private static string m_GraphmlDir = "Graphml/";

	private static string m_SFXDir = "SFX/";

	private static string m_GuiDir = "Gui/";

	private static string m_SceneDir = "Scene/";

	private static StringBuilder m_PersistentPath;

	private static string m_RawFileDir = null;

	private const string Environment_MEDIA_MOUNTED = "mounted";

	private static string m_FashionDir = "Fashion/";

	public static string GraphmlDir => m_GraphmlDir;

	public static string SFXDir => m_SFXDir;

	public static string GuiDir => m_GuiDir;

	public static string SceneDir => m_SceneDir;

	public static string FashionDir => m_FashionDir;

	public static string GetPersistentDataPath()
	{
		return Application.persistentDataPath + "/";
	}

	private static void InitPersistentPath()
	{
		string text = GetPersistentDataPath() + "/StreamingAssets/";
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			text = Application.dataPath + "/StreamingAssets/";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}
		m_PersistentPath = new StringBuilder(text);
	}

	public static string GetPersistentUrlPath()
	{
		string persistentPath = GetPersistentPath();
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return persistentPath;
		}
		return "file://" + persistentPath;
	}

	public static string GetPersistentPath()
	{
		if (m_PersistentPath == null)
		{
			InitPersistentPath();
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Persistent " + m_PersistentPath.ToString());
		}
		return m_PersistentPath.ToString();
	}

	public static string GetUriScenePath(string sceneName)
	{
		return GetPersistentUrlPath() + SceneDir + sceneName + ".assetbundle";
	}

	public static string GetLocalUrlScenePath(string sceneName)
	{
		return GetPersistentUrlPath() + SceneDir + sceneName + ".assetbundle";
	}

	public static string GetLocalScenePath(string sceneName)
	{
		return GetPersistentPath() + SceneDir + sceneName + ".assetbundle";
	}
}
