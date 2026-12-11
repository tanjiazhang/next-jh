using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuaShanLunJianView : Form
{
	public MainPanel mainPanel;

	public EditTeamPanel editPanel;

	public SwitchMatePanel switchPanel;

	public JieSuanPanel jieSuanPanel;

	public RectTransform mask;

	public TMP_InputField nameInput;

	public TMP_InputField descInput;

	public TextMeshProUGUI wordNum;

	public Button btn_cancel;

	public Button btn_ok;

	public List<Sprite> taolus;

	public List<Sprite> taolus2;

	public List<Sprite> levels;

	public RectTransform waitMask;

	private int selectedTeamIndex;

	private Image img_yuan;

	protected override void Awake()
	{
		base.Awake();
		Singleton<HuaShanLunJianManager>.Instance.Init();
		btn_cancel.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(nameInput.text))
			{
				Tools.ShowItemUsedPop(LocalString.inputteam);
			}
			else
			{
				mask.SetActivate(active: false);
			}
		});
		btn_ok.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(nameInput.text))
			{
				Tools.ShowItemUsedPop(LocalString.inputteam);
			}
			else if (switchPanel.isActiveAndEnabled)
			{
				mask.SetActivate(active: false);
			}
			else
			{
				Submit(delegate
				{
					mask.SetActivate(active: false);
					editPanel.RefreshDetails(selectedTeamIndex);
				});
			}
		});
		descInput.onValueChanged.AddListener(delegate(string str)
		{
			int num = ((!string.IsNullOrEmpty(str)) ? str.Length : 0);
			if (num > 50)
			{
				Tools.ShowItemUsedPop(LocalString.inputtoolong);
			}
			else
			{
				wordNum.SetLocalText($"{num}/50");
			}
		});
		nameInput.onValueChanged.AddListener(delegate(string str)
		{
			if (((!string.IsNullOrEmpty(str)) ? str.Length : 0) > 8)
			{
				Tools.ShowItemUsedPop(LocalString.inputtoolong);
			}
		});
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Other);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.GetHuaShanData)
		{
			bool active = (bool)args.Params[0];
			waitMask.SetActivate(active);
		}
		return true;
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Other);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	public override void Open()
	{
		base.Open();
		ShowMain(mainPanel);
		editPanel.SetActivate(active: false);
		switchPanel.SetActivate(active: false);
		jieSuanPanel.SetActivate(active: false);
		mask.SetActivate(active: false);
		waitMask.SetActivate(active: false);
		if (waitMask != null)
		{
			img_yuan = waitMask.FindChildCustom<Image>("yuan");
		}
	}

	protected override void Update()
	{
		base.Update();
		if (img_yuan != null)
		{
			img_yuan.material = null;
			img_yuan.transform.Rotate(new Vector3(0f, 0f, 2f));
		}
	}

	public void ShowMain(UnityEngine.Object panel)
	{
		mainPanel.SetActivate(active: true);
		mask.SetActivate(active: false);
	}

	public void ShowJiesuanPanel(bool win)
	{
		mainPanel.SetActivate(active: true);
		jieSuanPanel.SetActivate(active: true);
		jieSuanPanel.Open(win);
	}

	public void OpenEditTeamNamePanel(int selectedTeamIndex)
	{
		mask.SetActivate(active: true);
		nameInput.text = "";
		descInput.text = "";
		if (selectedTeamIndex < mainPanel.myTeamInfos.Count)
		{
			ZrData zrData = mainPanel.myTeamInfos[selectedTeamIndex];
			if (!string.IsNullOrEmpty(zrData.name_json))
			{
				JsonData jsonData = JsonMapper.ToObject(zrData.name_json);
				if (jsonData.Keys.Contains("name"))
				{
					nameInput.text = jsonData["name"].ToString();
				}
				if (jsonData.Keys.Contains("desc"))
				{
					descInput.text = jsonData["desc"].ToString();
				}
			}
		}
		this.selectedTeamIndex = selectedTeamIndex;
	}

	public void Submit(Action callback = null)
	{
		if (selectedTeamIndex >= mainPanel.myTeamInfos.Count)
		{
			Tools.ShowItemUsedPop(LocalString.editteam);
			return;
		}
		int zr_id = mainPanel.myTeamInfos[selectedTeamIndex].zr_id;
		JsonData obj = new JsonData
		{
			["name"] = nameInput.text,
			["desc"] = descInput.text
		};
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text = obj.ToJson();
		string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(zr_id + text + num + "digua");
		string[] array = new string[4]
		{
			$"zr_id={zr_id}",
			"name_json=" + text,
			$"time={num}",
			"code=" + text2
		};
		Singleton<HuaShanLunJianManager>.Instance.UpdateZr(array, delegate
		{
			GetDataFromServer(delegate
			{
				callback?.Invoke();
			});
		});
	}

	public void GetDataFromServer(Action callback = null)
	{
		string account = Singleton<HuaShanLunJianManager>.Instance.account;
		_ = "get_by_acc?acc_uin=" + account;
		string[] array = new string[1] { "acc_uin=" + account };
		Singleton<HuaShanLunJianManager>.Instance.QueryByAccount(array, delegate(string data)
		{
			ZrData[] array2 = JsonMapper.ToObject<ZrData[]>(data);
			mainPanel.myTeams = new List<List<NpcEntity>>();
			if (array2 != null)
			{
				mainPanel.myTeamInfos = array2.ToList();
				ZrData[] array3 = array2;
				foreach (ZrData zrData in array3)
				{
					try
					{
						JsonData jsonData = JsonMapper.ToObject(zrData.zhenrong_json);
						mainPanel.myTeams.Add(HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData));
					}
					catch (Exception)
					{
						int zr_id = zrData.zr_id;
						long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
						string text = zr_id.ToString() + num + "digua";
						if (Debuger.EnableLog)
						{
							Debuger.Log(text);
						}
						string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(text);
						string[] array4 = new string[3]
						{
							$"zr_id={zr_id}",
							$"time={num}",
							"code=" + text2
						};
						Singleton<HuaShanLunJianManager>.Instance.DeleteZr(array4);
						if (Debuger.EnableLog)
						{
							Debuger.LogError("阵容异常！");
						}
						throw;
					}
				}
			}
			else
			{
				mainPanel.myTeamInfos = new List<ZrData>();
			}
			callback?.Invoke();
		});
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_HuashanlunjianView;
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_HuashanlunjianView))
		{
			Close();
		}
	}

	public override void Close()
	{
		base.Close();
	}
}
