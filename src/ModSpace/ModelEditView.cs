using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Excalibur;
using LitJson;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using rail;

namespace ModSpace;

public class ModelEditView : Form
{
	public Button btn_close;

	public Button btn_create;

	public Button btn_delete;

	public Button btn_upload;

	public Button btn_edit;

	public ModelEditAdapter adapater;

	public TMP_InputField findInput;

	public RectTransform rightRect;

	public TMP_InputField nameText;

	public TMP_InputField authorText;

	public TMP_InputField descriptionText;

	private string localPath;

	public ModelEditData SelectModelEditData { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		btn_close.onClick.AddListener(delegate
		{
			Close();
			MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEnterView").Open();
		});
		btn_create.onClick.AddListener(Create);
		btn_delete.onClick.AddListener(Delete);
		btn_upload.onClick.AddListener(Upload);
		btn_edit.onClick.AddListener(Edit);
		findInput.onValueChanged.AddListener(Find);
		nameText.onEndEdit.AddListener(delegate
		{
			Save();
		});
		descriptionText.onEndEdit.AddListener(delegate
		{
			Save();
		});
	}

	private void Delete()
	{
		if (SelectModelEditData == null)
		{
			return;
		}
		TipForm.Instance.MessageBox.OpenBox(LocalString.deletemod, delegate
		{
			if (Directory.Exists(SelectModelEditData.workpath))
			{
				if (File.Exists(SelectModelEditData.workpath + ".meta"))
				{
					File.Delete(SelectModelEditData.workpath + ".meta");
				}
				Directory.Delete(SelectModelEditData.workpath, recursive: true);
			}
			Filter();
			TipForm.Instance.Close();
		});
	}

	public void Start()
	{
		Singleton<WorksShopManager>.Instance.Init();
		localPath = Singleton<WorksShopManager>.Instance.basePath;
		Filter();
	}

	public override void Open()
	{
		base.Open();
		nameText.interactable = true;
		authorText.interactable = false;
		descriptionText.interactable = true;
		rightRect.SetActivate(active: false);
		findInput.SetTextWithoutNotify("");
		Filter();
	}

	private void Save()
	{
		if (SelectModelEditData != null)
		{
			ModPack pack = SelectModelEditData.pack;
			pack.title = nameText.text;
			pack.description = descriptionText.text;
			string filename = SelectModelEditData.workpath + "/workshop.json";
			pack.Save(filename);
			Filter();
		}
	}

	private void Find(string value)
	{
		Filter();
	}

	private void Edit()
	{
		if (SelectModelEditData != null)
		{
			Close();
			MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModeMakerUI");
			Singleton<DataMgr>.Instance.InitData(SelectModelEditData.workpath);
		}
	}

	private void Create()
	{
		findInput.SetTextWithoutNotify("");
		CreateJson();
		Filter();
	}

	private void Upload()
	{
		(MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelUploadView") as ModelUploadView).SetData(SelectModelEditData);
	}

	private void CreateJson(string name = "New Title", string desc = "")
	{
		desc = (string.IsNullOrEmpty(desc) ? LocalString.nodes : desc);
		string text = DateTime.Now.ToString("yyyy_MM_dd_hh_mm_ss", CultureInfo.InvariantCulture);
		Singleton<WorksShopManager>.Instance.CreateMod("MyMod" + text, name, desc);
	}

	private void Filter()
	{
		if (string.IsNullOrEmpty(localPath))
		{
			return;
		}
		List<ModelEditData> list = new List<ModelEditData>();
		if (!Directory.Exists(localPath))
		{
			Directory.CreateDirectory(localPath);
		}
		string[] directories = Directory.GetDirectories(localPath);
		foreach (string text in directories)
		{
			if (!string.IsNullOrEmpty(findInput.text) && !text.EndsWith(findInput.text))
			{
				continue;
			}
			Directory.GetFiles(text, "*.json");
			string text2 = text + "/workshop.json";
			if (!File.Exists(text2))
			{
				continue;
			}
			ModPack pack = ModPack.Load(text2);
			using FileStream input = new FileStream(text2, FileMode.Open);
			using BinaryReader binaryReader = new BinaryReader(input);
			string json = binaryReader.ReadString();
			string text3 = "";
			string description = "";
			JsonData jsonData = JsonMapper.ToObject(json);
			if (jsonData.ContainsKey("title"))
			{
				text3 = jsonData["title"].ToString();
			}
			if (jsonData.ContainsKey("description"))
			{
				description = jsonData["description"].ToString();
			}
			list.Add(new ModelEditData
			{
				workpath = text,
				name = text3,
				description = description,
				pack = pack
			});
		}
		SetItems(list);
	}

	private void SetItems(List<ModelEditData> datas)
	{
		adapater.SetItems(datas);
		SelectModelEditData = null;
		if (datas.Count > 0)
		{
			adapater.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
	}

	public void RefreshDetails(ModelEditData data)
	{
		SelectModelEditData = data;
		rightRect.SetActivate(active: true);
		nameText.text = data.name;
		descriptionText.text = data.description;
		if (AppGame.Instance != null)
		{
			if (AppGame.Instance.m_IsSteamTest)
			{
				authorText.text = SteamFriends.GetPersonaName();
			}
			else if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
			{
				rail_api.RailFactory().RailPlayer().GetPlayerName(out var text);
				authorText.text = text;
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
	}
}
