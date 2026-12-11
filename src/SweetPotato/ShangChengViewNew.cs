using System;
using System.Collections.Generic;
using System.Linq;
using ProceduralWorlds.HDRPTOD;
using TMPro;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace SweetPotato;

public class ShangChengViewNew : Form
{
	public enum ShangChengViewNewToggleType
	{
		None = -1,
		ShiZhuang,
		ZuoQi,
		ChengHao,
		JiHuoMa,
		JiNengTeXiao,
		WuqiTeXiao,
		QingGong,
		PCFree
	}

	public static ShangChengViewNew Instance;

	public RectTransform bgMask;

	public Button closeBtn;

	public RectTransform root;

	public Toggle m_ShiZhuangToggle;

	public Toggle m_ZuoQiToggle;

	public Toggle m_ChengHaoToggle;

	public Toggle m_JiHuoMaToggle;

	public Toggle m_JiNengTeXiaoToggle;

	public Toggle m_WuqiTeXiaoToggle;

	public Toggle m_QingGongToggle;

	public Toggle m_PCFuLiToggle;

	public List<Sprite> selectSprites;

	public List<Sprite> unselectSprites;

	public RectTransform m_shizhuangpanel;

	public RectTransform m_zhuoqipanel;

	public RectTransform m_chenghaopanel;

	public RectTransform m_jihuomapanel;

	public RectTransform m_jinengtexiaomapanel;

	public RectTransform m_wuqitexiaomapanel;

	public RectTransform m_qinggongpanel;

	public Button m_dengluzhanghaobtn;

	public Button m_qiehuanzhanghaobtn;

	public TextMeshProUGUI m_dangqianzhanghaotext;

	public RectTransform m_appheadicon;

	public ScrollRect m_ScrollRect;

	public RectTransform m_ScrollRectItemPrefab;

	public ScrollRect m_ScrollRectForSuit;

	public RectTransform m_ScrollRectItemPrefabForSuit;

	public RectTransform m_itemContent;

	public List<Sprite> sprites;

	private List<RectTransform> m_CreatedScrollRectItemPrefab = new List<RectTransform>();

	private List<RectTransform> m_CreatedScrollRectItemPrefabForMobileSuit = new List<RectTransform>();

	public List<Sprite> m_ListItemBg = new List<Sprite>();

	public TMP_InputField m_jihuomainput;

	public Button m_jihuobtn;

	public RawImage m_RawImage;

	public GameObject backgroundGO;

	public Button m_chuandaibtn;

	public Button m_chuandaiallbtn;

	public TextMeshProUGUI m_chuandaitxt;

	public TextMeshProUGUI scrollTip;

	public RectTransform select;

	public RectTransform selectPrefab;

	private ShangChengViewNewToggleType m_CurToggleType;

	private ShangChengViewNewScrollItem m_CurSelectedItem;

	private bool m_Init;

	private int m_PlayerOriginLayer;

	private bool isDragging;

	private float lastMouseX;

	private float touchDistance;

	private Vector2 initPos = new Vector2(580f, -156f);

	private Vector2 initScrollPos = new Vector2(557f, -717f);

	private Vector2 wuqiPos = new Vector2(580f, -185f);

	private Vector2 wuqiScrollPos = new Vector2(557f, -747f);

	private List<string> wuqiSelect;

	public Vector3 rotateCenter = Vector3.zero;

	private List<Toggle> toggles;

	private int weapnTypeIndex;

	private List<ItemPrototype> showJiNengTeXiaoItems = new List<ItemPrototype>();

	private bool isEnterScroll;

	private List<string> datas = new List<string>();

	private GameObject sunObj;

	private ItemStorage PlayerStorage => WorldManager.Instance.m_PlayerEntity.m_itemStorage;

	protected override void Awake()
	{
		base.Awake();
		wuqiSelect = new List<string>
		{
			LocalString.title_all,
			LocalString.sword,
			LocalString.knife,
			LocalString.spear,
			LocalString.fist
		};
		Init();
		toggles = new List<Toggle> { m_ShiZhuangToggle, m_ZuoQiToggle, m_ChengHaoToggle, m_JiHuoMaToggle, m_JiNengTeXiaoToggle, m_WuqiTeXiaoToggle, m_QingGongToggle, m_PCFuLiToggle };
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int i = 0; i < toggles.Count; i++)
		{
			if (!(toggles[i] == null))
			{
				toggles[i].transform.FindChildCustom<Image>("icon").sprite = unselectSprites[i];
				TextMeshProUGUI componentInChildren = toggles[i].GetComponentInChildren<TextMeshProUGUI>();
				Graphic[] componentsInChildren = toggles[i].GetComponentsInChildren<Graphic>(includeInactive: false);
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				componentInChildren.color = color;
				Graphic[] array = componentsInChildren;
				foreach (Graphic obj in array)
				{
					Color color2 = obj.color;
					color2.a = 0.7f;
					obj.color = color2;
				}
			}
		}
	}

	private void Init()
	{
		if (!m_Init)
		{
			m_Init = true;
			Instance = this;
			m_ScrollRectItemPrefab.SetActivate(active: false);
			closeBtn.onClick.AddListener(OnClickClose);
			m_dengluzhanghaobtn.onClick.AddListener(OnDengLuZhangHaoBtnClick);
			m_qiehuanzhanghaobtn.onClick.AddListener(OnOnQieHuanZhangHaoBtnClick);
			m_jihuobtn.onClick.AddListener(OnJiHuoBtnClick);
			m_chuandaibtn.onClick.AddListener(OnChuanDaiBtnClick);
			m_chuandaiallbtn.onClick.AddListener(OnChuanDaiAllBtnClick);
			m_shizhuangpanel.SetActivate(active: false);
			m_zhuoqipanel.SetActivate(active: false);
			m_chenghaopanel.SetActivate(active: false);
			m_jihuomapanel.SetActivate(active: false);
			m_qinggongpanel.SetActivate(active: false);
			m_ShiZhuangToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_ShiZhuangToggle, ShangChengViewNewToggleType.ShiZhuang, 0);
			});
			m_ZuoQiToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_ZuoQiToggle, ShangChengViewNewToggleType.ZuoQi, 1);
			});
			m_ChengHaoToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_ChengHaoToggle, ShangChengViewNewToggleType.ChengHao, 2);
			});
			m_JiHuoMaToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_JiHuoMaToggle, ShangChengViewNewToggleType.JiHuoMa, 3);
			});
			m_JiNengTeXiaoToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_JiNengTeXiaoToggle, ShangChengViewNewToggleType.JiNengTeXiao, 4);
			});
			m_WuqiTeXiaoToggle.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_WuqiTeXiaoToggle, ShangChengViewNewToggleType.WuqiTeXiao, 5);
			});
			m_QingGongToggle?.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_QingGongToggle, ShangChengViewNewToggleType.QingGong, 6);
			});
			m_PCFuLiToggle?.onValueChanged.AddListener(delegate(bool ison)
			{
				OnToggleChange(ison, m_PCFuLiToggle, ShangChengViewNewToggleType.PCFree, 7);
			});
		}
	}

	protected override void Update()
	{
		base.Update();
		float num = 0f;
		if (WorldManager.Instance.useMouse)
		{
			if (Input.GetMouseButtonDown(1))
			{
				AppGame.ScreenPointToLocalPointInRectangle(m_RawImage.rectTransform, Input.mousePosition, out var localPoint);
				if (m_RawImage.rectTransform.rect.Contains(localPoint))
				{
					isDragging = true;
					lastMouseX = Input.mousePosition.x;
				}
			}
			if (Input.GetMouseButtonUp(1))
			{
				isDragging = false;
			}
			if (isDragging)
			{
				num = Input.mousePosition.x - lastMouseX;
				lastMouseX = Input.mousePosition.x;
			}
		}
		if (num != 0f)
		{
			PlayerFaceCamera.Instance.m_CurrentLookObj.transform.Rotate(Vector3.up, (0f - num) * 30f * Time.unscaledDeltaTime, Space.World);
		}
		AppGame.ScreenPointToLocalPointInRectangle(m_RawImage.rectTransform, Input.mousePosition, out var localPoint2);
		if (m_RawImage.rectTransform.rect.Contains(localPoint2))
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			PlayerFaceCamera.Instance.targetOGSize = Mathf.Clamp(PlayerFaceCamera.Instance.targetOGSize - axis * 1f, 0.5f, 0.75f);
			PlayerFaceCamera.Instance.targetFOV = Mathf.Clamp(PlayerFaceCamera.Instance.targetFOV - axis * 10f, 50f, 90f);
		}
		if (m_ScrollRect.gameObject.activeSelf)
		{
			AppGame.ScreenPointToLocalPointInRectangle(m_ScrollRect.transform as RectTransform, Input.mousePosition, out var localPoint3);
			isEnterScroll = (m_ScrollRect.transform as RectTransform).rect.Contains(localPoint3);
		}
		else if (m_ScrollRectForSuit != null && m_ScrollRectForSuit.gameObject.activeSelf)
		{
			AppGame.ScreenPointToLocalPointInRectangle(m_ScrollRectForSuit.transform as RectTransform, Input.mousePosition, out var localPoint4);
			isEnterScroll = (m_ScrollRectForSuit.transform as RectTransform).rect.Contains(localPoint4);
		}
		if (Input.mouseScrollDelta.y != 0f && !isEnterScroll)
		{
			PlayerFaceCamera.Instance.fill += Input.mouseScrollDelta.y / (float)PlayerFaceCamera.Instance.lerpSpeed;
			PlayerFaceCamera.Instance.fill = Math.Clamp(PlayerFaceCamera.Instance.fill, 0f, 1f);
			PlayerFaceCamera.Instance.OnLerpPos();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Init();
		m_CurToggleType = ShangChengViewNewToggleType.ShiZhuang;
		m_ShiZhuangToggle.isOn = true;
		Refresh();
		m_PlayerOriginLayer = PlayerController.Instance.gameObject.layer;
		PlayerController.Instance.gameObject.layer = LayerManager.layerPlayer;
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE1);
		UnityHelper.SetPlayerLayer(PlayerController.Instance.gameObject);
		CameraStackingCompositing.m_NorRenderCamera.Add(PlayerFaceCamera.Instance.m_Camera);
		PlayerFaceCamera.Instance.lookMa = false;
		PlayerFaceCamera.Instance.lookTexiao = false;
		PlayerFaceCamera.Instance.fill = 0f;
		PlayerFaceCamera.Instance.OnLerpPos();
		uint lightLayer = 1u;
		Tools.HDRPLightToURPLight(base.gameObject, lightLayer);
	}

	public void Refresh()
	{
		RefreshList();
		RefreshAccountStatus();
	}

	public void RefreshList()
	{
		PlayerFaceCamera.Instance.lookMa = false;
		PlayerFaceCamera.Instance.lookTexiao = false;
		m_ScrollRectForSuit.SetActivate(active: false);
		m_ScrollRect.SetActivate(active: true);
		if (m_CurToggleType == ShangChengViewNewToggleType.ShiZhuang)
		{
			ShowPanel(m_shizhuangpanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				RefreshShiZhuangList();
			}
			PlayerFaceCamera.Instance.lookMa = false;
			PlayerFaceCamera.Instance.RevertPos();
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.ZuoQi)
		{
			ShowPanel(m_zhuoqipanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				RefreshZuoQiList();
			}
			PlayerFaceCamera.Instance.lookMa = true;
			PlayerFaceCamera.Instance.RevertPos();
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.ChengHao)
		{
			ShowPanel(m_chenghaopanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				RefreshChengHaoList();
			}
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.JiHuoMa)
		{
			OpenJihuama();
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.JiNengTeXiao)
		{
			ShowPanel(m_jinengtexiaomapanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				RefreshJiNengTeXiaoList();
			}
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.WuqiTeXiao)
		{
			ShowPanel(m_wuqitexiaomapanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				SetSelectData();
			}
			PlayerFaceCamera.Instance.lookTexiao = true;
			PlayerFaceCamera.Instance.RevertPos();
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.QingGong)
		{
			ShowPanel(m_qinggongpanel);
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshList_ForMoible();
			}
			else
			{
				RefreshQingGongList();
			}
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.PCFree)
		{
			ShowPanel(null);
			RefreshFreeList();
		}
	}

	public void OpenJihuama()
	{
		ShowRoot(isShow: false);
		ShowPanel(m_jihuomapanel);
		RefreshJiHuoMaList();
	}

	public void HideJihuoma()
	{
		m_jihuomapanel.SetActivate(active: false);
	}

	public void ShowRoot(bool isShow = true)
	{
		root.SetActivate(isShow);
		if (isShow)
		{
			m_CurToggleType = ShangChengViewNewToggleType.ShiZhuang;
		}
	}

	private void RefreshList_ForMoible()
	{
		m_ScrollRectForSuit.SetActivate(active: true);
		m_ScrollRect.SetActivate(active: false);
		select.SetActivate(active: false);
		if (datas.Count == 0)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				foreach (KeyValuePair<string, long> item2 in DLC_Prototype_Mobile.mTemplateListForName)
				{
					string str = Stringlang.GetStr(item2.Value);
					if (!datas.Contains(str))
					{
						if (item2.Key.Equals("1"))
						{
							datas.Insert(0, str);
						}
						else if (item2.Key.Equals("2"))
						{
							datas.Insert(1, str);
						}
						else
						{
							datas.Add(str);
						}
					}
				}
			}
			else
			{
				foreach (KeyValuePair<string, long> item3 in DLC_Prototype.mTemplateListForName)
				{
					string str2 = Stringlang.GetStr(item3.Value);
					if (!datas.Contains(str2))
					{
						if (item3.Key.Equals("1"))
						{
							datas.Insert(0, str2);
						}
						else if (item3.Key.Equals("2"))
						{
							datas.Insert(1, str2);
						}
						else
						{
							datas.Add(str2);
						}
					}
				}
			}
		}
		int count = datas.Count;
		for (int i = m_CreatedScrollRectItemPrefabForMobileSuit.Count; i < count; i++)
		{
			RectTransform item = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefabForSuit, m_ScrollRectItemPrefabForSuit.parent);
			m_CreatedScrollRectItemPrefabForMobileSuit.Add(item);
		}
		Button button = null;
		for (int j = 0; j < m_CreatedScrollRectItemPrefabForMobileSuit.Count; j++)
		{
			RectTransform rect = m_CreatedScrollRectItemPrefabForMobileSuit[j];
			if (!ContentHasItem(j))
			{
				rect.SetActivate(active: false);
				continue;
			}
			Button button2 = rect.FindChildCustom<Button>();
			button2.onClick.RemoveAllListeners();
			int j2 = j;
			if (j < count)
			{
				rect.SetActivate(active: true);
				button2.transform.FindChildCustom<TextMeshProUGUI>().SetLocalText(datas[j].Trim());
				button2.onClick.AddListener(delegate
				{
					OnClickButton(button2, j2, rect);
					LayoutRebuilder.ForceRebuildLayoutImmediate(m_ScrollRectForSuit.content);
				});
				if (button == null)
				{
					button = button2;
				}
			}
			else
			{
				rect.SetActivate(active: false);
			}
		}
		if ((bool)button)
		{
			button.onClick?.Invoke();
		}
		else
		{
			foreach (RectTransform item4 in m_CreatedScrollRectItemPrefab)
			{
				item4.SetActivate(active: false);
			}
			m_CurSelectedItem = null;
			m_shizhuangpanel.SetActivate(active: false);
			m_zhuoqipanel.SetActivate(active: false);
			m_chenghaopanel.SetActivate(active: false);
			m_jinengtexiaomapanel.SetActivate(active: false);
			m_wuqitexiaomapanel.SetActivate(active: false);
			m_qinggongpanel.SetActivate(active: false);
			m_RawImage.SetActivate(active: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_ScrollRectForSuit.content);
	}

	private bool ContentHasItem(int index)
	{
		List<long> list = new List<long>();
		switch (index)
		{
		case 0:
			list = (AppGame.Instance.m_MobileTest ? DLC_Prototype_Mobile.mTemplateListByDLCId["1"] : DLC_Prototype.mTemplateListByDLCId["1"]);
			break;
		case 1:
			list = (AppGame.Instance.m_MobileTest ? DLC_Prototype_Mobile.mTemplateListByDLCId["2"] : DLC_Prototype.mTemplateListByDLCId["2"]);
			break;
		default:
		{
			int num = index - 2;
			if (AppGame.Instance.m_MobileTest)
			{
				foreach (KeyValuePair<string, List<long>> item in DLC_Prototype_Mobile.mTemplateListByDLCId)
				{
					if (!item.Key.Equals("1") && !item.Key.Equals("2"))
					{
						if (num == 0)
						{
							list = item.Value;
							break;
						}
						num--;
					}
				}
				break;
			}
			foreach (KeyValuePair<string, List<long>> item2 in DLC_Prototype.mTemplateListByDLCId)
			{
				if (!item2.Key.Equals("1") && !item2.Key.Equals("2"))
				{
					if (num == 0)
					{
						list = item2.Value;
						break;
					}
					num--;
				}
			}
			break;
		}
		}
		if (list.Count == 0)
		{
			return false;
		}
		if (m_CurToggleType == ShangChengViewNewToggleType.ShiZhuang)
		{
			foreach (KeyValuePair<long, ItemPrototype> shiZhuang in ItemPrototype.m_ShiZhuangList)
			{
				if (list.Contains(shiZhuang.Key) && IsNeedShow(shiZhuang.Value))
				{
					return true;
				}
			}
		}
		if (m_CurToggleType == ShangChengViewNewToggleType.ZuoQi)
		{
			ItemMaPrototype itemMaPrototype = null;
			foreach (KeyValuePair<long, ItemPrototype> zuoQi in ItemPrototype.m_ZuoQiList)
			{
				if (int.TryParse(zuoQi.Value.miscvalue1, out var result))
				{
					itemMaPrototype = ItemMaPrototype.GetInfoById(result);
					if (itemMaPrototype != null && itemMaPrototype.shangchengnotshow == 1)
					{
						continue;
					}
				}
				if (list.Contains(zuoQi.Key) && IsNeedShow(zuoQi.Value))
				{
					return true;
				}
			}
		}
		if (m_CurToggleType == ShangChengViewNewToggleType.ChengHao)
		{
			foreach (KeyValuePair<long, ItemPrototype> chengHao in ItemPrototype.m_ChengHaoList)
			{
				if (list.Contains(chengHao.Key) && IsNeedShow(chengHao.Value))
				{
					return true;
				}
			}
		}
		if (m_CurToggleType == ShangChengViewNewToggleType.JiNengTeXiao)
		{
			foreach (KeyValuePair<long, ItemPrototype> jiNengTeXiao in ItemPrototype.m_JiNengTeXiaoList)
			{
				if (list.Contains(jiNengTeXiao.Key) && IsNeedShow(jiNengTeXiao.Value))
				{
					return true;
				}
			}
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.WuqiTeXiao)
		{
			foreach (KeyValuePair<long, ItemPrototype> wuqiTeXiao in ItemPrototype.m_WuqiTeXiaoList)
			{
				if (list.Contains(wuqiTeXiao.Key))
				{
					return true;
				}
			}
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.QingGong)
		{
			foreach (KeyValuePair<long, ItemPrototype> qingGongAnim in ItemPrototype.m_QingGongAnimList)
			{
				if (list.Contains(qingGongAnim.Key) && IsNeedShow(qingGongAnim.Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnClickButton(Button button, int index, RectTransform rect)
	{
		List<ItemPrototype> list = new List<ItemPrototype>();
		List<long> list2 = new List<long>();
		switch (index)
		{
		case 0:
			list2 = (AppGame.Instance.m_MobileTest ? DLC_Prototype_Mobile.mTemplateListByDLCId["1"] : DLC_Prototype.mTemplateListByDLCId["1"]);
			break;
		case 1:
			list2 = (AppGame.Instance.m_MobileTest ? DLC_Prototype_Mobile.mTemplateListByDLCId["2"] : DLC_Prototype.mTemplateListByDLCId["2"]);
			break;
		default:
		{
			int num = index - 2;
			if (AppGame.Instance.m_MobileTest)
			{
				foreach (KeyValuePair<string, List<long>> item in DLC_Prototype_Mobile.mTemplateListByDLCId)
				{
					if (!item.Key.Equals("1") && !item.Key.Equals("2"))
					{
						if (num == 0)
						{
							list2 = item.Value;
							break;
						}
						num--;
					}
				}
				break;
			}
			foreach (KeyValuePair<string, List<long>> item2 in DLC_Prototype.mTemplateListByDLCId)
			{
				if (!item2.Key.Equals("1") && !item2.Key.Equals("2"))
				{
					if (num == 0)
					{
						list2 = item2.Value;
						break;
					}
					num--;
				}
			}
			break;
		}
		}
		m_itemContent.GetComponent<GridLayoutGroup>().padding.top = 27;
		if (m_CurToggleType == ShangChengViewNewToggleType.ShiZhuang)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList != null)
			{
				string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
				List<long> list3 = new List<long>();
				string[] array = modelItemList;
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						list3.Add(result);
					}
				}
				foreach (KeyValuePair<long, ItemPrototype> shiZhuang in ItemPrototype.m_ShiZhuangList)
				{
					if (list3.Contains(shiZhuang.Key) && list2.Contains(shiZhuang.Key) && IsNeedShow(shiZhuang.Value))
					{
						list.Add(shiZhuang.Value);
					}
				}
			}
			RefreshShiZhuangList(list);
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.ZuoQi)
		{
			foreach (KeyValuePair<long, ItemPrototype> zuoQi in ItemPrototype.m_ZuoQiList)
			{
				if (int.TryParse(zuoQi.Value.miscvalue1, out var result2))
				{
					ItemMaPrototype infoById = ItemMaPrototype.GetInfoById(result2);
					if (infoById != null && infoById.shangchengnotshow == 1)
					{
						continue;
					}
				}
				if (list2.Contains(zuoQi.Key) && IsNeedShow(zuoQi.Value))
				{
					list.Add(zuoQi.Value);
				}
			}
			RefreshZuoQiList(list);
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.ChengHao)
		{
			foreach (KeyValuePair<long, ItemPrototype> chengHao in ItemPrototype.m_ChengHaoList)
			{
				if (list2.Contains(chengHao.Key) && IsNeedShow(chengHao.Value))
				{
					list.Add(chengHao.Value);
				}
			}
			RefreshChengHaoList(list);
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.JiNengTeXiao)
		{
			foreach (KeyValuePair<long, ItemPrototype> jiNengTeXiao in ItemPrototype.m_JiNengTeXiaoList)
			{
				if (list2.Contains(jiNengTeXiao.Key) && IsNeedShow(jiNengTeXiao.Value))
				{
					list.Add(jiNengTeXiao.Value);
				}
			}
			RefreshJiNengTeXiaoList(list);
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.WuqiTeXiao)
		{
			foreach (KeyValuePair<long, ItemPrototype> wuqiTeXiao in ItemPrototype.m_WuqiTeXiaoList)
			{
				if (list2.Contains(wuqiTeXiao.Key))
				{
					list.Add(wuqiTeXiao.Value);
				}
			}
			m_itemContent.GetComponent<GridLayoutGroup>().padding.top = 72;
			select.SetActivate(active: true);
			SetSelectDataForMobile(list);
			select.transform.SetParent(m_itemContent);
			select.SetAsFirstSibling();
		}
		else if (m_CurToggleType == ShangChengViewNewToggleType.QingGong)
		{
			foreach (KeyValuePair<long, ItemPrototype> qingGongAnim in ItemPrototype.m_QingGongAnimList)
			{
				if (list2.Contains(qingGongAnim.Key) && IsNeedShow(qingGongAnim.Value))
				{
					list.Add(qingGongAnim.Value);
				}
			}
			RefreshQingGongList(list);
		}
		for (int j = 0; j < m_CreatedScrollRectItemPrefabForMobileSuit.Count; j++)
		{
			m_CreatedScrollRectItemPrefabForMobileSuit[j].FindChildCustom<Button>().image.sprite = sprites[1];
		}
		button.image.sprite = sprites[0];
		m_itemContent.SetSiblingIndex(index + 2);
		ShangChengViewNewScrollItem shangChengViewNewScrollItem = m_itemContent.GetComponentsInChildren<ShangChengViewNewScrollItem>(includeInactive: false).FirstOrDefault();
		if ((bool)shangChengViewNewScrollItem)
		{
			shangChengViewNewScrollItem.OnClick();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_ScrollRectForSuit.content);
	}

	private void RefreshShiZhuangList(List<ItemPrototype> itemPrototypes = null)
	{
		if (itemPrototypes == null)
		{
			itemPrototypes = new List<ItemPrototype>();
			if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList != null)
			{
				string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
				List<long> list = new List<long>();
				string[] array = modelItemList;
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						list.Add(result);
					}
				}
				foreach (KeyValuePair<long, ItemPrototype> shiZhuang in ItemPrototype.m_ShiZhuangList)
				{
					if (list.Contains(shiZhuang.Value.itemId) && IsNeedShow(shiZhuang.Value) && DLC_Prototype.allItems.Contains(shiZhuang.Key))
					{
						itemPrototypes.Add(shiZhuang.Value);
					}
				}
			}
		}
		while (itemPrototypes.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int j = 0; j < itemPrototypes.Count; j++)
		{
			ItemPrototype itemPrototype = itemPrototypes[j];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[j].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			component.SetActivate(active: true);
			component.SetData(itemPrototype, 0);
			component.onClickAction = OnListItemSelect;
			bool flag = PlayerStorage.IsItemEquiped(itemPrototype.itemId, ItemStorage.ItemSlot.SlotEquipmentShiZhuang);
			if (CheckItemActivate(component.itemProxy))
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
			}
			else
			{
				component.Lock();
			}
			if (!flag)
			{
				component.UnUse();
			}
		}
		for (int k = itemPrototypes.Count; k < m_CreatedScrollRectItemPrefab.Count; k++)
		{
			m_CreatedScrollRectItemPrefab[k].SetActivate(active: false);
		}
	}

	private void RefreshZuoQiList(List<ItemPrototype> itemPrototypes = null)
	{
		if (itemPrototypes == null)
		{
			itemPrototypes = new List<ItemPrototype>();
			foreach (KeyValuePair<long, ItemPrototype> zuoQi in ItemPrototype.m_ZuoQiList)
			{
				if (int.TryParse(zuoQi.Value.miscvalue1, out var result))
				{
					ItemMaPrototype infoById = ItemMaPrototype.GetInfoById(result);
					if (infoById != null && infoById.shangchengnotshow == 1)
					{
						continue;
					}
				}
				if (IsNeedShow(zuoQi.Value) && DLC_Prototype.allItems.Contains(zuoQi.Key))
				{
					itemPrototypes.Add(zuoQi.Value);
				}
			}
		}
		while (itemPrototypes.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < itemPrototypes.Count; i++)
		{
			ItemPrototype itemPrototype = itemPrototypes[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			component.SetData(itemPrototype, 1);
			component.SetActivate(active: true);
			component.onClickAction = OnListItemSelect;
			bool flag = PlayerStorage.IsItemEquiped(itemPrototype.itemId, ItemStorage.ItemSlot.SlotEquipmentMa);
			if (CheckItemActivate(component.itemProxy))
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
			}
			else
			{
				component.Lock();
			}
			if (!flag)
			{
				component.UnUse();
			}
		}
		for (int j = itemPrototypes.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
	}

	private void RefreshChengHaoList(List<ItemPrototype> itemPrototypes = null)
	{
		if (itemPrototypes == null)
		{
			itemPrototypes = new List<ItemPrototype>();
			foreach (KeyValuePair<long, ItemPrototype> chengHao in ItemPrototype.m_ChengHaoList)
			{
				if (IsNeedShow(chengHao.Value) && DLC_Prototype.allItems.Contains(chengHao.Key))
				{
					itemPrototypes.Add(chengHao.Value);
				}
			}
		}
		while (itemPrototypes.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < itemPrototypes.Count; i++)
		{
			ItemPrototype itemPrototype = itemPrototypes[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			component.SetData(itemPrototype, 2);
			component.SetActivate(active: true);
			component.onClickAction = OnListItemSelect;
			bool flag = PlayerStorage.IsItemEquiped(itemPrototype.itemId, ItemStorage.ItemSlot.SlotEquipmentChengHao);
			if (CheckItemActivate(component.itemProxy))
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
			}
			else
			{
				component.Lock();
			}
			if (!flag)
			{
				component.UnUse();
			}
		}
		for (int j = itemPrototypes.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
	}

	private void RefreshJiHuoMaList()
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			MessageBox.Instance.Show(LocalString.xianlogin, delegate
			{
				OnDengLuZhangHaoBtnClick();
			}, confirmBtnOnly: true);
		}
	}

	private void RefreshJiNengTeXiaoList(List<ItemPrototype> itemPrototypes = null)
	{
		if (itemPrototypes == null)
		{
			itemPrototypes = new List<ItemPrototype>();
			foreach (KeyValuePair<long, ItemPrototype> jiNengTeXiao in ItemPrototype.m_JiNengTeXiaoList)
			{
				if (IsNeedShow(jiNengTeXiao.Value) && DLC_Prototype.allItems.Contains(jiNengTeXiao.Key))
				{
					itemPrototypes.Add(jiNengTeXiao.Value);
				}
			}
		}
		m_RawImage.SetActivate(active: false);
		showJiNengTeXiaoItems = itemPrototypes;
		while (itemPrototypes.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < itemPrototypes.Count; i++)
		{
			ItemPrototype data = itemPrototypes[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			component.SetActivate(active: true);
			component.SetData(data, 4);
			component.onClickAction = OnListItemSelect;
			bool num = IsHaveItem(component.itemProxy);
			bool flag = WorldManager.Instance.IsItemSpellSfxEnabed(component.itemProxy);
			if (num)
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
			}
			else
			{
				component.Lock();
			}
			if (!flag)
			{
				component.UnUse();
			}
		}
		for (int j = itemPrototypes.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
	}

	private void RefreshWuqiTeXiaoListForMobile(int type, List<ItemPrototype> prop)
	{
		List<ItemPrototype> list = new List<ItemPrototype>();
		foreach (ItemPrototype item in prop)
		{
			if ((IsNeedShow(item) && type == 0) || item.subType == type + 1)
			{
				list.Add(item);
			}
		}
		m_RawImage.SetActivate(active: true);
		while (list.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_itemContent);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < list.Count; i++)
		{
			ItemPrototype data = list[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_itemContent);
			component.SetActivate(active: true);
			component.SetData(data, 5);
			component.onClickAction = OnListItemSelect;
			bool num = IsHaveItemNew(component.itemProxy);
			bool flag = WorldManager.Instance.IsItemWeaponSfxEnabed(component.itemProxy);
			if (num)
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
				else
				{
					component.UnUse();
				}
			}
			else
			{
				component.Lock();
				component.UnUse();
			}
		}
		for (int j = list.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
		RectTransform rectTransform2 = m_CreatedScrollRectItemPrefab.FirstOrDefault();
		if ((bool)rectTransform2 && rectTransform2.gameObject.activeSelf)
		{
			m_wuqitexiaomapanel.SetActivate(active: true);
			m_RawImage.SetActivate(active: true);
			rectTransform2.GetComponent<ShangChengViewNewScrollItem>().OnClick();
		}
		else
		{
			m_wuqitexiaomapanel.SetActivate(active: false);
			m_RawImage.SetActivate(active: false);
		}
	}

	private void RefreshWuqiTeXiaoList(int type)
	{
		List<ItemPrototype> list = new List<ItemPrototype>();
		foreach (KeyValuePair<long, ItemPrototype> wuqiTeXiao in ItemPrototype.m_WuqiTeXiaoList)
		{
			if ((IsNeedShow(wuqiTeXiao.Value) && type == 0) || (wuqiTeXiao.Value.subType == type + 1 && DLC_Prototype.allItems.Contains(wuqiTeXiao.Key)))
			{
				list.Add(wuqiTeXiao.Value);
			}
		}
		m_RawImage.SetActivate(active: true);
		while (list.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < list.Count; i++)
		{
			ItemPrototype data = list[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(m_ScrollRect.content);
			component.SetActivate(active: true);
			component.SetData(data, 5);
			component.onClickAction = OnListItemSelect;
			bool num = IsHaveItemNew(component.itemProxy);
			bool flag = WorldManager.Instance.IsItemWeaponSfxEnabed(component.itemProxy);
			if (num)
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
				else
				{
					component.UnUse();
				}
			}
			else
			{
				component.Lock();
				component.UnUse();
			}
		}
		for (int j = list.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			RectTransform rectTransform2 = m_CreatedScrollRectItemPrefab.FirstOrDefault();
			if ((bool)rectTransform2 && rectTransform2.gameObject.activeSelf)
			{
				rectTransform2.GetComponent<ShangChengViewNewScrollItem>().OnClick();
			}
		}
	}

	private void RefreshQingGongList(List<ItemPrototype> itemPrototypes = null)
	{
		if (itemPrototypes == null)
		{
			itemPrototypes = new List<ItemPrototype>();
			foreach (KeyValuePair<long, ItemPrototype> qingGongAnim in ItemPrototype.m_QingGongAnimList)
			{
				if (IsNeedShow(qingGongAnim.Value) && DLC_Prototype.allItems.Contains(qingGongAnim.Key))
				{
					itemPrototypes.Add(qingGongAnim.Value);
				}
			}
		}
		m_RawImage.SetActivate(active: false);
		while (itemPrototypes.Count > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		for (int i = 0; i < itemPrototypes.Count; i++)
		{
			ItemPrototype data = itemPrototypes[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
			component.SetActivate(active: true);
			component.SetData(data, 6);
			component.onClickAction = OnListItemSelect;
			bool num = CheckItemActivate(component.itemProxy);
			bool flag = WorldManager.Instance.IsQingGongAnimEquiped(component.itemProxy);
			if (num)
			{
				component.UnLock();
				if (flag)
				{
					component.Use();
				}
				else
				{
					component.UnUse();
				}
			}
			else
			{
				component.Lock();
				component.UnUse();
			}
		}
		for (int j = itemPrototypes.Count; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
	}

	private void RefreshFreeList()
	{
		Dictionary<int, List<ItemPrototype>> dictionary = new Dictionary<int, List<ItemPrototype>>();
		List<long> list = DLC_Prototype.mTemplateListByDLCId["1"];
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList != null)
		{
			dictionary.Add(0, new List<ItemPrototype>());
			string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
			List<long> list2 = new List<long>();
			string[] array = modelItemList;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					list2.Add(result);
				}
			}
			foreach (KeyValuePair<long, ItemPrototype> shiZhuang in ItemPrototype.m_ShiZhuangList)
			{
				if (list.Contains(shiZhuang.Key) && list2.Contains(shiZhuang.Key) && IsNeedShow(shiZhuang.Value))
				{
					dictionary[0].Add(shiZhuang.Value);
				}
			}
		}
		dictionary.Add(1, new List<ItemPrototype>());
		foreach (KeyValuePair<long, ItemPrototype> zuoQi in ItemPrototype.m_ZuoQiList)
		{
			if (int.TryParse(zuoQi.Value.miscvalue1, out var result2))
			{
				ItemMaPrototype infoById = ItemMaPrototype.GetInfoById(result2);
				if (infoById != null && infoById.shangchengnotshow == 1)
				{
					continue;
				}
			}
			if (list.Contains(zuoQi.Key) && IsNeedShow(zuoQi.Value))
			{
				dictionary[1].Add(zuoQi.Value);
			}
		}
		dictionary.Add(2, new List<ItemPrototype>());
		foreach (KeyValuePair<long, ItemPrototype> chengHao in ItemPrototype.m_ChengHaoList)
		{
			if (list.Contains(chengHao.Key) && IsNeedShow(chengHao.Value))
			{
				dictionary[2].Add(chengHao.Value);
			}
		}
		dictionary.Add(4, new List<ItemPrototype>());
		foreach (KeyValuePair<long, ItemPrototype> jiNengTeXiao in ItemPrototype.m_JiNengTeXiaoList)
		{
			if (list.Contains(jiNengTeXiao.Key) && IsNeedShow(jiNengTeXiao.Value))
			{
				dictionary[4].Add(jiNengTeXiao.Value);
			}
		}
		dictionary.Add(5, new List<ItemPrototype>());
		foreach (KeyValuePair<long, ItemPrototype> wuqiTeXiao in ItemPrototype.m_WuqiTeXiaoList)
		{
			if (list.Contains(wuqiTeXiao.Key) && IsNeedShow(wuqiTeXiao.Value))
			{
				dictionary[5].Add(wuqiTeXiao.Value);
			}
		}
		dictionary.Add(6, new List<ItemPrototype>());
		foreach (KeyValuePair<long, ItemPrototype> qingGongAnim in ItemPrototype.m_QingGongAnimList)
		{
			if (list.Contains(qingGongAnim.Key) && IsNeedShow(qingGongAnim.Value))
			{
				dictionary[6].Add(qingGongAnim.Value);
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, List<ItemPrototype>> item in dictionary)
		{
			num += item.Value.Count();
		}
		while (num > m_CreatedScrollRectItemPrefab.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ScrollRectItemPrefab, m_ScrollRect.content);
			rectTransform.SetActivate(active: true);
			m_CreatedScrollRectItemPrefab.Add(rectTransform);
		}
		int num2 = 0;
		foreach (KeyValuePair<int, List<ItemPrototype>> item2 in dictionary)
		{
			foreach (ItemPrototype item3 in item2.Value)
			{
				ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[num2].GetComponent<ShangChengViewNewScrollItem>();
				component.transform.SetParent(AppGame.Instance.m_MobileTest ? m_itemContent : m_ScrollRect.content);
				component.SetActivate(active: true);
				component.SetData(item3, item2.Key);
				component.onClickAction = OnListItemSelect;
				bool flag = false;
				bool flag2 = false;
				switch ((ShangChengViewNewToggleType)item2.Key)
				{
				case ShangChengViewNewToggleType.ShiZhuang:
					flag = CheckItemActivate(component.itemProxy);
					flag2 = PlayerStorage.IsItemEquiped(item3.itemId, ItemStorage.ItemSlot.SlotEquipmentShiZhuang);
					break;
				case ShangChengViewNewToggleType.ZuoQi:
					flag = CheckItemActivate(component.itemProxy);
					flag2 = PlayerStorage.IsItemEquiped(item3.itemId, ItemStorage.ItemSlot.SlotEquipmentMa);
					break;
				case ShangChengViewNewToggleType.ChengHao:
					flag = CheckItemActivate(component.itemProxy);
					flag2 = PlayerStorage.IsItemEquiped(item3.itemId, ItemStorage.ItemSlot.SlotEquipmentChengHao);
					break;
				case ShangChengViewNewToggleType.JiNengTeXiao:
					flag = IsHaveItem(component.itemProxy);
					flag2 = WorldManager.Instance.IsItemSpellSfxEnabed(component.itemProxy);
					break;
				case ShangChengViewNewToggleType.WuqiTeXiao:
					flag = IsHaveItemNew(component.itemProxy);
					flag2 = WorldManager.Instance.IsItemWeaponSfxEnabed(component.itemProxy);
					break;
				case ShangChengViewNewToggleType.QingGong:
					flag = CheckItemActivate(component.itemProxy);
					flag2 = WorldManager.Instance.IsQingGongAnimEquiped(component.itemProxy);
					break;
				}
				if (flag)
				{
					component.UnLock();
					if (flag2)
					{
						component.Use();
					}
				}
				else
				{
					component.Lock();
				}
				if (!flag2)
				{
					component.UnUse();
				}
				num2++;
			}
		}
		for (int j = num; j < m_CreatedScrollRectItemPrefab.Count; j++)
		{
			m_CreatedScrollRectItemPrefab[j].SetActivate(active: false);
		}
	}

	private void RefreshCurList()
	{
		ShangChengViewNewScrollItem shangChengViewNewScrollItem = null;
		foreach (RectTransform item in m_CreatedScrollRectItemPrefab)
		{
			if (item.gameObject.activeInHierarchy)
			{
				shangChengViewNewScrollItem = item.GetComponent<ShangChengViewNewScrollItem>();
				if (IsScrollItemEnabled(shangChengViewNewScrollItem))
				{
					shangChengViewNewScrollItem.Use();
				}
				else
				{
					shangChengViewNewScrollItem.UnUse();
				}
			}
		}
	}

	private bool IsScrollItemEnabled(ShangChengViewNewScrollItem item)
	{
		bool result = false;
		switch ((ShangChengViewNewToggleType)item.ShangChengType)
		{
		case ShangChengViewNewToggleType.ShiZhuang:
			result = PlayerStorage.IsItemEquiped(item._Data.itemId, ItemStorage.ItemSlot.SlotEquipmentShiZhuang);
			break;
		case ShangChengViewNewToggleType.ZuoQi:
			result = PlayerStorage.IsItemEquiped(item._Data.itemId, ItemStorage.ItemSlot.SlotEquipmentMa);
			break;
		case ShangChengViewNewToggleType.ChengHao:
			result = PlayerStorage.IsItemEquiped(item._Data.itemId, ItemStorage.ItemSlot.SlotEquipmentChengHao);
			break;
		case ShangChengViewNewToggleType.JiNengTeXiao:
			result = WorldManager.Instance.IsItemSpellSfxEnabed(item.itemProxy);
			break;
		case ShangChengViewNewToggleType.WuqiTeXiao:
			result = WorldManager.Instance.IsItemWeaponSfxEnabed(item.itemProxy);
			break;
		case ShangChengViewNewToggleType.QingGong:
			result = WorldManager.Instance.IsQingGongAnimEquiped(item.itemProxy);
			break;
		}
		return result;
	}

	private void SetSelectDataForMobile(List<ItemPrototype> props)
	{
		List<string> data = new List<string>();
		data = wuqiSelect.ToList();
		int num = data.Count - select.childCount;
		for (int i = 0; i < num; i++)
		{
			UnityEngine.Object.Instantiate(selectPrefab.gameObject, select);
		}
		for (int j = 0; j < select.childCount; j++)
		{
			int index = j;
			Transform child = select.GetChild(j);
			if (j < data.Count)
			{
				child.SetActivate(active: true);
				child.GetChildComponentRecursively<TextMeshProUGUI>("Text").SetLocalText(data[j]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					RefreshColor(index, data.Count);
					RefreshWuqiTeXiaoListForMobile(index, props);
				};
			}
			else
			{
				child.SetActivate(active: false);
			}
		}
		select.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private void SetSelectData()
	{
		List<string> data = new List<string>();
		data = wuqiSelect.ToList();
		if (data.Count > select.childCount)
		{
			int num = data.Count - select.childCount;
			for (int i = 0; i < num; i++)
			{
				UnityEngine.Object.Instantiate(selectPrefab.gameObject, select);
			}
			for (int j = 0; j < select.childCount; j++)
			{
				int index = j;
				Transform child = select.GetChild(j);
				child.SetActivate(active: true);
				child.GetChildComponentRecursively<TextMeshProUGUI>("Text").SetLocalText(data[j]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					RefreshColor(index, data.Count);
					RefreshWuqiTeXiaoList(index);
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < select.childCount; num2++)
			{
				int index2 = num2;
				Transform child2 = select.GetChild(num2);
				if (num2 < data.Count)
				{
					child2.SetActivate(active: true);
					child2.GetChildComponentRecursively<TextMeshProUGUI>("Text").SetLocalText(data[num2]);
					child2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
					{
						RefreshColor(index2, data.Count);
						RefreshWuqiTeXiaoList(index2);
					};
				}
				else
				{
					child2.SetActivate(active: false);
				}
			}
		}
		select.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private void RefreshColor(int index, int length)
	{
		for (int i = 0; i < length; i++)
		{
			TextMeshProUGUI childComponentRecursively = select.GetChild(i).GetChildComponentRecursively<TextMeshProUGUI>("Text");
			Color color;
			if (index == i)
			{
				ColorUtility.TryParseHtmlString("#eab458", out color);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#888585", out color);
			}
			childComponentRecursively.color = color;
		}
	}

	private void SetScrollTipPos(bool isWuqiTeXiao = false)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			return;
		}
		if (!isWuqiTeXiao)
		{
			if (scrollTip != null)
			{
				scrollTip.GetComponent<RectTransform>().anchoredPosition = initPos;
			}
			m_ScrollRect.GetComponent<RectTransform>().anchoredPosition = initScrollPos;
		}
		else
		{
			if (scrollTip != null)
			{
				scrollTip.GetComponent<RectTransform>().anchoredPosition = wuqiPos;
			}
			m_ScrollRect.GetComponent<RectTransform>().anchoredPosition = wuqiScrollPos;
		}
		select.SetActivate(isWuqiTeXiao);
	}

	private void OnListItemSelect(ShangChengViewNewScrollItem obj)
	{
		if (m_CurSelectedItem != null)
		{
			m_CurSelectedItem.UnSelect();
		}
		m_CurSelectedItem = obj;
		m_CurSelectedItem.Select();
		ShangChengViewNewToggleType shangChengViewNewToggleType = m_CurToggleType;
		if (shangChengViewNewToggleType == ShangChengViewNewToggleType.PCFree)
		{
			PlayerFaceCamera.Instance.lookMa = false;
			PlayerFaceCamera.Instance.lookTexiao = false;
			shangChengViewNewToggleType = (ShangChengViewNewToggleType)obj.ShangChengType;
			RectTransform willShowPanel = null;
			switch (shangChengViewNewToggleType)
			{
			case ShangChengViewNewToggleType.ShiZhuang:
				willShowPanel = m_shizhuangpanel;
				PlayerFaceCamera.Instance.RevertPos();
				break;
			case ShangChengViewNewToggleType.ZuoQi:
				willShowPanel = m_zhuoqipanel;
				PlayerFaceCamera.Instance.lookMa = true;
				PlayerFaceCamera.Instance.RevertPos();
				break;
			case ShangChengViewNewToggleType.ChengHao:
				willShowPanel = m_chenghaopanel;
				break;
			case ShangChengViewNewToggleType.JiNengTeXiao:
				willShowPanel = m_jinengtexiaomapanel;
				break;
			case ShangChengViewNewToggleType.WuqiTeXiao:
				willShowPanel = m_wuqitexiaomapanel;
				PlayerFaceCamera.Instance.lookTexiao = true;
				PlayerFaceCamera.Instance.RevertPos();
				break;
			case ShangChengViewNewToggleType.QingGong:
				willShowPanel = m_qinggongpanel;
				break;
			}
			ShowPanel(willShowPanel);
		}
		switch (shangChengViewNewToggleType)
		{
		case ShangChengViewNewToggleType.ShiZhuang:
			RefreshShiZhuangSelectItem();
			break;
		case ShangChengViewNewToggleType.ZuoQi:
			RefreshZuoQiSelectItem();
			break;
		case ShangChengViewNewToggleType.ChengHao:
			RefreshChengHaoSelectItem();
			break;
		case ShangChengViewNewToggleType.JiHuoMa:
			m_RawImage.SetActivate(active: false);
			m_chuandaibtn.SetActivate(active: false);
			break;
		case ShangChengViewNewToggleType.JiNengTeXiao:
			RefreshJiNengTeXiaoSelectItem();
			break;
		case ShangChengViewNewToggleType.WuqiTeXiao:
			RefreshWuqiTeXiaoSelectItem();
			break;
		case ShangChengViewNewToggleType.QingGong:
			RefreshQingGongSelectItem();
			break;
		}
	}

	public void RefreshShiZhuangSelectItem()
	{
		if (!(m_CurSelectedItem == null))
		{
			TextMeshProUGUI text = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("titletext");
			TextMeshProUGUI text2 = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
			TextMeshProUGUI text3 = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
			TextMeshProUGUI text4 = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("destext");
			TextMeshProUGUI text5 = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("xiaoguotext");
			TextMeshProUGUI textMeshProUGUI = m_shizhuangpanel.FindChildCustom<TextMeshProUGUI>("source");
			text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
			text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
			text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
			text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
			text5.SetLocalText(FaceModelView.GetEffectDes(m_CurSelectedItem.itemProxy));
			ItemPrototype data = m_CurSelectedItem._Data;
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.SetLocalText(GetSource(data));
			}
			PlayerController.Instance.SetInSightCombat(set: false);
			PlayerController.Instance.HideWeaponSfx();
			PlayerController.Instance.ApplyShiZhuangFromItemEquipFromShangCheng(m_CurSelectedItem.itemProxy);
			if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 4)
			{
				PlayerController.Instance.m_AnimationComponent.PlayAnim("idle_5");
			}
			PlayerFaceCamera.Instance.Show();
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_PlayerStateComponent.SetEnable(enable: false);
			m_RawImage.SetActivate(active: true);
			m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
			m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
			if ((bool)m_RawImage.material)
			{
				Debuger.Log("rawimage:" + m_RawImage.material.name);
			}
			if (m_RawImage.material.HasFloat("_RenderTargetUI"))
			{
				Debuger.Log("_RenderTargetUI:" + m_RawImage.material.GetFloat("_RenderTargetUI"));
			}
			Debuger.Log("hasKeyEnabled=" + m_RawImage.material.IsKeywordEnabled("UNITY_UI_RENDERTEXTURE"));
			if (m_RawImage.material.GetFloat("_RenderTargetUI") == 1f)
			{
				m_RawImage.material.EnableKeyword("UNITY_UI_RENDERTEXTURE");
			}
			else
			{
				m_RawImage.material.DisableKeyword("UNITY_UI_RENDERTEXTURE");
			}
			m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
			bool flag = CheckItemActivate(m_CurSelectedItem.itemProxy);
			m_chuandaibtn.interactable = flag;
			m_chuandaibtn.SetActivate(flag);
			bool flag2 = PlayerStorage.IsItemEquiped(data.itemId, ItemStorage.ItemSlot.SlotEquipmentShiZhuang);
			m_chuandaitxt.SetLocalText(flag2 ? LocalString.takeoff2 : LocalString.wear);
		}
	}

	public void RefreshZuoQiSelectItem()
	{
		if (m_CurSelectedItem == null)
		{
			return;
		}
		TextMeshProUGUI text = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("titletext");
		TextMeshProUGUI text2 = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
		TextMeshProUGUI text3 = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
		TextMeshProUGUI text4 = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("destext");
		TextMeshProUGUI text5 = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("sudutext");
		TextMeshProUGUI textMeshProUGUI = m_zhuoqipanel.FindChildCustom<TextMeshProUGUI>("source");
		text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
		text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
		text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
		text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
		ItemPrototype itemPro = m_CurSelectedItem.itemProxy.GetItemPro();
		if (textMeshProUGUI != null)
		{
			textMeshProUGUI.SetLocalText(GetSource(itemPro));
		}
		ItemMaPrototype itemMaPrototype = null;
		if (itemPro != null && int.TryParse(itemPro.miscvalue1, out var result))
		{
			itemMaPrototype = ItemMaPrototype.GetInfoById(result);
			if (itemMaPrototype != null)
			{
				text5.SetLocalText(LocalString.maspeed, itemMaPrototype.value2.ToString());
			}
		}
		PlayerFaceCamera.Instance.ShowMa(itemMaPrototype.value1, delegate
		{
			m_RawImage.SetActivate(active: true);
			m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
			m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
			m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
		});
		bool flag = CheckItemActivate(m_CurSelectedItem.itemProxy);
		m_chuandaibtn.interactable = flag;
		m_chuandaibtn.SetActivate(flag);
		bool flag2 = PlayerStorage.IsItemEquiped(itemPro.itemId, ItemStorage.ItemSlot.SlotEquipmentMa);
		m_chuandaitxt.SetLocalText(flag2 ? LocalString.xiexia : LocalString.use2);
	}

	public void RefreshChengHaoSelectItem()
	{
		if (!(m_CurSelectedItem == null))
		{
			TextMeshProUGUI text = m_chenghaopanel.FindChildCustom<TextMeshProUGUI>("titletext");
			TextMeshProUGUI text2 = m_chenghaopanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
			TextMeshProUGUI text3 = m_chenghaopanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
			TextMeshProUGUI text4 = m_chenghaopanel.FindChildCustom<TextMeshProUGUI>("destext");
			TextMeshProUGUI textMeshProUGUI = m_chenghaopanel.FindChildCustom<TextMeshProUGUI>("source");
			text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
			text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
			text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
			text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
			ItemPrototype data = m_CurSelectedItem._Data;
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.SetLocalText(GetSource(data));
			}
			m_RawImage.SetActivate(active: false);
			m_chenghaopanel.FindChildCustom<Image>("ChengHaoImage").sprite = m_CurSelectedItem.itemProxy.Icon_NOS();
			bool flag = CheckItemActivate(m_CurSelectedItem.itemProxy);
			m_chuandaibtn.interactable = flag;
			m_chuandaibtn.SetActivate(flag);
			bool flag2 = PlayerStorage.IsItemEquiped(data.itemId, ItemStorage.ItemSlot.SlotEquipmentChengHao);
			m_chuandaitxt.SetLocalText(flag2 ? LocalString.xiexia : LocalString.use2);
		}
	}

	public void RefreshJiNengTeXiaoSelectItem()
	{
		if (!(m_CurSelectedItem == null))
		{
			TextMeshProUGUI text = m_jinengtexiaomapanel.FindChildCustom<TextMeshProUGUI>("titletext");
			TextMeshProUGUI text2 = m_jinengtexiaomapanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
			TextMeshProUGUI text3 = m_jinengtexiaomapanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
			TextMeshProUGUI text4 = m_jinengtexiaomapanel.FindChildCustom<TextMeshProUGUI>("destext");
			TextMeshProUGUI textMeshProUGUI = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("source");
			text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
			text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
			text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
			text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
			m_RawImage.SetActivate(active: false);
			m_jinengtexiaomapanel.FindChildCustom<Image>("jinengtexiao").sprite = m_CurSelectedItem.itemProxy.Icon_NOS();
			bool flag = IsHaveItem(m_CurSelectedItem.itemProxy);
			m_chuandaibtn.interactable = flag;
			m_chuandaibtn.SetActivate(flag);
			Item itemProxy = m_CurSelectedItem.itemProxy;
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.SetLocalText(GetSource(itemProxy.GetItemPro()));
			}
			bool flag2 = WorldManager.Instance.IsItemSpellSfxEnabed(itemProxy);
			m_chuandaitxt.SetLocalText(flag2 ? LocalString.xiexia : LocalString.use2);
		}
	}

	public void RefreshWuqiTeXiaoSelectItem()
	{
		if (!(m_CurSelectedItem == null))
		{
			TextMeshProUGUI text = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("titletext");
			TextMeshProUGUI text2 = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
			TextMeshProUGUI text3 = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
			TextMeshProUGUI text4 = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("destext");
			m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("sudutext");
			TextMeshProUGUI textMeshProUGUI = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("source");
			text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
			text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
			text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
			text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
			ItemPrototype itemPro = m_CurSelectedItem.itemProxy.GetItemPro();
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.SetLocalText(GetSource(itemPro));
			}
			PlayerFaceCamera.Instance.ShowWuqiTexiao(itemPro, delegate
			{
				m_RawImage.SetActivate(active: true);
				m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
				m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
				m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
			});
			bool flag = IsHaveItemNew(m_CurSelectedItem.itemProxy);
			m_chuandaibtn.interactable = flag;
			m_chuandaibtn.SetActivate(flag);
			Item itemProxy = m_CurSelectedItem.itemProxy;
			bool flag2 = WorldManager.Instance.IsItemWeaponSfxEnabed(itemProxy);
			m_chuandaitxt.SetLocalText(flag2 ? LocalString.xiexia : LocalString.use2);
		}
	}

	public void RefreshQingGongSelectItem()
	{
		if (!(m_CurSelectedItem == null))
		{
			TextMeshProUGUI text = m_qinggongpanel.FindChildCustom<TextMeshProUGUI>("titletext");
			TextMeshProUGUI text2 = m_qinggongpanel.FindChildCustom<TextMeshProUGUI>("dengjitext");
			TextMeshProUGUI text3 = m_qinggongpanel.FindChildCustom<TextMeshProUGUI>("pingzhitext");
			TextMeshProUGUI text4 = m_qinggongpanel.FindChildCustom<TextMeshProUGUI>("destext");
			TextMeshProUGUI textMeshProUGUI = m_wuqitexiaomapanel.FindChildCustom<TextMeshProUGUI>("source");
			text.SetLocalText(m_CurSelectedItem.itemProxy.Name_NOS);
			text2.SetLocalText(m_CurSelectedItem.itemProxy.LevelDes_NOS);
			text3.SetLocalText(m_CurSelectedItem.itemProxy.QualityDes_NOS);
			text4.SetLocalText(m_CurSelectedItem.itemProxy.Description_NOS);
			m_RawImage.SetActivate(active: false);
			m_qinggongpanel.FindChildCustom<Image>("qinggong").sprite = m_CurSelectedItem.itemProxy.Icon_NOS();
			bool flag = CheckItemActivate(m_CurSelectedItem.itemProxy);
			m_chuandaibtn.interactable = flag;
			m_chuandaibtn.SetActivate(flag);
			Item itemProxy = m_CurSelectedItem.itemProxy;
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.SetLocalText(GetSource(itemProxy.GetItemPro()));
			}
			bool flag2 = WorldManager.Instance.IsQingGongAnimEquiped(itemProxy);
			m_chuandaitxt.SetLocalText(flag2 ? LocalString.xiexia : LocalString.use2);
		}
	}

	private string GetSource(ItemPrototype itemPrototype)
	{
		string sourceDes = itemPrototype.GetSourceDes();
		if (!string.IsNullOrEmpty(sourceDes))
		{
			return sourceDes;
		}
		return LocalString.WU;
	}

	public void RefreshAccountStatus()
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			m_dengluzhanghaobtn.SetActivate(active: true);
			m_qiehuanzhanghaobtn.SetActivate(active: false);
			m_dangqianzhanghaotext.SetLocalText(string.Empty);
		}
		else
		{
			m_dengluzhanghaobtn.SetActivate(active: false);
			m_qiehuanzhanghaobtn.SetActivate(active: true);
			m_dangqianzhanghaotext.SetLocalText(LocalString.curyun, UploadFile.username);
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			m_appheadicon.SetActivate(active: false);
		}
		else if (AppGame.Instance.m_IsWegame)
		{
			m_appheadicon.SetActivate(active: false);
		}
		else
		{
			m_appheadicon.SetActivate(active: false);
		}
	}

	private void OnToggleChange(bool isOn, Toggle toggle, ShangChengViewNewToggleType type, int index)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			toggle.transform.FindChildCustom<Image>("icon").sprite = (isOn ? selectSprites[index] : unselectSprites[index]);
		}
		TextMeshProUGUI componentInChildren = toggle.GetComponentInChildren<TextMeshProUGUI>();
		Graphic[] componentsInChildren = toggle.GetComponentsInChildren<Graphic>(includeInactive: false);
		if (!isOn)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				componentInChildren.color = color;
				Graphic[] array = componentsInChildren;
				foreach (Graphic obj in array)
				{
					Color color2 = obj.color;
					color2.a = 0.7f;
					obj.color = color2;
				}
			}
			else
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color3);
				componentInChildren.color = color3;
			}
			return;
		}
		m_CurToggleType = type;
		m_chuandaiallbtn.SetActivate(type == ShangChengViewNewToggleType.JiNengTeXiao);
		if (AppGame.Instance.m_MobileTest)
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color4);
			componentInChildren.color = color4;
			Graphic[] array = componentsInChildren;
			foreach (Graphic obj2 in array)
			{
				Color color5 = obj2.color;
				color5.a = 1f;
				obj2.color = color5;
			}
		}
		else
		{
			ColorUtility.TryParseHtmlString("#141313", out var color6);
			componentInChildren.color = color6;
		}
		switch (type)
		{
		case ShangChengViewNewToggleType.ShiZhuang:
			Refresh();
			if (!AppGame.Instance.m_MobileTest)
			{
				RectTransform rectTransform3 = m_CreatedScrollRectItemPrefab.FirstOrDefault();
				if ((bool)rectTransform3 && rectTransform3.gameObject.activeSelf)
				{
					rectTransform3.GetComponent<ShangChengViewNewScrollItem>().OnClick();
				}
			}
			break;
		case ShangChengViewNewToggleType.ZuoQi:
		case ShangChengViewNewToggleType.ChengHao:
		case ShangChengViewNewToggleType.JiHuoMa:
		case ShangChengViewNewToggleType.JiNengTeXiao:
		case ShangChengViewNewToggleType.QingGong:
		{
			Refresh();
			RectTransform rectTransform2 = m_CreatedScrollRectItemPrefab.FirstOrDefault();
			if ((bool)rectTransform2 && rectTransform2.gameObject.activeSelf)
			{
				rectTransform2.GetComponent<ShangChengViewNewScrollItem>().OnClick();
			}
			break;
		}
		case ShangChengViewNewToggleType.WuqiTeXiao:
			Refresh();
			break;
		case ShangChengViewNewToggleType.PCFree:
		{
			Refresh();
			RectTransform rectTransform = m_CreatedScrollRectItemPrefab.FirstOrDefault();
			if ((bool)rectTransform && rectTransform.gameObject.activeSelf)
			{
				rectTransform.GetComponent<ShangChengViewNewScrollItem>().OnClick();
			}
			break;
		}
		}
	}

	private void ShowPanel(RectTransform willShowPanel)
	{
		if (AppGame.Instance.m_MobileTest && willShowPanel == m_jihuomapanel)
		{
			m_jihuomapanel.SetActivate(active: true);
			m_CurToggleType = ShangChengViewNewToggleType.JiHuoMa;
			return;
		}
		m_shizhuangpanel.SetActivate(willShowPanel != null && willShowPanel == m_shizhuangpanel);
		m_zhuoqipanel.SetActivate(willShowPanel != null && willShowPanel == m_zhuoqipanel);
		m_chenghaopanel.SetActivate(willShowPanel != null && willShowPanel == m_chenghaopanel);
		m_jihuomapanel.SetActivate(willShowPanel != null && willShowPanel == m_jihuomapanel);
		m_jinengtexiaomapanel.SetActivate(willShowPanel != null && willShowPanel == m_jinengtexiaomapanel);
		m_wuqitexiaomapanel.SetActivate(willShowPanel != null && willShowPanel == m_wuqitexiaomapanel);
		m_qinggongpanel.SetActivate(willShowPanel != null && willShowPanel == m_qinggongpanel);
		if (willShowPanel == m_jihuomapanel)
		{
			m_ScrollRect.SetActivate(active: false);
		}
		else
		{
			m_ScrollRect.SetActivate(active: true);
		}
		SetScrollTipPos(willShowPanel == m_wuqitexiaomapanel);
	}

	private bool CheckItemActivate(Item item)
	{
		if (item == null)
		{
			return false;
		}
		bool flag = UploadFile.m_ActivatedItemIds.ContainsKey(item.m_pProtoId);
		if (!flag)
		{
			flag = UploadFile.m_ActivatedItemIdsFromDlc.ContainsKey(item.m_pProtoId);
		}
		if (!flag)
		{
			flag = GameSaving.Instance.itemListByKey.Contains(item.m_pProtoId);
		}
		if (!flag)
		{
			flag = WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Contains(item.m_pProtoId);
		}
		if (!flag && WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList != null)
		{
			string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
			if (modelItemList.Length != 0 && !flag && int.TryParse(modelItemList[0], out var _) && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.m_pProtoId) > 0)
			{
				flag = true;
			}
		}
		return flag;
	}

	private bool IsHaveItem(Item item)
	{
		foreach (UIItemData item3 in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemByType(6, 1))
		{
			if (item3 is Item item2 && item2.m_pProtoId == item.m_pProtoId)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsHaveItemNew(Item item)
	{
		return WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Proto_NOS().itemId) > 0;
	}

	private bool IsNeedShow(ItemPrototype itemPrototype)
	{
		return itemPrototype.shangchengshow != 1;
	}

	private bool IsFirstFreeItem(long itemId)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList != null)
		{
			string[] modelItemList = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.modelItemList;
			if (modelItemList.Length != 0 && int.TryParse(modelItemList[0], out var result) && result == itemId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnDengLuZhangHaoBtnClick()
	{
		UploadFile obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_UPLOADFILE, "UploadFile") as UploadFile;
		obj.ShowRegisloginPart();
		obj.m_Action = delegate
		{
			Refresh();
		};
	}

	private void OnOnQieHuanZhangHaoBtnClick()
	{
		Dictionary<long, int> dlcItemsOld = UploadFile.GetDlcItems();
		UploadFile obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_UPLOADFILE, "UploadFile") as UploadFile;
		obj.ShowRegisloginPart();
		obj.m_Action = delegate
		{
			Dictionary<long, int> dlcItems = UploadFile.GetDlcItems();
			if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_itemStorage != null)
			{
				ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
				foreach (KeyValuePair<long, int> item in dlcItemsOld)
				{
					if (!dlcItems.ContainsKey(item.Key) && !GameSaving.Instance.itemListByKey.Contains(item.Key) && !WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Contains(item.Key))
					{
						Item firstItem = itemStorage.GetFirstItem(item.Key);
						if (firstItem != null)
						{
							itemStorage.RemoveItem(firstItem, firstItem.GetOverlap());
						}
					}
				}
			}
			Refresh();
		};
	}

	private void OnJiHuoBtnClick()
	{
		if (string.IsNullOrEmpty(m_jihuomainput.text))
		{
			MessageBox.Instance.Show(LocalString.inputactivatecode, null, confirmBtnOnly: true);
			return;
		}
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			MessageBox.Instance.Show(LocalString.xianlogin, delegate
			{
				OnDengLuZhangHaoBtnClick();
			}, confirmBtnOnly: true);
			return;
		}
		UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_UPLOADFILE, "UploadFile") as UploadFile;
		uploadFile.HideAllPart();
		uploadFile.OnUseActivateCodeBtnClick(m_jihuomainput.text, delegate
		{
			uploadFile.OnClickClose();
			Refresh();
		});
	}

	private void OnChuanDaiBtnClick()
	{
		if (m_CurSelectedItem == null)
		{
			return;
		}
		SystemInfo.IsFormatSupported(GraphicsFormat.R8G8B8A8_SRGB, FormatUsage.Render);
		Item itemProxy = m_CurSelectedItem.itemProxy;
		if (itemProxy.GetItemPro().type == 6 && itemProxy.GetItemPro().subType == 1)
		{
			if (!IsHaveItem(itemProxy))
			{
				return;
			}
		}
		else if (itemProxy.GetItemPro().type == 6 && itemProxy.GetItemPro().subType > 1 && itemProxy.GetItemPro().subType <= 5)
		{
			if (!IsHaveItemNew(itemProxy))
			{
				return;
			}
		}
		else if (!CheckItemActivate(itemProxy))
		{
			return;
		}
		bool flag = IsScrollItemEnabled(m_CurSelectedItem);
		ShangChengViewNewToggleType shangChengViewNewToggleType = m_CurToggleType;
		if (m_CurToggleType == ShangChengViewNewToggleType.PCFree)
		{
			shangChengViewNewToggleType = (ShangChengViewNewToggleType)m_CurSelectedItem.ShangChengType;
		}
		switch (shangChengViewNewToggleType)
		{
		case ShangChengViewNewToggleType.ShiZhuang:
		{
			Item firstItem = PlayerStorage.GetFirstItem(itemProxy.m_pProtoId);
			if (flag)
			{
				PlayerStorage.EquipItem(firstItem, bOn: false, -1, mbRemove: false, 0L);
			}
			else
			{
				PlayerStorage.EquipItem(firstItem, bOn: true, 11, mbRemove: false, 0L);
			}
			break;
		}
		case ShangChengViewNewToggleType.ZuoQi:
		{
			Item firstItem3 = PlayerStorage.GetFirstItem(itemProxy.m_pProtoId);
			if (flag)
			{
				PlayerStorage.EquipItem(firstItem3, bOn: false, -1, mbRemove: false, 0L);
			}
			else
			{
				PlayerStorage.EquipItem(firstItem3, !flag, 9, mbRemove: false, 0L);
			}
			break;
		}
		case ShangChengViewNewToggleType.ChengHao:
		{
			Item firstItem2 = PlayerStorage.GetFirstItem(itemProxy.m_pProtoId);
			if (flag)
			{
				PlayerStorage.EquipItem(firstItem2, bOn: false, -1, mbRemove: false, 0L);
			}
			else
			{
				PlayerStorage.EquipItem(firstItem2, !flag, 10, mbRemove: false, 0L);
			}
			break;
		}
		case ShangChengViewNewToggleType.JiNengTeXiao:
			WorldManager.Instance.EnableItemSpellSfx(itemProxy, !flag);
			break;
		case ShangChengViewNewToggleType.WuqiTeXiao:
			WorldManager.Instance.EnableItemWeaponSfx(itemProxy, !flag);
			break;
		default:
			if (m_CurToggleType == ShangChengViewNewToggleType.QingGong)
			{
				WorldManager.Instance.EquipCustomQingGongAnim(itemProxy.GetItemPro().itemId, !flag);
			}
			break;
		}
		RefreshCurList();
		flag = IsScrollItemEnabled(m_CurSelectedItem);
		if (shangChengViewNewToggleType == ShangChengViewNewToggleType.ShiZhuang)
		{
			m_chuandaitxt.SetLocalText(flag ? LocalString.xiexia : LocalString.wear);
		}
		else
		{
			m_chuandaitxt.SetLocalText(flag ? LocalString.xiexia : LocalString.use2);
		}
	}

	private void OnChuanDaiAllBtnClick()
	{
		if (m_CurToggleType != ShangChengViewNewToggleType.JiNengTeXiao)
		{
			return;
		}
		for (int i = 0; i < showJiNengTeXiaoItems.Count; i++)
		{
			_ = showJiNengTeXiaoItems[i];
			ShangChengViewNewScrollItem component = m_CreatedScrollRectItemPrefab[i].GetComponent<ShangChengViewNewScrollItem>();
			if (IsHaveItem(component.itemProxy))
			{
				WorldManager.Instance.EnableItemSpellSfx(component.itemProxy, enable: true);
				component.Use();
			}
		}
	}

	private void SetHDRP(bool res)
	{
		HDRPTimeOfDayComponentType[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayComponentType>();
		if (array.Length != 0)
		{
			HDRPTimeOfDayComponentType[] array2 = array;
			foreach (HDRPTimeOfDayComponentType hDRPTimeOfDayComponentType in array2)
			{
				if (hDRPTimeOfDayComponentType.m_componentType == TimeOfDayComponentType.PostProcessing)
				{
					for (int j = 0; j < hDRPTimeOfDayComponentType.m_volumeProfile.components.Count; j++)
					{
						if (hDRPTimeOfDayComponentType.m_volumeProfile.components[j].name.Contains("Shadows"))
						{
							hDRPTimeOfDayComponentType.m_volumeProfile.components[j].active = res;
						}
						else if (hDRPTimeOfDayComponentType.m_volumeProfile.components[j].name.Contains("Color"))
						{
							hDRPTimeOfDayComponentType.m_volumeProfile.components[j].active = res;
						}
						else if (hDRPTimeOfDayComponentType.m_volumeProfile.components[j].name.Contains("Split"))
						{
							hDRPTimeOfDayComponentType.m_volumeProfile.components[j].active = res;
						}
					}
				}
				else
				{
					if (hDRPTimeOfDayComponentType.m_componentType != TimeOfDayComponentType.Lighting)
					{
						continue;
					}
					for (int k = 0; k < hDRPTimeOfDayComponentType.m_volumeProfile.components.Count; k++)
					{
						if (!hDRPTimeOfDayComponentType.m_volumeProfile.components[k].name.Contains("Fog"))
						{
							if (hDRPTimeOfDayComponentType.m_volumeProfile.components[k].name.Contains("VisualEnvironment"))
							{
								hDRPTimeOfDayComponentType.m_volumeProfile.components[k].active = res;
							}
							else if (hDRPTimeOfDayComponentType.m_volumeProfile.components[k].name.Contains("Exposure"))
							{
								hDRPTimeOfDayComponentType.m_volumeProfile.components[k].active = res;
							}
						}
					}
				}
			}
		}
		if (sunObj == null)
		{
			sunObj = GameObject.Find("Sun Rotation Object");
		}
		if (sunObj != null)
		{
			sunObj.SetActivate(res);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.ShangChengViewNew;
	}

	private void OnClickClose()
	{
		FaceSetView.Instance.OnReturnView();
		if (!SafeClose())
		{
			Close();
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		FaceSetView.Instance.OnReturnView();
		PlayerController.Instance.gameObject.layer = m_PlayerOriginLayer;
		Transform[] componentsInChildren = PlayerController.Instance.gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = m_PlayerOriginLayer;
		}
		CameraStackingCompositing.m_NorRenderCamera.Remove(PlayerFaceCamera.Instance.m_Camera);
		PlayerController.Instance.SetInSightCombat(set: false);
		PlayerController.Instance.ResetBodyAppearanceNew();
		PlayerFaceCamera.Instance.ClearModels();
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.ShangChengViewNew);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.ShangChengViewNew);
		PlayerFaceCamera.Instance.Hide();
		PlayerController.Instance.m_PlayerStateComponent.SetEnable(enable: true);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.Delete_CloudAccount)
		{
			RefreshAccountStatus();
		}
		return true;
	}
}
