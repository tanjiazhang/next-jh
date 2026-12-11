using System.Collections.Generic;
using System.IO;
using System.Text;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class Automat
{
	public AutomatScript _automatComponent;

	private StringBuilder sb = new StringBuilder();

	private long m_nScriptID;

	private bool m_bFinishedLoad;

	public static Dictionary<long, AutomatData> m_FileAutomatData = new Dictionary<long, AutomatData>();

	public AutomatState m_pNextState;

	public AutomatState m_pState;

	public AutomatData m_pData;

	public Automat(AutomatScript automatComponent)
	{
		m_bFinishedLoad = false;
		m_nScriptID = 0L;
		m_pData = new AutomatData();
		_automatComponent = automatComponent;
	}

	public void ResetAllTimers()
	{
	}

	public void Awake()
	{
	}

	public void Load(long fileid)
	{
		m_nScriptID = fileid;
		ClientScriptsDef value;
		if (m_FileAutomatData.ContainsKey(fileid))
		{
			m_pData = m_FileAutomatData[fileid];
			m_pNextState = m_pData.GetEntryState();
			m_pState = null;
			m_bFinishedLoad = true;
		}
		else if (ClientScriptsDef.mTemplateList.TryGetValue(m_nScriptID, out value))
		{
			string strScriptFileName = value.m_strScriptFileName;
			sb.Clear();
			sb.Append(Application.persistentDataPath).Append("/DLC/G/").Append(strScriptFileName)
				.Append(".txt");
			string path = sb.ToString();
			sb.Clear();
			sb.Append("Graphml/Bin/").Append(strScriptFileName);
			string text = sb.ToString();
			if (File.Exists(path))
			{
				if (!Real_Load(File.ReadAllBytes(path), null))
				{
					Object obj = Resources.Load(text);
					if (obj == null)
					{
						_automatComponent.m_bLoadFailed = true;
						DebugManager.ExDebugLogErrorFormat("Resources/Graphml/Bin/ has no strScriptFile:{0}", strScriptFileName);
					}
					else
					{
						Real_Load(obj, null);
					}
				}
			}
			else if (DataMgr.GetModId(m_nScriptID) != 0)
			{
				string path2 = Singleton<DataMgr>.Instance.GetModPath(DataMgr.GetModId(m_nScriptID)) + "/Graphml/Bin/" + strScriptFileName + ".bytes";
				Real_Load(File.ReadAllBytes(path2), null);
			}
			else
			{
				Object prefabMix = ResourceManager.Instance.GetPrefabMix<TextAsset>(text + ".bytes");
				if (prefabMix == null)
				{
					_automatComponent.m_bLoadFailed = true;
					DebugManager.ExDebugLogErrorFormat("Resources/Graphml/Bin/ has no strScriptFile:{0}", strScriptFileName);
				}
				else
				{
					Real_Load(prefabMix, null);
				}
			}
		}
		else
		{
			_automatComponent.m_bLoadFailed = true;
			DebugManager.ExDebugLogErrorFormat("Loading Script(ID " + m_nScriptID + ") failed ClientScriptsDef 配置不存在");
		}
	}

	private void Real_Load(Object textObject, LoadFinishedProcessor _customParams)
	{
		TextAsset textAsset = textObject as TextAsset;
		if ((bool)textAsset)
		{
			MemoryStream memorystream = new MemoryStream(textAsset.bytes);
			m_pData.Load(memorystream, m_nScriptID);
			m_FileAutomatData[m_nScriptID] = m_pData;
			m_bFinishedLoad = true;
			m_pNextState = m_pData.GetEntryState();
			Resources.UnloadAsset(textAsset);
		}
	}

	private bool Real_Load(byte[] bytes, LoadFinishedProcessor _customParams)
	{
		if (bytes.Length != 0)
		{
			MemoryStream memorystream = new MemoryStream(bytes);
			m_pData.Load(memorystream, m_nScriptID);
			m_FileAutomatData[m_nScriptID] = m_pData;
			m_bFinishedLoad = true;
			m_pNextState = m_pData.GetEntryState();
			return true;
		}
		return false;
	}
}
