using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditTriggerData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<Areatrigger> createobjs = new List<Areatrigger>();

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
	}

	public static void DeleteTriggerFromDB()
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
		new StringBuilder();
		foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
		{
			if (deleteobj.Key >= EditorDataPanel.MINID_Real && deleteobj.Key <= AppGame.Instance.MAXID)
			{
				_ = deleteobj.Value;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("DELETE FROM `areatrigger` WHERE id = '{0}';", deleteobj.Key);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
	}

	public static void SaveTriggerToDB()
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
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<long, Areatrigger> areatrigger in EditorDataPanel.m_AreatriggerList)
		{
			if (areatrigger.Value.id >= EditorDataPanel.MINID_Real && areatrigger.Value.id <= AppGame.Instance.MAXID)
			{
				Areatrigger value = areatrigger.Value;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("replace into areatrigger Values({0}, {1}, {2}, {3}, {4}, {5}, {6}, '{7}', '{8}', '{9}', '{10}', '{11}',{12},{13},{14},{15},{16},'{17}',{18},{19});", value.id, value.mapID, value.x, value.y, value.z, value.o, value.script_in, value.script_out, value.isactive, value.radiusx, value.radiusy, value.radiusz, value.triggertype, value.displayerId, value.triggerCount, value.triggerresulttype, value.bSave, value.bgm, value.byTable, value.characterlineFlag);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("修改areatrigger数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (Areatrigger createobj in createobjs)
			{
				EditorDataPanel.m_AreatriggerList.Add(createobj.id, createobj);
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_AreatriggerList.Remove(deleteobj.Key);
				Object.DestroyImmediate(deleteobj.Value);
			}
			DeleteTriggerFromDB();
			deleteobjs.Clear();
			SaveTriggerToDB();
		});
	}

	public override void Back()
	{
		foreach (Areatrigger createobj in createobjs)
		{
			GameObject gameObject = GameObject.Find(createobj.id.ToString());
			if (gameObject != null)
			{
				Object.DestroyImmediate(gameObject);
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
}
