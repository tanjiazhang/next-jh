using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditWayPointData : EditData
{
	public static Dictionary<int, GameObject> deleteobjs = new Dictionary<int, GameObject>();

	public static List<WayPoint> createobjs = new List<WayPoint>();

	private bool onDrawingRect;

	private Vector3 startPoint;

	private Vector3 currentPoint;

	private Vector3 endPoint;

	private WayPointSelector selector;

	public List<int> m_WayPointIds = new List<int>();

	public GameObject m_LastObject;

	public virtual void StartEditData()
	{
		createobjs.Clear();
		deleteobjs.Clear();
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this, showcreate2: true, showmodify: true, deletearrow: true);
		EditorDataPanel.RefreshNew(EditorType.RandomNpcPoint);
		base.transform.GetComponentInParent<EditorDataPanel>().SetRefreshRandomNpcPoint();
	}

	private void UpdateRect()
	{
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			onDrawingRect = true;
			startPoint = Input.mousePosition;
		}
		if (onDrawingRect)
		{
			currentPoint = Input.mousePosition;
		}
		if (Input.GetKeyUp(KeyCode.Mouse0))
		{
			endPoint = Input.mousePosition;
			onDrawingRect = false;
			selector = new WayPointSelector(startPoint, endPoint);
			CheckSelection(selector);
		}
	}

	private void CheckSelection(WayPointSelector selector)
	{
		if (Math.Abs(selector.Xmax - selector.Xmin) > 5f && Math.Abs(selector.Ymax - selector.Ymin) > 5f)
		{
			int num = 0;
			m_WayPointIds.Clear();
			for (int i = 0; i < AppGame.Instance._ObjectRoot.transform.childCount; i++)
			{
				Transform child = AppGame.Instance._ObjectRoot.transform.GetChild(i);
				if (child.name.StartsWith("WayPoint_"))
				{
					Vector3 vector = Camera.main.WorldToScreenPoint(child.position);
					if (vector.x > selector.Xmin && vector.x < selector.Xmax && vector.y > selector.Ymin && vector.y < selector.Ymax)
					{
						num++;
						int idFromObjName = GetIdFromObjName(child);
						m_WayPointIds.Add(idFromObjName);
					}
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("已选中目标数量:{0}", num);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogFormat("选择区域太小");
		}
	}

	private void Update()
	{
		if (isSettingGroup)
		{
			UpdateRect();
		}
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
		stringBuilder.Append("DELETE FROM way_point WHERE id in (");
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
		MySqlDataReader mySqlDataReader = new MySqlCommand("SELECT * FROM way_point", mySqlConnection).ExecuteReader();
		Dictionary<long, WayPoint> dictionary = new Dictionary<long, WayPoint>();
		while (mySqlDataReader.Read())
		{
			WayPoint wayPoint = new WayPoint();
			wayPoint.id = mySqlDataReader.GetInt32("id");
			wayPoint.position.x = mySqlDataReader.GetFloat("x");
			wayPoint.position.y = mySqlDataReader.GetFloat("y");
			wayPoint.position.z = mySqlDataReader.GetFloat("z");
			wayPoint.joint[0] = mySqlDataReader.GetInt32("joint1");
			wayPoint.joint[1] = mySqlDataReader.GetInt32("joint2");
			wayPoint.joint[2] = mySqlDataReader.GetInt32("joint3");
			wayPoint.joint[3] = mySqlDataReader.GetInt32("joint4");
			wayPoint.group = (short)mySqlDataReader.GetInt32("attribute");
			wayPoint.eventGroup = mySqlDataReader.GetInt32("eventGroup");
			dictionary[wayPoint.id] = wayPoint;
		}
		mySqlDataReader.Close();
		if (EditorDataPanel.m_RandomNpcPointList.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<long, WayPoint> randomNpcPoint in EditorDataPanel.m_RandomNpcPointList)
		{
			if (randomNpcPoint.Value.id < EditorDataPanel.MINID_Real || randomNpcPoint.Value.id > AppGame.Instance.MAXID)
			{
				continue;
			}
			WayPoint value = randomNpcPoint.Value;
			if (dictionary.ContainsKey(value.id))
			{
				WayPoint wayPoint2 = dictionary[value.id];
				if (wayPoint2.id == value.id && wayPoint2.position == value.position && wayPoint2.joint[0] == value.joint[0] && wayPoint2.joint[1] == value.joint[1] && wayPoint2.joint[2] == value.joint[2] && wayPoint2.joint[3] == value.joint[3] && wayPoint2.group == value.group && wayPoint2.eventGroup == value.eventGroup)
				{
					continue;
				}
			}
			stringBuilder.AppendFormat("replace into way_point (id,x,y,z,joint1,joint2,joint3,joint4,attribute,eventGroup) Values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}');", value.id, value.position.x, value.position.y, value.position.z, value.joint[0], value.joint[1], value.joint[2], value.joint[3], value.group, value.eventGroup);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(stringBuilder.ToString());
		}
		MySqlTransaction mySqlTransaction = mySqlConnection.BeginTransaction();
		try
		{
			new MySqlCommand(stringBuilder.ToString(), mySqlConnection, mySqlTransaction).ExecuteNonQuery();
			mySqlTransaction.Commit();
			if (Debuger.EnableLog)
			{
				Debuger.Log("修改WayPoint数据成功");
			}
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("修改WayPoint数据失败");
			}
			mySqlTransaction.Rollback();
			throw ex;
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (WayPoint createobj in createobjs)
			{
				EditorDataPanel.m_RandomNpcPointList[createobj.id] = createobj;
			}
			createobjs.Clear();
			foreach (KeyValuePair<int, GameObject> deleteobj in deleteobjs)
			{
				EditorDataPanel.m_RandomNpcPointList.Remove(deleteobj.Key);
				UnityEngine.Object.Destroy(deleteobj.Value);
			}
			DeletePointFromDB();
			deleteobjs.Clear();
			SavePointToDB();
		});
	}

	public override void Back()
	{
		foreach (WayPoint createobj in createobjs)
		{
			GameObject gameObject = GameObject.Find("WayPoint_" + createobj.id);
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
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
		if (trans.name.StartsWith("WayPoint_") && int.TryParse(trans.name.Replace("WayPoint_", ""), out var result))
		{
			foreach (KeyValuePair<long, WayPoint> randomNpcPoint in EditorDataPanel.m_RandomNpcPointList)
			{
				if (randomNpcPoint.Value.id == result)
				{
					return true;
				}
			}
			foreach (WayPoint createobj in createobjs)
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
		if (trans.name.StartsWith("WayPoint_") && int.TryParse(trans.name.Replace("WayPoint_", ""), out var result))
		{
			return result;
		}
		return 0;
	}
}
