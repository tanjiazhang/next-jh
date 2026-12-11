using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class ShopStoreViewNew : Form
{
	public static ShopStoreViewNew Instance;

	public RectTransform bgMask;

	public Button m_CloseBtn;

	public Text m_DianMingText;

	public Button m_TipBtn;

	public ShopStoreViewItemListAdapter m_PlayerBagItemsAdapter;

	public ShopStoreViewItemListAdapter m_NpcBagItemsAdapter;

	public Button m_PiLiangChuShouBtn;

	public Button m_PiLiangGouMaiBtn;

	public Button m_ChuShouBtn;

	public Button m_GouMaiBtn;

	public Button m_PlayerAddCountBtn;

	public Button m_PlayerReduceCountBtn;

	public TextMeshProUGUI m_PlayerShuLiangText;

	public TextMeshProUGUI m_PlayerZongJiaText;

	public TextMeshProUGUI m_PlayerQianShanBiText;

	public TextMeshProUGUI m_PlayerQianShanBiNameText;

	public Image m_PlayerHuoBiImg1;

	public Image m_PlayerHuoBiImg2;

	public TextMeshProUGUI m_ShangDaoPriceText;

	public TextMeshProUGUI m_PlayerTitleText;

	public TMP_Dropdown m_PlayerSort;

	public TMP_Dropdown m_PlayerLevel;

	public TMP_InputField m_PlayerInputName;

	public Button m_NpcAddCountBtn;

	public Button m_NpcRecudeCountBtn;

	public TextMeshProUGUI m_NpcShuLiangText;

	public TextMeshProUGUI m_NpcZongJiaText;

	public TextMeshProUGUI m_NpcQianShanBiText;

	public TextMeshProUGUI m_NpcQianShanBiNameText;

	public TextMeshProUGUI m_NpcByPlayerQianShanBiText;

	public Image m_NpcHuoBiImg1;

	public Image m_NpcHuoBiImg2;

	public TextMeshProUGUI m_KouCaiPriceText;

	public TextMeshProUGUI m_NpcTitleText;

	public TMP_Dropdown m_NpcSort;

	public TMP_Dropdown m_NpcLevel;

	public TMP_InputField m_NpcInputName;

	public Sprite m_HuoBiSprite;

	public TextMeshProUGUI m_TipText;

	public RectTransform playMoney;

	public RectTransform npcMoney;

	public RectTransform playZhongJia;

	public RectTransform npcZhongJia;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private CustomPassVolume customPassVolume;

	private ScreenSpaceCameraUIBlur uiBlurCustomPass;

	public long m_ShopId;

	public NpcEntity m_NpcEntity;

	public List<ShopStoreItemData> m_ShopItems = new List<ShopStoreItemData>();

	public List<Toggle> m_PlayerBagFilterToggles = new List<Toggle>();

	public List<Toggle> m_NpcBagFilterToggles = new List<Toggle>();

	public Sprite[] m_GouXuanSprite;

	public Sprite m_ActivePiLiangChuShouSprite;

	public Sprite m_UnActivePiLiangChuShouSprite;

	public Sprite m_ActivePiLiangGouMaiSprite;

	public Sprite m_UnActivePiLiangGouMaiSprite;

	private int m_SellCount;

	private int m_BuyCount;

	public int m_JiaoYiItemId;

	private bool m_PiLiangChuShou;

	private bool m_PiLiangGouMai;

	private ShopStoreViewItemModel curPlayerModel;

	private ShopStoreViewItemModel curShopModel;

	private int m_PlayerMoneyCount;

	private int m_NpcMoneyCount;

	private int m_SellZongJia;

	private int m_BuyZongJia;

	private int m_KouCaiPrice;

	private int m_ShangDaoPrice;

	private bool m_IsPress;

	private bool m_IsDoPressChangeCount;

	private float m_PressTime;

	private bool m_AddPress;

	private bool m_IsPlayerBtnPress;

	[HideInInspector]
	public bool m_IsCanvasOrderOverried;

	private Dictionary<ShopStoreViewItemModel, int> m_SellItemDanJia = new Dictionary<ShopStoreViewItemModel, int>();

	public TMP_InputField player_InputField;

	public TMP_InputField npc_InputField;

	public TextMeshProUGUI m_ShopRemainRefreshTimeText;

	public Button m_ShuaXingBtn;

	public TextMeshProUGUI m_ShuaXingBtnJiaGeText;

	public bool isFullMatch = true;

	private int playerSort;

	private int playerLevel;

	private string playerInput = string.Empty;

	private int npcSort;

	private int npcLevel;

	private string npcInput = string.Empty;

	private int m_FilterIndex;

	private string m_FilterIndexStr = "";

	public RectTransform npcBagSelectNew;

	public RectTransform playerBagSelectNew;

	public RectTransform BagSelectPrefabNew;

	private List<Item> buyItems = new List<Item>();

	private int type;

	private int subtype;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Shop);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Shop);
	}

	protected override void Awake()
	{
		base.Awake();
		AudioController.PlayBtn("system_shangdiankai");
		Instance = this;
		m_ShopId = 0L;
		m_NpcEntity = null;
		player_InputField.onValueChanged.AddListener(SellInpuFeildChance);
		player_InputField.onEndEdit.AddListener(SellInputOnEndEdit);
		npc_InputField.onValueChanged.AddListener(BuyInpuFeildChance);
		npc_InputField.onEndEdit.AddListener(BuyInputOnEndEdit);
		m_PlayerSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		m_NpcSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		m_PlayerLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		m_NpcLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		m_PlayerSort.onValueChanged.AddListener(delegate(int index)
		{
			RefreshPlayerBagNew(index);
		});
		m_PlayerLevel.onValueChanged.AddListener(delegate(int index)
		{
			RefreshPlayerBagNew(index);
		});
		m_NpcSort.onValueChanged.AddListener(delegate(int index)
		{
			RefreshNpcBagNew(index);
		});
		m_NpcLevel.onValueChanged.AddListener(delegate(int index)
		{
			RefreshNpcBagNew(index);
		});
		m_PlayerSort.value = 0;
		m_PlayerLevel.value = 0;
		m_NpcSort.value = 0;
		m_NpcLevel.value = 0;
		m_PlayerTitleText.SetLocalText(LocalStringArray.bagtiptags[0]);
		m_NpcTitleText.SetLocalText(LocalStringArray.bagtiptags[0]);
		m_PlayerInputName.onValueChanged.AddListener(delegate
		{
			InpuFeildChance(m_PlayerInputName);
		});
		m_PlayerInputName.onSelect.AddListener(delegate
		{
			InpuFeildOnSelect(m_PlayerInputName);
		});
		m_PlayerInputName.onDeselect.AddListener(delegate
		{
			InpuFeildOnDeselect(m_PlayerInputName);
		});
		m_PlayerInputName.onEndEdit.AddListener(delegate
		{
			InpuFeildOnEndEdit(m_PlayerInputName);
		});
		m_NpcInputName.onValueChanged.AddListener(delegate
		{
			InpuFeildChance(m_NpcInputName);
		});
		m_NpcInputName.onSelect.AddListener(delegate
		{
			InpuFeildOnSelect(m_NpcInputName);
		});
		m_NpcInputName.onDeselect.AddListener(delegate
		{
			InpuFeildOnDeselect(m_NpcInputName);
		});
		m_NpcInputName.onEndEdit.AddListener(delegate
		{
			InpuFeildOnEndEdit(m_NpcInputName);
		});
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		m_PiLiangChuShouBtn.onClick.RemoveAllListeners();
		m_PiLiangChuShouBtn.onClick.AddListener(PiLiangChuShou);
		m_PiLiangGouMaiBtn.onClick.RemoveAllListeners();
		m_PiLiangGouMaiBtn.onClick.AddListener(PiLiangGouMai);
		m_ChuShouBtn.onClick.RemoveAllListeners();
		m_ChuShouBtn.onClick.AddListener(ChuShou);
		m_GouMaiBtn.onClick.RemoveAllListeners();
		m_GouMaiBtn.onClick.AddListener(GouMai);
		m_ShuaXingBtn.onClick.AddListener(ForceRefreshShopItems);
		PointerInOutClickComponnet orAddComponent = m_PlayerAddCountBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = delegate
		{
			ChangeSellCount(1);
		};
		orAddComponent.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = true;
			m_IsPlayerBtnPress = true;
		};
		orAddComponent.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent.On_MouseOut = orAddComponent.On_MouseUp;
		PointerInOutClickComponnet orAddComponent2 = m_PlayerReduceCountBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseClick = delegate
		{
			ChangeSellCount(-1);
		};
		orAddComponent2.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = false;
			m_IsPlayerBtnPress = true;
		};
		orAddComponent2.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent2.On_MouseOut = orAddComponent2.On_MouseUp;
		PointerInOutClickComponnet orAddComponent3 = m_NpcAddCountBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent3.On_MouseClick = delegate
		{
			ChangeBuyCount(1);
		};
		orAddComponent3.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = true;
			m_IsPlayerBtnPress = false;
		};
		orAddComponent3.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent3.On_MouseOut = orAddComponent3.On_MouseUp;
		PointerInOutClickComponnet orAddComponent4 = m_NpcRecudeCountBtn.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent4.On_MouseClick = delegate
		{
			ChangeBuyCount(-1);
		};
		orAddComponent4.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = false;
			m_IsPlayerBtnPress = false;
		};
		orAddComponent4.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent4.On_MouseOut = orAddComponent4.On_MouseUp;
		m_PiLiangChuShouBtn.image.sprite = (m_PiLiangChuShou ? m_ActivePiLiangChuShouSprite : m_UnActivePiLiangChuShouSprite);
		m_PiLiangGouMaiBtn.image.sprite = (m_PiLiangGouMai ? m_ActivePiLiangGouMaiSprite : m_UnActivePiLiangGouMaiSprite);
		m_TipBtn.onClick.RemoveAllListeners();
		m_TipBtn.onClick.AddListener(delegate
		{
			ShowTip();
		});
		m_TipText.SetLocalText("");
		m_TipText.transform.parent.SetActivate(active: false);
		for (int num = 0; num < m_PlayerBagFilterToggles.Count; num++)
		{
			int j = num;
			m_PlayerBagFilterToggles[num].onValueChanged.RemoveAllListeners();
			m_PlayerBagFilterToggles[num].onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					m_PlayerLevel.value = 0;
					m_PlayerSort.value = 0;
					m_PlayerInputName.text = "";
					m_PlayerTitleText.SetLocalText(LocalStringArray.bagtiptags[j]);
					RefreshAll(1);
				}
			});
		}
		for (int num2 = 0; num2 < m_NpcBagFilterToggles.Count; num2++)
		{
			int j2 = num2;
			m_NpcBagFilterToggles[num2].onValueChanged.RemoveAllListeners();
			m_NpcBagFilterToggles[num2].onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					m_NpcSort.value = 0;
					m_NpcLevel.value = 0;
					m_NpcInputName.text = "";
					m_NpcTitleText.SetLocalText(LocalStringArray.bagtiptags[j2]);
					RefreshAll(2);
				}
			});
		}
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		if (customPassVolume == null)
		{
			customPassVolume = base.transform.GetComponentInChildren<CustomPassVolume>();
			uiBlurCustomPass = (from e in customPassVolume.customPasses
				where e is ScreenSpaceCameraUIBlur
				select e as ScreenSpaceCameraUIBlur).FirstOrDefault();
		}
		if (uiBlurCustomPass != null)
		{
			openAnimSequece.Join(DOTween.To(() => 0f, delegate(float v)
			{
				uiBlurCustomPass.blurRadius = v;
			}, 10f, 0.25f));
		}
	}

	private void InpuFeildChance(TMP_InputField input)
	{
		string key = "";
		if (!KeywordFilter.CanPass(input.text, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			input.text = "";
		}
		else if (input == m_PlayerInputName)
		{
			RefreshPlayerBag();
			CalSellPrice();
		}
		else
		{
			RefreshNpcBag();
			CalBuyPrice();
		}
	}

	private void InpuFeildOnSelect(TMP_InputField input)
	{
		input.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildOnDeselect(TMP_InputField input)
	{
		input.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
	}

	private void InpuFeildOnEndEdit(TMP_InputField input)
	{
		string key = "";
		if (!KeywordFilter.CanPass(input.text, out key))
		{
			input.text = "";
		}
	}

	private void SellInputOnEndEdit(string value)
	{
		if (!int.TryParse(value, out m_SellCount))
		{
			CalSellPrice();
		}
	}

	private void BuyInputOnEndEdit(string value)
	{
		if (!int.TryParse(value, out m_BuyCount))
		{
			CalBuyPrice();
		}
	}

	private void SellInpuFeildChance(string value)
	{
		if (int.TryParse(value, out m_SellCount))
		{
			if (m_SellCount <= 0)
			{
				m_SellCount = 0;
			}
			if (curPlayerModel != null && m_SellCount >= curPlayerModel.m_TempItem.Amount_NOS)
			{
				m_SellCount = curPlayerModel.m_TempItem.Amount_NOS;
			}
			if (curPlayerModel != null)
			{
				curPlayerModel.selectedNum = m_SellCount;
				m_PlayerBagItemsAdapter.RefreshAllVH();
			}
		}
		CalSellPrice();
	}

	private void BuyInpuFeildChance(string value)
	{
		if (int.TryParse(value, out m_BuyCount))
		{
			if (m_BuyCount <= 0)
			{
				m_BuyCount = 0;
			}
			if (curShopModel != null && m_BuyCount >= curShopModel.m_TempItem.Amount_NOS)
			{
				m_BuyCount = curShopModel.m_TempItem.Amount_NOS;
			}
			if (curShopModel != null)
			{
				curShopModel.selectedNum = m_BuyCount;
				m_NpcBagItemsAdapter.RefreshAllVH();
			}
		}
		CalBuyPrice();
	}

	private void RefreshPlayerBagNew(int index)
	{
		RefreshPlayerBag();
		CalSellPrice();
	}

	private void RefreshNpcBagNew(int index)
	{
		RefreshNpcBag();
		CalBuyPrice();
	}

	public new void Update()
	{
		if (m_IsPress)
		{
			if (m_IsPlayerBtnPress)
			{
				if ((m_IsDoPressChangeCount && Time.time - m_PressTime >= 0.25f) || Time.time - m_PressTime >= 0.5f)
				{
					m_PressTime = Time.time;
					m_IsDoPressChangeCount = true;
					if (m_AddPress)
					{
						ChangeSellCount(10);
					}
					else
					{
						ChangeSellCount(-10);
					}
				}
			}
			else if ((m_IsDoPressChangeCount && Time.time - m_PressTime >= 0.25f) || Time.time - m_PressTime >= 0.5f)
			{
				m_PressTime = Time.time;
				m_IsDoPressChangeCount = true;
				if (m_AddPress)
				{
					ChangeBuyCount(10);
				}
				else
				{
					ChangeBuyCount(-10);
				}
			}
		}
		UpdateShopRefreshTime();
	}

	private void ChangeBuyCount(int count)
	{
		AudioController.PlayBtn("system_shangdiansl");
		m_BuyCount += count;
		if (m_BuyCount <= 0)
		{
			m_BuyCount = 0;
		}
		if (curShopModel != null && m_BuyCount >= curShopModel.m_TempItem.Amount_NOS)
		{
			m_BuyCount = curShopModel.m_TempItem.Amount_NOS;
		}
		if (count != 0 && curShopModel != null)
		{
			curShopModel.selectedNum = m_BuyCount;
			m_NpcBagItemsAdapter.RefreshAllVH();
		}
		CalBuyPrice();
	}

	private void CalBuyPrice()
	{
		int num = 0;
		int num2 = 0;
		List<ShopStoreViewItemModel> list = m_NpcBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		_ = list.Count;
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				num += item.m_TempItem.Amount_NOS;
				if (m_ShopId > 0)
				{
					num2 = ((m_JiaoYiItemId <= 0) ? (num2 + item.selectedNum * item.m_ShopStoreItemData.Price) : (num2 + item.selectedNum * item.m_ShopStoreItemData.costItemCount));
				}
				else if (m_JiaoYiItemId > 0)
				{
					int m_IsCostAll = 0;
					int m_CostAllCount = 0;
					Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(item.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
					num2 = ((m_IsCostAll != 1) ? (num2 + item.selectedNum * costItemDic[m_JiaoYiItemId]) : (num2 + item.selectedNum * m_CostAllCount));
				}
				else
				{
					num2 += item.selectedNum * item.m_TempItem.GetSellPrice(isSell: false);
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = (curShopModel = list.First());
			if (shopStoreViewItemModel.m_TempItem != null && m_BuyCount > shopStoreViewItemModel.m_TempItem.Amount_NOS)
			{
				m_BuyCount = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			m_BuyCount = Mathf.Max(1, m_BuyCount);
			shopStoreViewItemModel.selectedNum = m_BuyCount;
			num = m_BuyCount;
			if (m_ShopId > 0)
			{
				num2 = ((m_JiaoYiItemId <= 0) ? (num2 + num * shopStoreViewItemModel.m_ShopStoreItemData.Price) : (num2 + num * shopStoreViewItemModel.m_ShopStoreItemData.costItemCount));
			}
			else if (m_JiaoYiItemId > 0)
			{
				int m_IsCostAll2 = 0;
				int m_CostAllCount2 = 0;
				Dictionary<int, int> costItemDic2 = ItemPrototype.GetCostItemDic(shopStoreViewItemModel.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll2, ref m_CostAllCount2);
				num2 = ((m_IsCostAll2 != 1) ? (num2 + num * costItemDic2[m_JiaoYiItemId]) : (num2 + num * m_CostAllCount2));
			}
			else
			{
				num2 += num * shopStoreViewItemModel.m_TempItem.GetSellPrice(isSell: false);
			}
		}
		m_KouCaiPrice = Mathf.RoundToInt((float)(num2 * WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.KouCai)) / 1000f * 0.2f);
		num2 -= m_KouCaiPrice;
		num2 = Mathf.Max(0, num2);
		if (m_KouCaiPrice > 0)
		{
			m_KouCaiPriceText.SetLocalText(LocalString.koucai, m_KouCaiPrice);
		}
		else
		{
			m_KouCaiPriceText.SetLocalText("");
		}
		if (curShopModel != null)
		{
			npc_InputField.text = curShopModel.selectedNum.ToString();
		}
		else
		{
			npc_InputField.text = "0";
		}
		m_NpcZongJiaText.SetLocalText(num2.ToString());
		m_BuyZongJia = num2;
		m_NpcByPlayerQianShanBiText.SetLocalText(m_PlayerMoneyCount.ToString());
		if (m_JiaoYiItemId > 0)
		{
			m_NpcQianShanBiNameText.SetLocalText(ItemPrototype.GetNameStr(m_JiaoYiItemId));
			if (m_ShopId > 0)
			{
				m_NpcMoneyCount = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId).shopItemMoney;
				m_NpcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
			else
			{
				m_NpcMoneyCount = m_NpcEntity.m_itemStorage.GetItemCount(m_JiaoYiItemId);
				m_NpcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
		}
		else
		{
			m_NpcQianShanBiNameText.SetLocalText(LocalString.coin);
			if (m_ShopId > 0)
			{
				m_NpcMoneyCount = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId).shopMoney;
				m_NpcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
			else
			{
				m_NpcMoneyCount = m_NpcEntity.m_AttriManager.GetAttriResult(AttriType.Money);
				m_NpcQianShanBiText.SetLocalText(m_NpcMoneyCount.ToString());
			}
		}
		ForceUpdateLayout();
	}

	private void ChangeSellCount(int count)
	{
		AudioController.PlayBtn("system_shangdiansl");
		m_SellCount += count;
		if (m_SellCount <= 0)
		{
			m_SellCount = 0;
		}
		if (curPlayerModel != null && m_SellCount >= curPlayerModel.m_TempItem.Amount_NOS)
		{
			m_SellCount = curPlayerModel.m_TempItem.Amount_NOS;
		}
		if (count != 0 && curPlayerModel != null)
		{
			curPlayerModel.selectedNum = m_SellCount;
			m_PlayerBagItemsAdapter.RefreshAllVH();
		}
		CalSellPrice();
	}

	private void CalSellPrice()
	{
		m_SellItemDanJia.Clear();
		int num = 0;
		int num2 = 0;
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		_ = list.Count;
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				num += item.m_TempItem.Amount_NOS;
				int num3 = 0;
				if (m_JiaoYiItemId > 0)
				{
					int m_IsCostAll = 0;
					int m_CostAllCount = 0;
					Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(item.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
					num3 = ((m_IsCostAll != 1) ? (item.selectedNum * costItemDic[m_JiaoYiItemId]) : (item.selectedNum * m_CostAllCount));
				}
				else
				{
					num3 = item.selectedNum * item.m_TempItem.GetSellPrice();
				}
				num2 += num3;
				if (!m_SellItemDanJia.ContainsKey(item))
				{
					m_SellItemDanJia[item] = num3 / item.m_TempItem.Amount_NOS;
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = (curPlayerModel = list.First());
			if (shopStoreViewItemModel.m_TempItem != null && m_SellCount > shopStoreViewItemModel.m_TempItem.Amount_NOS)
			{
				m_SellCount = shopStoreViewItemModel.m_TempItem.Amount_NOS;
			}
			m_SellCount = Mathf.Max(1, m_SellCount);
			shopStoreViewItemModel.selectedNum = m_SellCount;
			num = m_SellCount;
			int num4 = 0;
			if (m_JiaoYiItemId > 0)
			{
				int m_IsCostAll2 = 0;
				int m_CostAllCount2 = 0;
				Dictionary<int, int> costItemDic2 = ItemPrototype.GetCostItemDic(shopStoreViewItemModel.m_TempItem.Proto_NOS().itemId, ref m_IsCostAll2, ref m_CostAllCount2);
				num4 = ((m_IsCostAll2 != 1) ? (num * costItemDic2[m_JiaoYiItemId]) : (num * m_CostAllCount2));
			}
			else
			{
				num4 = num * shopStoreViewItemModel.m_TempItem.GetSellPrice();
			}
			num2 += num4;
			if (!m_SellItemDanJia.ContainsKey(shopStoreViewItemModel) && num != 0)
			{
				m_SellItemDanJia[shopStoreViewItemModel] = num4 / num;
			}
		}
		num2 += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.NpcChuShouGetMoreMoney, num2);
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
		num2 += Mathf.CeilToInt((float)num2 * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpShangDianShouJia, attriResult));
		m_ShangDaoPrice = Mathf.RoundToInt((float)(num2 * WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.ShangDao)) / 1000f * 0.2f);
		num2 += m_ShangDaoPrice;
		num2 = Mathf.Max(0, num2);
		if (m_ShangDaoPrice > 0)
		{
			m_ShangDaoPriceText.SetLocalText(LocalString.shangdao, m_ShangDaoPrice);
		}
		else
		{
			m_ShangDaoPriceText.SetLocalText("");
		}
		if (curPlayerModel != null)
		{
			player_InputField.text = curPlayerModel.selectedNum.ToString();
		}
		else
		{
			player_InputField.text = "0";
		}
		m_PlayerZongJiaText.SetLocalText(num2.ToString());
		m_SellZongJia = num2;
		if (m_JiaoYiItemId > 0)
		{
			m_PlayerQianShanBiNameText.SetLocalText(ItemPrototype.GetNameStr(m_JiaoYiItemId));
			m_PlayerMoneyCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JiaoYiItemId);
		}
		else
		{
			m_PlayerQianShanBiNameText.SetLocalText(LocalString.coin2);
			m_PlayerMoneyCount = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		}
		m_PlayerQianShanBiText.SetLocalText(m_PlayerMoneyCount.ToString());
		ForceUpdateLayout();
	}

	private void ChuShou()
	{
		if (m_NpcMoneyCount < m_SellZongJia || m_SellZongJia == 0)
		{
			if (m_SellZongJia == 0)
			{
				MessageBox.Instance.Show(LocalString.selectitem, null);
			}
			else
			{
				MessageBox.Instance.Show(LocalString.henomoney, null);
			}
			return;
		}
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId);
			if (m_JiaoYiItemId > 0)
			{
				shopStoreData.shopItemMoney -= m_SellZongJia;
				shopStoreData.shopItemMoney = ((shopStoreData.shopItemMoney >= 0) ? shopStoreData.shopItemMoney : 0);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_SellZongJia);
			}
			else
			{
				shopStoreData.shopMoney -= m_SellZongJia;
				shopStoreData.shopMoney = ((shopStoreData.shopMoney >= 0) ? shopStoreData.shopMoney : 0);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, m_SellZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
			}
		}
		else if (m_JiaoYiItemId > 0)
		{
			m_NpcEntity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_SellZongJia);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_SellZongJia);
		}
		else
		{
			m_NpcEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_SellZongJia);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, m_SellZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
		}
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item3 in list)
			{
				if (!m_SellItemDanJia.ContainsKey(item3))
				{
					return;
				}
				Item item = new Item();
				item.CreateData(item3.m_Item);
				ShopStoreData shopStoreData2 = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId);
				item.SetOverlap(item3.selectedNum);
				shopStoreData2.OnPlayerSellToShop(item, m_JiaoYiItemId, item3.selectedNum);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item3.m_Item, item3.selectedNum);
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = list[0];
			if (!m_SellItemDanJia.ContainsKey(shopStoreViewItemModel))
			{
				return;
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(shopStoreViewItemModel.m_Item, m_SellCount);
			Item item2 = new Item();
			item2.CreateData(shopStoreViewItemModel.m_Item);
			item2.SetOverlap(m_SellCount);
			Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId).OnPlayerSellToShop(item2, m_JiaoYiItemId, m_SellItemDanJia[shopStoreViewItemModel]);
		}
		curPlayerModel = null;
		curShopModel = null;
		RefreshAll();
		AudioController.PlayBtn("system_shangdianmai");
	}

	private void BuyItem(long itemId, Item buyItem, int num)
	{
		if (buyItem.IsEquip_NOS)
		{
			for (int i = 0; i < num; i++)
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, 1, mbPopMsgBox: false);
				if (item != null)
				{
					item.CreateData(buyItem);
					item.SetOverlap(1);
					buyItems.Add(item);
				}
			}
		}
		else
		{
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, num, mbPopMsgBox: false);
			if (item2 != null)
			{
				item2.CreateData(buyItem);
				item2.SetOverlap(num);
				buyItems.Add(item2);
			}
		}
	}

	private void GouMai()
	{
		if (m_PlayerMoneyCount < m_BuyZongJia)
		{
			MessageBox.Instance.Show(LocalString.nomoney5, null);
			return;
		}
		if (m_BuyZongJia <= 0 && m_KouCaiPrice <= 0)
		{
			MessageBox.Instance.Show(LocalString.selectitem, null);
			return;
		}
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId);
			if (shopStoreData != null)
			{
				if (m_JiaoYiItemId > 0)
				{
					shopStoreData.shopItemMoney += m_BuyZongJia;
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_BuyZongJia);
				}
				else
				{
					shopStoreData.shopMoney += m_BuyZongJia;
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_BuyZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
				}
			}
		}
		else if (m_JiaoYiItemId > 0)
		{
			m_NpcEntity.m_itemStorage.CreateAndAddByItemId(m_JiaoYiItemId, m_BuyZongJia);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_JiaoYiItemId, m_BuyZongJia);
		}
		else
		{
			m_NpcEntity.m_AttriManager.ModAttriField(AttriType.Money, m_BuyZongJia);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_BuyZongJia, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: false);
		}
		buyItems.Clear();
		List<ShopStoreViewItemModel> list = m_NpcBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count > 1 || (list.Count == 1 && list[0].m_PiLiang))
		{
			foreach (ShopStoreViewItemModel item in list)
			{
				long num = 0L;
				Item buyItem = null;
				bool flag = false;
				if (m_ShopId > 0)
				{
					if (item.m_ShopStoreItemData != null && item.m_ShopStoreItemData.ToItem() != null)
					{
						num = item.m_ShopStoreItemData.itemid;
						buyItem = item.m_ShopStoreItemData.ToItem();
						flag = true;
					}
				}
				else
				{
					num = item.m_Item.m_pProtoId;
					buyItem = item.m_Item;
				}
				if (num != 0L)
				{
					BuyItem(num, buyItem, item.selectedNum);
					if (flag)
					{
						item.m_ShopStoreItemData.amount = Math.Max(0, item.m_ShopStoreItemData.amount - item.selectedNum);
					}
					else
					{
						m_NpcEntity.m_itemStorage.RemoveItem(item.m_Item, item.selectedNum);
					}
				}
			}
		}
		else if (list.Count == 1 && !list[0].m_PiLiang)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = list[0];
			long num2 = 0L;
			Item buyItem2 = null;
			if (m_ShopId > 0)
			{
				if (shopStoreViewItemModel.m_ShopStoreItemData != null && shopStoreViewItemModel.m_ShopStoreItemData.ToItem() != null)
				{
					num2 = shopStoreViewItemModel.m_ShopStoreItemData.itemid;
					buyItem2 = shopStoreViewItemModel.m_ShopStoreItemData.ToItem();
				}
			}
			else
			{
				num2 = shopStoreViewItemModel.m_Item.m_pProtoId;
				buyItem2 = shopStoreViewItemModel.m_Item;
			}
			if (num2 != 0L)
			{
				BuyItem(num2, buyItem2, m_BuyCount);
				if (m_ShopId > 0)
				{
					if (shopStoreViewItemModel.m_ShopStoreItemData != null && shopStoreViewItemModel.m_ShopStoreItemData.ToItem() != null)
					{
						shopStoreViewItemModel.m_ShopStoreItemData.amount = Math.Max(0, shopStoreViewItemModel.m_ShopStoreItemData.amount - m_BuyCount);
					}
				}
				else
				{
					m_NpcEntity.m_itemStorage.RemoveItem(shopStoreViewItemModel.m_Item, m_BuyCount);
				}
			}
		}
		curShopModel = null;
		curPlayerModel = null;
		if (!WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.ContainsKey(m_NpcEntity.guid))
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.Add(m_NpcEntity.guid, m_BuyCount);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic[m_NpcEntity.guid] += m_BuyCount;
		}
		RefreshAll();
		AudioController.PlayBtn("system_shangdianmai");
		foreach (Item buyItem3 in buyItems)
		{
			if (buyItem3.Proto_NOS().notShowTip == 0)
			{
				string text = "";
				if (buyItem3.m_Quality > 0 && (ItemEquip.mTemplateList.ContainsKey(buyItem3.m_pProtoId) || (buyItem3.Proto_NOS().type == 3 && (buyItem3.Proto_NOS().subType == 12 || buyItem3.Proto_NOS().subType == 13))) && buyItem3.Proto_NOS().wordentrygroup > 0)
				{
					text = LocalString.weibo;
				}
				string qualityDesNew = Tools.GetQualityDesNew(buyItem3.m_Quality, $"{text + buyItem3.Name_NOS} x {buyItem3.GetOverlap()}");
				HintUILayer.Instance.PopGetItemMsg(qualityDesNew, LocalString.get, buyItem3.GetItemPro());
			}
		}
	}

	public void OpenFromShopId(NpcEntity npcEntity, long shopId)
	{
		StartCoroutine(OpenFromShopIdIE(npcEntity, shopId));
	}

	private IEnumerator OpenFromShopIdIE(NpcEntity npcEntity, long shopId)
	{
		m_ShopId = shopId;
		m_NpcEntity = npcEntity;
		m_DianMingText.SetLocalText(npcEntity.GetNpcName());
		m_PlayerHuoBiImg1.sprite = m_HuoBiSprite;
		m_PlayerHuoBiImg2.sprite = m_HuoBiSprite;
		m_NpcHuoBiImg1.sprite = m_HuoBiSprite;
		m_NpcHuoBiImg2.sprite = m_HuoBiSprite;
		m_TipText.SetLocalText(Stringlang.GetStr(5000081L));
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
		{
			ShopProto fisrtShopProtoBuyGroup = ShopProto.GetFisrtShopProtoBuyGroup(m_ShopId);
			m_JiaoYiItemId = fisrtShopProtoBuyGroup.costItem;
			m_PlayerHuoBiImg1.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
			m_PlayerHuoBiImg2.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
			m_NpcHuoBiImg1.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
			m_NpcHuoBiImg2.sprite = ItemPrototype.GetIcon(m_JiaoYiItemId);
			m_ChuShouBtn.SetActivate(active: false);
		}
		SetSelectData(isPlayer: true);
		SetSelectData(isPlayer: false);
		RefreshShopBag(m_NpcEntity.guid, m_ShopId);
		RefreshPlayerBag();
		yield return null;
		CalSellPrice();
		CalBuyPrice();
	}

	public void OpenFromNpc(NpcEntity npcEntity)
	{
		m_NpcEntity = npcEntity;
		m_DianMingText.SetLocalText(npcEntity.GetNpcName());
		m_PlayerHuoBiImg1.sprite = m_HuoBiSprite;
		m_PlayerHuoBiImg2.sprite = m_HuoBiSprite;
		m_NpcHuoBiImg1.sprite = m_HuoBiSprite;
		m_NpcHuoBiImg2.sprite = m_HuoBiSprite;
		m_TipText.SetLocalText(Stringlang.GetStr(5000081L));
		RefreshNpcBag(m_NpcEntity.guid);
		RefreshPlayerBag();
		CalSellPrice();
		CalBuyPrice();
	}

	public void RefreshAll(int type = 0)
	{
		StartCoroutine(RefreshAllIE(type));
	}

	private void RefreshNpcBag()
	{
		if (m_NpcEntity != null && m_ShopId > 0)
		{
			RefreshShopBag(m_NpcEntity.guid, m_ShopId);
		}
		else if (m_NpcEntity != null)
		{
			RefreshNpcBag(m_NpcEntity.guid);
		}
	}

	private IEnumerator RefreshAllIE(int type = 0)
	{
		if (type != 1)
		{
			if (m_NpcEntity != null && m_ShopId > 0)
			{
				if (type != 0)
				{
					SetSelectData(isPlayer: false);
				}
				RefreshShopBag(m_NpcEntity.guid, m_ShopId);
			}
			else if (m_NpcEntity != null)
			{
				SetSelectData(isPlayer: false);
				RefreshNpcBag(m_NpcEntity.guid);
			}
		}
		yield return null;
		if (type != 2)
		{
			if (type != 0)
			{
				SetSelectData(isPlayer: true);
			}
			RefreshPlayerBag();
			RefreshPiLiang();
		}
		yield return null;
		CheckPiLiangChuShou();
		CheckPiLiangGouMai();
	}

	private bool CheckNpcChange()
	{
		if (!npcInput.Equals(m_NpcInputName.text) || npcLevel != m_NpcLevel.value || npcSort != m_NpcSort.value)
		{
			npcInput = m_NpcInputName.text;
			npcLevel = m_NpcLevel.value;
			npcSort = m_NpcSort.value;
			return true;
		}
		return false;
	}

	private bool CheckPlayerChange()
	{
		if (!playerInput.Equals(m_PlayerInputName.text) || playerLevel != m_PlayerLevel.value || playerSort != m_PlayerSort.value)
		{
			playerInput = m_PlayerInputName.text;
			playerLevel = m_PlayerLevel.value;
			playerSort = m_PlayerSort.value;
			return true;
		}
		return false;
	}

	public void RefreshShopBag(long shopNpcId, long shopId)
	{
		List<ShopStoreViewItemModel> piliangModels = new List<ShopStoreViewItemModel>();
		if (m_PiLiangGouMai)
		{
			piliangModels = m_NpcBagItemsAdapter.Data.Where((ShopStoreViewItemModel model) => model.m_PiLiang && model.Selected && model.m_ShopStoreItemData.amount > 0).ToList();
		}
		m_ShopItems = Singleton<ShopStoreSystem>.Instance.OnEnterShopMode(shopNpcId, shopId);
		List<ShopStoreViewItemModel> source = (from e in m_ShopItems
			where e.Amount > 0 || (ShopProto.GetInfoByShopAndItem(m_ShopId, e.ItemID) != null && ShopProto.GetInfoByShopAndItem(m_ShopId, e.ItemID).isQuota == 1)
			select new ShopStoreViewItemModel
			{
				m_ShopStoreItemData = e,
				m_PiLiang = m_PiLiangGouMai
			}).ToList();
		List<Item> allItems = source.Select((ShopStoreViewItemModel e) => e.m_TempItem).ToList();
		List<Item> itemsNew = GetItemsNew(m_NpcBagFilterToggles, allItems);
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_ShopStoreItemData.itemid)).ToList();
		source = FilterModel(isPlayer: false, source);
		source = source.Where((ShopStoreViewItemModel e) => piliangModels.Find((ShopStoreViewItemModel p) => p.m_TempItem.Proto_NOS().itemId == e.m_ShopStoreItemData.itemid) == null).ToList();
		bool flag = false;
		foreach (ShopStoreViewItemModel item in source)
		{
			if (item.Selected)
			{
				flag = true;
				break;
			}
		}
		if (!flag && source.Count > 0 && piliangModels.Count <= 0 && !m_PiLiangGouMai)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = source.FirstOrDefault((ShopStoreViewItemModel p) => p.m_TempItem.Amount_NOS > 0);
			if (shopStoreViewItemModel != null)
			{
				shopStoreViewItemModel.Selected = true;
			}
			curShopModel = shopStoreViewItemModel;
		}
		if (piliangModels.Count > 0)
		{
			piliangModels.AddRange(source);
			source = piliangModels;
		}
		m_NpcBagItemsAdapter.SetItems(source);
	}

	public void RefreshPlayerBag()
	{
		List<ShopStoreViewItemModel> piliangModels = new List<ShopStoreViewItemModel>();
		if (m_PiLiangChuShou)
		{
			piliangModels = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel model) => model.m_PiLiang && model.Selected && model.m_TempItem.Amount_NOS > 0).ToList();
		}
		List<Item> list = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
		if (m_JiaoYiItemId > 0)
		{
			list = list.Where(delegate(Item e)
			{
				int m_IsCostAll = 0;
				int m_CostAllCount = 0;
				Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(e.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
				if (m_IsCostAll == 1)
				{
					return true;
				}
				return costItemDic.ContainsKey(m_JiaoYiItemId) ? true : false;
			}).ToList();
		}
		List<ShopStoreViewItemModel> source = (from e in list
			where e.Proto_NOS().cost != 0
			select new ShopStoreViewItemModel
			{
				m_Item = e,
				isPlayer = true,
				m_PiLiang = m_PiLiangChuShou
			}).ToList();
		List<Item> itemsNew = GetItemsNew(m_PlayerBagFilterToggles, list);
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		source = FilterModel(isPlayer: true, source);
		source = source.Where((ShopStoreViewItemModel e) => !piliangModels.Exists((ShopStoreViewItemModel p) => p.m_TempItem.Proto_NOS().itemId == e.m_Item.Proto_NOS().itemId)).ToList();
		bool flag = false;
		foreach (ShopStoreViewItemModel item in source)
		{
			if (item.Selected)
			{
				flag = true;
				break;
			}
		}
		if (!flag && source.Count > 0 && piliangModels.Count <= 0 && !m_PiLiangChuShou)
		{
			source.FirstOrDefault().Selected = true;
			curPlayerModel = source.FirstOrDefault();
		}
		if (piliangModels.Count > 0)
		{
			piliangModels.AddRange(source);
			source = piliangModels;
		}
		m_PlayerBagItemsAdapter.SetItems(source);
	}

	public void RefreshNpcBag(long shopNpcId)
	{
		List<Item> allItemsAsItem = (WorldManager.Instance.GetEntity(shopNpcId) as NpcEntity).m_itemStorage.GetAllItemsAsItem(IncEqu: false);
		List<ShopStoreViewItemModel> source = allItemsAsItem.Select((Item e) => new ShopStoreViewItemModel
		{
			m_Item = e,
			shopId = m_ShopId,
			isPlayer = false
		}).ToList();
		List<Item> itemsNew = GetItemsNew(m_NpcBagFilterToggles, allItemsAsItem);
		HashSet<long> showItemIds = itemsNew.Select((Item e) => e.m_pProtoId).ToHashSet();
		source = source.Where((ShopStoreViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).ToList();
		m_NpcBagItemsAdapter.SetItems(source);
	}

	private List<ShopStoreViewItemModel> FilterModel(bool isPlayer, List<ShopStoreViewItemModel> models)
	{
		int num = 0;
		bool isAscending = false;
		bool flag = false;
		string empty = string.Empty;
		if (isPlayer)
		{
			num = m_PlayerLevel.value;
			isAscending = m_PlayerSort.value == 1;
			empty = m_PlayerInputName.text;
		}
		else
		{
			num = m_NpcLevel.value;
			isAscending = m_NpcSort.value == 1;
			empty = m_NpcInputName.text;
		}
		flag = num == 0;
		List<ShopStoreViewItemModel> list = new List<ShopStoreViewItemModel>();
		foreach (ShopStoreViewItemModel model in models)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = model;
			if (flag)
			{
				if (string.IsNullOrEmpty(empty))
				{
					list.Add(model);
				}
				else if (isFullMatch)
				{
					if (shopStoreViewItemModel.m_TempItem.Name_NOS.Equals(empty))
					{
						list.Add(model);
					}
				}
				else if (shopStoreViewItemModel.m_TempItem.Name_NOS.Contains(empty))
				{
					list.Add(model);
				}
			}
			else
			{
				if (shopStoreViewItemModel.m_TempItem.m_Level != num - 1)
				{
					continue;
				}
				if (string.IsNullOrEmpty(empty))
				{
					list.Add(model);
				}
				else if (isFullMatch)
				{
					if (shopStoreViewItemModel.m_TempItem.Name_NOS.Equals(empty))
					{
						list.Add(model);
					}
				}
				else if (shopStoreViewItemModel.m_TempItem.Name_NOS.Contains(empty))
				{
					list.Add(model);
				}
			}
		}
		list.Sort(delegate(ShopStoreViewItemModel item1, ShopStoreViewItemModel item2)
		{
			if (item1 == null)
			{
				if (item2 != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (item2 == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			int num2 = (num2 = item1.m_TempItem.m_Level.CompareTo(item2.m_TempItem.m_Level));
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item1.m_TempItem.m_Quality.CompareTo(item2.m_TempItem.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item1.m_TempItem.GetSellPrice().CompareTo(item2.m_TempItem.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return list;
	}

	public void CheckPiLiang(ShopStoreViewItemListAdapter adapter, ShopStoreViewItemModel curModel)
	{
		if (adapter == m_PlayerBagItemsAdapter)
		{
			curPlayerModel = (curModel.Selected ? curModel : null);
			CheckPiLiangChuShou();
			curShopModel = null;
			npc_InputField.text = "0";
		}
		else if (adapter == m_NpcBagItemsAdapter)
		{
			curShopModel = (curModel.Selected ? curModel : null);
			CheckPiLiangGouMai();
			curPlayerModel = null;
			player_InputField.text = "0";
		}
	}

	public void CheckPiLiangChuShou()
	{
		List<ShopStoreViewItemModel> list = m_PlayerBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count <= 0)
		{
			curPlayerModel = null;
		}
		if (list.Count == 1 && !list[0].m_PiLiang)
		{
			if (curPlayerModel != null)
			{
				curPlayerModel.selectedNum = 0;
			}
			list[0].selectedNum = 1;
		}
		m_SellCount = 0;
		ChangeSellCount(0);
	}

	public void CheckPiLiangGouMai()
	{
		List<ShopStoreViewItemModel> list = m_NpcBagItemsAdapter.Data.Where((ShopStoreViewItemModel e) => e.Selected).ToList();
		if (list.Count <= 0)
		{
			curShopModel = null;
		}
		if (list.Count == 1 && !list[0].m_PiLiang)
		{
			if (curShopModel != null)
			{
				curShopModel.selectedNum = 0;
			}
			list[0].selectedNum = 1;
		}
		m_BuyCount = 0;
		ChangeBuyCount(0);
	}

	public void PiLiangChuShou()
	{
		curPlayerModel = null;
		player_InputField.text = "0";
		m_PiLiangChuShou = !m_PiLiangChuShou;
		m_PiLiangChuShouBtn.image.sprite = (m_PiLiangChuShou ? m_ActivePiLiangChuShouSprite : m_UnActivePiLiangChuShouSprite);
		m_PlayerBagItemsAdapter.SetPiLiang(m_PiLiangChuShou);
		CalSellPrice();
	}

	public void PiLiangGouMai()
	{
		curShopModel = null;
		npc_InputField.text = "1";
		m_PiLiangGouMai = !m_PiLiangGouMai;
		m_PiLiangGouMaiBtn.image.sprite = (m_PiLiangGouMai ? m_ActivePiLiangGouMaiSprite : m_UnActivePiLiangGouMaiSprite);
		m_NpcBagItemsAdapter.SetPiLiang(m_PiLiangGouMai);
		CalBuyPrice();
	}

	public void RefreshPiLiang()
	{
		m_PlayerBagItemsAdapter.SetPiLiang(m_PiLiangChuShou);
		m_NpcBagItemsAdapter.SetPiLiang(m_PiLiangGouMai);
	}

	private void ForceUpdateLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(playMoney);
		LayoutRebuilder.ForceRebuildLayoutImmediate(npcMoney);
		LayoutRebuilder.ForceRebuildLayoutImmediate(playZhongJia);
		LayoutRebuilder.ForceRebuildLayoutImmediate(npcZhongJia);
	}

	private void ShowTip()
	{
		if (m_TipText.transform.parent.gameObject.activeSelf)
		{
			m_TipText.transform.parent.SetActivate(active: false);
		}
		else
		{
			m_TipText.transform.parent.SetActivate(active: true);
		}
	}

	private void RefreshColor(int index, int length, bool isPlayer)
	{
		RectTransform rectTransform = (isPlayer ? playerBagSelectNew : npcBagSelectNew);
		for (int i = 0; i < length; i++)
		{
			TextMeshProUGUI childComponentRecursively = rectTransform.GetChild(i).GetChildComponentRecursively<TextMeshProUGUI>("Text");
			Color color;
			if (index == i)
			{
				ColorUtility.TryParseHtmlString("#c89f6f", out color);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#565656", out color);
			}
			childComponentRecursively.color = color;
		}
	}

	private void SetSelectData(bool isPlayer)
	{
		List<Toggle> list = (isPlayer ? m_PlayerBagFilterToggles : m_NpcBagFilterToggles);
		RectTransform rectTransform = (isPlayer ? playerBagSelectNew : npcBagSelectNew);
		int key = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].isOn)
			{
				key = i;
			}
		}
		List<string> data = new List<string>();
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic[key]);
		if (data.Count > rectTransform.childCount)
		{
			int num = data.Count - rectTransform.childCount;
			for (int j = 0; j < num; j++)
			{
				UnityEngine.Object.Instantiate(BagSelectPrefabNew.gameObject, rectTransform);
			}
			for (int k = 0; k < rectTransform.childCount; k++)
			{
				int index = k;
				Transform child = rectTransform.GetChild(k);
				child.SetActivate(active: true);
				TextMeshProUGUI childComponentRecursively = child.GetChildComponentRecursively<TextMeshProUGUI>("Text");
				child.FindChildRecursively("line").SetActivate(active: true);
				childComponentRecursively.SetLocalText(data[k]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					m_FilterIndex = index - 1;
					m_FilterIndexStr = data[index];
					RefreshColor(index, data.Count, isPlayer);
					if (isPlayer)
					{
						RefreshPlayerBag();
						CalSellPrice();
					}
					else
					{
						RefreshNpcBag();
						CalBuyPrice();
					}
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < rectTransform.childCount; num2++)
			{
				int index2 = num2;
				Transform child2 = rectTransform.GetChild(num2);
				if (num2 < data.Count)
				{
					child2.SetActivate(active: true);
					TextMeshProUGUI childComponentRecursively2 = child2.GetChildComponentRecursively<TextMeshProUGUI>("Text");
					child2.FindChildRecursively("line").SetActivate(active: true);
					childComponentRecursively2.SetLocalText(data[num2]);
					child2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
					{
						m_FilterIndex = index2 - 1;
						m_FilterIndexStr = data[index2];
						RefreshColor(index2, data.Count, isPlayer);
						if (isPlayer)
						{
							RefreshPlayerBag();
							CalSellPrice();
						}
						else
						{
							RefreshNpcBag();
							CalBuyPrice();
						}
					};
				}
				else
				{
					child2.SetActivate(active: false);
				}
			}
		}
		int index3 = data.Count - 1;
		rectTransform.GetChild(index3).FindChildRecursively("line").SetActivate(active: false);
		rectTransform.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private bool CheckFilter(Item item)
	{
		if (type == 0)
		{
			return true;
		}
		item.InitFilterType();
		if (item.filterType == type && (subtype == -1 || item.filterTypesubType == subtype))
		{
			return true;
		}
		return false;
	}

	private List<Item> GetItemsNew(List<Toggle> toggles, List<Item> allItems)
	{
		type = 0;
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				type = i;
			}
		}
		subtype = m_FilterIndex;
		if (type == 0 && subtype == -1)
		{
			return allItems;
		}
		if (type != 0)
		{
			subtype++;
		}
		List<Item> list = new List<Item>();
		for (int j = 0; j < allItems.Count; j++)
		{
			if (CheckFilter(allItems[j]))
			{
				list.Add(allItems[j]);
			}
		}
		return list;
	}

	private List<ItemPrototype> GetShowItems(List<Toggle> toggles, List<ItemPrototype> allItems)
	{
		int num = 0;
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				num = i;
			}
		}
		List<ItemPrototype> list = new List<ItemPrototype>();
		switch (num)
		{
		case 0:
			list = allItems;
			break;
		case 1:
			foreach (ItemPrototype allItem in allItems)
			{
				ItemPrototype itemPrototype7 = allItem;
				if (itemPrototype7.type == 1 && itemPrototype7.subType == 1)
				{
					list.Add(allItem);
				}
			}
			break;
		case 2:
			foreach (ItemPrototype allItem2 in allItems)
			{
				ItemPrototype itemPrototype6 = allItem2;
				if (itemPrototype6.type == 1 && ((itemPrototype6.subType >= 2) & (itemPrototype6.subType <= 4)))
				{
					list.Add(allItem2);
				}
			}
			break;
		case 3:
			foreach (ItemPrototype allItem3 in allItems)
			{
				ItemPrototype itemPrototype5 = allItem3;
				if (itemPrototype5.type == 1 && ((itemPrototype5.subType >= 5) & (itemPrototype5.subType <= 8)))
				{
					list.Add(allItem3);
				}
			}
			break;
		case 4:
			foreach (ItemPrototype allItem4 in allItems)
			{
				ItemPrototype itemPrototype4 = allItem4;
				if (itemPrototype4.type == 4 && itemPrototype4.subType <= 6)
				{
					list.Add(allItem4);
				}
			}
			break;
		case 5:
			foreach (ItemPrototype allItem5 in allItems)
			{
				if (allItem5.type == 3)
				{
					list.Add(allItem5);
				}
			}
			break;
		case 6:
			foreach (ItemPrototype allItem6 in allItems)
			{
				ItemPrototype itemPrototype3 = allItem6;
				if (itemPrototype3.type == 4 && itemPrototype3.subType > 6 && itemPrototype3.subType != 15 && itemPrototype3.subType != 8 && itemPrototype3.subType != 16)
				{
					list.Add(allItem6);
				}
			}
			break;
		case 7:
			foreach (ItemPrototype allItem7 in allItems)
			{
				ItemPrototype itemPrototype2 = allItem7;
				if (itemPrototype2.type == 4 && (itemPrototype2.subType == 15 || itemPrototype2.subType == 8 || itemPrototype2.subType == 16))
				{
					list.Add(allItem7);
				}
			}
			break;
		case 8:
			foreach (ItemPrototype allItem8 in allItems)
			{
				ItemPrototype itemPrototype = allItem8;
				if (itemPrototype.type == 4 && itemPrototype.subType == 3)
				{
					list.Add(allItem8);
				}
			}
			break;
		}
		return list;
	}

	private void UpdateShopRefreshTime()
	{
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId);
			if (shopStoreData != null)
			{
				float refreshRemainTime = shopStoreData.GetRefreshRemainTime();
				TimeSpan timeSpan = TimeSpan.FromSeconds(refreshRemainTime);
				_ = timeSpan.Minutes;
				_ = timeSpan.Seconds;
				m_ShopRemainRefreshTimeText?.SetLocalText(Tools.GetRemainTimeDate(refreshRemainTime));
				m_ShuaXingBtnJiaGeText?.SetLocalText(LocalString.refresh, shopStoreData.refreshCost.ToString());
			}
		}
		else
		{
			m_ShopRemainRefreshTimeText?.SetLocalText("");
			m_ShuaXingBtnJiaGeText?.SetLocalText(LocalString.refresh, "");
		}
	}

	private void ForceRefreshShopItems()
	{
		if (m_ShopId > 0)
		{
			ShopStoreData shopStoreData = Singleton<ShopStoreSystem>.Instance.GetShopStoreData(m_NpcEntity.guid, m_ShopId);
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= shopStoreData.refreshCost)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -shopStoreData.refreshCost);
				shopStoreData.Refresh(isForce: true);
				OpenFromShopId(m_NpcEntity, m_ShopId);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.shoprefresh);
			}
			else
			{
				MessageBox.Instance.Show(LocalString.moneyunsatisfied, null);
			}
		}
		RefreshAll();
	}

	public void SetItemsCanvasSortOrder()
	{
		Canvas component = GetComponent<Canvas>();
		m_IsCanvasOrderOverried = true;
		Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT);
		if (form != null)
		{
			Canvas component2 = form.GetComponent<Canvas>();
			if (component2 != null)
			{
				component2.sortingOrder = component.sortingOrder - 1;
			}
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW;
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f));
		if (uiBlurCustomPass != null)
		{
			s.Join(DOTween.To(() => uiBlurCustomPass.blurRadius, delegate(float v)
			{
				uiBlurCustomPass.blurRadius = v;
			}, 0f, 0.25f));
		}
		s.AppendCallback(delegate
		{
			if (!SafeClose())
			{
				Close();
			}
		});
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, new Vector2(-210f, 40f));
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).OnClickClose(isFinishNotClose: true);
	}

	public override void Close()
	{
		base.Close();
		AudioController.PlayBtn("system_tongyongguan");
	}
}
