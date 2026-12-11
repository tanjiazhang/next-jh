using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace SweetPotato;

public class SettingViewNew : Form
{
	public static SettingViewNew Instance;

	public Image m_Mask;

	public Button closeBtn;

	public Button saveBtn;

	public Button resetBtn;

	public RectTransform leftPanel;

	public Image panelTitle;

	public TextMeshProUGUI txt_PanelName;

	public List<Toggle> leftPanelToggles = new List<Toggle>();

	public List<RectTransform> rightPanels = new List<RectTransform>();

	public RectTransform details;

	public TextMeshProUGUI title;

	public TextMeshProUGUI description;

	[Header("按键设置")]
	public RectTransform anjianshezhiContent;

	public RectTransform anjianshezhiPrefab;

	private Dictionary<int, List<KeyData>> keyDatasDic = new Dictionary<int, List<KeyData>>();

	private List<RectTransform> createdAnjianPrefabs = new List<RectTransform>();

	private List<KeyData> lst_ChangeData = new List<KeyData>();

	private Dictionary<int, SettingViewKeyItem> dic_KeyItem = new Dictionary<int, SettingViewKeyItem>();

	[Header("音乐设置")]
	public RectTransform YingyuePrefab;

	public RectTransform YingxiaoPrefab;

	public RectTransform YuyingPrefab;

	public Slider YingyueSlider;

	public Slider YingxiaoSlider;

	public Slider YuyingSlider;

	public Slider ShubiaoSlider;

	public Slider GuangbiaoSlider;

	public Slider ShijiaoSlider;

	public Slider CamerSpeedControl;

	public Slider ScreenPercentage;

	public Slider GrassDeisity;

	[Header("画面设置")]
	public RectTransform fenbianlv;

	public RectTransform huazhisheding;

	public RectTransform xianshimoshi;

	public RectTransform 环境光遮蔽Rect;

	public RectTransform 接触阴影Rect;

	public RectTransform 屏幕全局光照Rect;

	public RectTransform 开启阴影Rect;

	public RectTransform 阴影质量Rect;

	public RectTransform 抗锯齿Rect;

	public RectTransform 抗锯齿newRect;

	public RectTransform fxaaRect;

	public RectTransform vSyncRect;

	public RectTransform DLSSRect;

	public RectTransform dynamicResRect;

	public RectTransform magicCloths;

	public RectTransform 限制帧率;

	public RectTransform LodDistance;

	public RectTransform VolumetricLight;

	public RectTransform SSS;

	public RectTransform TextureFilter;

	public RectTransform MeshQuality;

	public RectTransform SSR;

	public RectTransform FogQuality;

	public RectTransform LoadMoreMap;

	public List<Toggle> fblToggles;

	public RectTransform fblTogParent;

	public Button customBtn;

	public RectTransform sliderParent;

	public RectTransform 开启日志;

	public RectTransform 启用2d血条;

	public RectTransform 隐藏伤害提示;

	public RectTransform npc显示距离;

	public RectTransform skillKeyScale;

	public RectTransform fontSize;

	public RectTransform closeChatBubble;

	public Dictionary<int, int> huamianshezhiSelect = new Dictionary<int, int>();

	[Header("系统设置")]
	public Button fanhuiyouxiBtn;

	public Button duquchundangBtn;

	public Button chunchujinduBtn;

	public Button yunzhanghaodengluBtn;

	public Button fanhuidenglujiemianBtn;

	public Button tuichuyouxiBtn;

	public Button caozuomoshiBtn;

	private bool hideXitongButtons;

	[Header("操作设置")]
	public RectTransform chaozuomoshi;

	public RectTransform righttip;

	public RectTransform lingmingdu;

	public RectTransform autoSave;

	public RectTransform cache;

	public RectTransform headIcon;

	public RectTransform autoTalkTF;

	public RectTransform shoubingView_LR;

	public RectTransform shoubingView_UD;

	public RectTransform guangbiaosudu;

	public RectTransform shijiaosudu;

	public RectTransform bgm;

	public RectTransform cameraLockBtn;

	public RectTransform cameraLockMovingSpeed;

	public RectTransform autoPickBtn;

	public RectTransform 锁45视角;

	public RectTransform pressToSkipChatBtn;

	[Space]
	public GameObject shoubingImg;

	public List<Sprite> sprites;

	private bool isDisable;

	private int selectedTogIndex;

	private List<int> levels = new List<int> { 50, 70, 85, 100 };

	private bool isCustom;

	private bool m_TempLockCameraView;

	private bool bAutoSave;

	private bool bCache;

	private bool rightTip;

	private bool showHeadIcon;

	private bool autotalk;

	private bool shoubingViewReverse_lr;

	private bool shoubingViewReverse_ud;

	private bool openBgm;

	private bool cameraLock;

	private int isJingjianghu;

	private bool autoPick;

	private bool lockView;

	private bool pressToSkipChat;

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Config);
		WorldManager.Instance?.UnFreezeTime();
		isDisable = true;
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Config);
		WorldManager.Instance?.FreezeTime();
		isDisable = false;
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

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		closeBtn.onClick.AddListener(OnClickClose);
		saveBtn.SetActivate(active: false);
		resetBtn.SetActivate(active: false);
		YingyueSlider.onValueChanged.AddListener(delegate
		{
			RefreshYingYueValueText();
		});
		YingxiaoSlider.onValueChanged.AddListener(delegate
		{
			RefreshYingYueValueText();
		});
		YuyingSlider.onValueChanged.AddListener(delegate
		{
			RefreshYingYueValueText();
		});
		Button button = YingyuePrefab.FindChildCustom<Button>("addBtn");
		Button button2 = YingyuePrefab.FindChildCustom<Button>("reduceBtn");
		button.onClick.AddListener(delegate
		{
			YingyueSlider.value += 0.01f;
			YingyueSlider.value = Mathf.Clamp(YingyueSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		button2.onClick.AddListener(delegate
		{
			YingyueSlider.value -= 0.01f;
			YingyueSlider.value = Mathf.Clamp(YingyueSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		Button button3 = YingxiaoPrefab.FindChildCustom<Button>("addBtn");
		Button button4 = YingxiaoPrefab.FindChildCustom<Button>("reduceBtn");
		button3.onClick.AddListener(delegate
		{
			YingxiaoSlider.value += 0.01f;
			YingxiaoSlider.value = Mathf.Clamp(YingxiaoSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		button4.onClick.AddListener(delegate
		{
			YingxiaoSlider.value -= 0.01f;
			YingxiaoSlider.value = Mathf.Clamp(YingxiaoSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		Button button5 = YuyingPrefab.FindChildCustom<Button>("addBtn");
		Button button6 = YuyingPrefab.FindChildCustom<Button>("reduceBtn");
		button5.onClick.AddListener(delegate
		{
			YuyingSlider.value += 0.01f;
			YuyingSlider.value = Mathf.Clamp(YuyingSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		button6.onClick.AddListener(delegate
		{
			YuyingSlider.value -= 0.01f;
			YuyingSlider.value = Mathf.Clamp(YuyingSlider.value, 0f, 1f);
			RefreshYingYueValueText();
			AudioController.PlayBtn("system_tongyongdj");
		});
		AddPointerComponent(YingyuePrefab);
		AddPointerComponent(YingxiaoPrefab);
		AddPointerComponent(YuyingPrefab);
		ShubiaoSlider.onValueChanged.AddListener(delegate
		{
			lingmingdu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(ShubiaoSlider.value * 100f)).ToString());
		});
		GuangbiaoSlider.onValueChanged.AddListener(delegate
		{
			guangbiaosudu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(GuangbiaoSlider.value * 99f + 1f)).ToString());
		});
		ShijiaoSlider.onValueChanged.AddListener(delegate
		{
			shijiaosudu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(ShijiaoSlider.value * 99f + 1f)).ToString());
		});
		CamerSpeedControl.onValueChanged.AddListener(delegate
		{
			cameraLockMovingSpeed.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(CamerSpeedControl.value * 99f + 1f)).ToString());
		});
		ScreenPercentage?.onValueChanged.AddListener(delegate(float v)
		{
			TextMeshProUGUI text = ScreenPercentage.transform.parent.FindChildCustom<TextMeshProUGUI>("currentvalue");
			int num3 = SliderToFeiBian(v);
			text.SetLocalText($"{num3}");
		});
		GrassDeisity?.onValueChanged.AddListener(delegate(float v)
		{
			TextMeshProUGUI text = GrassDeisity.transform.parent.FindChildCustom<TextMeshProUGUI>("currentvalue");
			int num3 = Mathf.RoundToInt(v * 99f + 1f);
			huamianshezhiSelect[22] = num3;
			text.SetLocalText($"{num3}");
			SetHuazhishedingText();
		});
		Button button7 = lingmingdu.FindChildCustom<Button>("addBtn");
		Button button8 = lingmingdu.FindChildCustom<Button>("reduceBtn");
		button7.onClick.AddListener(delegate
		{
			ShubiaoSlider.value += 0.01f;
			ShubiaoSlider.value = Mathf.Clamp(ShubiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		button8.onClick.AddListener(delegate
		{
			ShubiaoSlider.value -= 0.01f;
			ShubiaoSlider.value = Mathf.Clamp(ShubiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		Button button9 = guangbiaosudu.FindChildCustom<Button>("addBtn");
		Button button10 = guangbiaosudu.FindChildCustom<Button>("reduceBtn");
		button9.onClick.AddListener(delegate
		{
			GuangbiaoSlider.value += 0.01f;
			GuangbiaoSlider.value = Mathf.Clamp(GuangbiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		button10.onClick.AddListener(delegate
		{
			GuangbiaoSlider.value -= 0.01f;
			GuangbiaoSlider.value = Mathf.Clamp(GuangbiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		Button button11 = shijiaosudu.FindChildCustom<Button>("addBtn");
		Button button12 = shijiaosudu.FindChildCustom<Button>("reduceBtn");
		Button button13 = cameraLockMovingSpeed.FindChildCustom<Button>("addBtn");
		Button button14 = cameraLockMovingSpeed.FindChildCustom<Button>("reduceBtn");
		button11.onClick.AddListener(delegate
		{
			ShijiaoSlider.value += 0.01f;
			ShijiaoSlider.value = Mathf.Clamp(ShijiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		button12.onClick.AddListener(delegate
		{
			ShijiaoSlider.value -= 0.01f;
			ShijiaoSlider.value = Mathf.Clamp(ShijiaoSlider.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		button13.onClick.AddListener(delegate
		{
			CamerSpeedControl.value += 0.01f;
			CamerSpeedControl.value = Mathf.Clamp(CamerSpeedControl.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		button14.onClick.AddListener(delegate
		{
			CamerSpeedControl.value -= 0.01f;
			CamerSpeedControl.value = Mathf.Clamp(CamerSpeedControl.value, 0f, 1f);
			AudioController.PlayBtn("system_tongyongdj");
		});
		for (int num = 0; num < leftPanelToggles.Count; num++)
		{
			int index = num;
			Toggle toggle = leftPanelToggles[index];
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleClick(ison, index);
			});
			toggle.SetIsOnWithoutNotify(value: false);
		}
		leftPanelToggles[0].isOn = true;
		AudioController.PlayBtn("system_xitongkai");
		if (HDDynamicResolutionPlatformCapabilities.DLSSDetected)
		{
			DLSSRect.gameObject.SetActive(value: true);
			dynamicResRect.gameObject.SetActive(value: false);
		}
		else
		{
			DLSSRect.gameObject.SetActive(value: false);
			dynamicResRect.gameObject.SetActive(value: true);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			OnClick(fanhuiyouxiBtn);
			OnClick(duquchundangBtn);
			OnClick(chunchujinduBtn);
			OnClick(yunzhanghaodengluBtn);
			OnClick(caozuomoshiBtn);
			OnClick(fanhuidenglujiemianBtn);
			OnClick(tuichuyouxiBtn);
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int num2 = 0; num2 < fblToggles.Count; num2++)
		{
			int j = num2;
			fblToggles[num2].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					AudioController.PlayBtn("system_tongyongdj");
					huamianshezhiSelect[21] = levels[j];
					SetHuazhishedingText();
				}
			});
		}
		customBtn.onClick.AddListener(OpenCustom);
	}

	private void OpenCustom()
	{
		isCustom = !isCustom;
		SetHuaMianFenBianLv(isInit: false);
	}

	private void OnClick(Button button)
	{
		PointerInOutClickComponnet orAddComponent = button.GetOrAddComponent<PointerInOutClickComponnet>();
		TextMeshProUGUI text = button.transform.FindChildCustom<TextMeshProUGUI>();
		orAddComponent.On_MouseDown = delegate
		{
			button.image.sprite = sprites[0];
			ColorUtility.TryParseHtmlString("#141313", out var color);
			text.color = color;
		};
		orAddComponent.On_MouseUp = delegate
		{
			button.image.sprite = sprites[1];
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
			text.color = color;
		};
	}

	private void AddPointerComponent(RectTransform rectTransform)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet outClickComponnet = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			outClickComponnet.On_MouseIn = delegate
			{
				outClickComponnet.transform.FindChildCustom<Image>("select").SetActivate(active: true);
			};
			outClickComponnet.On_MouseOut = delegate
			{
				outClickComponnet.transform.FindChildCustom<Image>("select").SetActivate(active: false);
			};
		}
	}

	public override bool ProcessEscKey()
	{
		OnClickClose();
		return true;
	}

	protected override void Update()
	{
		base.Update();
		if (!WorldManager.Instance.m_IsFreezeTime && !isDisable)
		{
			WorldManager.Instance?.FreezeTime();
		}
		if (rightPanels[3].gameObject.activeSelf)
		{
			SetChaoZuoMoshi();
		}
		CheckShoubingInput();
	}

	private void CheckShoubingInput()
	{
		if (!WorldManager.Instance.IsShouBingMode || !WorldManager.Instance.m_PlayerInputAction.UI.enabled || selectedTogIndex == 5)
		{
			return;
		}
		SelectablePanel component = GetComponent<SelectablePanel>();
		if (component == null)
		{
			return;
		}
		Selectable currect = component.GetCurrect();
		if (currect == null)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerInputAction.UI.ToLeft.WasPerformedThisFrame())
		{
			Button[] componentsInChildren = currect.GetComponentsInChildren<Button>(includeInactive: false);
			if (componentsInChildren != null)
			{
				componentsInChildren[0].onClick?.Invoke();
			}
		}
		else if (WorldManager.Instance.m_PlayerInputAction.UI.ToRight.WasPerformedThisFrame())
		{
			Button[] componentsInChildren2 = currect.GetComponentsInChildren<Button>(includeInactive: false);
			if (componentsInChildren2 != null)
			{
				componentsInChildren2[1].onClick?.Invoke();
			}
		}
	}

	private void ShowReinTip()
	{
		if (WorldManager.Instance.IsShouBing())
		{
			leftPanelToggles[6].SetActivate(active: true);
			return;
		}
		leftPanelToggles[6].SetActivate(active: false);
		if (shoubingImg.activeSelf)
		{
			leftPanelToggles[0].isOn = true;
			shoubingImg.SetActivate(active: false);
		}
	}

	private void OnToggleClick(bool isOn, int index)
	{
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < rightPanels.Count; i++)
		{
			rightPanels[i].SetActivate(index == i);
		}
		selectedTogIndex = index;
		panelTitle.SetActivate(index <= 4 && !AppGame.Instance.m_MobileTest);
		details.SetActivate(index < 4);
		string text = string.Empty;
		string text2 = string.Empty;
		switch (index)
		{
		case 0:
			if (AppGame.Instance.m_MobileTest)
			{
				rightPanels[0].SetActivate(active: false);
				saveBtn.SetActivate(active: false);
				resetBtn.SetActivate(active: false);
			}
			else
			{
				OpenAnjianshezhi();
			}
			text = LocalString.keyset;
			break;
		case 1:
			OpenYingyueshezhi();
			text = LocalString.musicset;
			text2 = LocalString.musicsettip;
			break;
		case 2:
			OpenHuamianshezhi();
			text = LocalString.huazhiset;
			text2 = LocalString.huazhisettip;
			break;
		case 3:
			OpenChaoZuoSheZhi();
			text = LocalString.caozuoset;
			text2 = LocalString.caozuosettip;
			break;
		case 4:
			OpenXitongshezhi();
			text = LocalString.sysset;
			break;
		case 5:
			OpenJiaoXue();
			break;
		case 6:
			OpenShoubingShuoming();
			break;
		}
		txt_PanelName.SetLocalText(text);
		if (text2 != string.Empty && description != null)
		{
			description.SetActivate(active: true);
			description.SetLocalText(text2);
		}
		else
		{
			description.SetActivate(active: false);
		}
		AudioController.PlayBtn("system_tongyongdj");
		SelectablePanel component = GetComponent<SelectablePanel>();
		if (component != null)
		{
			component.CurrentSelection(null);
			component.FirstSelectable = null;
			component.OnFocus();
		}
		if (AppGame.Instance.m_MobileTest)
		{
			title.SetLocalText(text);
			description.SetLocalText(text2);
		}
	}

	public bool CheckAnjianChongtu(SettingViewKeyItem item, KeyCode code, bool isfirst)
	{
		foreach (KeyValuePair<int, List<KeyData>> item2 in keyDatasDic)
		{
			foreach (KeyData keyData in item2.Value)
			{
				if (keyData.first == code)
				{
					MessageBox.Instance.Show(string.Format(LocalString.coverkey, Stringlang.GetStr(keyData.Config.keydes), code), delegate
					{
						dic_KeyItem[keyData.id].m_keydata.first = KeyCode.None;
						dic_KeyItem[keyData.id].OnFugai();
						if (isfirst)
						{
							item.m_keydata.first = code;
						}
						else
						{
							item.m_keydata.second = code;
						}
						item.OnFugai();
					});
					return false;
				}
				if (keyData.second != code)
				{
					continue;
				}
				MessageBox.Instance.Show(string.Format(LocalString.coverkey, Stringlang.GetStr(keyData.Config.keydes), code), delegate
				{
					dic_KeyItem[keyData.id].m_keydata.second = KeyCode.None;
					dic_KeyItem[keyData.id].OnFugai();
					if (isfirst)
					{
						item.m_keydata.first = code;
					}
					else
					{
						item.m_keydata.second = code;
					}
					item.OnFugai();
				});
				return false;
			}
		}
		return true;
	}

	private void OpenAnjianshezhi()
	{
		saveBtn.SetActivate(active: true);
		shoubingImg.SetActivate(active: false);
		saveBtn.onClick.RemoveAllListeners();
		saveBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			OnAnjianshezhiSave();
			Tools.ShowItemUsedPop(LocalString.savesuccess);
		});
		resetBtn.SetActivate(active: true);
		resetBtn.onClick.RemoveAllListeners();
		resetBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			OnAnjianshezhiReset();
			Tools.ShowItemUsedPop(LocalString.reset);
		});
		keyDatasDic.Clear();
		dic_KeyItem.Clear();
		anjianshezhiPrefab.SetActivate(active: false);
		createdAnjianPrefabs.ClearListGameObject();
		keyDatasDic[1] = GetDatas(1);
		keyDatasDic[2] = GetDatas(2);
		keyDatasDic[3] = GetDatas(3);
		keyDatasDic[4] = GetDatas(4);
		Dictionary<int, string> dictionary = new Dictionary<int, string>
		{
			{
				1,
				LocalString.battle
			},
			{
				2,
				LocalString.move
			},
			{
				3,
				LocalString.interact
			},
			{
				4,
				LocalString.system
			}
		};
		bool istop = true;
		foreach (KeyValuePair<int, List<KeyData>> item in keyDatasDic)
		{
			string text = dictionary[item.Key];
			RectTransform rectTransform = UnityEngine.Object.Instantiate(anjianshezhiPrefab, anjianshezhiContent);
			rectTransform.SetActivate(active: true);
			rectTransform.GetOrAddComponent<SettingViewKeyItem>().SetTitle(text, istop);
			istop = false;
			createdAnjianPrefabs.Add(rectTransform);
			foreach (KeyData item2 in item.Value)
			{
				RectTransform rectTransform2 = UnityEngine.Object.Instantiate(anjianshezhiPrefab, anjianshezhiContent);
				rectTransform2.SetActivate(active: true);
				SettingViewKeyItem orAddComponent = rectTransform2.GetOrAddComponent<SettingViewKeyItem>();
				orAddComponent.SetKey(item2);
				createdAnjianPrefabs.Add(rectTransform2);
				dic_KeyItem.Add(orAddComponent.m_keydata.id, orAddComponent);
			}
		}
	}

	public List<KeyData> GetDatas(int keyType)
	{
		List<KeyData> list = new List<KeyData>();
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType)
			{
				list.Add(new KeyData(keyData.id, keyData.first, keyData.second));
			}
		}
		return list;
	}

	public void OnKeyChange(KeyData data)
	{
		if (!lst_ChangeData.Contains(data))
		{
			lst_ChangeData.Add(data);
		}
	}

	public void OnAnjianshezhiSave()
	{
		List<KeyData> list = Singleton<InputKit>.Instance.lst_Keys.Select((KeyData e) => new KeyData(e.id, e.first, e.second)).ToList();
		foreach (KeyData lst_ChangeDatum in lst_ChangeData)
		{
			foreach (KeyData item in list)
			{
				if (lst_ChangeDatum.id == item.id)
				{
					item.first = lst_ChangeDatum.first;
					item.second = lst_ChangeDatum.second;
				}
			}
		}
		Singleton<InputKit>.Instance.UpdateKeys(list);
		GameSaving.Instance.SaveLocalFile();
		OpenAnjianshezhi();
		if (MainView.instance != null)
		{
			MainView.instance?.m_MainKeyTip.OnRefresh();
			MonoSingleton<PlayerStatusUI>.Instance.RefreshWeaponIcon();
		}
		PlayerController.Instance.m_PlayerStateComponent.RefreshDirKeyList();
	}

	public void OnAnjianshezhiReset()
	{
		Singleton<InputKit>.Instance.ResetKeys();
		OpenAnjianshezhi();
	}

	private void OpenYingyueshezhi()
	{
		saveBtn.SetActivate(active: true);
		shoubingImg.SetActivate(active: false);
		saveBtn.onClick.RemoveAllListeners();
		saveBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			OnSaveYingYue();
			Tools.ShowItemUsedPop(LocalString.savesuccess);
		});
		resetBtn.SetActivate(active: true);
		resetBtn.onClick.RemoveAllListeners();
		resetBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			OnResetYingYue();
			Tools.ShowItemUsedPop(LocalString.reset);
		});
		RefreshYingYueSheZhiUI();
	}

	public void RefreshYingYueSheZhiUI()
	{
		YingyueSlider.value = (float)GameSaving.Instance.m_musicVolume;
		YingxiaoSlider.value = (float)GameSaving.Instance.m_soundVolume;
		YuyingSlider.value = (float)GameSaving.Instance.m_yuyingVolume;
		RefreshYingYueValueText();
	}

	public void RefreshYingYueValueText()
	{
		YingyuePrefab.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(YingyueSlider.value * 100f)).ToString());
		YingxiaoPrefab.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(YingxiaoSlider.value * 100f)).ToString());
		YuyingPrefab.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(((int)(YuyingSlider.value * 100f)).ToString());
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Music, YingyueSlider.value);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Sfx, YingxiaoSlider.value);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Yuying, YuyingSlider.value);
			SingletonMonoBehaviour<AudioController>.Instance._ApplyVolumeChange();
		}
	}

	public void OnSaveYingYue()
	{
		if (GameSaving.Instance != null)
		{
			GameSaving.Instance.m_musicVolume = YingyueSlider.value;
			GameSaving.Instance.m_soundVolume = YingxiaoSlider.value;
			GameSaving.Instance.m_yuyingVolume = YuyingSlider.value;
		}
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Music, (float)GameSaving.Instance.m_musicVolume);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Sfx, (float)GameSaving.Instance.m_soundVolume);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Yuying, (float)GameSaving.Instance.m_yuyingVolume);
			SingletonMonoBehaviour<AudioController>.Instance._ApplyVolumeChange();
		}
		RefreshYingYueSheZhiUI();
		GameSaving.Instance.SaveLocalFile();
		MPEventArgs args = new MPEventArgs(MPETypes.SaveMuscSound);
		MPEventManager.Instance.AddNewEventImmediately(args);
	}

	public void OnResetYingYue()
	{
		if (GameSaving.Instance != null)
		{
			GameSaving.Instance.m_musicVolume = 1.0;
			GameSaving.Instance.m_soundVolume = 1.0;
			GameSaving.Instance.m_yuyingVolume = 0.0;
		}
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Music, (float)GameSaving.Instance.m_musicVolume);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Sfx, (float)GameSaving.Instance.m_soundVolume);
			SingletonMonoBehaviour<AudioController>.Instance.SetCategoryVolume(AudioCategoryEnum.Yuying, (float)GameSaving.Instance.m_yuyingVolume);
		}
		RefreshYingYueSheZhiUI();
	}

	private void OpenHuamianshezhi()
	{
		saveBtn.SetActivate(active: true);
		shoubingImg.SetActivate(active: false);
		saveBtn.onClick.RemoveAllListeners();
		saveBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			SaveHuamianshezhi();
			Tools.ShowItemUsedPop(LocalString.savesuccess);
		});
		resetBtn.SetActivate(active: true);
		resetBtn.onClick.RemoveAllListeners();
		resetBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			ResetHuamianshezhi();
			Tools.ShowItemUsedPop(LocalString.reset);
		});
		SetFenBianLv();
		SetHuazhisheding();
		SetXianshimoshi();
		SetHuanJingGuangZheBi();
		SetJieChuYinYing();
		SetPingMuQuanJuGuangZhao();
		SetYinYingZhiLiang();
		SetKangJuChi();
		SetVSync();
		SetDLSS();
		SetDynamicRes();
		SetMagicCloths();
		Set限制帧率();
		SetLodDistance();
		SetVolumetricLight();
		SetSSS();
		SetTextureFilter();
		SetMeshQuality();
		SetSSR();
		SetFogQuality();
		SetLoadMoreMap();
		SetGrassDensity();
		SetShadow();
		SetDebug();
		Set2dHpbar();
		SetAtliasingNew();
		SetFXAA();
		SetHideAttriTip();
		SetNpcShowDis();
		SetSkillKeyScale();
		SetFontSize();
		SetCloseChatBubble();
		SetHuaMianFenBianLv();
		SetHuazhishedingText();
	}

	public void SetFenBianLv()
	{
		huamianshezhiSelect[0] = GameSaving.Instance.m_PIX_VALUE;
		Button button = fenbianlv.FindChildCustom<Button>("leftbtn");
		Button button2 = fenbianlv.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = fenbianlv.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(fenbianlv);
		if (IsSteamDeck())
		{
			int[] resolution = GetResolution();
			selectText.SetLocalText($"{resolution[0]}X{resolution[1]}");
		}
		else
		{
			selectText.SetLocalText(Enum.GetName(typeof(GameSaving.PIX_VALUE), (GameSaving.PIX_VALUE)huamianshezhiSelect[0]).Split("_")[1]);
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[0]--;
			if (huamianshezhiSelect[0] < 0)
			{
				huamianshezhiSelect[0] = (int)AppGame.Instance.max_res;
			}
			if (!IsSteamDeck())
			{
				selectText.SetLocalText(Enum.GetName(typeof(GameSaving.PIX_VALUE), (GameSaving.PIX_VALUE)huamianshezhiSelect[0]).Split("_")[1]);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[0]++;
			if (huamianshezhiSelect[0] > (int)AppGame.Instance.max_res)
			{
				huamianshezhiSelect[0] = 0;
			}
			if (!IsSteamDeck())
			{
				selectText.SetLocalText(Enum.GetName(typeof(GameSaving.PIX_VALUE), (GameSaving.PIX_VALUE)huamianshezhiSelect[0]).Split("_")[1]);
			}
		});
	}

	public bool IsNotDefaultSetting()
	{
		GameSaving.PIC_QUALITY quality = (GameSaving.PIC_QUALITY)huamianshezhiSelect[1];
		if (huamianshezhiSelect[3] == Tools.GetDefaultAOByQuality(quality) && huamianshezhiSelect[4] == Tools.GetDefaultCantactShadowByQuality(quality) && huamianshezhiSelect[5] == Tools.GetDefaultGIByQuality(quality) && huamianshezhiSelect[6] == Tools.GetDefaultShadowQualityByQuality(quality) && huamianshezhiSelect[7] == Tools.GetDefaultAntialiasingByQuality(quality) && huamianshezhiSelect[8] == Tools.GetDefaultVSyncByQuality(quality) && huamianshezhiSelect[9] == Tools.GetDefaultDLSSByQuality(quality) && huamianshezhiSelect[10] == Tools.GetDefaultDynamicResByQuality(quality) && huamianshezhiSelect[11] == Tools.GetDefaultOpenMagicClothByQuality(quality) && huamianshezhiSelect[12] == Tools.GetDefaultLockFrameRate(quality) && huamianshezhiSelect[13] == Tools.GetDefaultLodDistance(quality) && huamianshezhiSelect[14] == Tools.GetDefaultVolumetricLight(quality) && huamianshezhiSelect[15] == Tools.GetDefaultSSS(quality) && huamianshezhiSelect[16] == Tools.GetDefaultTextureFilter(quality) && huamianshezhiSelect[17] == Tools.GetDefaultMeshQuality(quality) && huamianshezhiSelect[18] == Tools.GetDefaultSSR(quality) && huamianshezhiSelect[19] == Tools.GetDefaultFogQuality(quality) && huamianshezhiSelect[21] == Tools.GetDefaultFenBianLv(quality))
		{
			return huamianshezhiSelect[23] != Tools.GetDefaultShadowEnable(quality);
		}
		return true;
	}

	public void SetHuazhishedingText()
	{
		List<string> list = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang,
			LocalString.zidingyi
		};
		TextMeshProUGUI text = huazhisheding.FindChildCustom<TextMeshProUGUI>("selectText");
		bool flag = false;
		if (GrassDeisity != null)
		{
			flag = huamianshezhiSelect[22] != Tools.GetDefaultGrassDensity((GameSaving.PIC_QUALITY)huamianshezhiSelect[1]);
		}
		bool flag2 = isCustom;
		if (flag2 && SliderToFeiBian(ScreenPercentage.value) == Tools.GetDefaultFenBianLv((GameSaving.PIC_QUALITY)huamianshezhiSelect[1]))
		{
			flag2 = false;
		}
		if (flag2 || IsNotDefaultSetting() || flag)
		{
			text.SetLocalText(list[4]);
		}
		else
		{
			text.SetLocalText(list[huamianshezhiSelect[1]]);
		}
	}

	public void SetGrassDensity()
	{
		int key = 22;
		huamianshezhiSelect[key] = GameSaving.Instance.m_grassDensity;
		if (GrassDeisity != null)
		{
			GrassDeisity.transform.parent.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(huamianshezhiSelect[key].ToString());
			GrassDeisity.SetValueWithoutNotify((float)(huamianshezhiSelect[key] - 1) / 99f);
		}
	}

	public void SetHuazhisheding()
	{
		huamianshezhiSelect[1] = (int)GameSaving.Instance.m_PictureQuality;
		Button button = huazhisheding.FindChildCustom<Button>("leftbtn");
		Button button2 = huazhisheding.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = huazhisheding.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(huazhisheding);
		List<string> strs = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang,
			LocalString.zidingyi
		};
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[1]++;
			if (huamianshezhiSelect[1] < 0)
			{
				huamianshezhiSelect[1] = 3;
			}
			if (huamianshezhiSelect[1] >= 4)
			{
				huamianshezhiSelect[1] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[1]]);
			ResetCustomSettingByQuality((GameSaving.PIC_QUALITY)huamianshezhiSelect[1]);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[1]--;
			if (huamianshezhiSelect[1] < 0)
			{
				huamianshezhiSelect[1] = 3;
			}
			if (huamianshezhiSelect[1] >= 4)
			{
				huamianshezhiSelect[1] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[1]]);
			ResetCustomSettingByQuality((GameSaving.PIC_QUALITY)huamianshezhiSelect[1]);
		});
	}

	public void SetXianshimoshi()
	{
		huamianshezhiSelect[2] = (GameSaving.Instance.m_IsFullScreen ? 1 : 0);
		Button button = xianshimoshi.FindChildCustom<Button>("leftbtn");
		Button button2 = xianshimoshi.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = xianshimoshi.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(xianshimoshi);
		List<string> strs = new List<string>
		{
			LocalString.windowmode,
			LocalString.fullscreenmode
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[2]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[2]--;
			if (huamianshezhiSelect[2] < 0)
			{
				huamianshezhiSelect[2] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[2]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[2]++;
			if (huamianshezhiSelect[2] >= strs.Count)
			{
				huamianshezhiSelect[2] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[2]]);
			SetHuazhishedingText();
		});
	}

	public int SliderToFeiBian(float v)
	{
		return (int)Mathf.Clamp(v * 100f, 1f, 100f);
	}

	public float FeiBianToSlider(int v)
	{
		return Mathf.Clamp((float)v / 100f, 0.01f, 1f);
	}

	public void ResetCustomSettingByQuality(GameSaving.PIC_QUALITY quality)
	{
		huamianshezhiSelect[3] = Tools.GetDefaultAOByQuality(quality);
		huamianshezhiSelect[4] = Tools.GetDefaultCantactShadowByQuality(quality);
		huamianshezhiSelect[5] = Tools.GetDefaultGIByQuality(quality);
		huamianshezhiSelect[6] = Tools.GetDefaultShadowQualityByQuality(quality);
		huamianshezhiSelect[7] = Tools.GetDefaultAntialiasingByQuality(quality);
		huamianshezhiSelect[8] = Tools.GetDefaultVSyncByQuality(quality);
		huamianshezhiSelect[9] = Tools.GetDefaultDLSSByQuality(quality);
		huamianshezhiSelect[10] = Tools.GetDefaultDynamicResByQuality(quality);
		huamianshezhiSelect[11] = Tools.GetDefaultOpenMagicClothByQuality(quality);
		huamianshezhiSelect[12] = Tools.GetDefaultLockFrameRate(quality);
		huamianshezhiSelect[13] = Tools.GetDefaultLodDistance(quality);
		huamianshezhiSelect[14] = Tools.GetDefaultVolumetricLight(quality);
		huamianshezhiSelect[15] = Tools.GetDefaultSSS(quality);
		huamianshezhiSelect[16] = Tools.GetDefaultTextureFilter(quality);
		huamianshezhiSelect[17] = Tools.GetDefaultMeshQuality(quality);
		huamianshezhiSelect[18] = Tools.GetDefaultSSR(quality);
		huamianshezhiSelect[19] = Tools.GetDefaultFogQuality(quality);
		huamianshezhiSelect[21] = Tools.GetDefaultFenBianLv(quality);
		huamianshezhiSelect[22] = Tools.GetDefaultGrassDensity(quality);
		TextMeshProUGUI text = 环境光遮蔽Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		List<string> list = new List<string>
		{
			LocalString.close,
			LocalString.low,
			LocalString.mid,
			LocalString.high
		};
		text.SetLocalText(list[huamianshezhiSelect[3]]);
		TextMeshProUGUI text2 = 接触阴影Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.low,
			LocalString.high
		};
		text2.SetLocalText(list[huamianshezhiSelect[4]]);
		TextMeshProUGUI text3 = 屏幕全局光照Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text3.SetLocalText(list[huamianshezhiSelect[5]]);
		TextMeshProUGUI text4 = 阴影质量Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		text4.SetLocalText(list[huamianshezhiSelect[6]]);
		TextMeshProUGUI text5 = 抗锯齿Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text5.SetLocalText(list[huamianshezhiSelect[7]]);
		TextMeshProUGUI text6 = vSyncRect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text6.SetLocalText(list[huamianshezhiSelect[8]]);
		TextMeshProUGUI text7 = DLSSRect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text7.SetLocalText(list[huamianshezhiSelect[9]]);
		TextMeshProUGUI text8 = dynamicResRect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text8.SetLocalText(list[huamianshezhiSelect[10]]);
		TextMeshProUGUI text9 = magicCloths.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		text9.SetLocalText(list[huamianshezhiSelect[11]]);
		TextMeshProUGUI text10 = 限制帧率.FindChildCustom<TextMeshProUGUI>("selectText");
		list = ((!AppGame.Instance.m_MobileTest) ? new List<string> { "30", "60", "90", "120" } : new List<string> { "30", "45", "60" });
		text10.SetLocalText(list[Math.Min(huamianshezhiSelect[12], list.Count - 1)]);
		TextMeshProUGUI text11 = LodDistance.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		text11.SetLocalText(list[huamianshezhiSelect[13]]);
		TextMeshProUGUI text12 = VolumetricLight.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text12.SetLocalText(list[huamianshezhiSelect[14]]);
		TextMeshProUGUI text13 = SSS.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text13.SetLocalText(list[huamianshezhiSelect[15]]);
		TextMeshProUGUI text14 = TextureFilter.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text14.SetLocalText(list[huamianshezhiSelect[16]]);
		TextMeshProUGUI text15 = MeshQuality.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		text15.SetLocalText(list[huamianshezhiSelect[17]]);
		TextMeshProUGUI text16 = SSR.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text16.SetLocalText(list[huamianshezhiSelect[18]]);
		TextMeshProUGUI text17 = FogQuality.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		text17.SetLocalText(list[huamianshezhiSelect[19]]);
		TextMeshProUGUI text18 = LoadMoreMap.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text18.SetLocalText(list[huamianshezhiSelect[20]]);
		if (AppGame.Instance.m_MobileTest)
		{
			if (isCustom)
			{
				ScreenPercentage.value = FeiBianToSlider(GameSaving.Instance.m_screenPercentage);
			}
			else
			{
				int fenBianLvIndex = GetFenBianLvIndex(huamianshezhiSelect[21]);
				fblToggles[fenBianLvIndex].isOn = true;
			}
		}
		if (GrassDeisity != null)
		{
			GrassDeisity.transform.parent.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(huamianshezhiSelect[22].ToString());
			GrassDeisity.value = (float)(huamianshezhiSelect[22] - 1) / 99f;
		}
		TextMeshProUGUI text19 = 开启阴影Rect.FindChildCustom<TextMeshProUGUI>("selectText");
		list = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		text19.SetLocalText(list[huamianshezhiSelect[23]]);
		if (开启日志 != null)
		{
			TextMeshProUGUI text20 = 开启日志.FindChildCustom<TextMeshProUGUI>("selectText");
			list = new List<string>
			{
				LocalString.open,
				LocalString.close
			};
			text20.SetLocalText(list[huamianshezhiSelect[24]]);
		}
		if (启用2d血条 != null)
		{
			TextMeshProUGUI text21 = 启用2d血条.FindChildCustom<TextMeshProUGUI>("selectText");
			list = new List<string>
			{
				LocalString.open,
				LocalString.close
			};
			text21.SetLocalText(list[huamianshezhiSelect[25]]);
		}
		if (抗锯齿newRect != null)
		{
			TextMeshProUGUI text22 = 抗锯齿newRect.FindChildCustom<TextMeshProUGUI>("selectText");
			list = new List<string>
			{
				LocalString.open,
				LocalString.close
			};
			text22.SetLocalText(list[huamianshezhiSelect[26]]);
		}
		if (fxaaRect != null)
		{
			TextMeshProUGUI text23 = fxaaRect.FindChildCustom<TextMeshProUGUI>("selectText");
			list = new List<string>
			{
				LocalString.close,
				LocalString.low,
				LocalString.mid,
				LocalString.high
			};
			text23.SetLocalText(list[huamianshezhiSelect[27]]);
		}
	}

	public void SetHuanJingGuangZheBi()
	{
		int index = 3;
		huamianshezhiSelect[index] = GameSaving.Instance.m_HuanJingGuangZheBi;
		RectTransform rectTransform = 环境光遮蔽Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.low,
			LocalString.mid,
			LocalString.high
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetJieChuYinYing()
	{
		int index = 4;
		huamianshezhiSelect[index] = GameSaving.Instance.m_JieChuYinYing;
		RectTransform rectTransform = 接触阴影Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.low,
			LocalString.high
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetPingMuQuanJuGuangZhao()
	{
		int index = 5;
		huamianshezhiSelect[index] = GameSaving.Instance.m_PingMuQuanJuGuangZhao;
		RectTransform rectTransform = 屏幕全局光照Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void Set2dHpbar()
	{
		if (启用2d血条 == null)
		{
			return;
		}
		int index = 25;
		huamianshezhiSelect[index] = ((!GameSaving.Instance.open2DHPBar) ? 1 : 0);
		RectTransform rectTransform = 启用2d血条;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
			Tools.ShowItemUsedPop(LocalString.needsave);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
			Tools.ShowItemUsedPop(LocalString.needsave);
		});
	}

	public void SetHideAttriTip()
	{
		if (隐藏伤害提示 == null)
		{
			return;
		}
		int index = 28;
		huamianshezhiSelect[index] = ((!GameSaving.Instance.hideAttriTip) ? 1 : 0);
		RectTransform rectTransform = 隐藏伤害提示;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetNpcShowDis()
	{
		if (npc显示距离 == null)
		{
			return;
		}
		int index = 29;
		huamianshezhiSelect[index] = GameSaving.Instance.npcloadDis;
		RectTransform rectTransform = npc显示距离;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.near,
			LocalString.mid,
			LocalString.far
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 2;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetSkillKeyScale()
	{
		if (skillKeyScale == null)
		{
			return;
		}
		int index = 30;
		huamianshezhiSelect[index] = GameSaving.Instance.skillKeyScale;
		RectTransform rectTransform = skillKeyScale;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.defaultSetting,
			LocalString.smallSetting
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		});
	}

	public void SetFontSize()
	{
		if (!(fontSize == null))
		{
			int index = 31;
			huamianshezhiSelect[index] = GameSaving.Instance.fontSize;
			RectTransform rectTransform = fontSize;
			Slider slider = fontSize.FindChildCustom<Slider>();
			AddPointerComponent(rectTransform);
			TextMeshProUGUI cur = fontSize.FindChildCustom<TextMeshProUGUI>("currentvalue");
			int min = 40;
			cur.SetLocalText($"{GameSaving.Instance.fontSize}");
			slider.SetValueWithoutNotify((float)(GameSaving.Instance.fontSize - min) / (100f - (float)min));
			slider.onValueChanged.RemoveAllListeners();
			slider.onValueChanged.AddListener(delegate(float value)
			{
				cur.SetLocalText($"{(int)(value * (float)(100 - min) + (float)min)}");
				huamianshezhiSelect[index] = (int)(value * (float)(100 - min) + (float)min);
			});
		}
	}

	public void SetCloseChatBubble()
	{
		if (closeChatBubble == null)
		{
			return;
		}
		int index = 32;
		huamianshezhiSelect[index] = ((!GameSaving.Instance.closeChatBubble) ? 1 : 0);
		RectTransform rectTransform = closeChatBubble;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		});
	}

	public void SetLockView()
	{
		if (锁45视角 == null)
		{
			return;
		}
		Button button = 锁45视角.FindChildCustom<Button>("leftbtn");
		Button button2 = 锁45视角.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = 锁45视角.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(锁45视角);
		if (selectText != null)
		{
			selectText.SetLocalText(lockView ? LocalString.open : LocalString.close);
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			lockView = !lockView;
			if (selectText != null)
			{
				selectText.SetLocalText(lockView ? LocalString.open : LocalString.close);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			lockView = !lockView;
			if (selectText != null)
			{
				selectText.SetLocalText(lockView ? LocalString.open : LocalString.close);
			}
		});
	}

	public void SetFXAA()
	{
		if (fxaaRect == null)
		{
			return;
		}
		int index = 27;
		huamianshezhiSelect[index] = GameSaving.Instance.fxaa;
		RectTransform rectTransform = fxaaRect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.low,
			LocalString.mid,
			LocalString.high
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 3;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetAtliasingNew()
	{
		if (抗锯齿newRect == null)
		{
			return;
		}
		int index = 26;
		huamianshezhiSelect[index] = GameSaving.Instance.atliasing;
		RectTransform rectTransform = 抗锯齿newRect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetDebug()
	{
		if (开启日志 == null)
		{
			return;
		}
		int index = 24;
		huamianshezhiSelect[index] = ((!GameSaving.Instance.openDebug) ? 1 : 0);
		RectTransform rectTransform = 开启日志;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetShadow()
	{
		int index = 23;
		huamianshezhiSelect[index] = GameSaving.Instance.openShadow;
		RectTransform rectTransform = 开启阴影Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetYinYingZhiLiang()
	{
		int index = 6;
		huamianshezhiSelect[index] = GameSaving.Instance.m_YinYingZhiLiang;
		RectTransform rectTransform = 阴影质量Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetKangJuChi()
	{
		int index = 7;
		huamianshezhiSelect[index] = GameSaving.Instance.m_KangJuChi;
		RectTransform rectTransform = 抗锯齿Rect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetVSync()
	{
		int index = 8;
		huamianshezhiSelect[index] = GameSaving.Instance.m_VSync;
		RectTransform rectTransform = vSyncRect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetDLSS()
	{
		int index = 9;
		huamianshezhiSelect[index] = GameSaving.Instance.m_DLSS;
		RectTransform dLSSRect = DLSSRect;
		Button button = dLSSRect.FindChildCustom<Button>("leftbtn");
		Button button2 = dLSSRect.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = dLSSRect.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(dLSSRect);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetDynamicRes()
	{
		int index = 10;
		huamianshezhiSelect[index] = GameSaving.Instance.m_DynamicRes;
		RectTransform rectTransform = dynamicResRect;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetMagicCloths()
	{
		int index = 11;
		huamianshezhiSelect[index] = GameSaving.Instance.m_OpenMagicCloth;
		RectTransform rectTransform = magicCloths;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs = new List<string>
		{
			LocalString.close,
			LocalString.open
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void Set限制帧率()
	{
		int index = 12;
		huamianshezhiSelect[index] = GameSaving.Instance.m_LockFrameRate;
		RectTransform rectTransform = 限制帧率;
		Button button = rectTransform.FindChildCustom<Button>("leftbtn");
		Button button2 = rectTransform.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = rectTransform.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(rectTransform);
		List<string> strs;
		if (AppGame.Instance.m_MobileTest)
		{
			strs = new List<string> { "30", "45", "60" };
		}
		else
		{
			strs = new List<string> { "30", "60", "90", "120" };
		}
		selectText.SetLocalText(strs[Math.Min(huamianshezhiSelect[index], strs.Count - 1)]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			if (AppGame.Instance.m_MobileTest && huamianshezhiSelect[index] == 0)
			{
				MessageBox.Instance.Show(LocalString.sureopen, delegate
				{
					huamianshezhiSelect[index]--;
					if (huamianshezhiSelect[index] < 0)
					{
						huamianshezhiSelect[index] = strs.Count - 1;
					}
					selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
					SetHuazhishedingText();
				}, confirmBtnOnly: false, LocalString.yes, LocalString.no);
			}
			else
			{
				huamianshezhiSelect[index]--;
				if (huamianshezhiSelect[index] < 0)
				{
					huamianshezhiSelect[index] = strs.Count - 1;
				}
				selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
				SetHuazhishedingText();
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			if (AppGame.Instance.m_MobileTest && huamianshezhiSelect[index] == strs.Count - 2)
			{
				MessageBox.Instance.Show(LocalString.sureopen, delegate
				{
					huamianshezhiSelect[index]++;
					if (huamianshezhiSelect[index] >= strs.Count)
					{
						huamianshezhiSelect[index] = 0;
					}
					selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
					SetHuazhishedingText();
				}, confirmBtnOnly: false, LocalString.yes, LocalString.no);
			}
			else
			{
				huamianshezhiSelect[index]++;
				if (huamianshezhiSelect[index] >= strs.Count)
				{
					huamianshezhiSelect[index] = 0;
				}
				selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
				SetHuazhishedingText();
			}
		});
	}

	public void SetLodDistance()
	{
		int index = 13;
		huamianshezhiSelect[index] = GameSaving.Instance.m_LodDistance;
		RectTransform lodDistance = LodDistance;
		Button button = lodDistance.FindChildCustom<Button>("leftbtn");
		Button button2 = lodDistance.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = lodDistance.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(lodDistance);
		List<string> strs = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetVolumetricLight()
	{
		int index = 14;
		huamianshezhiSelect[index] = GameSaving.Instance.m_VolumetricLight;
		RectTransform volumetricLight = VolumetricLight;
		Button button = volumetricLight.FindChildCustom<Button>("leftbtn");
		Button button2 = volumetricLight.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = volumetricLight.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(volumetricLight);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetSSS()
	{
		int index = 15;
		huamianshezhiSelect[index] = GameSaving.Instance.m_SSS;
		RectTransform sSS = SSS;
		Button button = sSS.FindChildCustom<Button>("leftbtn");
		Button button2 = sSS.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = sSS.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(sSS);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetHuaMianFenBianLv(bool isInit = true)
	{
		if (isInit)
		{
			isCustom = GameSaving.Instance.isCustom;
		}
		int key = 21;
		huamianshezhiSelect[key] = GameSaving.Instance.m_screenPercentage;
		if (AppGame.Instance.m_MobileTest)
		{
			fblTogParent.SetActivate(!isCustom);
			sliderParent.SetActivate(isCustom);
			if (isCustom)
			{
				ScreenPercentage.value = FeiBianToSlider(GameSaving.Instance.m_screenPercentage);
				return;
			}
			int fenBianLvIndex = GetFenBianLvIndex(huamianshezhiSelect[key]);
			fblToggles[fenBianLvIndex].isOn = true;
		}
	}

	public int GetFenBianLvIndex(int value)
	{
		int num = levels.IndexOf(value);
		if (num != -1)
		{
			return num;
		}
		return 0;
	}

	public void SetLoadMoreMap()
	{
		int index = 20;
		huamianshezhiSelect[index] = GameSaving.Instance.m_LoadMoreMap;
		RectTransform loadMoreMap = LoadMoreMap;
		Button button = loadMoreMap.FindChildCustom<Button>("leftbtn");
		Button button2 = loadMoreMap.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = loadMoreMap.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(loadMoreMap);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			if (!AppGame.Instance.m_CanOpenLoadMoreMap)
			{
				MessageBox.Instance.Show(LocalString.devicecantsupport, delegate
				{
				}, confirmBtnOnly: true, LocalString.ok, LocalString.cancel, delegate
				{
				});
			}
			else if (huamianshezhiSelect[index] - 1 == 0)
			{
				MessageBox.Instance.Show(LocalString.sureopen2, delegate
				{
					AudioController.PlayBtn("system_tongyongdj");
					huamianshezhiSelect[index]--;
					if (huamianshezhiSelect[index] < 0)
					{
						huamianshezhiSelect[index] = strs.Count - 1;
					}
					selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
					SetHuazhishedingText();
				}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
				{
				});
			}
			else
			{
				AudioController.PlayBtn("system_tongyongdj");
				huamianshezhiSelect[index]--;
				if (huamianshezhiSelect[index] < 0)
				{
					huamianshezhiSelect[index] = strs.Count - 1;
				}
				selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
				SetHuazhishedingText();
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			if (!AppGame.Instance.m_CanOpenLoadMoreMap)
			{
				MessageBox.Instance.Show(LocalString.devicecantsupport, delegate
				{
				}, confirmBtnOnly: true, LocalString.ok, LocalString.cancel, delegate
				{
				});
			}
			else if (huamianshezhiSelect[index] + 1 >= strs.Count)
			{
				MessageBox.Instance.Show(LocalString.sureopen2, delegate
				{
					AudioController.PlayBtn("system_tongyongdj");
					huamianshezhiSelect[index]++;
					if (huamianshezhiSelect[index] >= strs.Count)
					{
						huamianshezhiSelect[index] = 0;
					}
					selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
					SetHuazhishedingText();
				}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
				{
				});
			}
			else
			{
				AudioController.PlayBtn("system_tongyongdj");
				huamianshezhiSelect[index]++;
				if (huamianshezhiSelect[index] >= strs.Count)
				{
					huamianshezhiSelect[index] = 0;
				}
				selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
				SetHuazhishedingText();
			}
		});
	}

	public void SetTextureFilter()
	{
		int index = 16;
		huamianshezhiSelect[index] = GameSaving.Instance.m_TextureFilter;
		RectTransform textureFilter = TextureFilter;
		Button button = textureFilter.FindChildCustom<Button>("leftbtn");
		Button button2 = textureFilter.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = textureFilter.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(textureFilter);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetMeshQuality()
	{
		int index = 17;
		huamianshezhiSelect[index] = GameSaving.Instance.m_MeshQuality;
		RectTransform meshQuality = MeshQuality;
		Button button = meshQuality.FindChildCustom<Button>("leftbtn");
		Button button2 = meshQuality.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = meshQuality.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(meshQuality);
		List<string> strs = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetSSR()
	{
		int index = 18;
		huamianshezhiSelect[index] = GameSaving.Instance.m_SSR;
		RectTransform sSR = SSR;
		Button button = sSR.FindChildCustom<Button>("leftbtn");
		Button button2 = sSR.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = sSR.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(sSR);
		List<string> strs = new List<string>
		{
			LocalString.open,
			LocalString.close
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SetFogQuality()
	{
		int index = 19;
		huamianshezhiSelect[index] = GameSaving.Instance.m_FogQuality;
		RectTransform fogQuality = FogQuality;
		Button button = fogQuality.FindChildCustom<Button>("leftbtn");
		Button button2 = fogQuality.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = fogQuality.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(fogQuality);
		List<string> strs = new List<string>
		{
			LocalString.jizhi,
			LocalString.gaoji,
			LocalString.quality_2,
			LocalString.liucang
		};
		selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]--;
			if (huamianshezhiSelect[index] < 0)
			{
				huamianshezhiSelect[index] = strs.Count - 1;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			huamianshezhiSelect[index]++;
			if (huamianshezhiSelect[index] >= strs.Count)
			{
				huamianshezhiSelect[index] = 0;
			}
			selectText.SetLocalText(strs[huamianshezhiSelect[index]]);
			SetHuazhishedingText();
		});
	}

	public void SaveHuamianshezhi()
	{
		GameSaving.Instance.m_PIX_VALUE = huamianshezhiSelect[0];
		GameSaving.Instance.m_PictureQuality = (GameSaving.PIC_QUALITY)huamianshezhiSelect[1];
		GameSaving.Instance.m_IsFullScreen = huamianshezhiSelect[2] == 1;
		GameSaving.Instance.m_HuanJingGuangZheBi = huamianshezhiSelect[3];
		GameSaving.Instance.m_JieChuYinYing = huamianshezhiSelect[4];
		GameSaving.Instance.m_PingMuQuanJuGuangZhao = huamianshezhiSelect[5];
		GameSaving.Instance.m_YinYingZhiLiang = huamianshezhiSelect[6];
		GameSaving.Instance.m_KangJuChi = huamianshezhiSelect[7];
		GameSaving.Instance.m_VSync = huamianshezhiSelect[8];
		GameSaving.Instance.m_DLSS = huamianshezhiSelect[9];
		GameSaving.Instance.m_DynamicRes = huamianshezhiSelect[10];
		GameSaving.Instance.m_OpenMagicCloth = huamianshezhiSelect[11];
		GameSaving.Instance.m_LockFrameRate = huamianshezhiSelect[12];
		GameSaving.Instance.m_LodDistance = huamianshezhiSelect[13];
		GameSaving.Instance.m_VolumetricLight = huamianshezhiSelect[14];
		GameSaving.Instance.m_SSS = huamianshezhiSelect[15];
		GameSaving.Instance.m_TextureFilter = huamianshezhiSelect[16];
		GameSaving.Instance.m_MeshQuality = huamianshezhiSelect[17];
		GameSaving.Instance.m_SSR = huamianshezhiSelect[18];
		GameSaving.Instance.m_FogQuality = huamianshezhiSelect[19];
		GameSaving.Instance.m_LoadMoreMap = huamianshezhiSelect[20];
		GameSaving.Instance.isCustom = isCustom;
		if (isCustom)
		{
			if (ScreenPercentage != null)
			{
				GameSaving.Instance.m_screenPercentage = SliderToFeiBian(ScreenPercentage.value);
			}
		}
		else
		{
			GameSaving.Instance.m_screenPercentage = huamianshezhiSelect[21];
		}
		GameSaving.Instance.m_grassDensity = huamianshezhiSelect[22];
		GameSaving.Instance.openShadow = huamianshezhiSelect[23];
		if (开启日志 != null)
		{
			GameSaving.Instance.openDebug = huamianshezhiSelect[24] == 0;
		}
		if (启用2d血条 != null)
		{
			GameSaving.Instance.open2DHPBar = huamianshezhiSelect[25] == 0;
		}
		if (抗锯齿newRect != null)
		{
			GameSaving.Instance.atliasing = huamianshezhiSelect[26];
		}
		if (fxaaRect != null)
		{
			GameSaving.Instance.fxaa = huamianshezhiSelect[27];
		}
		if (隐藏伤害提示 != null)
		{
			GameSaving.Instance.hideAttriTip = huamianshezhiSelect[28] == 0;
		}
		if (npc显示距离 != null)
		{
			GameSaving.Instance.npcloadDis = huamianshezhiSelect[29];
		}
		if (skillKeyScale != null)
		{
			GameSaving.Instance.skillKeyScale = huamianshezhiSelect[30];
		}
		if (fontSize != null)
		{
			GameSaving.Instance.fontSize = huamianshezhiSelect[31];
		}
		if (closeChatBubble != null)
		{
			GameSaving.Instance.closeChatBubble = huamianshezhiSelect[32] == 0;
		}
		AppGame.Instance.SetPictureQuality(GameSaving.Instance.m_PictureQuality);
		SetResolution(GameSaving.Instance.m_PIX_VALUE);
		AppGame.Instance.SetScreenPercent();
		MySceneManager.Instance.SetTerrainGrassDesity(null, (float)GameSaving.Instance.m_grassDensity / 100f);
		DynamicResolutionHandler.SetDynamicResScaler(AppGame.Instance.GetDynamicResolutionScalePCT, DynamicResScalePolicyType.ReturnsPercentage);
		AppGame.Instance.SetUpscalingFilterFsr(GameSaving.Instance.atliasing != 0);
		AppGame.Instance.SetAntiAliasingFxaa(GameSaving.Instance.fxaa);
		GameSaving.Instance.SaveLocalFile();
		MPEventManager.Instance.AddNewEvent(MPETypes.SettingsChanged);
	}

	public void ResetHuamianshezhi()
	{
		GameSaving.Instance.GetDefaultFullScreenAndFbl();
		GameSaving.Instance.m_PictureQuality = Tools.GetPictureQualityByDevice();
		GameSaving.Instance.m_IsFullScreen = true;
		GameSaving.Instance.m_HuanJingGuangZheBi = Tools.GetDefaultAOByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_JieChuYinYing = Tools.GetDefaultCantactShadowByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_PingMuQuanJuGuangZhao = Tools.GetDefaultGIByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_YinYingZhiLiang = Tools.GetDefaultShadowQualityByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_KangJuChi = Tools.GetDefaultAntialiasingByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_VSync = Tools.GetDefaultVSyncByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_DLSS = Tools.GetDefaultDLSSByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_DynamicRes = Tools.GetDefaultDynamicResByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_OpenMagicCloth = Tools.GetDefaultOpenMagicClothByQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_LockFrameRate = Tools.GetDefaultLockFrameRate(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_LodDistance = Tools.GetDefaultLodDistance(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_VolumetricLight = Tools.GetDefaultVolumetricLight(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_SSS = Tools.GetDefaultSSS(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_TextureFilter = Tools.GetDefaultTextureFilter(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_MeshQuality = Tools.GetDefaultMeshQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_SSR = Tools.GetDefaultSSR(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_FogQuality = Tools.GetDefaultFogQuality(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_LoadMoreMap = Tools.GetDefaultLoadMoreMap(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.isCustom = false;
		GameSaving.Instance.m_screenPercentage = Tools.GetDefaultFenBianLv(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.m_grassDensity = Tools.GetDefaultGrassDensity(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.openShadow = Tools.GetDefaultShadowEnable(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.openDebug = false;
		GameSaving.Instance.open2DHPBar = Tools.GetDefault2DHpBarEnable(GameSaving.Instance.m_PictureQuality);
		GameSaving.Instance.atliasing = Tools.GetDefaultAntialiasingNew();
		GameSaving.Instance.fxaa = Tools.GetDefaultFXAA();
		GameSaving.Instance.hideAttriTip = false;
		GameSaving.Instance.npcloadDis = 0;
		GameSaving.Instance.skillKeyScale = 0;
		GameSaving.Instance.fontSize = 100;
		GameSaving.Instance.closeChatBubble = false;
		AppGame.Instance.SetPictureQuality(GameSaving.Instance.m_PictureQuality);
		SetResolution(GameSaving.Instance.m_PIX_VALUE);
		AppGame.Instance.SetScreenPercent();
		MySceneManager.Instance.SetTerrainGrassDesity(null, (float)GameSaving.Instance.m_grassDensity / 100f);
		DynamicResolutionHandler.SetDynamicResScaler(AppGame.Instance.GetDynamicResolutionScalePCT, DynamicResScalePolicyType.ReturnsPercentage);
		AppGame.Instance.SetUpscalingFilterFsr(GameSaving.Instance.atliasing != 0);
		AppGame.Instance.SetAntiAliasingFxaa(GameSaving.Instance.fxaa);
		GameSaving.Instance.SaveLocalFile();
		MPEventManager.Instance.AddNewEvent(MPETypes.SettingsChanged);
		OpenHuamianshezhi();
	}

	public void ResetChaoZuoshezhi()
	{
		GameSaving.Instance.m_ShuBiaoLingMingDu = Tools.GetDefaultShuBiaoLingMingDu();
		GameSaving.Instance.m_GuangBiaoSuDu = 50;
		GameSaving.Instance.m_ShiJiaoSuDu = 50;
		GameSaving.Instance.m_CameraMoveSpeed = 50;
		AppGame.Instance.m_LockCameraView = true;
		GameSaving.Instance.m_LockCameraView = false;
		AppGame.Instance.showRightTip = true;
		AppGame.Instance.showHeadIcon = false;
		AppGame.Instance.autoTalk = false;
		GameSaving.Instance.m_AutoSave = 0;
		GameSaving.Instance.IsNoCacheResource = true;
		AppGame.Instance.shoubingViewReverse_lr = false;
		AppGame.Instance.shoubingViewReverse_ud = false;
		AppGame.Instance.openBgm = true;
		AppGame.Instance.m_CameraLockSystem = true;
		GameSaving.Instance.autoPick = false;
		GameSaving.Instance.pressToSkipChat = true;
		GameSaving.Instance.lockView = 0;
		OpenChaoZuoSheZhi();
		if (MainView.instance != null)
		{
			MainView.instance?.m_MainKeyTip.OnRefresh();
		}
		if (m_TempLockCameraView)
		{
			WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: true);
			WorldManager.Instance?.m_PlayerVMFreeCamera?.SetFollowTarget(PlayerController.Instance.transform);
			WorldManager.Instance?.m_PlayerVMFreeCamera?.InitCameraDistance();
		}
		else
		{
			Camera.main.fieldOfView = 60f;
		}
		GameSaving.Instance.SaveLocalFile();
		if (MainView.instance != null)
		{
			MainView.instance?.m_MainKeyTip.OnRefresh();
		}
		if (!(MainView.instance == null))
		{
			return;
		}
		SingletonMonoBehaviour<AudioController>.Instance.AudioObjectPrefab.GetComponent<AudioSource>();
		if (openBgm)
		{
			if (!AudioController.ResumeMusic() && isJingjianghu == 0)
			{
				AudioController.PlayMusic("xiayizhanjianghu");
			}
			else if (!AudioController.ResumeMusic() && isJingjianghu == 1)
			{
				AudioController.PlayMusic("jingjianghu");
			}
		}
		else
		{
			AudioController.PauseMusic();
		}
	}

	private static bool IsSteamDeck()
	{
		if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized)
		{
			return SteamUtils.IsSteamRunningOnSteamDeck();
		}
		return false;
	}

	private static int[] GetResolution()
	{
		if (!Screen.resolutions.Any((Resolution res) => Mathf.Abs((float)res.width * 1f / (float)res.height - 1.6f) < 0.01f))
		{
			return new int[2] { 1280, 720 };
		}
		return new int[2] { 1280, 800 };
	}

	public static void SetResolution(int value)
	{
		if (IsSteamDeck())
		{
			int[] resolution = GetResolution();
			Screen.SetResolution(resolution[0], resolution[1], FullScreenMode.FullScreenWindow);
			return;
		}
		float num = (float)Screen.currentResolution.width / (float)Screen.currentResolution.height;
		int num2 = Screen.currentResolution.width;
		int num3 = Screen.currentResolution.height;
		switch (value)
		{
		case 5:
			num2 = 3840;
			num3 = 2160;
			break;
		case 4:
			num2 = 2560;
			num3 = 1440;
			break;
		case 3:
			num2 = 1920;
			num3 = 1080;
			break;
		case 2:
			num2 = 1600;
			num3 = 900;
			break;
		case 1:
			num2 = 1366;
			num3 = 768;
			break;
		case 0:
			num2 = 1280;
			num3 = 720;
			break;
		}
		float num4 = (float)num2 / (float)num3;
		if (Debuger.EnableLog)
		{
			Debuger.Log("thewidth:" + num2);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("theheight:" + num3);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("softradio:" + num4);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("hardradio:" + num);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Screen.currentResolution.width:" + Screen.currentResolution.width);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Screen.currentResolution.height:" + Screen.currentResolution.height);
		}
		if (GameSaving.Instance.m_IsFullScreen)
		{
			if ((double)num < (double)num4 - 0.02)
			{
				num2 = num3 * Screen.currentResolution.width / Screen.currentResolution.height;
			}
			else if ((double)num > (double)num4 + 0.02)
			{
				num3 = num2 * Screen.currentResolution.height / Screen.currentResolution.width;
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("thewidth:" + num2);
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("theheight:" + num3);
			}
		}
		Screen.SetResolution(num2, num3, GameSaving.Instance.m_IsFullScreen);
	}

	private void OpenXitongshezhi()
	{
		saveBtn.SetActivate(active: false);
		resetBtn.SetActivate(active: false);
		fanhuiyouxiBtn.SetActivate(active: true);
		duquchundangBtn.SetActivate(active: true);
		chunchujinduBtn.SetActivate(active: true);
		if (!AppGame.IsIOSTiShen)
		{
			yunzhanghaodengluBtn.SetActivate(active: true);
		}
		fanhuidenglujiemianBtn.SetActivate(active: true);
		tuichuyouxiBtn.SetActivate(active: true);
		caozuomoshiBtn.SetActivate(active: false);
		shoubingImg.SetActivate(active: false);
		fanhuiyouxiBtn.onClick.RemoveAllListeners();
		duquchundangBtn.onClick.RemoveAllListeners();
		chunchujinduBtn.onClick.RemoveAllListeners();
		yunzhanghaodengluBtn.onClick.RemoveAllListeners();
		fanhuidenglujiemianBtn.onClick.RemoveAllListeners();
		tuichuyouxiBtn.onClick.RemoveAllListeners();
		caozuomoshiBtn.onClick.RemoveAllListeners();
		fanhuiyouxiBtn.onClick.AddListener(OnFahuiyouxiBtn);
		duquchundangBtn.onClick.AddListener(OnDuquchundangBtn);
		chunchujinduBtn.onClick.AddListener(OnChunchujinduBtn);
		yunzhanghaodengluBtn.onClick.AddListener(OnYunzhanghaodengluBtn);
		fanhuidenglujiemianBtn.onClick.AddListener(OnFanhuidenglujiemianBtn);
		tuichuyouxiBtn.onClick.AddListener(OnTuichuyouxiBtn);
		caozuomoshiBtn.onClick.AddListener(OnCaoZuoMoShiBtn);
		if (hideXitongButtons)
		{
			HideXitongButtons();
		}
	}

	private void OpenShoubingShuoming()
	{
		saveBtn.SetActivate(active: false);
		resetBtn.SetActivate(active: false);
		fanhuiyouxiBtn.SetActivate(active: false);
		duquchundangBtn.SetActivate(active: false);
		chunchujinduBtn.SetActivate(active: false);
		yunzhanghaodengluBtn.SetActivate(active: false);
		fanhuidenglujiemianBtn.SetActivate(active: false);
		tuichuyouxiBtn.SetActivate(active: false);
		caozuomoshiBtn.SetActivate(active: false);
		shoubingImg.SetActivate(active: true);
	}

	private void OpenJiaoXue()
	{
		saveBtn.SetActivate(active: false);
		resetBtn.SetActivate(active: false);
		shoubingImg.SetActivate(active: false);
	}

	private void OnFahuiyouxiBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		OnClickClose();
	}

	private void OnDuquchundangBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		(MainUILayer.Instance.PushForm("FileView") as FileView).Show(isLoad: true);
	}

	private void OnChunchujinduBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		if (AppGame.Instance.IsSaveableNow())
		{
			FileView obj = MainUILayer.Instance.PushForm("FileView") as FileView;
			obj.Show(isLoad: false);
			obj.HasChecked();
		}
	}

	private void OnYunzhanghaodengluBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
		obj.ShowRegisloginPart();
		obj.m_Action = delegate
		{
		};
	}

	private void OnFanhuidenglujiemianBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		OnClickClose();
		SteamManager.startUpdateTime = Time.time + 10f;
		AppGame.Instance.BeginGame();
	}

	private void OnTuichuyouxiBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		AppGame.Instance.RequestExitGame();
	}

	private void OnCaoZuoMoShiBtn()
	{
		AudioController.PlayBtn("system_tongyongdj");
		MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QieHuanMoShiView, "QieHuanMoShiView");
	}

	private void OpenChaoZuoSheZhi()
	{
		m_TempLockCameraView = AppGame.Instance.m_LockCameraView;
		rightTip = AppGame.Instance.showRightTip;
		showHeadIcon = AppGame.Instance.showHeadIcon;
		autotalk = AppGame.Instance.autoTalk;
		bAutoSave = GameSaving.Instance.m_AutoSave == 1;
		bCache = GameSaving.Instance.m_bNoCache == 0;
		shoubingViewReverse_lr = AppGame.Instance.shoubingViewReverse_lr;
		shoubingViewReverse_ud = AppGame.Instance.shoubingViewReverse_ud;
		openBgm = AppGame.Instance.openBgm;
		cameraLock = AppGame.Instance.m_CameraLockSystem;
		isJingjianghu = AppGame.Instance.isJingjianghu;
		autoPick = GameSaving.Instance.autoPick;
		lockView = GameSaving.Instance.lockView == 1;
		pressToSkipChat = GameSaving.Instance.pressToSkipChat;
		saveBtn.SetActivate(active: true);
		shoubingImg.SetActivate(active: false);
		saveBtn.onClick.RemoveAllListeners();
		saveBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			SaveChaoZuoSheZhi();
			Tools.ShowItemUsedPop(LocalString.savesuccess);
		});
		resetBtn.SetActivate(active: true);
		resetBtn.onClick.RemoveAllListeners();
		resetBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			ResetChaoZuoshezhi();
			Tools.ShowItemUsedPop(LocalString.reset);
		});
		SetChaoZuoMoshi();
		SetCaoZuoTip();
		SetShuBiaoLingMingDu();
		SetAutoSave();
		SetCache();
		SetHeadIconTip();
		SetAutoTalkTip();
		SetCameraLockBtn();
		SetShoubingView_LR();
		SetShoubingView_UD();
		SetGuangBiaoSudu();
		SetShiJiaoSudu();
		SetCameraSpeedControl();
		SetBgm();
		SetAutoPickBtn();
		SetLockView();
		SetPressSkipChatBtn();
	}

	public void SetChaoZuoMoshi()
	{
		Button button = chaozuomoshi.FindChildCustom<Button>("leftbtn");
		Button button2 = chaozuomoshi.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = chaozuomoshi.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(chaozuomoshi);
		selectText.SetLocalText(m_TempLockCameraView ? LocalString.actionmode : LocalString.jingdianmode);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			if (AppGame.Instance.m_MobileTest)
			{
				Tools.ShowItemUsedPop(LocalString.cantswitch);
			}
			else
			{
				m_TempLockCameraView = !m_TempLockCameraView;
				selectText.SetLocalText(m_TempLockCameraView ? LocalString.actionmode : LocalString.jingdianmode);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			if (AppGame.Instance.m_MobileTest)
			{
				Tools.ShowItemUsedPop(LocalString.cantswitch);
			}
			else
			{
				m_TempLockCameraView = !m_TempLockCameraView;
				selectText.SetLocalText(m_TempLockCameraView ? LocalString.actionmode : LocalString.jingdianmode);
			}
		});
	}

	public void SetShuBiaoLingMingDu()
	{
		AddPointerComponent(lingmingdu);
		lingmingdu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(GameSaving.Instance.m_ShuBiaoLingMingDu.ToString());
		ShubiaoSlider.value = (float)GameSaving.Instance.m_ShuBiaoLingMingDu / 100f;
	}

	public void SetAutoSave()
	{
		Button button = autoSave.FindChildCustom<Button>("leftbtn");
		Button button2 = autoSave.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = autoSave.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(autoSave);
		selectText.SetLocalText(bAutoSave ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			bAutoSave = !bAutoSave;
			selectText.SetLocalText(bAutoSave ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			bAutoSave = !bAutoSave;
			selectText.SetLocalText(bAutoSave ? LocalString.open : LocalString.close);
		});
	}

	private void SetCache()
	{
		Button button = cache.FindChildCustom<Button>("leftbtn");
		Button button2 = cache.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = cache.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(cache);
		selectText.SetLocalText(bCache ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			bCache = !bCache;
			selectText.SetLocalText(bCache ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			bCache = !bCache;
			selectText.SetLocalText(bCache ? LocalString.open : LocalString.close);
		});
	}

	public void SetCaoZuoTip()
	{
		Button button = righttip.FindChildCustom<Button>("leftbtn");
		Button button2 = righttip.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = righttip.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(righttip);
		selectText.SetLocalText(rightTip ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			rightTip = !rightTip;
			selectText.SetLocalText(rightTip ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			rightTip = !rightTip;
			selectText.SetLocalText(rightTip ? LocalString.open : LocalString.close);
		});
	}

	public void SetHeadIconTip()
	{
		Button button = headIcon.FindChildCustom<Button>("leftbtn");
		Button button2 = headIcon.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = headIcon.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(headIcon);
		selectText.SetLocalText(showHeadIcon ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			showHeadIcon = !showHeadIcon;
			selectText.SetLocalText(showHeadIcon ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			showHeadIcon = !showHeadIcon;
			selectText.SetLocalText(showHeadIcon ? LocalString.open : LocalString.close);
		});
	}

	public void SetAutoTalkTip()
	{
		Button button = autoTalkTF.FindChildCustom<Button>("leftbtn");
		Button button2 = autoTalkTF.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = autoTalkTF.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(autoTalkTF);
		selectText.SetLocalText(autotalk ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			autotalk = !autotalk;
			selectText.SetLocalText(autotalk ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			autotalk = !autotalk;
			selectText.SetLocalText(autotalk ? LocalString.open : LocalString.close);
		});
		autoTalkTF.SetActivate(AppGame.Instance.autoTalk);
	}

	public void SetCameraLockBtn()
	{
		Button button = cameraLockBtn.FindChildCustom<Button>("leftbtn");
		Button button2 = cameraLockBtn.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = cameraLockBtn.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(cameraLockBtn);
		if (selectText != null)
		{
			selectText.SetLocalText(cameraLock ? LocalString.camerazuizong : LocalString.locktarget);
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			cameraLock = !cameraLock;
			if (selectText != null)
			{
				selectText.SetLocalText(cameraLock ? LocalString.camerazuizong : LocalString.locktarget);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			cameraLock = !cameraLock;
			if (selectText != null)
			{
				selectText.SetLocalText(cameraLock ? LocalString.camerazuizong : LocalString.locktarget);
			}
		});
	}

	public void SetAutoPickBtn()
	{
		Button button = autoPickBtn.FindChildCustom<Button>("leftbtn");
		Button button2 = autoPickBtn.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = autoPickBtn.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(autoPickBtn);
		if (selectText != null)
		{
			selectText.SetLocalText(autoPick ? LocalString.open : LocalString.close);
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			autoPick = !autoPick;
			if (selectText != null)
			{
				selectText.SetLocalText(autoPick ? LocalString.open : LocalString.close);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			autoPick = !autoPick;
			if (selectText != null)
			{
				selectText.SetLocalText(autoPick ? LocalString.open : LocalString.close);
			}
		});
	}

	public void SetPressSkipChatBtn()
	{
		Button button = pressToSkipChatBtn.FindChildCustom<Button>("leftbtn");
		Button button2 = pressToSkipChatBtn.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = pressToSkipChatBtn.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(pressToSkipChatBtn);
		if (selectText != null)
		{
			selectText.SetLocalText(pressToSkipChat ? LocalString.open : LocalString.close);
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			pressToSkipChat = !pressToSkipChat;
			if (selectText != null)
			{
				selectText.SetLocalText(pressToSkipChat ? LocalString.open : LocalString.close);
			}
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			pressToSkipChat = !pressToSkipChat;
			if (selectText != null)
			{
				selectText.SetLocalText(pressToSkipChat ? LocalString.open : LocalString.close);
			}
		});
	}

	private void SetShoubingView_LR()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			shoubingView_LR.SetActivate(active: false);
			return;
		}
		Button button = shoubingView_LR.FindChildCustom<Button>("leftbtn");
		Button button2 = shoubingView_LR.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = shoubingView_LR.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(shoubingView_LR);
		selectText.SetLocalText(shoubingViewReverse_lr ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			shoubingViewReverse_lr = !shoubingViewReverse_lr;
			selectText.SetLocalText(shoubingViewReverse_lr ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			shoubingViewReverse_lr = !shoubingViewReverse_lr;
			selectText.SetLocalText(shoubingViewReverse_lr ? LocalString.open : LocalString.close);
		});
	}

	private void SetShoubingView_UD()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			shoubingView_UD.SetActivate(active: false);
			return;
		}
		Button button = shoubingView_UD.FindChildCustom<Button>("leftbtn");
		Button button2 = shoubingView_UD.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = shoubingView_UD.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(shoubingView_UD);
		selectText.SetLocalText(shoubingViewReverse_ud ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			shoubingViewReverse_ud = !shoubingViewReverse_ud;
			selectText.SetLocalText(shoubingViewReverse_ud ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			shoubingViewReverse_ud = !shoubingViewReverse_ud;
			selectText.SetLocalText(shoubingViewReverse_ud ? LocalString.open : LocalString.close);
		});
	}

	private void SetBgm()
	{
		Button button = bgm.FindChildCustom<Button>("leftbtn");
		Button button2 = bgm.FindChildCustom<Button>("rightbtn");
		TextMeshProUGUI selectText = bgm.FindChildCustom<TextMeshProUGUI>("selectText");
		AddPointerComponent(bgm);
		selectText.SetLocalText(openBgm ? LocalString.open : LocalString.close);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			openBgm = !openBgm;
			selectText.SetLocalText(openBgm ? LocalString.open : LocalString.close);
		});
		button2.onClick.RemoveAllListeners();
		button2.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			openBgm = !openBgm;
			selectText.SetLocalText(openBgm ? LocalString.open : LocalString.close);
		});
	}

	private void SetGuangBiaoSudu()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			guangbiaosudu.SetActivate(active: false);
			return;
		}
		guangbiaosudu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(GameSaving.Instance.m_GuangBiaoSuDu.ToString());
		GuangbiaoSlider.value = (float)(GameSaving.Instance.m_GuangBiaoSuDu - 1) / 99f;
		AddPointerComponent(guangbiaosudu);
	}

	private void SetShiJiaoSudu()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			shijiaosudu.SetActivate(active: false);
			return;
		}
		shijiaosudu.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(GameSaving.Instance.m_ShiJiaoSuDu.ToString());
		ShijiaoSlider.value = (float)(GameSaving.Instance.m_ShiJiaoSuDu - 1) / 99f;
		AddPointerComponent(shijiaosudu);
	}

	private void SetCameraSpeedControl()
	{
		cameraLockMovingSpeed.FindChildCustom<TextMeshProUGUI>("currentvalue").SetLocalText(GameSaving.Instance.m_CameraMoveSpeed.ToString());
		CamerSpeedControl.value = (float)(GameSaving.Instance.m_CameraMoveSpeed - 1) / 99f;
		AddPointerComponent(cameraLockMovingSpeed);
	}

	private void SaveChaoZuoSheZhi()
	{
		GameSaving.Instance.m_ShuBiaoLingMingDu = (int)Mathf.Clamp(ShubiaoSlider.value * 100f, 0f, 100f);
		GameSaving.Instance.m_GuangBiaoSuDu = (int)Mathf.Clamp(GuangbiaoSlider.value * 99f + 1f, 1f, 100f);
		GameSaving.Instance.m_ShiJiaoSuDu = (int)Mathf.Clamp(ShijiaoSlider.value * 99f + 1f, 1f, 100f);
		GameSaving.Instance.m_CameraMoveSpeed = (int)Mathf.Clamp(CamerSpeedControl.value * 99f + 1f, 1f, 100f);
		AppGame.Instance.m_LockCameraView = m_TempLockCameraView;
		GameSaving.Instance.m_LockCameraView = m_TempLockCameraView;
		AppGame.Instance.showRightTip = rightTip;
		AppGame.Instance.showHeadIcon = showHeadIcon;
		AppGame.Instance.autoTalk = autotalk;
		GameSaving.Instance.m_AutoSave = (bAutoSave ? 1 : 0);
		GameSaving.Instance.IsNoCacheResource = !bCache;
		AppGame.Instance.shoubingViewReverse_lr = shoubingViewReverse_lr;
		AppGame.Instance.shoubingViewReverse_ud = shoubingViewReverse_ud;
		AppGame.Instance.openBgm = openBgm;
		AppGame.Instance.m_CameraLockSystem = cameraLock;
		GameSaving.Instance.autoPick = autoPick;
		GameSaving.Instance.lockView = (lockView ? 1 : 0);
		GameSaving.Instance.pressToSkipChat = pressToSkipChat;
		if (MainView.instance != null)
		{
			MainView.instance?.m_MainKeyTip.OnRefresh();
		}
		if (m_TempLockCameraView)
		{
			WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: true);
			WorldManager.Instance?.m_PlayerVMFreeCamera?.SetFollowTarget(PlayerController.Instance.transform);
			WorldManager.Instance?.m_PlayerVMFreeCamera?.InitCameraDistance();
		}
		else
		{
			Camera.main.fieldOfView = 60f;
		}
		GameSaving.Instance.SaveLocalFile();
		if (MainView.instance != null)
		{
			MainView.instance?.m_MainKeyTip.OnRefresh();
		}
		if (!(MainView.instance == null))
		{
			return;
		}
		SingletonMonoBehaviour<AudioController>.Instance.AudioObjectPrefab.GetComponent<AudioSource>();
		if (openBgm)
		{
			if (!AudioController.ResumeMusic() && isJingjianghu == 0)
			{
				AudioController.PlayMusic("xiayizhanjianghu");
			}
			else if (!AudioController.ResumeMusic() && isJingjianghu == 1)
			{
				AudioController.PlayMusic("jingjianghu");
			}
		}
		else
		{
			AudioController.PauseMusic();
		}
	}

	private void ResetChaoZuoSheZhi()
	{
		OpenChaoZuoSheZhi();
	}

	public void HideXitongButtons()
	{
		fanhuidenglujiemianBtn.SetActivate(active: false);
		chunchujinduBtn.SetActivate(active: false);
		fanhuidenglujiemianBtn.SetActivate(active: false);
		hideXitongButtons = true;
	}

	public void OpenMask()
	{
		m_Mask.SetActivate(active: true);
	}

	public void CloseMask()
	{
		m_Mask.SetActivate(active: false);
	}

	public void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	public override void Close()
	{
		base.Close();
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
		AudioController.PlayBtn("system_tongyongguan");
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SETTINGVIEWNEW;
	}
}
