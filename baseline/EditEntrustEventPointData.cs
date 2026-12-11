using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditEntrustEventPointData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<EntrustEventPointPrototype> createobjs = new List<EntrustEventPointPrototype>();

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
	}

	public static void DeletePointFromDB()
	{
		using MySqlConnection mySqlConnection = new MySqlConnection(EditorDataPanel.conStr);
		if (mySqlConnection == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("连接数据库失败");
			}
			return;
		}
		mySqlConnection.Open();
		StringBuilder stringBuilder = new StringBuilder();
		if (deleteobjs.Count <= 0)
		{
			return;
		}
		stringBuilder.Append("DELETE FROM entrust_event_point_prototype WHERE id in (");
		int num = 0;
		foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
		{
			stringBuilder.AppendFormat("{0}", deleteobj.Key);
			if (num < deleteobjs.Count - 1)
			{
				stringBuilder.Append(",");
			}
			num++;
		}
		stringBuilder.Append(");");
		if (Debuger.EnableLog)
		{
			Debuger.Log(stringBuilder.ToString());
		}
		new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
	}

	public static void SavePointToDB()
	{
		using MySqlConnection mySqlConnection = new MySqlConnection(EditorDataPanel.conStr);
		if (mySqlConnection == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("连接数据库失败");
			}
			return;
		}
		mySqlConnection.Open();
		if (EditorDataPanel.m_EntrustEventPointPrototypeList.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<long, EntrustEventPointPrototype> entrustEventPointPrototype in EditorDataPanel.m_EntrustEventPointPrototypeList)
			{
				if (entrustEventPointPrototype.Value.id >= EditorDataPanel.MINID_Real && entrustEventPointPrototype.Value.id <= AppGame.Instance.MAXID)
				{
					EntrustEventPointPrototype value = entrustEventPointPrototype.Value;
					stringBuilder.AppendFormat("replace into entrust_event_point_prototype (id,mapId,x,y,z,type) Values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}');", value.id, value.mapId, value.x, value.y, value.z, value.type);
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log(stringBuilder.ToString());
			}
			new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("修改entrust_event_point_prototype数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (EntrustEventPointPrototype createobj in createobjs)
			{
				EditorDataPanel.m_EntrustEventPointPrototypeList[createobj.id] = createobj;
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_EntrustEventPointPrototypeList.Remove(deleteobj.Key);
				Object.Destroy(deleteobj.Value);
			}
			DeletePointFromDB();
			deleteobjs.Clear();
			SavePointToDB();
		});
	}

	public override void Back()
	{
		foreach (EntrustEventPointPrototype createobj in createobjs)
		{
			GameObject gameObject = GameObject.Find("EntrustEventPoint_" + createobj.id);
			if (gameObject != null)
			{
				Object.Destroy(gameObject);
			}
		}
		foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
		{
			deleteobj.Value.SetActive(value: true);
		}
		Toggle[] componentsInChildren = EditorDataPanel.instance.page2.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isOn = false;
		}
		EditorDataPanel.instance.page1.SetActive(value: true);
		EditorDataPanel.instance.page2.SetActive(value: false);
		EditorDataPanel.instance.script.Clear();
	}

	public override void refresh()
	{
		base.refresh();
	}

	public override void Clear()
	{
		base.Clear();
		deleteobjs.Clear();
		createobjs.Clear();
	}

	public override bool CheckSelect(Transform trans)
	{
		if (trans.name.StartsWith("EntrustEventPoint_") && int.TryParse(trans.name.Replace("EntrustEventPoint_", ""), out var result))
		{
			foreach (KeyValuePair<long, EntrustEventPointPrototype> entrustEventPointPrototype in EditorDataPanel.m_EntrustEventPointPrototypeList)
			{
				if (entrustEventPointPrototype.Value.id == result)
				{
					return true;
				}
			}
			foreach (EntrustEventPointPrototype createobj in createobjs)
			{
				if (createobj.id == result)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override int GetIdFromObjName(Transform trans)
	{
		if (trans.name.StartsWith("EntrustEventPoint_") && int.TryParse(trans.name.Replace("EntrustEventPoint_", ""), out var result))
		{
			return result;
		}
		return 0;
	}
}
