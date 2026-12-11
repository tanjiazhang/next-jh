using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
	public HuaShanLunJianView huashanView;

	public RectTransform sectsPanel;

	public RectTransform myTeamPanel;

	public RectTransform editTeamPanel;

	public TextMeshProUGUI account;

	public Button btn_SwitchAccount;

	public ScrollRect scrollview;

	public UIItemGrid sectGrid;

	public RectTransform prefab;

	public Button arrow;

	public TextMeshProUGUI sectName;

	public TextMeshProUGUI sectDesc;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI teamDesc;

	public TMP_Dropdown moshiDropdown;

	public RectTransform teamContent;

	public UIItemGrid myTeamGrid;

	public RectTransform teamPrefab;

	public TextMeshProUGUI teamNum;

	public RectTransform randomTeam;

	public RectTransform editTeamContent;

	public UIItemGrid enermyGrid;

	public RectTransform editTeamPrefab;

	public TMP_InputField code;

	public Button btn_Reset;

	public MsgBoard msgBoard;

	public List<RectTransform> teamMates;

	public RectTransform randomMate;

	public Button switchBtn;

	public Button prepareBtn;

	public Button myTeamBtn;

	public TextMeshProUGUI score;

	public Image scroeBg;

	public TextMeshProUGUI scoreText;

	public List<Sprite> sprites;

	public MyTeamPart myTeamPart;

	public EnermyTeamPart enermyTeamPart;

	private List<PVE_Data> sectInfos = new List<PVE_Data>();

	public List<ZrData> myTeamInfos = new List<ZrData>();

	public List<List<NpcEntity>> myTeams = new List<List<NpcEntity>>();

	public List<ZrData> enermyTeamInfos = new List<ZrData>();

	public ZrData randomTeamInfo = new ZrData();

	private int selectedIndex;

	public int selectedZrCode;

	private void Awake()
	{
		prefab.SetActivate(active: false);
		teamPrefab.SetActivate(active: false);
		editTeamPrefab.SetActivate(active: false);
		msgBoard.SetActivate(active: false);
		code.text = "";
		sectInfos = PVE_Data.GetData();
		switchBtn.onClick.AddListener(delegate
		{
			SwtichEnermy();
		});
		PointerInOutClickComponnet orAddComponent = switchBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		RectTransform selectGo = switchBtn.transform.FindChildCustom<RectTransform>("Select");
		selectGo.SetActivate(active: false);
		orAddComponent.On_MouseIn = delegate
		{
			selectGo.SetActivate(active: true);
		};
		orAddComponent.On_MouseOut = delegate
		{
			selectGo.SetActivate(active: false);
		};
		prepareBtn.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				huashanView.GetDataFromServer(delegate
				{
					huashanView.editPanel.Open();
					huashanView.editPanel.ShowOrHideBattleBtn(isShow: true);
					ShowLeft(1);
				});
			}
		});
		myTeamBtn.onClick.AddListener(delegate
		{
			OpenMyTeam();
		});
		arrow.onClick.AddListener(delegate
		{
			sectGrid.SelectItemSlot(sectGrid.SelectIndex++);
		});
		btn_SwitchAccount.onClick.AddListener(delegate
		{
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				account.SetLocalText(string.Format(LocalString.yunaccount, uploadFile.loginName.text));
				Singleton<HuaShanLunJianManager>.Instance.account = uploadFile.loginName.text;
				ShowScore();
				Singleton<HuaShanLunJianManager>.Instance.ClearLocalData();
				RefreshLeft(1);
				Singleton<HuaShanLunJianManager>.Instance.selectedMoshi = 0;
				SwtichEnermy();
			};
		});
		btn_Reset.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(code.text))
			{
				switchBtn.onClick?.Invoke();
			}
			else
			{
				code.text = "";
			}
		});
		moshiDropdown.AddLocalOptions(new List<string> { "1v1", "4v4" });
		moshiDropdown.onValueChanged.AddListener(delegate(int value)
		{
			string text = Singleton<HuaShanLunJianManager>.Instance.account;
			if (!string.IsNullOrEmpty(text))
			{
				int num = ((value == 0) ? 1 : 4);
				string[] array = new string[2]
				{
					"acc_uin=" + text,
					$"zr_length={num}"
				};
				Singleton<HuaShanLunJianManager>.Instance.GetRandomZr(array, delegate(string data)
				{
					RefreshEnermyData(data, isShow: false);
					ShowEnermy(isSingle: true);
				});
				Singleton<HuaShanLunJianManager>.Instance.selectedMoshi = value;
			}
		});
		code.onEndEdit.AddListener(delegate(string value)
		{
			InputCode(value);
		});
		randomTeam.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (AppGame.Instance.m_MobileTest)
			{
				enermyTeamPart.RefreshEnermy();
			}
			else
			{
				ShowEnermy(isSingle: true);
			}
			SelectRandom();
		};
		moshiDropdown.value = Singleton<HuaShanLunJianManager>.Instance.selectedMoshi;
	}

	public void InputCode(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			string text = Singleton<HuaShanLunJianManager>.Instance.account;
			int num = ((moshiDropdown.value == 0) ? 1 : 4);
			string[] array = new string[2]
			{
				"acc_uin=" + text,
				$"zr_length={num}"
			};
			Singleton<HuaShanLunJianManager>.Instance.GetRandomZr(array, delegate(string data)
			{
				RefreshEnermyData(data);
				ShowEnermy(isSingle: true);
			});
		}
		else
		{
			string text2 = Singleton<HuaShanLunJianManager>.Instance.account;
			string[] array2 = new string[2]
			{
				"acc_uin=" + text2,
				"zr_id=" + value
			};
			Singleton<HuaShanLunJianManager>.Instance.QueryByZrId(array2, delegate(string json)
			{
				RefreshEnermyData(json, isShow: true, isnotArray: true);
				ShowEnermy(isSingle: true);
			});
		}
	}

	public void OpenMsg()
	{
		msgBoard.SetActivate(active: true);
	}

	public void OpenMyTeam()
	{
		if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
		{
			Tools.ShowItemUsedPop(LocalString.xianlogin);
			return;
		}
		huashanView.GetDataFromServer(delegate
		{
			if (AppGame.Instance.m_MobileTest)
			{
				myTeamPart.Open();
			}
			ShowLeft(2);
			RefreshLeft(2);
		});
	}

	public void SwtichEnermy()
	{
		string text = Singleton<HuaShanLunJianManager>.Instance.account;
		if (string.IsNullOrEmpty(text))
		{
			Tools.ShowItemUsedPop(LocalString.xianlogin);
			return;
		}
		code.SetTextWithoutNotify("");
		int num = ((moshiDropdown.value == 0) ? 1 : 4);
		string[] array = new string[2]
		{
			"acc_uin=" + text,
			$"zr_length={num}"
		};
		Singleton<HuaShanLunJianManager>.Instance.GetRandomZr(array, delegate(string data)
		{
			RefreshEnermyData(data);
			ShowEnermy(isSingle: true);
			if (AppGame.Instance.m_MobileTest)
			{
				enermyTeamPart.Open();
			}
		});
	}

	public void ShowScore()
	{
		scroeBg.transform.parent.SetActivate(active: false);
		if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
		{
			return;
		}
		string[] array = new string[1] { "acc_uin=" + Singleton<HuaShanLunJianManager>.Instance.account };
		Singleton<HuaShanLunJianManager>.Instance.GetScore(array, delegate(string jsonData)
		{
			if (!(scroeBg == null))
			{
				int num = int.Parse(jsonData);
				Singleton<HuaShanLunJianManager>.Instance.score = num;
				int index = 0;
				scoreText.SetLocalText($"{Singleton<HuaShanLunJianManager>.Instance.GetTitle(num, out index)}   {num}");
				scroeBg.sprite = sprites[index];
				scroeBg.transform.parent.SetActivate(active: true);
			}
		});
	}

	public void RefreshEnermyData(string data, bool isShow = true, bool isnotArray = false)
	{
		ZrData[] array = null;
		if (isnotArray)
		{
			ZrData zrData = JsonMapper.ToObject<ZrData>(data);
			if (zrData != null)
			{
				array = new ZrData[1] { zrData };
			}
		}
		else
		{
			array = JsonMapper.ToObject<ZrData[]>(data);
		}
		if (array != null && array.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, array.Length);
			randomTeamInfo = array[num];
			Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr = randomTeamInfo;
			enermyTeamInfos = new List<ZrData>();
			for (int i = 0; i < array.Length; i++)
			{
				enermyTeamInfos.Add(array[i]);
			}
		}
		else
		{
			enermyTeamInfos = new List<ZrData>();
			randomTeamInfo = new ZrData();
			Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr = null;
		}
		if (isShow)
		{
			ShowLeft(3);
		}
		RefreshLeft(3, data);
	}

	private void Start()
	{
		ShowScore();
		RefreshAccount();
		ShowLeft(1);
		RefreshLeft(1);
		ShowEnermy(isSingle: true);
		CheckOpenUploadFile();
	}

	public void CheckOpenUploadFile()
	{
		if (!Singleton<HuaShanLunJianManager>.Instance.isJieSuaning && string.IsNullOrEmpty(UploadFile.Token))
		{
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				account.SetLocalText(string.Format(LocalString.yunaccount, uploadFile.loginName.text));
				Singleton<HuaShanLunJianManager>.Instance.account = uploadFile.loginName.text;
				ShowScore();
				SwtichEnermy();
			};
		}
	}

	public ZrData[] FilterTeam(ZrData[] datas)
	{
		bool flag = moshiDropdown.value == 0;
		List<ZrData> list = new List<ZrData>();
		if (datas == null || datas.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < datas.Length; i++)
		{
			new JsonData();
			List<NpcEntity> list2 = HuaShanLunJianManager.FromJsonCombatTeamMembers(JsonMapper.ToObject(datas[i].zhenrong_json));
			if (flag && list2.Count == 1)
			{
				list.Add(datas[i]);
			}
			if (!flag && list2.Count == 4)
			{
				list.Add(datas[i]);
			}
		}
		return list.ToArray();
	}

	public void ShowEnermy(bool isSingle)
	{
		randomMate.SetActivate(isSingle);
		for (int i = 0; i < teamMates.Count; i++)
		{
			teamMates[i].SetActivate(!isSingle);
		}
		randomTeam.FindChildCustom<RectTransform>("select").SetActivate(isSingle);
		score.SetLocalText(string.Format(LocalString.score2, (!isSingle) ? "b46049" : "6ba27b", (!isSingle) ? LocalString.cantget : LocalString.canget));
		if (AppGame.Instance.m_MobileTest && isSingle)
		{
			teamName.SetLocalText("???");
			teamDesc.SetLocalText(LocalString.scoretip);
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Mouse1))
		{
			if (editTeamPanel.gameObject.activeSelf)
			{
				ShowLeft(1);
			}
			else if (myTeamPanel.gameObject.activeSelf)
			{
				ShowLeft(1);
			}
		}
		if (Input.GetKeyDown(KeyCode.A) && !editTeamPanel.gameObject.activeSelf && myTeamPanel.gameObject.activeSelf)
		{
			GUIUtility.systemCopyBuffer = $"{selectedZrCode}";
			Tools.ShowItemUsedPop(LocalString.copysuccess);
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			_ = editTeamPanel.gameObject.activeSelf;
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			_ = editTeamPanel.gameObject.activeSelf;
		}
	}

	public void RefreshLeft(int type, object data = null)
	{
		switch (type)
		{
		case 1:
		{
			List<UIItemData> list2 = new List<UIItemData>();
			list2 = ((IEnumerable<PVE_Data>)sectInfos).Select((Func<PVE_Data, UIItemData>)((PVE_Data e) => e)).ToList();
			sectGrid.AutoSelect = true;
			sectGrid.DataProvider = list2;
			break;
		}
		case 2:
			teamNum.SetLocalText($"{myTeamInfos.Count}/4");
			myTeamGrid.AutoSelect = true;
			myTeamGrid.DataProvider = new List<UIItemData>
			{
				new UIItemData(),
				new UIItemData(),
				new UIItemData(),
				new UIItemData()
			};
			break;
		default:
		{
			List<UIItemData> list = new List<UIItemData>();
			list = ((IEnumerable<ZrData>)enermyTeamInfos).Select((Func<ZrData, UIItemData>)((ZrData e) => e)).ToList();
			enermyGrid.AutoSelect = false;
			enermyGrid.DataProvider = list;
			SelectRandom();
			break;
		}
		}
	}

	public void SelectRandom(bool isRandom = true)
	{
		randomTeam.FindChildCustom<RectTransform>("select").SetActivate(isRandom);
		if (isRandom)
		{
			if (enermyGrid.SelectItem != null)
			{
				enermyGrid.SelectItem.IsSelected = false;
			}
			for (int i = 0; i < teamMates.Count; i++)
			{
				teamMates[i].FindChildCustom<Image>("Icon").SetActivate(active: false);
			}
		}
		if (AppGame.Instance.m_MobileTest)
		{
			TextMeshProUGUI textMeshProUGUI = randomTeam.FindChildCustom<TextMeshProUGUI>("name");
			if (ColorUtility.TryParseHtmlString(isRandom ? "#141313" : "#f0f0f0", out var color))
			{
				textMeshProUGUI.color = color;
			}
		}
	}

	private void RefreshAccount()
	{
		account.SetLocalText(LocalString.yunaccount2);
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			return;
		}
		string url = UploadFile.serverurl + "/userInfo";
		WWWForm wForm = new WWWForm();
		AppGame.Instance.StartCoroutine(UploadFile.SendUserInfo(url, wForm, delegate(JsonData jsonData)
		{
			if (jsonData.ContainsKey("userInfo") && jsonData["userInfo"].ContainsKey("username"))
			{
				account.SetLocalText(string.Format(LocalString.yunaccount, jsonData["userInfo"]["username"]));
				Singleton<HuaShanLunJianManager>.Instance.account = jsonData["userInfo"]["username"].ToString();
				ShowScore();
			}
		}));
	}

	public void RefreshSectInfo(PVE_Data data)
	{
		sectName.SetLocalText(Stringlang.GetStr(data.placeName));
		sectDesc.SetLocalText(Stringlang.GetStr(data.desc));
	}

	public void RefreshEnermy(ZrData data = null)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			enermyTeamPart.RefreshEnermy(data);
		}
		teamName.SetLocalText("");
		teamDesc.SetLocalText("");
		if (data == null)
		{
			ShowEnermy(isSingle: true);
			SelectRandom();
			return;
		}
		ShowEnermy(isSingle: false);
		SelectRandom(isRandom: false);
		JsonData jsonData = new JsonData();
		jsonData = JsonMapper.ToObject(data.zhenrong_json);
		List<NpcEntity> list = HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData);
		for (int i = 0; i < teamMates.Count; i++)
		{
			Image image = teamMates[i].FindChildCustom<Image>("Icon");
			image.SetActivate(i < list.Count);
			if (i >= list.Count)
			{
				continue;
			}
			NpcEntity npcEntity = list[i];
			if (npcEntity != null && image != null)
			{
				if (npcEntity.guid == 1)
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npcEntity as PlayerEntity).modelClothesId.ToString() ?? "");
				}
				else
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
				}
			}
		}
		if (string.IsNullOrEmpty(data.name_json))
		{
			teamName.SetLocalText("");
			teamDesc.SetLocalText("");
			return;
		}
		new JsonData();
		jsonData = JsonMapper.ToObject(data.name_json);
		if (jsonData.Keys.Contains("name"))
		{
			teamName.SetLocalText(jsonData["name"].ToString());
		}
		if (jsonData.Keys.Contains("desc"))
		{
			teamDesc.SetLocalText(jsonData["desc"].ToString());
		}
	}

	public void ShowLeft(int type)
	{
		sectsPanel.SetActivate(type == 1);
		myTeamPanel.SetActivate(type == 2);
		editTeamPanel.SetActivate(type == 3);
	}
}
