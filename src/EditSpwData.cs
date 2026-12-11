using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditSpwData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<SpawnPointPrototype_Editor> createobjs = new List<SpawnPointPrototype_Editor>();

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
	}

	public static void DeleteSpawnPointFromDB()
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
				stringBuilder.AppendFormat("DELETE FROM `spawnpoint` WHERE id = '{0}';", deleteobj.Key);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
	}

	public static void SaveSpawnPointToDB()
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
		foreach (KeyValuePair<long, SpawnPointPrototype_Editor> spawnPointPrototype in EditorDataPanel.m_SpawnPointPrototypeList)
		{
			if (spawnPointPrototype.Value.id >= EditorDataPanel.MINID_Real && spawnPointPrototype.Value.id <= AppGame.Instance.MAXID)
			{
				SpawnPointPrototype_Editor value = spawnPointPrototype.Value;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("replace into spawnpoint Values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}','{12}','{13}','{14}','{15}','{16}','{17}');", value.id, value.mapId, value.spawntype, value.x, value.y, value.z, value.o, value.rateType, value.template, value.refreshCount, value.refreshInterval, value.isActive, value.param1, value.radius, value.refreshType, value.condition1, value.shenBingId, value.condition2);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("修改SpawnPoint数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (SpawnPointPrototype_Editor createobj in createobjs)
			{
				EditorDataPanel.m_SpawnPointPrototypeList.Add(createobj.id, createobj);
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_SpawnPointPrototypeList.Remove(deleteobj.Key);
				Object.DestroyImmediate(deleteobj.Value);
			}
			DeleteSpawnPointFromDB();
			deleteobjs.Clear();
			SaveSpawnPointToDB();
		});
	}

	public override void Back()
	{
		foreach (SpawnPointPrototype_Editor createobj in createobjs)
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
