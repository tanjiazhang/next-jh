using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ModelUploadView : Form
{
	public Button btn_close;

	public Button btn_upload;

	public TMP_Dropdown visibility;

	public TMP_Dropdown open;

	public Button btn_pre;

	public Image image;

	public TMP_InputField changeNoteText;

	public List<Toggle> toggles;

	public TextMeshProUGUI ruleText;

	public RectTransform waitMask;

	private List<string> vis;

	private List<string> opens;

	private ModelEditData editData;

	private Sprite originSprite;

	private List<string> tagStr;

	private bool isUploading;

	protected override void Awake()
	{
		base.Awake();
		tagStr = new List<string>
		{
			LocalString.modtag_1,
			LocalString.modtag_2,
			LocalString.modtag_3,
			LocalString.modtag_4,
			LocalString.modtag_5,
			LocalString.modtag_6,
			LocalString.modtag_7,
			LocalString.modtag_8
		};
		btn_close.onClick.AddListener(delegate
		{
			Save();
			Close();
		});
		btn_upload.onClick.AddListener(Upload);
		visibility.onValueChanged.AddListener(delegate
		{
			Save();
		});
		open.onValueChanged.AddListener(delegate
		{
			Save();
		});
		btn_pre.onClick.AddListener(OpenLocal);
		changeNoteText.onValueChanged.AddListener(delegate
		{
			Save();
		});
		for (int num = 0; num < toggles.Count; num++)
		{
			toggles[num].onValueChanged.AddListener(delegate
			{
				Save();
			});
		}
		ruleText.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			Application.OpenURL("https://steamcommunity.com/sharedfiles/workshoplegalagreement");
		};
		originSprite = btn_pre.image.sprite;
		Init();
		waitMask.SetActivate(active: false);
	}

	public void SetData(ModelEditData data)
	{
		editData = data;
		Refresh();
	}

	private void Init()
	{
		vis = new List<string>();
		opens = new List<string>();
		if (AppGame.Instance.m_IsSteamTest)
		{
			vis.Add(LocalString.modelvisibleLv_1);
			vis.Add(LocalString.modelvisibleLv_2);
			vis.Add(LocalString.modelvisibleLv_3);
		}
		else if (AppGame.Instance.m_IsWegame)
		{
			vis.Add(LocalString.modelvisibleLv_3);
			vis.Add(LocalString.modelvisibleLv_2);
			vis.Add(LocalString.modelvisibleLv_1);
		}
		visibility.AddLocalOptions(vis);
		open.AddLocalOptions(opens);
		open.SetActivate(active: false);
		visibility.SetValueWithoutNotify(0);
		open.SetValueWithoutNotify(0);
		toggles[0].SetIsOnWithoutNotify(value: true);
	}

	private void Refresh()
	{
		if (editData != null)
		{
			changeNoteText.SetTextWithoutNotify(editData.pack.changeNote);
		}
		LoadImage((editData == null) ? string.Empty : editData.pack.previewUrl);
		image.SetActivate(btn_pre.image.sprite == null);
		if (btn_pre.image.sprite == null)
		{
			btn_pre.image.sprite = originSprite;
		}
	}

	private void LoadImage(string path)
	{
		if (!File.Exists(path) || string.IsNullOrEmpty(path))
		{
			btn_pre.image.sprite = null;
			return;
		}
		Texture2D texture2D = new Texture2D(1, 1);
		texture2D.LoadImage(File.ReadAllBytes(path));
		Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
		btn_pre.image.sprite = sprite;
	}

	private void OpenLocal()
	{
		OpenFileName openFileName = new OpenFileName();
		if (GetOpenFileName(openFileName))
		{
			string file = openFileName.file;
			if (!ValidateModPack(file))
			{
				SweetPotato.Tools.ShowItemUsedPop(LocalString.lessthan1M);
				return;
			}
			editData.pack.previewUrl = file;
			LoadImage(file);
		}
	}

	public bool ValidateModPack(string path)
	{
		if (new FileInfo(path).Length >= 1048576)
		{
			return false;
		}
		return true;
	}

	private void Upload()
	{
		if (editData != null)
		{
			isUploading = true;
			waitMask.SetActivate(active: true);
			StartCoroutine(WaitCloseMask());
			Singleton<WorksShopManager>.Instance.UploadItem(editData.workpath, editData.pack);
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		isUploading = false;
		return true;
	}

	private IEnumerator WaitCloseMask()
	{
		while (isUploading)
		{
			yield return null;
		}
		waitMask.SetActivate(active: false);
	}

	private void Save()
	{
		if (editData == null)
		{
			return;
		}
		ModPack pack = editData.pack;
		pack.changeNote = changeNoteText.text;
		pack.visibility = visibility.value;
		List<string> list = new List<string>();
		for (int i = 1; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				list.Add(tagStr[i]);
			}
		}
		pack.tags = list;
		string filename = editData.workpath + "/workshop.json";
		pack.Save(filename);
	}

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool GetOpenFileName([In][Out] OpenFileName ofd);
}
