using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditTeleData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<teleport_spot> createobjs = new List<teleport_spot>();

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
	}

	public static void DeleteTeleportFromDB()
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
				stringBuilder.AppendFormat("DELETE FROM `teleport_spot` WHERE id = '{0}';", deleteobj.Key);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
	}

	public static void SaveTeleportToDB()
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
		foreach (KeyValuePair<long, teleport_spot> teleportspot in EditorDataPanel.m_TeleportspotList)
		{
			if (teleportspot.Value.id >= EditorDataPanel.MINID_Real && teleportspot.Value.id <= AppGame.Instance.MAXID)
			{
				teleport_spot value = teleportspot.Value;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("replace into teleport_spot Values({0}, {1}, '{2}', {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12},{13},{14});", value.id, value.mapId, value.name, value.x, value.y, value.z, value.targetmapid, value.targetbornid, value.levelmin, value.levelmax, value.itemid, value.itemcout, value.displayerid, value.isactive, value.scriptid);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("修改Teleport数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (teleport_spot createobj in createobjs)
			{
				EditorDataPanel.m_TeleportspotList.Add(createobj.id, createobj);
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_TeleportspotList.Remove(deleteobj.Key);
				Object.DestroyImmediate(deleteobj.Value);
			}
			DeleteTeleportFromDB();
			deleteobjs.Clear();
			SaveTeleportToDB();
		});
	}

	public override void Back()
	{
		foreach (teleport_spot createobj in createobjs)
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
