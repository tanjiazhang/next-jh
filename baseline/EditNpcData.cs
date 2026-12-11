using System.Collections.Generic;
using System.IO;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EditNpcData : EditData
{
	public static EditNpcData instance;

	public static Dictionary<int, GameObject> deletenpcs = new Dictionary<int, GameObject>();

	public static List<NpcPrototype_Editor> createnpcs = new List<NpcPrototype_Editor>();

	private void Awake()
	{
		instance = this;
	}

	public virtual void StartEditData()
	{
		base.transform.GetComponentInParent<EditorDataPanel>().StartEdit(this);
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0) || EditorDataPanel.isclickui)
		{
			return;
		}
		if (!Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hit))
		{
			return;
		}
		if (isCreateMode)
		{
			string text = "Creature/" + ResoureNode.GetPathById(20000);
			Path.GetFileNameWithoutExtension(text);
			LoadFinishedProcessor loadFinishedProcessor = new LoadFinishedProcessor();
			loadFinishedProcessor.callBack = delegate(Object obj, LoadFinishedProcessor @params)
			{
				if (obj == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.Log("新建npc失败");
					}
				}
				else
				{
					NpcPrototype_Editor item = new NpcPrototype_Editor
					{
						mapId = (byte)WorldManager.Instance.m_CurMapinfo.id,
						id = ++AppGame.Instance.MINID,
						x = hit.point.x,
						y = hit.point.y,
						z = hit.point.z
					};
					createnpcs.Add(item);
					GameObject obj2 = Object.Instantiate(obj, AppGame.Instance._ObjectRoot.transform) as GameObject;
					obj2.transform.position = hit.point;
					obj2.name = AppGame.Instance.MINID.ToString();
					obj2.AddComponent<ShowEditObjID>();
				}
			};
			ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/" + text, loadFinishedProcessor);
		}
		if (!isDeleteMode || !int.TryParse(hit.transform.name, out var result))
		{
			return;
		}
		foreach (NpcPrototype_Editor createnpc in createnpcs)
		{
			if (createnpc.id == result)
			{
				Object.Destroy(hit.transform.gameObject);
				createnpcs.Remove(createnpc);
				return;
			}
		}
		if (EditorDataPanel.m_NpcPrototypeList.ContainsKey(result))
		{
			deletenpcs.Add(result, hit.transform.gameObject);
			hit.transform.gameObject.SetActive(value: false);
		}
	}

	public static void DeleteNpcFromDB()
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
		foreach (KeyValuePair<int, GameObject> deletenpc in deletenpcs)
		{
			if (deletenpc.Key >= EditorDataPanel.MINID_Real && deletenpc.Key <= AppGame.Instance.MAXID)
			{
				_ = deletenpc.Value;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("DELETE FROM `npc_prototype` WHERE id = '{0}';", deletenpc.Key);
				new MySqlCommand(stringBuilder.ToString(), mySqlConnection).ExecuteNonQuery();
			}
		}
	}

	public static void SaveNpcToDB()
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
		foreach (KeyValuePair<long, NpcPrototype_Editor> npcPrototype in EditorDataPanel.m_NpcPrototypeList)
		{
			if (npcPrototype.Value.id == 0L)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("修改npc数据失败，npc id为零");
				}
				return;
			}
		}
		foreach (KeyValuePair<long, NpcPrototype_Editor> npcPrototype2 in EditorDataPanel.m_NpcPrototypeList)
		{
			if (npcPrototype2.Value.id >= EditorDataPanel.MINID_Real && npcPrototype2.Value.id <= AppGame.Instance.MAXID)
			{
				NpcPrototype_Editor value = npcPrototype2.Value;
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("replace into npc_prototype Values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}','{29}', '{30}','{31}','{32}','{33}','{34}','{35}','{36}');", value.id, value.name, value.nameId, value.titleId, value.NpcType, value.NpcSubType, value.shopID, value.popoId, value.chatScript, value.miscValue, value.lootGroupId, value.mapId, value.x, value.y, value.z, value.o, value.isactive, value.aiScript, value.introduceId, value.defaultAnim, value.bag, value.equip, value.scale * 100f, value.relationfilter, value.sectGenreId, value.baseId, value.npcAttribute, value.miscValue2, value.miscValue3, value.bubblegroupid, value.talents, value.stunts, value.shopInitMoney, value.menpaitalents, value.characterlineFlag, value.menpaiinfo, 0);
				MySqlCommand mySqlCommand = new MySqlCommand(stringBuilder.ToString(), mySqlConnection);
				if (Debuger.EnableLog)
				{
					Debuger.Log(stringBuilder.ToString());
				}
				mySqlCommand.ExecuteNonQuery();
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogError("修改npc数据成功");
		}
	}

	public override void Save()
	{
		(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show("是否保存？", delegate
		{
			foreach (NpcPrototype_Editor createnpc in createnpcs)
			{
				EditorDataPanel.m_NpcPrototypeList.Add(createnpc.id, createnpc);
			}
			createnpcs.Clear();
			foreach (KeyValuePair<int, GameObject> deletenpc in deletenpcs)
			{
				EditorDataPanel.m_NpcPrototypeList.Remove(deletenpc.Key);
				Object.DestroyImmediate(deletenpc.Value);
			}
			DeleteNpcFromDB();
			deletenpcs.Clear();
			SaveNpcToDB();
		});
	}

	public override void Back()
	{
		foreach (NpcPrototype_Editor createnpc in createnpcs)
		{
			GameObject gameObject = GameObject.Find(createnpc.id.ToString());
			if (gameObject != null)
			{
				Object.DestroyImmediate(gameObject);
			}
		}
		foreach (KeyValuePair<int, GameObject> deletenpc in deletenpcs)
		{
			deletenpc.Value.SetActive(value: true);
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
		EditorDataPanel.Refresh(EditorType.NPC);
		base.refresh();
	}

	public override void Clear()
	{
		base.Clear();
		deletenpcs.Clear();
		createnpcs.Clear();
	}
}
