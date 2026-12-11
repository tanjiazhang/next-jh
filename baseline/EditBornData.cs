using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditBornData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<born_points> createobjs = new List<born_points>();

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
	}

	public static void DeleteBornPointFromDB()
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
				stringBuilder.AppendFormat("DELETE FROM `born_points` WHERE id = '{0}';", deleteobj.Key);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
	}

	public static void SaveBornPointToDB()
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
		foreach (KeyValuePair<long, born_points> bornPoints in EditorDataPanel.m_BornPointsList)
		{
			if (bornPoints.Value.id >= EditorDataPanel.MINID_Real && bornPoints.Value.id <= AppGame.Instance.MAXID)
			{
				born_points value = bornPoints.Value;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("replace into born_points Values({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, '{8}');", value.id, value.x, value.y, value.z, value.o, (uint)value.borntype, value.mapId, (uint)value.faction, value.name);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("修改BornPoint数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (born_points createobj in createobjs)
			{
				EditorDataPanel.m_BornPointsList.Add(createobj.id, createobj);
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_BornPointsList.Remove(deleteobj.Key);
				Object.DestroyImmediate(deleteobj.Value);
			}
			DeleteBornPointFromDB();
			deleteobjs.Clear();
			SaveBornPointToDB();
		});
	}

	public override void Back()
	{
		foreach (born_points createobj in createobjs)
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
