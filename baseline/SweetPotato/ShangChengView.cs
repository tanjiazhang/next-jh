using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZenFulcrum.EmbeddedBrowser;

namespace SweetPotato;

public class ShangChengView : Form
{
	public static ShangChengView Instance;

	public RectTransform bgMask;

	public Button closeBtn;

	public RectTransform m_ToggleGroup;

	public RectTransform m_ToggleGroupPrefab;

	private List<RectTransform> m_CreatedToggleGroupPrefab = new List<RectTransform>();

	public RectTransform m_SubToggleGroup;

	public RectTransform m_SubToggleGroupPrefab;

	private List<RectTransform> m_CreatedSubToggleGroupPrefab = new List<RectTransform>();

	public RectTransform m_ListContent;

	public RectTransform m_ListPrefab;

	private List<ShangChengListItem> m_CreatedListPrefab = new List<ShangChengListItem>();

	public Button m_BuyButton;

	public Button m_ZhengSongBtn;

	public TextMeshProUGUI m_NameText;

	public TextMeshProUGUI m_DesText;

	public TextMeshProUGUI m_JiaGeText;

	public RectTransform m_ShiChuanGrid;

	public RectTransform m_ShiChuanGridPrefab;

	private List<ShangChengShiChuanSlot> m_CreatedShiChuanPrefab = new List<ShangChengShiChuanSlot>();

	public RectTransform m_YiYouYuLanGrid;

	public RectTransform m_YiYouYuLanPrefab;

	private List<RectTransform> m_CreatedYiYouYuLanPrefab = new List<RectTransform>();

	public Button m_HuiFuMoRenBtn;

	public Button m_BaoChunYuLanBtn;

	public RawImage m_RawImage;

	public RectTransform m_BrowserMask;

	public Browser m_Browser;

	public Button m_BrowserCloseBtn;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private ShangChengType m_CurrentSelectType;

	private ShangChengSubType m_CurrentSelectSubType;

	private ShangChengListItem m_SelectedItem;

	private ShangChengYuLanInfo m_SelectedShangChengYuLanInfo;

	private int m_PlayerOriginLayer;

	public float rotationSpeed = 10f;

	private bool isDragging;

	private float lastMouseX;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(OnClickClose);
		m_ToggleGroupPrefab.SetActivate(active: false);
		m_SubToggleGroupPrefab.SetActivate(active: false);
		m_ListPrefab.SetActivate(active: false);
		m_YiYouYuLanPrefab.SetActivate(active: false);
		m_ShiChuanGridPrefab.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_BuyButton.onClick.RemoveAllListeners();
		m_BuyButton.onClick.AddListener(OnBuyBtnClick);
		m_HuiFuMoRenBtn.onClick.RemoveAllListeners();
		m_HuiFuMoRenBtn.onClick.AddListener(HuiFuMoRenClick);
		m_BaoChunYuLanBtn.onClick.RemoveAllListeners();
		m_BaoChunYuLanBtn.onClick.AddListener(BaoChunYuLanClick);
		m_BrowserMask.SetActivate(active: false);
		m_Browser.LoadURL("blank", force: true);
		m_BrowserCloseBtn.onClick.AddListener(OnBrowserCloseBtn);
		Init();
	}

	public void Init()
	{
		List<string> list = new List<string>
		{
			"None",
			LocalString.title_wuqi,
			LocalString.shizhuang,
			LocalString.zuoqi,
			"DLC"
		};
		for (int i = 1; i <= 4; i++)
		{
			int index = i;
			RectTransform rectTransform = Object.Instantiate(m_ToggleGroupPrefab, m_ToggleGroup);
			rectTransform.SetActivate(active: true);
			rectTransform.FindChildCustom<TextMeshProUGUI>("Label").SetLocalText(list[i]);
			Toggle toggle = rectTransform.GetComponent<Toggle>();
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnTypeToggleClick(isOn, toggle, index);
			});
			if (list[i].Equals("DLC"))
			{
				toggle.interactable = false;
				toggle.transform.FindChildCustom<TextMeshProUGUI>("Label").color = Color.gray;
				toggle.onValueChanged.RemoveAllListeners();
			}
			m_CreatedToggleGroupPrefab.Add(rectTransform);
		}
		for (int num = 0; num <= 3; num++)
		{
			RectTransform rectTransform2 = Object.Instantiate(m_ShiChuanGridPrefab, m_ShiChuanGrid);
			rectTransform2.SetActivate(active: true);
			ShangChengShiChuanSlot component = rectTransform2.GetComponent<ShangChengShiChuanSlot>();
			component.SetData(null);
			m_CreatedShiChuanPrefab.Add(component);
		}
		if (Singleton<ShangChengManager>.Instance.m_SavedYuLan.Count <= 0)
		{
			Singleton<ShangChengManager>.Instance.m_SavedYuLan.Add(new ShangChengYuLanInfo());
		}
		RefreshYuLanBtns();
		SelectYuLanIndex(0);
		m_CreatedToggleGroupPrefab[0].GetComponent<Toggle>().SetIsOnWithoutNotify(value: false);
		m_CreatedToggleGroupPrefab[0].GetComponent<Toggle>().isOn = true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_PlayerOriginLayer = PlayerController.Instance.gameObject.layer;
		PlayerController.Instance.gameObject.layer = LayerManager.layerPlayer;
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE1);
		UnityHelper.SetPlayerLayer(PlayerController.Instance.gameObject);
		CameraStackingCompositing.m_NorRenderCamera.Add(PlayerFaceCamera.Instance.m_Camera);
		WorldManager.Instance.FreezeTime();
	}

	private void OnTypeToggleClick(bool isOn, Toggle toggle, int index)
	{
		TextMeshProUGUI textMeshProUGUI = toggle.transform.FindChildCustom<TextMeshProUGUI>("Label");
		Color color;
		if (!isOn)
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
			textMeshProUGUI.color = color;
			return;
		}
		ColorUtility.TryParseHtmlString("#141313", out color);
		textMeshProUGUI.color = color;
		m_CurrentSelectType = (ShangChengType)index;
		m_CreatedSubToggleGroupPrefab.ClearListGameObject();
		List<string> list = new List<string>();
		switch (m_CurrentSelectType)
		{
		case ShangChengType.Weapon:
		{
			list = LocalStringArray.WEAPON_DES.ToList();
			Toggle toggle3 = null;
			for (int num = 1; num <= 4; num++)
			{
				RectTransform rectTransform2 = Object.Instantiate(m_SubToggleGroupPrefab, m_SubToggleGroup);
				rectTransform2.SetActivate(active: true);
				TextMeshProUGUI textMeshProUGUI3 = rectTransform2.FindChildCustom<TextMeshProUGUI>("Label");
				textMeshProUGUI3.SetLocalText(list[num - 1]);
				ColorUtility.TryParseHtmlString("#b8b8b8", out color);
				textMeshProUGUI3.color = color;
				textMeshProUGUI3.fontSize = 26f;
				int subindex2 = num;
				Toggle subToggle2 = rectTransform2.GetComponent<Toggle>();
				if (toggle3 == null)
				{
					toggle3 = subToggle2;
				}
				subToggle2.SetIsOnWithoutNotify(value: false);
				subToggle2.onValueChanged.AddListener(delegate(bool isOn2)
				{
					OnSubToggleClick(isOn2, subToggle2, subindex2);
				});
				m_CreatedSubToggleGroupPrefab.Add(rectTransform2);
			}
			toggle3.isOn = true;
			PlayerFaceCamera.Instance.Show();
			m_RawImage.SetActivate(active: true);
			m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
			m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
			m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
			break;
		}
		case ShangChengType.ShiZhuang:
		{
			list = new List<string>
			{
				LocalString.hair,
				LocalString.body
			};
			Toggle toggle2 = null;
			for (int i = 50; i <= 51; i++)
			{
				RectTransform rectTransform = Object.Instantiate(m_SubToggleGroupPrefab, m_SubToggleGroup);
				rectTransform.SetActivate(active: true);
				TextMeshProUGUI textMeshProUGUI2 = rectTransform.FindChildCustom<TextMeshProUGUI>("Label");
				textMeshProUGUI2.SetLocalText(list[i - 50]);
				ColorUtility.TryParseHtmlString("#b8b8b8", out color);
				textMeshProUGUI2.color = color;
				textMeshProUGUI2.fontSize = 26f;
				int subindex = i;
				Toggle subToggle = rectTransform.GetComponent<Toggle>();
				if (toggle2 == null)
				{
					toggle2 = subToggle;
				}
				subToggle.SetIsOnWithoutNotify(value: false);
				subToggle.onValueChanged.AddListener(delegate(bool isOn2)
				{
					OnSubToggleClick(isOn2, subToggle, subindex);
				});
				m_CreatedSubToggleGroupPrefab.Add(rectTransform);
			}
			toggle2.isOn = true;
			PlayerFaceCamera.Instance.Show();
			m_RawImage.SetActivate(active: true);
			m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
			m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
			m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
			break;
		}
		case ShangChengType.ZuoQi:
			m_CurrentSelectSubType = ShangChengSubType.Ma;
			m_RawImage.SetActivate(active: false);
			PlayerFaceCamera.Instance.Hide();
			break;
		case ShangChengType.DLC:
			m_CurrentSelectSubType = ShangChengSubType.DLC_Detault;
			m_RawImage.SetActivate(active: false);
			PlayerFaceCamera.Instance.Hide();
			break;
		}
		if (m_CreatedSubToggleGroupPrefab.Count <= 0)
		{
			m_SubToggleGroup.SetActivate(active: false);
		}
		else
		{
			m_SubToggleGroup.SetActivate(active: true);
		}
		RefreshList();
		switch (m_CurrentSelectType)
		{
		case ShangChengType.ZuoQi:
			if (m_CreatedListPrefab.Count > 0)
			{
				SelectShangChengItem(m_CreatedListPrefab[0]);
			}
			break;
		case ShangChengType.Weapon:
		case ShangChengType.ShiZhuang:
		case ShangChengType.DLC:
			break;
		}
	}

	private void OnSubToggleClick(bool isOn, Toggle toggle, int index)
	{
		TextMeshProUGUI textMeshProUGUI = toggle.transform.FindChildCustom<TextMeshProUGUI>("Label");
		Color color;
		if (!isOn)
		{
			ColorUtility.TryParseHtmlString("#b8b8b8", out color);
			textMeshProUGUI.color = color;
			textMeshProUGUI.fontSize = 26f;
		}
		else
		{
			ColorUtility.TryParseHtmlString("#f7f3ee", out color);
			textMeshProUGUI.color = color;
			textMeshProUGUI.fontSize = 28f;
			m_CurrentSelectSubType = (ShangChengSubType)index;
			RefreshList();
		}
	}

	public void RefreshList()
	{
		m_CreatedListPrefab.ClearListGameObject();
		foreach (ShangChengPrototype item in (from e in ShangChengPrototype.GetByType((int)m_CurrentSelectType)
			where e.subtype == (int)m_CurrentSelectSubType
			select e).ToList())
		{
			RectTransform rectTransform = Object.Instantiate(m_ListPrefab, m_ListContent);
			rectTransform.SetActivate(active: true);
			ShangChengListItem component = rectTransform.GetComponent<ShangChengListItem>();
			component.SetData(item);
			m_CreatedListPrefab.Add(component);
		}
		SelectShangChengItem(null);
	}

	public void JustRefreshList()
	{
		foreach (ShangChengListItem item in m_CreatedListPrefab)
		{
			item.SetData(item.m_ShangChengPrototype);
		}
		RefreshSelectShangChengItem();
	}

	public void RefreshYuLanBtns()
	{
		m_CreatedYiYouYuLanPrefab.ClearListGameObject();
		foreach (ShangChengYuLanInfo item in Singleton<ShangChengManager>.Instance.m_SavedYuLan)
		{
			int index = Singleton<ShangChengManager>.Instance.m_SavedYuLan.IndexOf(item);
			RectTransform rectTransform = Object.Instantiate(m_YiYouYuLanPrefab, m_YiYouYuLanGrid);
			rectTransform.SetActivate(active: true);
			m_CreatedYiYouYuLanPrefab.Add(rectTransform);
			rectTransform.FindChildCustom<TextMeshProUGUI>("indextext").SetLocalText((index + 1).ToString());
			rectTransform.FindChildCustom<RectTransform>("select").SetActivate(active: false);
			rectTransform.FindChildCustom<RectTransform>("addbtn").SetActivate(active: false);
			rectTransform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				SelectYuLanIndex(index);
			};
		}
		if (Singleton<ShangChengManager>.Instance.m_SavedYuLan.Count < 4)
		{
			RectTransform rectTransform = Object.Instantiate(m_YiYouYuLanPrefab, m_YiYouYuLanGrid);
			rectTransform.SetActivate(active: true);
			m_CreatedYiYouYuLanPrefab.Add(rectTransform);
			rectTransform.FindChildCustom<TextMeshProUGUI>("indextext").SetLocalText("");
			rectTransform.FindChildCustom<RectTransform>("select").SetActivate(active: false);
			rectTransform.FindChildCustom<RectTransform>("addbtn").SetActivate(active: true);
			rectTransform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				Singleton<ShangChengManager>.Instance.m_SavedYuLan.Add(new ShangChengYuLanInfo());
				RefreshYuLanBtns();
				SelectYuLanIndex(Singleton<ShangChengManager>.Instance.m_SavedYuLan.Count - 1);
			};
		}
	}

	public void SelectShangChengItem(ShangChengListItem shangChengListItem)
	{
		if (m_SelectedItem != null)
		{
			m_SelectedItem.UnSelect();
		}
		m_SelectedItem = shangChengListItem;
		if (m_SelectedItem == null)
		{
			RefreshSelectShangChengItem();
			return;
		}
		m_SelectedItem.Select();
		switch (shangChengListItem.m_ShangChengPrototype.type)
		{
		case 1:
			m_CreatedShiChuanPrefab[0].SetData(shangChengListItem.m_ShangChengPrototype);
			SetPlayerApperarance(shangChengListItem.m_ShangChengPrototype);
			break;
		case 2:
			if (shangChengListItem.m_ShangChengPrototype.subtype == 50)
			{
				m_CreatedShiChuanPrefab[1].SetData(shangChengListItem.m_ShangChengPrototype);
				SetPlayerApperarance(shangChengListItem.m_ShangChengPrototype);
			}
			else if (shangChengListItem.m_ShangChengPrototype.subtype == 51)
			{
				m_CreatedShiChuanPrefab[2].SetData(shangChengListItem.m_ShangChengPrototype);
				SetPlayerApperarance(shangChengListItem.m_ShangChengPrototype);
			}
			break;
		case 3:
			m_CreatedShiChuanPrefab[3].SetData(shangChengListItem.m_ShangChengPrototype);
			PlayerFaceCamera.Instance.ShowMa(shangChengListItem.m_ShangChengPrototype.value1, delegate
			{
				m_RawImage.SetActivate(active: true);
				m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
				m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
				m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
			});
			break;
		}
		RefreshSelectShangChengItem();
	}

	public void RefreshSelectShangChengItem()
	{
		if (m_SelectedItem == null)
		{
			m_ZhengSongBtn.SetActivate(active: false);
			m_NameText.SetLocalText("");
			m_DesText.SetLocalText("");
			m_JiaGeText.SetActivate(active: false);
			m_BuyButton.SetActivate(active: false);
			return;
		}
		m_ZhengSongBtn.SetActivate(active: true);
		ShangChengPrototype shangChengPrototype = m_SelectedItem.m_ShangChengPrototype;
		m_NameText.SetLocalText(Tools.GetQualityDes(shangChengPrototype.quality, Stringlang.GetStr(shangChengPrototype.name)));
		m_DesText.SetLocalText(Stringlang.GetStr(shangChengPrototype.des));
		m_JiaGeText.SetLocalText(shangChengPrototype.price.ToString());
		m_JiaGeText.SetActivate(active: true);
		m_BuyButton.SetActivate(active: true);
		if (Singleton<ShangChengManager>.Instance.IsUnLock(shangChengPrototype.id))
		{
			m_JiaGeText.SetActivate(active: false);
			m_BuyButton.SetActivate(active: false);
		}
	}

	private void OnBuyBtnClick()
	{
		if (!(m_SelectedItem == null))
		{
			if (!Singleton<ShangChengManager>.Instance.IsUnLock(m_SelectedItem.m_ShangChengPrototype.id))
			{
				Singleton<ShangChengManager>.Instance.BuyShangChengItem(m_SelectedItem.m_ShangChengPrototype.id, OnButResultCallback);
			}
			RefreshSelectShangChengItem();
		}
	}

	private void HuiFuMoRenClick()
	{
		if (m_SelectedShangChengYuLanInfo != null)
		{
			RefreshYuLanSlot();
			PlayerController.Instance.ApplyShiZhuang();
		}
	}

	private void BaoChunYuLanClick()
	{
		if (m_SelectedShangChengYuLanInfo == null)
		{
			return;
		}
		int weaponShangChengId = m_CreatedShiChuanPrefab[0].GetShangChengProtetypeID();
		int toufaShangChengId = m_CreatedShiChuanPrefab[1].GetShangChengProtetypeID();
		int shentiShangChengId = m_CreatedShiChuanPrefab[2].GetShangChengProtetypeID();
		int zuoqiShangChengId = m_CreatedShiChuanPrefab[3].GetShangChengProtetypeID();
		if (weaponShangChengId > 0 && !Singleton<ShangChengManager>.Instance.IsUnLock(weaponShangChengId))
		{
			MessageBox.Instance.Show(LocalString.needoutline, delegate
			{
				Singleton<ShangChengManager>.Instance.BuyShangChengItem(weaponShangChengId, OnButResultCallback);
			});
			return;
		}
		if (toufaShangChengId > 0 && !Singleton<ShangChengManager>.Instance.IsUnLock(toufaShangChengId))
		{
			MessageBox.Instance.Show(LocalString.needoutline2, delegate
			{
				Singleton<ShangChengManager>.Instance.BuyShangChengItem(toufaShangChengId, OnButResultCallback);
			});
			return;
		}
		if (shentiShangChengId > 0 && !Singleton<ShangChengManager>.Instance.IsUnLock(shentiShangChengId))
		{
			MessageBox.Instance.Show(LocalString.needoutline3, delegate
			{
				Singleton<ShangChengManager>.Instance.BuyShangChengItem(shentiShangChengId, OnButResultCallback);
			});
			return;
		}
		if (zuoqiShangChengId > 0 && !Singleton<ShangChengManager>.Instance.IsUnLock(zuoqiShangChengId))
		{
			MessageBox.Instance.Show(LocalString.needoutline4, delegate
			{
				Singleton<ShangChengManager>.Instance.BuyShangChengItem(zuoqiShangChengId, OnButResultCallback);
			});
			return;
		}
		m_SelectedShangChengYuLanInfo.weaponShangChengId = weaponShangChengId;
		m_SelectedShangChengYuLanInfo.toufaShangChengId = toufaShangChengId;
		m_SelectedShangChengYuLanInfo.shentiShangChengId = shentiShangChengId;
		m_SelectedShangChengYuLanInfo.zuoqiShangChengId = zuoqiShangChengId;
		Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo = (ShangChengYuLanInfo)Tools.DeepClone(m_SelectedShangChengYuLanInfo);
		RefreshYuLanSlot();
		PlayerController.Instance.ApplyShiZhuang();
	}

	private void RefreshYuLanSlot()
	{
		int index = Singleton<ShangChengManager>.Instance.m_SavedYuLan.IndexOf(m_SelectedShangChengYuLanInfo);
		SelectYuLanIndex(index);
	}

	private void SelectYuLanIndex(int index)
	{
		ShangChengYuLanInfo shangChengYuLanInfo = Singleton<ShangChengManager>.Instance.m_SavedYuLan[index];
		ShangChengPrototype infoById = ShangChengPrototype.GetInfoById(shangChengYuLanInfo.weaponShangChengId);
		m_CreatedShiChuanPrefab[0].SetData(infoById);
		infoById = ShangChengPrototype.GetInfoById(shangChengYuLanInfo.toufaShangChengId);
		m_CreatedShiChuanPrefab[1].SetData(infoById);
		infoById = ShangChengPrototype.GetInfoById(shangChengYuLanInfo.shentiShangChengId);
		m_CreatedShiChuanPrefab[2].SetData(infoById);
		infoById = ShangChengPrototype.GetInfoById(shangChengYuLanInfo.zuoqiShangChengId);
		m_CreatedShiChuanPrefab[3].SetData(infoById);
		m_SelectedShangChengYuLanInfo = shangChengYuLanInfo;
		for (int i = 0; i < m_CreatedYiYouYuLanPrefab.Count; i++)
		{
			m_CreatedYiYouYuLanPrefab[i].FindChildCustom<RectTransform>("select").SetActivate(active: false);
		}
		m_CreatedYiYouYuLanPrefab[index].FindChildCustom<RectTransform>("select").SetActivate(active: true);
		ShowPlayerAppearance(shangChengYuLanInfo);
	}

	private void ShowPlayerAppearance(ShangChengYuLanInfo shangChengYuLanInfo)
	{
		SetPlayerApperarance(shangChengYuLanInfo.weaponShangChengId, ShangChengType.Weapon);
	}

	private void SetPlayerApperarance(int shangChengPrototypeId, ShangChengType shangChengType)
	{
		ShangChengPrototype infoById = ShangChengPrototype.GetInfoById(shangChengPrototypeId);
		if (infoById != null)
		{
			SetPlayerApperarance(infoById);
		}
		else if (shangChengType == ShangChengType.Weapon)
		{
			PlayerController.Instance.ResetWeaponAppearance();
		}
	}

	private void SetPlayerApperarance(ShangChengPrototype shangChengPrototype)
	{
		PlayerController.Instance.SetShiZhuangShiChuan(shangChengPrototype);
	}

	public void OnButResultCallback()
	{
		RefreshList();
	}

	public void OpenBrowser(string url)
	{
		m_BrowserMask.SetActivate(active: true);
		m_Browser.SetActivate(active: true);
		m_Browser.LoadURL(url, force: true);
	}

	private void OnBrowserCloseBtn()
	{
		m_BrowserMask.SetActivate(active: false);
		CheckOrderInfoAndGetUserInfoAndRefreshList();
	}

	private void CheckUrlAndRefreshUserInfo()
	{
		if (m_Browser.Url.Contains("www.baidu.com"))
		{
			m_Browser.LoadURL("blank", force: true);
			CheckOrderInfoAndGetUserInfoAndRefreshList();
		}
	}

	private void CheckOrderInfoAndGetUserInfoAndRefreshList()
	{
		UploadFile.QueryOrderInfo(delegate
		{
			UploadFile.GetUserInfo(delegate
			{
				JustRefreshList();
			});
		});
	}

	protected override void OnClose()
	{
		base.OnClose();
		PlayerController.Instance.gameObject.layer = m_PlayerOriginLayer;
		Transform[] componentsInChildren = PlayerController.Instance.gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = m_PlayerOriginLayer;
		}
		CameraStackingCompositing.m_NorRenderCamera.Remove(PlayerFaceCamera.Instance.m_Camera);
		PlayerController.Instance.ClearShiZhuangShiChuan();
		PlayerController.Instance.ApplyShiZhuang();
		WorldManager.Instance.UnFreezeTime();
	}

	public void OnClickClose()
	{
		AudioController.PlayBtn("system_tongyongguan");
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
		PlayerFaceCamera.Instance.ClearModels();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ShangCheng;
	}

	public new void Update()
	{
		if (m_Browser.gameObject.activeInHierarchy && m_Browser.Url.Contains("www.baidu.com"))
		{
			m_BrowserMask.SetActivate(active: false);
			CheckUrlAndRefreshUserInfo();
		}
		if (Input.GetMouseButtonDown(0))
		{
			AppGame.ScreenPointToLocalPointInRectangle(m_RawImage.rectTransform, Input.mousePosition, out var localPoint);
			if (m_RawImage.rectTransform.rect.Contains(localPoint))
			{
				isDragging = true;
				lastMouseX = Input.mousePosition.x;
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			isDragging = false;
		}
		if (isDragging)
		{
			float num = Input.mousePosition.x - lastMouseX;
			lastMouseX = Input.mousePosition.x;
			PlayerFaceCamera.Instance.m_CurrentLookObj.transform.Rotate(Vector3.up, (0f - num) * rotationSpeed * Time.unscaledDeltaTime);
		}
		AppGame.ScreenPointToLocalPointInRectangle(m_RawImage.rectTransform, Input.mousePosition, out var localPoint2);
		if (m_RawImage.rectTransform.rect.Contains(localPoint2))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			PlayerFaceCamera.Instance.targetOGSize = Mathf.Clamp(PlayerFaceCamera.Instance.targetOGSize - axis * 1f, 0.5f, 0.75f);
		}
	}
}
