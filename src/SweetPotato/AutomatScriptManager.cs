using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class AutomatScriptManager : MonoBehaviour
{
	public static AutomatScriptManager Instance;

	public List<AutomatScript> m_AutomatComponentList = new List<AutomatScript>();

	private UnitEntity sceneEntity;

	public UnitEntity SceneEntity => sceneEntity;

	private void Awake()
	{
		Instance = this;
		m_AutomatComponentList.Clear();
		sceneEntity = new UnitEntity();
	}

	public AutomatScript GetScript(uint id, UnitEntity entity)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].entity == entity)
			{
				return m_AutomatComponentList[i];
			}
		}
		return null;
	}

	public IEnumerator WaitExeScript(uint id, UnitEntity holder, AutomatScript.ScriptType type)
	{
		yield return new WaitForSeconds(0.5f);
		ExeScript(id, holder, type);
	}

	public IEnumerator WaitExeDlgLstConditionScript(uint id, UnitEntity holder, AutomatScript.ScriptType type, Dialoguelist m_dlglst)
	{
		yield return new WaitForSeconds(0.5f);
		ExeScript(id, holder, type).DialogList = m_dlglst;
	}

	public void RemoveScriptByParent(AutomatScript parentScript)
	{
		if (parentScript == null)
		{
			return;
		}
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			if (m_AutomatComponentList[num].m_pParentScript == parentScript)
			{
				m_AutomatComponentList[num].Exit = true;
			}
		}
	}

	public AutomatScript ExeScript(long id, UnitEntity holder, AutomatScript.ScriptType type)
	{
		if (AppGame.Instance.m_NoLoadScripts.Contains(id))
		{
			return null;
		}
		if (id == 0L)
		{
			return null;
		}
		UnitEntity tobject = sceneEntity;
		if (holder != null)
		{
			tobject = holder;
		}
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].m_holder == holder)
			{
				m_AutomatComponentList[i].LoadAutomat(id);
				m_AutomatComponentList[i].m_bUpdateable = true;
				return m_AutomatComponentList[i];
			}
		}
		AutomatScript automatScript = new AutomatScript(tobject);
		automatScript.LoadAutomat(id);
		automatScript.m_holder = holder;
		automatScript.m_nScriptID = id;
		automatScript.m_ScriptType = type;
		if (automatScript.m_bLoadFailed)
		{
			return null;
		}
		m_AutomatComponentList.Add(automatScript);
		if (holder != null)
		{
			DebugManager.ExDebugLogFormat("ExeScript {0},guid:{1}", id, holder.guid);
		}
		return automatScript;
	}

	public void PrintExeFuctionScript()
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("无法存档，正在执行功能脚本id:" + m_AutomatComponentList[i].m_nScriptID);
			}
		}
	}

	public bool IsExeFuctionScript()
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_ScriptType != AutomatScript.ScriptType.ST_NONE && m_AutomatComponentList[i].freezeTime < 60f)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExePostFuctionScript()
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_ScriptType == AutomatScript.ScriptType.ST_MAPPOST && m_AutomatComponentList[i].freezeTime < 20f)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExeScript(long id, UnitEntity entity)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].entity == entity)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExeScript(long id)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsExeScript(AutomatScript script)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i] == script)
			{
				return true;
			}
		}
		return false;
	}

	public void ReExeScript(uint id, UnitEntity entity)
	{
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			if (m_AutomatComponentList[num].m_nScriptID == id && m_AutomatComponentList[num].entity == entity)
			{
				m_AutomatComponentList[num].LoadAutomat(id);
				m_AutomatComponentList[num].m_bUpdateable = true;
				break;
			}
		}
	}

	public void RemoveScript(UnitEntity entity)
	{
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			if (m_AutomatComponentList[num].entity == entity && (!(entity is NpcEntity) || ((NpcEntity)entity).GetKeepRunScript() == null || !((NpcEntity)entity).GetKeepRunScript().Contains(m_AutomatComponentList[num].m_nScriptID)))
			{
				m_AutomatComponentList[num].Exit = true;
			}
		}
	}

	public void RemoveScript(uint id, UnitEntity entity)
	{
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			if (m_AutomatComponentList[num].m_nScriptID == id && m_AutomatComponentList[num].entity == entity)
			{
				m_AutomatComponentList[num].Exit = true;
			}
		}
	}

	public void PauseAllScript()
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			m_AutomatComponentList[i].m_bUpdateable = false;
		}
	}

	public void PauseScript(long id, UnitEntity entity)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].entity == entity)
			{
				m_AutomatComponentList[i].m_bUpdateable = false;
			}
		}
	}

	public void UnPauseScript(long id, UnitEntity entity)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].entity == entity)
			{
				m_AutomatComponentList[i].m_bUpdateable = true;
			}
		}
	}

	public void StartScript(long id)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id)
			{
				m_AutomatComponentList[i].m_bUpdateable = true;
			}
		}
	}

	public void StartScript(long id, UnitEntity entity)
	{
		for (int i = 0; i < m_AutomatComponentList.Count; i++)
		{
			if (m_AutomatComponentList[i].m_nScriptID == id && m_AutomatComponentList[i].entity == entity)
			{
				m_AutomatComponentList[i].m_bUpdateable = true;
			}
		}
	}

	public void ClearTriggerScript()
	{
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			if (m_AutomatComponentList[num].m_ScriptType == AutomatScript.ScriptType.ST_TRIGGER)
			{
				m_AutomatComponentList[num].Exit = true;
			}
		}
	}

	public void ClearScript()
	{
		m_AutomatComponentList.Clear();
	}

	public void ManagerUpdate()
	{
		for (int num = m_AutomatComponentList.Count - 1; num >= 0; num--)
		{
			AutomatScript automatScript = m_AutomatComponentList[num];
			automatScript.Update();
			if (automatScript.Exit)
			{
				m_AutomatComponentList.RemoveAt(num);
			}
		}
	}
}
