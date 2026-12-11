using System.IO;
using System.Text;
using UnityEngine;

namespace ModSpace;

public class ResourcePath
{
	private static string m_GraphmlDir = "Graphml/";

	private static string m_SFXDir = "SFX/";

	private static string m_GuiDir = "Gui/";

	private static string m_SceneDir = "Scene/";

	private static StringBuilder m_PersistentPath;

	private static string m_RawPath = null;

	private const string Environment_MEDIA_MOUNTED = "mounted";

	public static string GraphmlDir => m_GraphmlDir;

	public static string SFXDir => m_SFXDir;

	public static string GuiDir => m_GuiDir;

	public static string SceneDir => m_SceneDir;

	public static string GetPersistentDataPath()
	{
		return Application.persistentDataPath + "/";
	}

	private static void InitPersistentPath()
	{
		string text = GetPersistentDataPath() + "/StreamingAssets/";
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			text = Application.dataPath + "/StreamingAssets/";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}
		m_PersistentPath = new StringBuilder(text);
	}

	private static void InitRawPathLocal()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			m_RawPath = Application.dataPath + "!/assets/";
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			m_RawPath = Application.dataPath + "/Raw/";
		}
		else
		{
			m_RawPath = Application.dataPath + "/StreamingAssets/";
		}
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
}
