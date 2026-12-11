using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PaiMaiHangView : Form
{
	public static PaiMaiHangView Instance;

	public RectTransform bgMask;

	public RectTransform mask2;

	public Button m_Help;

	public RectTransform m_HelpInfo;

	public Toggle m_JingPaiToggle;

	public Toggle m_GouMaiToggle;

	public Sprite m_AnNiuAn;

	public Sprite m_AnNiuLiang;

	public Button m_ShuaXinBtn;

	public Button m_CloseBtn;

	public PaiMaiHangListItemAdapter m_PaiMaiHangListItemAdapter;

	public RectTransform m_RightPanel;

	public Image m_DaoJuImg;

	public TextMeshProUGUI m_DaoJuName;

	public TextMeshProUGUI m_DaoJuFenLeiText;

	public TextMeshProUGUI m_WuPingJieShaoText;

	public RectTransform m_GuaPaiZhongPart;

	public RectTransform m_GuaPaiPart;

	public RectTransform m_JingPaiPart;

	public ItemDetailView itemDetailView;

	public RectTransform jiagePanel;

	public TMP_InputField jiageField;

	public TextMeshProUGUI jiageText;

	public TextMeshProUGUI chenggonglvText;

	public Button btn_OK;

	public Image itemType;

	public Image itemIcon;

	public Image itemQuality;

	public TextMeshProUGUI titleText;

	public TextMeshProUGUI dijiaText;

	public TextMeshProUGUI cankaoJiaText;

	public TextMeshProUGUI successText;

	public Button recordBtn;

	public RectTransform redRect;

	public TextMeshProUGUI huojiaText;

	public RectTransform recordPanel;

	public UIItemGrid dealGrid;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private PaiMaiHangListItem m_SelectedPaiMaiHangItem;

	private Item m_SelectedGuaPaiItem;

	public List<Item> m_JingPaiItems = new List<Item>();

	public long enterNpcId;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		m_JingPaiToggle.onValueChanged.RemoveAllListeners();
		m_JingPaiToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				RefreshPanelList();
			}
		});
		m_GouMaiToggle.onValueChanged.RemoveAllListeners();
		m_GouMaiToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				RefreshPanelList();
			}
		});
		m_HelpInfo.SetActivate(active: false);
		m_Help.onClick.RemoveAllListeners();
		m_Help.onClick.AddListener(delegate
		{
			m_HelpInfo.SetActivate(!m_HelpInfo.gameObject.activeSelf);
		});
		m_ShuaXinBtn.onClick.RemoveAllListeners();
		m_ShuaXinBtn.onClick.AddListener(delegate
		{
			OnShuaXinClick();
		});
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		m_RightPanel.gameObject.SetActive(value: false);
		jiagePanel.SetActivate(active: false);
		recordPanel.SetActivate(active: false);
		if (recordBtn != null)
		{
			recordBtn.onClick.AddListener(OnClickRecord);
			List<Item> listingItems = Singleton<BuYeJingManager>.Instance.m_ListingItems;
			List<Item> paiMaiHangJingPaiItems = Singleton<BuYeJingManager>.Instance.m_PaiMaiHangJingPaiItems;
			listingItems.AddRange(paiMaiHangJingPaiItems.Where((Item x) => x.m_YiChengJiao));
			redRect.SetActivate(!Singleton<BuYeJingManager>.Instance.hasChecked && listingItems.Count > 0);
		}
		mask2.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
	}

	private void OnClickRecord()
	{
		recordPanel.SetActivate(active: true);
		Singleton<BuYeJingManager>.Instance.hasChecked = true;
		RefreshRecord();
	}

	public void RefreshRecord()
	{
		List<Item> listingItems = Singleton<BuYeJingManager>.Instance.m_ListingItems;
		List<Item> paiMaiHangJingPaiItems = Singleton<BuYeJingManager>.Instance.m_PaiMaiHangJingPaiItems;
		listingItems.AddRange(paiMaiHangJingPaiItems.Where((Item x) => x.m_YiChengJiao));
		dealGrid.DataProvider = listingItems.ConvertAll((Converter<Item, UIItemData>)((Item x) => x));
		redRect.SetActivate(!Singleton<BuYeJingManager>.Instance.hasChecked && dealGrid.DataProvider.Count > 0);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_JingPaiToggle.SetIsOnWithoutNotify(value: true);
		RefreshPanelList();
	}

	protected override void Update()
	{
		base.Update();
		BagTipView bagTipView = FormManager.Instance.Find("BagTipView") as BagTipView;
		if (bagTipView == null || bagTipView.IsClosed() || !bagTipView.gameObject.activeSelf || !bagTipView.content.gameObject.activeSelf)
		{
			m_DisableEscClose = false;
		}
		else
		{
			m_DisableEscClose = true;
		}
	}

	public void OnShuaXinClick()
	{
		m_SelectedPaiMaiHangItem = null;
		RefreshSelectedItem();
		if (Singleton<BuYeJingManager>.Instance.m_PaiMaiHangRefreshTime > 0)
		{
			Singleton<BuYeJingManager>.Instance.RefreshPaiMaiHangJingPaiItems();
			Tools.ShowItemUsedPop(string.Format(LocalString.refreshsuccess, Singleton<BuYeJingManager>.Instance.m_PaiMaiHangRefreshTime));
			RefreshPanelList();
		}
		else
		{
			Tools.ShowItemUsedPop(LocalString.norefreshtimes);
		}
	}

	public void RefreshPanelList()
	{
		if (m_GouMaiToggle.isOn)
		{
			OnGuaPaiToggleClick();
		}
		else
		{
			OnJingPaiToggleClick();
		}
	}

	public void OpenGuaPai()
	{
		m_GouMaiToggle.SetIsOnWithoutNotify(value: true);
		OnGuaPaiToggleClick();
	}

	public void OnGuaPaiToggleClick()
	{
		m_SelectedPaiMaiHangItem = null;
		RefreshSelectedItem();
		recordBtn.SetActivate(active: true);
		List<PaiMaiHangListItemModel> list = new List<PaiMaiHangListItemModel>();
		List<Item> listingItems = Singleton<BuYeJingManager>.Instance.m_ListingItems;
		foreach (Item item in listingItems)
		{
			list.Add(new PaiMaiHangListItemModel
			{
				m_Item = item
			});
		}
		for (int i = list.Count; i < 12; i++)
		{
			list.Add(new PaiMaiHangListItemModel
			{
				m_Item = null
			});
		}
		if (huojiaText != null)
		{
			huojiaText.SetLocalText(LocalString.mytanwei, listingItems.Count, Mathf.Max(12, listingItems.Count));
		}
		m_PaiMaiHangListItemAdapter.SetItems(list);
	}

	public void OnJingPaiToggleClick()
	{
		m_SelectedPaiMaiHangItem = null;
		RefreshSelectedItem();
		recordBtn.SetActivate(active: false);
		List<PaiMaiHangListItemModel> list = new List<PaiMaiHangListItemModel>();
		foreach (Item paiMaiHangJingPaiItem in Singleton<BuYeJingManager>.Instance.m_PaiMaiHangJingPaiItems)
		{
			list.Add(new PaiMaiHangListItemModel
			{
				m_Item = paiMaiHangJingPaiItem
			});
		}
		if (huojiaText != null)
		{
			huojiaText.SetLocalText(LocalString.huojia);
		}
		m_PaiMaiHangListItemAdapter.SetItems(list);
	}

	public void OnItemSelected(PaiMaiHangListItem paiMaiHangListItem)
	{
		if (paiMaiHangListItem.item != null)
		{
			m_SelectedGuaPaiItem = null;
			if (m_SelectedPaiMaiHangItem != null)
			{
				m_SelectedPaiMaiHangItem.UnSelected();
			}
			m_SelectedPaiMaiHangItem = paiMaiHangListItem;
			m_SelectedPaiMaiHangItem.Selected();
			RefreshSelectedItem();
		}
	}

	public void RefreshSelectedItem()
	{
		m_GuaPaiZhongPart.SetActivate(active: false);
		m_GuaPaiPart.SetActivate(active: false);
		m_JingPaiPart.SetActivate(active: false);
		m_RightPanel.SetActivate(active: false);
		if (m_SelectedGuaPaiItem != null)
		{
			m_RightPanel.SetActivate(active: true);
			m_GuaPaiPart.SetActivate(active: true);
			Button guapaibtn = m_GuaPaiPart.FindChildCustom<Button>("Button");
			if (AppGame.Instance.m_MobileTest)
			{
				itemDetailView.ShowItem(m_SelectedGuaPaiItem);
				guapaibtn.onClick.RemoveAllListeners();
				guapaibtn.onClick.AddListener(delegate
				{
					RefreshItemForMobile();
				});
				return;
			}
			m_DaoJuImg.sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_SelectedGuaPaiItem.GetItemPro().icon);
			m_DaoJuName.SetLocalText(m_SelectedGuaPaiItem.NameDesWithIntensify_NOS);
			m_DaoJuFenLeiText.SetLocalText((m_SelectedGuaPaiItem.Proto_NOS().type == 1) ? LocalString.zhuang : LocalString.item2);
			m_WuPingJieShaoText.SetLocalText(m_SelectedGuaPaiItem.Description_NOS);
			TextMeshProUGUI text = m_GuaPaiPart.FindChildCustom<TextMeshProUGUI>("cankaojiaText");
			TMP_InputField dijiaInput = m_GuaPaiPart.FindChildCustom<TMP_InputField>("DiJiaInputField (TMP)");
			TextMeshProUGUI chenggonglvText = m_GuaPaiPart.FindChildCustom<TextMeshProUGUI>("chenggonglvText");
			text.SetLocalText(m_SelectedGuaPaiItem.GetPrice().ToString());
			dijiaInput.text = m_SelectedGuaPaiItem.GetPrice().ToString();
			float mincgl = 0f;
			if (m_SelectedGuaPaiItem.m_Level == 5)
			{
				mincgl = 0.2f;
			}
			else if (m_SelectedGuaPaiItem.m_Level == 6)
			{
				mincgl = 0.1f;
			}
			float t = (m_SelectedGuaPaiItem.GetPrice() - m_SelectedGuaPaiItem.GetPrice()) / (m_SelectedGuaPaiItem.GetPrice() * 9);
			float cgl = Mathf.Lerp(0.99f, mincgl, t) * 100f;
			chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
			dijiaInput.onEndEdit.RemoveAllListeners();
			dijiaInput.onEndEdit.AddListener(delegate(string value)
			{
				if (float.TryParse(value, out var result))
				{
					if (result > (float)(m_SelectedGuaPaiItem.GetPrice() * 10))
					{
						dijiaInput.text = (m_SelectedGuaPaiItem.GetPrice() * 10).ToString();
					}
					else
					{
						float t3 = (float.Parse(value) - (float)m_SelectedGuaPaiItem.GetPrice()) / ((float)m_SelectedGuaPaiItem.GetPrice() * 9f);
						float cgl2 = Mathf.Lerp(0.99f, mincgl, t3) * 100f;
						chenggonglvText.SetLocalText(cgl2.ToString("#0.00") + "%");
						guapaibtn.onClick.RemoveAllListeners();
						guapaibtn.onClick.AddListener(delegate
						{
							OnClickRightGuaPai(int.Parse(dijiaInput.text), cgl2 / 100f);
						});
					}
				}
				else
				{
					chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
				}
			});
			dijiaInput.onValueChanged.RemoveAllListeners();
			dijiaInput.onValueChanged.AddListener(delegate(string value)
			{
				if (float.TryParse(value, out var result))
				{
					if (result > (float)(m_SelectedGuaPaiItem.GetPrice() * 10))
					{
						dijiaInput.text = (m_SelectedGuaPaiItem.GetPrice() * 10).ToString();
					}
					else
					{
						float t3 = (float.Parse(value) - (float)m_SelectedGuaPaiItem.GetPrice()) / ((float)m_SelectedGuaPaiItem.GetPrice() * 9f);
						float cgl2 = Mathf.Lerp(0.99f, mincgl, t3) * 100f;
						chenggonglvText.SetLocalText(cgl2.ToString("#0.00") + "%");
						guapaibtn.onClick.RemoveAllListeners();
						guapaibtn.onClick.AddListener(delegate
						{
							OnClickRightGuaPai(int.Parse(dijiaInput.text), cgl2 / 100f);
						});
					}
				}
				else
				{
					chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
				}
			});
			guapaibtn.onClick.RemoveAllListeners();
			guapaibtn.onClick.AddListener(delegate
			{
				OnClickRightGuaPai(int.Parse(dijiaInput.text), cgl / 100f);
			});
			return;
		}
		if (m_SelectedPaiMaiHangItem == null)
		{
			m_RightPanel.SetActivate(active: false);
			return;
		}
		m_RightPanel.SetActivate(active: true);
		Item selectedItem = m_SelectedPaiMaiHangItem.item;
		if (AppGame.Instance.m_MobileTest)
		{
			itemDetailView.ShowItem(selectedItem);
		}
		else
		{
			m_DaoJuImg.sprite = Tools.GetIconSprite(IconType.IT_ITEM, selectedItem.GetItemPro().icon);
			m_DaoJuName.SetLocalText(selectedItem.NameDesWithIntensify_NOS);
			m_DaoJuFenLeiText.SetLocalText((selectedItem.Proto_NOS().type == 1) ? LocalString.zhuang : LocalString.item2);
			m_WuPingJieShaoText.SetLocalText(selectedItem.Description_NOS);
		}
		if (selectedItem.m_GuaPaiShiJian > 0.0)
		{
			m_GuaPaiZhongPart.SetActivate(active: true);
			m_GuaPaiZhongPart.FindChildCustom<TextMeshProUGUI>("dijiaText").SetLocalText(selectedItem.m_GuaPaiJiaGe.ToString());
			return;
		}
		if (selectedItem.m_YiChuJia && selectedItem.m_YiChengJiao)
		{
			m_JingPaiPart.SetActivate(active: false);
			return;
		}
		m_JingPaiPart.SetActivate(active: true);
		Button guapaibtn2 = m_JingPaiPart.FindChildCustom<Button>("Button");
		if (AppGame.Instance.m_MobileTest)
		{
			guapaibtn2.onClick.RemoveAllListeners();
			guapaibtn2.onClick.AddListener(delegate
			{
				RefreshItemForMobile();
			});
			return;
		}
		TextMeshProUGUI text2 = m_JingPaiPart.FindChildCustom<TextMeshProUGUI>("cankaojiaText");
		TMP_InputField dijiaInput2 = m_JingPaiPart.FindChildCustom<TMP_InputField>("DiJiaInputField (TMP)");
		TextMeshProUGUI chenggonglvText2 = m_JingPaiPart.FindChildCustom<TextMeshProUGUI>("chenggonglvText");
		text2.SetLocalText(selectedItem.GetPrice().ToString());
		float mincgl2 = 0f;
		if (selectedItem.m_Level == 5)
		{
			mincgl2 = 0.2f;
		}
		else if (selectedItem.m_Level == 6)
		{
			mincgl2 = 0.1f;
		}
		float t2 = (float.Parse(dijiaInput2.text) - (float)selectedItem.GetPrice()) / (float)(selectedItem.GetPrice() * 9);
		float num = Mathf.Lerp(mincgl2, 0.99f, t2) * 100f;
		chenggonglvText2.SetLocalText(num.ToString("#0.00") + "%");
		dijiaInput2.onEndEdit.RemoveAllListeners();
		dijiaInput2.onEndEdit.AddListener(delegate(string value)
		{
			if (int.TryParse(value, out var result) && result > m_SelectedPaiMaiHangItem.item.GetPrice() * 10)
			{
				dijiaInput2.text = (m_SelectedPaiMaiHangItem.item.GetPrice() * 10).ToString();
			}
			else
			{
				float t3 = (float.Parse(value) - (float)selectedItem.GetPrice()) / (float)(selectedItem.GetPrice() * 9);
				float num2 = Mathf.Lerp(mincgl2, 0.99f, t3) * 100f;
				chenggonglvText2.SetLocalText(num2.ToString("#0.00") + "%");
			}
		});
		dijiaInput2.onValueChanged.RemoveAllListeners();
		dijiaInput2.onValueChanged.AddListener(delegate(string value)
		{
			if (int.TryParse(value, out var result) && result > m_SelectedPaiMaiHangItem.item.GetPrice() * 10)
			{
				dijiaInput2.text = (m_SelectedPaiMaiHangItem.item.GetPrice() * 10).ToString();
			}
			else
			{
				float t3 = (float.Parse(value) - (float)selectedItem.GetPrice()) / ((float)selectedItem.GetPrice() * 9f);
				float num2 = Mathf.Lerp(mincgl2, 0.99f, t3) * 100f;
				chenggonglvText2.SetLocalText(num2.ToString("#0.00") + "%");
				guapaibtn2.interactable = float.Parse(value) >= (float)selectedItem.GetPrice();
			}
		});
		dijiaInput2.text = selectedItem.GetPrice().ToString();
		guapaibtn2.onClick.RemoveAllListeners();
		guapaibtn2.onClick.AddListener(delegate
		{
			OnClickRightJingPai(int.Parse(dijiaInput2.text));
		});
	}

	public static Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void RefreshItemForMobile()
	{
		jiagePanel.SetActivate(active: false);
		if (m_SelectedGuaPaiItem != null)
		{
			titleText.SetLocalText(LocalString.setprice);
			dijiaText.SetLocalText(LocalString.price2);
			cankaoJiaText.SetLocalText(LocalString.price3);
			successText.SetLocalText(LocalString.sellratio);
			jiagePanel.SetActivate(active: true);
			itemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_SelectedGuaPaiItem.GetItemPro().icon);
			if (m_SelectedGuaPaiItem.IsEquip_NOS)
			{
				itemType.sprite = m_SelectedGuaPaiItem.WeaponTypeIcon_NOS();
			}
			else
			{
				itemType.sprite = m_SelectedGuaPaiItem.ItemTypeIcon_NOS();
			}
			itemQuality.sprite = GetIconByQua(m_SelectedGuaPaiItem.m_Quality);
			jiageText.SetLocalText(m_SelectedGuaPaiItem.GetPrice().ToString());
			jiageField.text = m_SelectedGuaPaiItem.GetPrice().ToString();
			float mincgl = 0f;
			if (m_SelectedGuaPaiItem.m_Level == 5)
			{
				mincgl = 0.2f;
			}
			else if (m_SelectedGuaPaiItem.m_Level == 6)
			{
				mincgl = 0.1f;
			}
			float t = (m_SelectedGuaPaiItem.GetPrice() - m_SelectedGuaPaiItem.GetPrice()) / (m_SelectedGuaPaiItem.GetPrice() * 9);
			float cgl = Mathf.Lerp(0.99f, mincgl, t) * 100f;
			chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
			jiageField.onEndEdit.RemoveAllListeners();
			jiageField.onEndEdit.AddListener(delegate(string value)
			{
				if (float.TryParse(value, out var result))
				{
					if (result > (float)(m_SelectedGuaPaiItem.GetPrice() * 10))
					{
						jiageField.text = (m_SelectedGuaPaiItem.GetPrice() * 10).ToString();
					}
					else
					{
						float t3 = (float.Parse(value) - (float)m_SelectedGuaPaiItem.GetPrice()) / ((float)m_SelectedGuaPaiItem.GetPrice() * 9f);
						float cgl2 = Mathf.Lerp(0.99f, mincgl, t3) * 100f;
						chenggonglvText.SetLocalText(cgl2.ToString("#0.00") + "%");
						btn_OK.onClick.RemoveAllListeners();
						btn_OK.onClick.AddListener(delegate
						{
							if (OnClickRightGuaPai(int.Parse(jiageField.text), cgl2 / 100f))
							{
								jiagePanel.SetActivate(active: false);
							}
						});
					}
				}
				else
				{
					chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
				}
			});
			jiageField.onValueChanged.RemoveAllListeners();
			jiageField.onValueChanged.AddListener(delegate(string value)
			{
				if (float.TryParse(value, out var result))
				{
					if (result > (float)(m_SelectedGuaPaiItem.GetPrice() * 10))
					{
						jiageField.text = (m_SelectedGuaPaiItem.GetPrice() * 10).ToString();
					}
					else
					{
						float t3 = (float.Parse(value) - (float)m_SelectedGuaPaiItem.GetPrice()) / ((float)m_SelectedGuaPaiItem.GetPrice() * 9f);
						float cgl2 = Mathf.Lerp(0.99f, mincgl, t3) * 100f;
						chenggonglvText.SetLocalText(cgl2.ToString("#0.00") + "%");
						btn_OK.onClick.RemoveAllListeners();
						btn_OK.onClick.AddListener(delegate
						{
							if (OnClickRightGuaPai(int.Parse(jiageField.text), cgl2 / 100f))
							{
								jiagePanel.SetActivate(active: false);
							}
						});
					}
				}
				else
				{
					chenggonglvText.SetLocalText(cgl.ToString("#0.00") + "%");
				}
			});
			btn_OK.onClick.RemoveAllListeners();
			btn_OK.onClick.AddListener(delegate
			{
				if (OnClickRightGuaPai(int.Parse(jiageField.text), cgl / 100f))
				{
					jiagePanel.SetActivate(active: false);
				}
			});
			return;
		}
		if (m_SelectedPaiMaiHangItem == null)
		{
			jiagePanel.SetActivate(active: false);
			return;
		}
		jiagePanel.SetActivate(active: true);
		Item selectedItem = m_SelectedPaiMaiHangItem.item;
		itemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, selectedItem.GetItemPro().icon);
		if (selectedItem.IsEquip_NOS)
		{
			itemType.sprite = selectedItem.WeaponTypeIcon_NOS();
		}
		else
		{
			itemType.sprite = selectedItem.ItemTypeIcon_NOS();
		}
		itemQuality.sprite = GetIconByQua(selectedItem.m_Quality);
		if (selectedItem.m_GuaPaiShiJian > 0.0)
		{
			jiageText.SetLocalText(selectedItem.m_GuaPaiJiaGe.ToString());
		}
		else
		{
			if (selectedItem.m_YiChuJia && selectedItem.m_YiChengJiao)
			{
				return;
			}
			titleText.SetLocalText(LocalString.price4);
			dijiaText.SetLocalText(LocalString.price5);
			cankaoJiaText.SetLocalText(LocalString.price2);
			successText.SetLocalText(LocalString.sellratio2);
			jiageText.SetLocalText(selectedItem.GetPrice().ToString());
			float mincgl2 = 0f;
			if (selectedItem.m_Level == 5)
			{
				mincgl2 = 0.2f;
			}
			else if (selectedItem.m_Level == 6)
			{
				mincgl2 = 0.1f;
			}
			float t2 = (float.Parse(jiageField.text) - (float)selectedItem.GetPrice()) / (float)(selectedItem.GetPrice() * 9);
			float num = Mathf.Lerp(mincgl2, 0.99f, t2) * 100f;
			chenggonglvText.SetLocalText(num.ToString("#0.00") + "%");
			jiageField.onEndEdit.RemoveAllListeners();
			jiageField.onEndEdit.AddListener(delegate(string value)
			{
				if (int.TryParse(value, out var result) && result > m_SelectedPaiMaiHangItem.item.GetPrice() * 10)
				{
					jiageField.text = (m_SelectedPaiMaiHangItem.item.GetPrice() * 10).ToString();
				}
				else
				{
					float t3 = (float.Parse(value) - (float)selectedItem.GetPrice()) / (float)(selectedItem.GetPrice() * 9);
					float num2 = Mathf.Lerp(mincgl2, 0.99f, t3) * 100f;
					chenggonglvText.SetLocalText(num2.ToString("#0.00") + "%");
				}
			});
			jiageField.onValueChanged.RemoveAllListeners();
			jiageField.onValueChanged.AddListener(delegate(string value)
			{
				if (int.TryParse(value, out var result) && result > m_SelectedPaiMaiHangItem.item.GetPrice() * 10)
				{
					jiageField.text = (m_SelectedPaiMaiHangItem.item.GetPrice() * 10).ToString();
				}
				else
				{
					float t3 = (float.Parse(value) - (float)selectedItem.GetPrice()) / ((float)selectedItem.GetPrice() * 9f);
					float num2 = Mathf.Lerp(mincgl2, 0.99f, t3) * 100f;
					chenggonglvText.SetLocalText(num2.ToString("#0.00") + "%");
					btn_OK.interactable = float.Parse(value) >= (float)selectedItem.GetPrice();
				}
			});
			jiageField.text = selectedItem.GetPrice().ToString();
			btn_OK.onClick.RemoveAllListeners();
			btn_OK.onClick.AddListener(delegate
			{
				if (OnClickRightJingPai(int.Parse(jiageField.text)))
				{
					jiagePanel.SetActivate(active: false);
				}
			});
		}
	}

	private bool OnClickRightJingPai(int jingpaiPrice)
	{
		if (m_SelectedPaiMaiHangItem == null)
		{
			return false;
		}
		Item item = m_SelectedPaiMaiHangItem.item;
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		if (jingpaiPrice > attriResult)
		{
			Tools.ShowItemUsedPop(LocalString.nomoney);
			return false;
		}
		if (!Singleton<BuYeJingManager>.Instance.m_PaiMaiHangJingPaiItems.Contains(item))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.yipai, delegate
			{
				RefreshPanelList();
			}, confirmBtnOnly: true);
			return false;
		}
		item.m_YiChuJia = true;
		item.m_ChuJiaPrice = jingpaiPrice;
		RefreshPanelList();
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -jingpaiPrice);
		BuYeJingManager.HuaFeiMoney += jingpaiPrice;
		Singleton<BuYeJingManager>.Instance.hasChecked = false;
		return true;
	}

	private bool OnClickRightGuaPai(int jiage, float rate)
	{
		if (m_SelectedGuaPaiItem == null)
		{
			return false;
		}
		if (jiage == 0)
		{
			Tools.ShowItemUsedPop(LocalString.inputprice);
			return false;
		}
		m_SelectedGuaPaiItem.SetUniqueId();
		Item item = new Item();
		item.CreateData(m_SelectedGuaPaiItem);
		item.m_IsPaiMaiItem = true;
		item.m_GuaPaiJiaGe = jiage;
		item.m_GuaPaiShiJian = PlayerQuest.mainQuestTimeSecond;
		item.m_GuaPaiChengJiaoRate = rate;
		int num = 0;
		int attriResult = PlayerController.Instance.m_Entity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
		num -= Mathf.CeilToInt((float)num * PlayerController.Instance.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.PaiMaiShouXuFei, attriResult));
		if (num <= 0)
		{
			num = 0;
		}
		if (num > 0)
		{
			PlayerController.Instance.m_Entity.m_AttriManager.ModAttriField(AttriType.Money, num);
		}
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_SelectedGuaPaiItem, 1);
		Singleton<BuYeJingManager>.Instance.m_ListingItems.Add(item);
		Singleton<BuYeJingManager>.Instance.hasChecked = false;
		m_SelectedGuaPaiItem = null;
		RefreshPanelList();
		Tools.ShowItemUsedPop(LocalString.guapaisuccess);
		return true;
	}

	public void OnShangJiaClick(int costLongJiaoLing)
	{
		if (Singleton<BuYeJingManager>.Instance.m_PaiMaiHangDoing)
		{
			Tools.ShowItemUsedPop(LocalString.cantguapai);
			return;
		}
		BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
		mask2.SetActivate(active: true);
		bagTipView.SetFiltrate();
		ChooseItemData paiMaiHangData = new ChooseItemData();
		bagTipView.SetPaiMaiHangData(paiMaiHangData);
		bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
		bagTipView.ShowBag(PlayerController.Instance.guid, new Vector2((float)Screen.width * 0.2f, (float)Screen.height * 0.5f), autoSelect: false);
		bagTipView.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
		{
			m_SelectedGuaPaiItem = item.data;
			RefreshSelectedItem();
			mask2.SetActivate(active: false);
			bagTipView.SafeClose();
		};
		bagTipView.OnCloseFormCallBack = delegate
		{
			mask2.SetActivate(active: false);
		};
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_PAIMAIHANGVIEW;
	}

	public void OnClickClose()
	{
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
	}
}
