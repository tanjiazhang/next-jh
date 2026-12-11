using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TianGongTuView : Form
{
	public static TianGongTuView Instance;

	public RectTransform bgMask;

	public RectTransform m_BagMask;

	public Button m_CloseBtn;

	public List<Toggle> m_Toggles = new List<Toggle>();

	public TianGongTuViewItemListAdapter m_TianGongTuViewItemListAdapter;

	public ItemDetailView m_ItemDetailView;

	public RectTransform m_BagSelect;

	public RectTransform m_BagSelectContent;

	public RectTransform m_BagSelectContentItemPrefab;

	private List<RectTransform> m_BagSelectContentCreatedItem = new List<RectTransform>();

	public RectTransform m_CiTiaoScrollView;

	public RectTransform m_FuXiePanel;

	public RectTransform m_CuiQuPanel;

	public RectTransform m_MaskOfCuiQuOrFuXie;

	public Button m_CuiQuBtn;

	public Button m_CuiQuCancleBtn;

	public Button m_CuiQuHelpBtn;

	public Image m_CuiQuItemBg;

	public Image m_CuiQuItemIcon;

	public TextMeshProUGUI m_CuiQuItemName;

	public RectTransform m_cuiquzhuangbetiptext;

	public RectTransform m_CuiQuTitle;

	public TextMeshProUGUI txt_FuXieCitiaoNum;

	public RectTransform m_FuXiePanelRight;

	public Button m_FuXieBtn;

	public Button m_FuXieCancleBtn;

	public Button m_FuXieHelpBtn;

	public Image m_FuXieItemBg;

	public Image m_FuXieItemIcon;

	public TextMeshProUGUI m_FuXieItemName;

	public RectTransform m_fuxiezhuangbetiptext;

	public RectTransform m_FuXieTitle;

	public Image m_FiXieProgress;

	public Image m_FuXieResultImage;

	public Sprite m_FuXieRestultSpriteSuccess;

	public Sprite m_FuXieRestultSpriteUnSuccess;

	public TextMeshProUGUI m_FuXieChengGongLvText;

	public TextMeshProUGUI m_FuXieDesText;

	public Button m_AddDaoJuBtn;

	public Button m_RemoveDaoJuBtn;

	public Image m_AddDaoJuBg;

	public Image m_AddDaoIcon;

	public Sprite sp_AddItem;

	public Sprite sp_TeJi;

	public TextMeshProUGUI m_AddDaoName;

	public Button m_AddSkillBtn;

	public Button m_RemoveSkillBtn;

	public Image m_AddSkillIcon;

	public TextMeshProUGUI m_AddSkillName;

	public RectTransform m_SkillDesPanel;

	public TextMeshProUGUI m_SkillDesText;

	public TextMeshProUGUI m_SkillNeedItemText;

	public RectTransform m_CiTiaoCentent;

	public RectTransform m_CiTiaoPrefab;

	public Sprite m_CiTiaoSpriteActive;

	public Sprite m_CiTiaoSpriteUnActive;

	private List<RectTransform> m_CreatedCiTiao = new List<RectTransform>();

	private RectTransform m_LastCreatedCiTiaoRect;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private Item m_TianGongTuItem;

	private Item m_SelectEquipItem;

	private WordEntryItem m_SelectCuiQuWordEntryItem;

	private RectTransform m_SelectCuiQuWordEntryItemUIOBJ;

	private Dictionary<WordEntryItem, RectTransform> m_CreatedCiTiaoMapRect = new Dictionary<WordEntryItem, RectTransform>();

	private Item m_FuXieAddDaoJu;

	private Mystique m_FiXieAddSkill;

	private int m_FilterIndex;

	private int m_SavedBagToggleSelectIndex;

	[HideInInspector]
	public Action<List<TianGongTuViewItemModel>> m_SelectItemsHandler;

	[HideInInspector]
	public Action m_OnItemSelectHandler;

	[HideInInspector]
	public Action m_OnCuiQuBtnClick;

	[HideInInspector]
	public Action m_OnFuXieBtnClick;

	public GameObject Go_Tip;

	public bool useOldBag;

	private bool isInChuiQu;

	private bool isInFuXie;

	public bool CanShowDetail
	{
		get
		{
			if (!doCloseAnim && !isInChuiQu)
			{
				return !isInFuXie;
			}
			return false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_BagMask.SetActivate(active: false);
		ShowOrHideDetailPanel();
		m_CloseBtn.onClick.RemoveAllListeners();
		m_CloseBtn.onClick.AddListener(OnClickClose);
		m_CuiQuBtn.onClick.RemoveAllListeners();
		m_CuiQuBtn.onClick.AddListener(OnCuiQuBtnClick);
		m_CuiQuCancleBtn.onClick.RemoveAllListeners();
		m_CuiQuCancleBtn.onClick.AddListener(OnCuiQuCancleBtnClick);
		m_FuXieBtn.onClick.RemoveAllListeners();
		m_FuXieBtn.onClick.AddListener(OnFuXieBtnClick);
		m_FuXieCancleBtn.onClick.RemoveAllListeners();
		m_FuXieCancleBtn.onClick.AddListener(OnFuXieCancleBtnClick);
		m_RemoveSkillBtn.onClick.RemoveAllListeners();
		m_RemoveSkillBtn.onClick.AddListener(delegate
		{
			m_FiXieAddSkill = null;
			RefreshFuXieItemInfo();
		});
		m_RemoveDaoJuBtn.onClick.RemoveAllListeners();
		m_RemoveDaoJuBtn.onClick.AddListener(delegate
		{
			m_FuXieAddDaoJu = null;
			RefreshFuXieItemInfo();
		});
		m_CiTiaoPrefab.SetActivate(active: false);
		m_BagSelectContentItemPrefab.SetActivate(active: false);
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				SetToggleText(toggle);
				OnToggleClick(isOn);
			});
		}
		int index = (AppGame.Instance.m_MobileTest ? 1 : 0);
		m_Toggles[index].SetIsOnWithoutNotify(value: true);
		SetToggleText(m_Toggles[index]);
		Image image = m_CuiQuPanel.FindChildCustom<Image>("itemicon");
		Material material = image.material;
		Material material2 = new Material(material.shader);
		material2.CopyPropertiesFromMaterial(material);
		image.material = material2;
		image.SetMaterialDirty();
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_FuXieHelpBtn.onClick.AddListener(ShowOrHideTip);
		m_CuiQuHelpBtn.onClick.AddListener(ShowOrHideTip);
		Go_Tip.SetActivate(active: false);
	}

	private new void OnEnable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_OnClose = (Action)Delegate.Combine(learnViewNew.m_OnClose, new Action(OnClickClose));
		}
	}

	private new void OnDisable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_OnClose = (Action)Delegate.Remove(learnViewNew.m_OnClose, new Action(OnClickClose));
		}
	}

	public override bool ProcessEscKey()
	{
		if (LearnViewNew.Instance != null && !LearnViewNew.Instance.m_IsYingDao)
		{
			OnClickClose();
		}
		return true;
	}

	private void ShowOrHideTip()
	{
		Go_Tip.SetActivate(!Go_Tip.activeInHierarchy);
	}

	private void SetToggleText(Toggle toggle)
	{
		TextMeshProUGUI textMeshProUGUI = toggle.transform.FindChildCustom<TextMeshProUGUI>();
		if (textMeshProUGUI != null)
		{
			Color color;
			if (toggle.isOn)
			{
				ColorUtility.TryParseHtmlString("#141313", out color);
				textMeshProUGUI.fontSize = 46f;
			}
			else
			{
				ColorUtility.TryParseHtmlString("#a1a1a1", out color);
				textMeshProUGUI.fontSize = 44f;
			}
			textMeshProUGUI.color = color;
		}
	}

	private void OnToggleClick(bool isOn)
	{
		if (isOn)
		{
			RefreshFilter();
			RefreshBag();
		}
	}

	public void InitFormTianGongTuItem(Item tianGongTuItem)
	{
		m_TianGongTuItem = tianGongTuItem;
		m_CiTiaoScrollView.SetActivate(active: false);
		if (!tianGongTuItem.m_IsCuiQu)
		{
			m_CuiQuPanel.SetActivate(active: true);
			m_FuXiePanel.SetActivate(active: false);
			RefreshCuiQuItemInfo();
		}
		else
		{
			m_CuiQuPanel.SetActivate(active: false);
			m_FuXiePanel.SetActivate(active: true);
			RefreshFuXieItemInfo();
		}
		RefreshFilter();
		RefreshBag();
	}

	public void RefreshBag()
	{
		ShowOrHideDetailPanel();
		WordEntryType.PARTTYPE thePartType = WordEntryType.PARTTYPE.PT_NONE;
		if (m_TianGongTuItem.m_WordEntryList.Count == 1)
		{
			WordEntryItem wordEntryItem = m_TianGongTuItem.m_WordEntryList[0];
			if (wordEntryItem != null)
			{
				WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(wordEntryItem.id);
				if (wordEntryTypeFromWordId != null)
				{
					thePartType = (WordEntryType.PARTTYPE)wordEntryTypeFromWordId.partType;
				}
			}
		}
		List<TianGongTuViewItemModel> source = (from e in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false, thePartType)
			select new TianGongTuViewItemModel
			{
				m_Item = e
			}).ToList();
		List<ItemPrototype> allItems = source.Select((TianGongTuViewItemModel e) => e.m_Item.Proto_NOS()).ToList();
		allItems = GetShowItems(m_Toggles, allItems);
		HashSet<long> showItemIds = allItems.Select((ItemPrototype e) => e.itemId).ToHashSet();
		source = source.Where((TianGongTuViewItemModel e) => showItemIds.Contains(e.m_Item.m_pProtoId)).Select(delegate(TianGongTuViewItemModel e)
		{
			if (m_SelectEquipItem != null && m_SelectEquipItem == e.m_Item)
			{
				e.Selected = true;
			}
			return e;
		}).ToList();
		m_SelectItemsHandler?.Invoke(source);
		m_TianGongTuViewItemListAdapter.SetItems(source);
		m_TianGongTuViewItemListAdapter.SetNormalizedPosition(1.0);
		if (source.Count > 0)
		{
			m_TianGongTuViewItemListAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
		else
		{
			OnItemSelect(null);
		}
		RoleBagItemSlot[] componentsInChildren = m_TianGongTuViewItemListAdapter.GetComponentsInChildren<RoleBagItemSlot>();
		SelectablePanel componentInChildren = m_TianGongTuViewItemListAdapter.GetComponentInChildren<SelectablePanel>();
		if (componentInChildren != null)
		{
			componentInChildren.ReCalcSelectables();
			componentInChildren.CurrentSelection(null);
			componentInChildren.FirstSelectable = componentsInChildren[0].GetComponent<Selectable>();
			componentInChildren.OnFocus();
		}
	}

	public void OnItemSelect(Item selectEquipItem)
	{
		m_SelectEquipItem = selectEquipItem;
		if (!m_TianGongTuItem.m_IsCuiQu)
		{
			RefreshCuiQuItemInfo();
		}
		else
		{
			RefreshFuXieItemInfo();
		}
		m_OnItemSelectHandler?.Invoke();
	}

	public void RefreshCuiQuItemInfo()
	{
		SetMaskOfCuiQuOrFuXie(show: false);
		if (m_SelectEquipItem == null)
		{
			m_cuiquzhuangbetiptext.SetActivate(active: true);
			RefreshCiTiaoList(show: false);
			m_CuiQuTitle.SetActivate(active: false);
			m_CuiQuItemBg.SetActivate(active: false);
			m_CuiQuItemName.SetLocalText("");
		}
		else
		{
			m_cuiquzhuangbetiptext.SetActivate(active: false);
			RefreshCiTiaoList(show: true);
			m_CuiQuTitle.SetActivate(active: true);
			m_CuiQuItemBg.SetActivate(active: true);
			m_CuiQuItemBg.sprite = m_SelectEquipItem.IconBGNotEquip_NOS();
			m_CuiQuItemIcon.sprite = m_SelectEquipItem.Icon_NOS();
			m_CuiQuItemName.SetLocalText(m_SelectEquipItem.Name_NOS);
			m_CuiQuItemIcon.material.SetFloat("_DissolveFactor", 0f);
		}
	}

	public void RefreshCiTiaoList(bool show)
	{
		m_CiTiaoScrollView.SetActivate(show);
		foreach (RectTransform item in m_CreatedCiTiao)
		{
			item.SetActivate(active: false);
		}
		m_CreatedCiTiaoMapRect.Clear();
		if (!show || m_SelectEquipItem == null)
		{
			return;
		}
		List<WordEntryItem> wordEntryList = m_SelectEquipItem.m_WordEntryList;
		int tianGongTuNengLiZhi = m_TianGongTuItem.GetTianGongTuNengLiZhi();
		for (int i = 0; i < wordEntryList.Count; i++)
		{
			WordEntryItem wordEntryItem = wordEntryList[i];
			int ciTioNengLi = wordEntryItem.GetCiTioNengLi();
			RectTransform citiaoGo = GetOneCiTiaoGo();
			m_LastCreatedCiTiaoRect = citiaoGo;
			m_CreatedCiTiaoMapRect[wordEntryItem] = citiaoGo;
			TextMeshProUGUI componentInChildren = citiaoGo.GetComponentInChildren<TextMeshProUGUI>();
			int quality = wordEntryItem.Quality_NOS();
			componentInChildren.SetLocalText(string.Format(Tools.GetQualityColorStr(quality), wordEntryItem.Name_NOS()) + "   " + wordEntryItem.Description_NOS());
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
			componentInChildren.color = color;
			Vector2 preferredValues = componentInChildren.GetPreferredValues(componentInChildren.text, componentInChildren.rectTransform.rect.width, 0f);
			citiaoGo.sizeDelta = new Vector2(citiaoGo.sizeDelta.x, preferredValues.y + 10f);
			Image image = citiaoGo.FindChildCustom<Image>("bg");
			Image select = citiaoGo.FindChildCustom<Image>("select");
			LayoutRebuilder.ForceRebuildLayoutImmediate(citiaoGo.FindChildCustom<RectTransform>("root"));
			select.SetActivate(active: false);
			PointerInOutClickComponnet orAddComponent = citiaoGo.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = null;
			orAddComponent.On_MouseOut = null;
			orAddComponent.On_MouseClick = null;
			if (!m_TianGongTuItem.m_IsCuiQu)
			{
				if (tianGongTuNengLiZhi >= ciTioNengLi)
				{
					image.sprite = m_CiTiaoSpriteActive;
					orAddComponent.On_MouseIn = delegate
					{
						if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
						{
							select.SetActivate(active: true);
						}
					};
					orAddComponent.On_MouseOut = delegate
					{
						if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf && m_SelectCuiQuWordEntryItem != wordEntryItem)
						{
							select.SetActivate(active: false);
						}
					};
					orAddComponent.On_MouseClick = delegate
					{
						if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
						{
							m_SelectCuiQuWordEntryItem = wordEntryItem;
							if (m_SelectCuiQuWordEntryItemUIOBJ != null)
							{
								m_SelectCuiQuWordEntryItemUIOBJ.FindChildCustom<Image>("select").SetActivate(active: false);
							}
							m_SelectCuiQuWordEntryItemUIOBJ = citiaoGo;
							select.SetActivate(active: true);
						}
					};
				}
				else
				{
					image.sprite = m_CiTiaoSpriteUnActive;
					componentInChildren.color = Color.gray;
				}
				continue;
			}
			image.sprite = m_CiTiaoSpriteActive;
			if (m_FiXieAddSkill == null || m_FiXieAddSkill.type != 3 || m_FiXieAddSkill.subtype != 0)
			{
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
				{
					select.SetActivate(active: true);
				}
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf && m_SelectCuiQuWordEntryItem != wordEntryItem)
				{
					select.SetActivate(active: false);
				}
			};
			orAddComponent.On_MouseClick = delegate
			{
				if (m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
				{
					m_SelectCuiQuWordEntryItem = wordEntryItem;
					if (m_SelectCuiQuWordEntryItemUIOBJ != null)
					{
						m_SelectCuiQuWordEntryItemUIOBJ.FindChildCustom<Image>("select").SetActivate(active: false);
					}
					m_SelectCuiQuWordEntryItemUIOBJ = citiaoGo;
					select.SetActivate(active: true);
				}
			};
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_CiTiaoCentent);
		if (AppGame.Instance.m_MobileTest && m_ItemDetailView.gameObject.activeInHierarchy)
		{
			m_CiTiaoScrollView.SetActivate(active: false);
		}
	}

	private RectTransform GetOneCiTiaoGo()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_CreatedCiTiao.Count; i++)
		{
			if (!m_CreatedCiTiao[i].gameObject.activeSelf)
			{
				rectTransform = m_CreatedCiTiao[i];
			}
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_CiTiaoPrefab, m_CiTiaoCentent);
			m_CreatedCiTiao.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.SetAsLastSibling();
		return rectTransform;
	}

	public void OnCuiQuBtnClick()
	{
		ShowOrHideDetailPanel();
		if (doCloseAnim || isInChuiQu)
		{
			return;
		}
		if (m_SelectEquipItem == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectweapon);
			return;
		}
		if (!m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
		{
			SetMaskOfCuiQuOrFuXie(show: true, LocalString.zhidingcitiao);
			return;
		}
		if (m_SelectCuiQuWordEntryItem == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectcitiao);
			return;
		}
		isInChuiQu = true;
		SetMaskOfCuiQuOrFuXie(show: false, LocalString.zhidingcitiao);
		Image cuiquEquipItemIconImg = m_CuiQuPanel.FindChildCustom<Image>("itemicon");
		m_BagMask.SetActivate(active: true);
		m_BagMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
		{
			cuiquEquipItemIconImg.material.SetFloat("_DissolveFactor", v);
		}, 8f, 1f))
			.AppendCallback(delegate
			{
				Tools.ShowItemUsedPop(LocalString.cuiqusuccess);
				m_TianGongTuItem.CuiQuCiTiao(m_SelectCuiQuWordEntryItem);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_SelectEquipItem, m_SelectEquipItem.Amount_NOS);
			})
			.AppendInterval(1f)
			.AppendCallback(delegate
			{
				AppGame.Instance.WaitFrameDo(2, delegate
				{
					m_OnCuiQuBtnClick?.Invoke();
				});
				m_BagMask.SetActivate(active: false);
				cuiquEquipItemIconImg.material.SetFloat("_DissolveFactor", 0f);
				OnClickClose();
				isInChuiQu = false;
			});
	}

	public void OnCuiQuCancleBtnClick()
	{
		m_SelectEquipItem = null;
		RefreshCuiQuItemInfo();
	}

	public void RefreshFuXieItemInfo()
	{
		SetMaskOfCuiQuOrFuXie(show: false);
		m_FuXieResultImage.SetActivate(active: false);
		if (m_SelectEquipItem == null)
		{
			RefreshCiTiaoList(show: false);
			m_FuXieAddDaoJu = null;
			m_FiXieAddSkill = null;
			RefreshAddDaoJu();
			RefreshAddSkill();
			m_FuXieTitle.SetActivate(active: false);
			m_fuxiezhuangbetiptext.SetActivate(active: true);
			m_FiXieProgress.fillAmount = 0f;
			m_FuXieChengGongLvText.SetLocalText("");
			m_FuXieDesText.SetLocalText("");
			txt_FuXieCitiaoNum.SetLocalText("");
			m_FuXieItemBg.SetActivate(active: false);
			m_FuXieItemIcon.SetActivate(active: false);
			m_FuXieItemName.SetLocalText("");
			return;
		}
		m_FuXieTitle.SetActivate(active: true);
		m_fuxiezhuangbetiptext.SetActivate(active: false);
		m_FuXieDesText.SetLocalText(LocalString.randomOverwrite);
		m_FuXieItemBg.SetActivate(active: true);
		m_FuXieItemIcon.SetActivate(active: true);
		txt_FuXieCitiaoNum.gameObject.SetActivate(active: true);
		m_FuXieItemBg.sprite = m_SelectEquipItem.IconBGNotEquip_NOS();
		m_FuXieItemIcon.sprite = m_SelectEquipItem.Icon_NOS();
		m_FuXieItemName.SetLocalText(m_SelectEquipItem.Name_NOS);
		if (m_TianGongTuItem == null)
		{
			return;
		}
		WordEntry wordEntry = WordEntry.GetWordEntry(m_TianGongTuItem.m_CuiQuCiTiao.id);
		if (wordEntry != null)
		{
			WordEntryType wordEntryType = WordEntryType.GetWordEntryType(wordEntry.worldType);
			if (wordEntryType != null)
			{
				int wordEntryCountByType = m_SelectEquipItem.GetWordEntryCountByType(wordEntryType.wordtype);
				int quality = m_TianGongTuItem.m_WordEntryList[0].Quality_NOS();
				if (wordEntryType.limitCount == 0)
				{
					txt_FuXieCitiaoNum.SetLocalText(LocalString.curOverwrite + string.Format(Tools.GetQualityColorStr(quality), m_TianGongTuItem.m_WordEntryList[0].Name_NOS()) + LocalString.nomaxlimit);
				}
				else
				{
					txt_FuXieCitiaoNum.SetLocalText(LocalString.curOverwrite + string.Format(Tools.GetQualityColorStr(quality), m_TianGongTuItem.m_WordEntryList[0].Name_NOS()) + $"  ({wordEntryCountByType}/{wordEntryType.limitCount})");
				}
			}
		}
		RefreshCiTiaoList(show: true);
		RefreshAddDaoJu();
		RefreshAddSkill();
		float num = m_TianGongTuItem.GetFuXieChengGongLv(m_FuXieAddDaoJu, m_SelectEquipItem) * 100f;
		num = (float)Math.Round(num, 1);
		num = ((num >= 100f) ? 100f : num);
		float num2 = m_TianGongTuItem.GetJiChuRate() * 100f;
		float num3 = (0f - m_TianGongTuItem.GetXiuZhengRate(m_SelectEquipItem)) * 100f;
		float num4 = m_TianGongTuItem.GetEWaiRate(m_FuXieAddDaoJu) * 100f;
		string text = num2.ToString("#0.0");
		string text2 = ((num3 >= 0f) ? ("+" + num3.ToString("#0.0")) : num3.ToString("#0.0"));
		string text3 = ((num4 >= 0f) ? ("+" + num4.ToString("#0.0")) : num4.ToString("#0.0"));
		m_FuXieChengGongLvText.SetLocalText(string.Format(LocalString.overwriteRatio, num, text, text2, text3));
	}

	private void RefreshAddDaoJu()
	{
		if (m_FuXieAddDaoJu == null)
		{
			m_AddDaoName.SetLocalText("");
			m_AddDaoJuBg.SetActivate(active: false);
			m_AddDaoIcon.sprite = sp_AddItem;
			m_RemoveDaoJuBtn.SetActivate(active: false);
			m_AddDaoJuBtn.SetActivate(active: true);
			m_AddDaoJuBtn.onClick.RemoveAllListeners();
			m_AddDaoJuBtn.onClick.AddListener(delegate
			{
				ShowOrHideDetailPanel();
				if (m_SelectEquipItem == null)
				{
					Tools.ShowItemUsedPop(LocalString.selectweapon);
				}
				else
				{
					if (useOldBag)
					{
						BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
						bagTipView.SetFiltrate(Filtrate.Cailiao);
						ChooseItemData tianGongTuChooseData = new ChooseItemData();
						bagTipView.SetTianGongTuChooseData(tianGongTuChooseData);
						bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
						bagTipView.ShowBag(PlayerController.Instance.guid, new Vector2((float)Screen.width * 0.4f, (float)Screen.height * 0.5f), autoSelect: false);
						bagTipView.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
						{
							m_FuXieAddDaoJu = item.data;
							RefreshFuXieItemInfo();
							bagTipView.SafeClose();
						};
					}
					else
					{
						MaterialSelectView selectView = MainUILayer.Instance.FindOrElsePushForm("MaterialSelectView") as MaterialSelectView;
						selectView.SetFiltrate(Filtrate.Cailiao);
						ChooseItemData tianGongTuChooseData2 = new ChooseItemData();
						selectView.SetTianGongTuChooseData(tianGongTuChooseData2);
						selectView.ShowBag();
						selectView.OnChooseItemCallBack = delegate(Item item, int num)
						{
							m_FuXieAddDaoJu = item;
							RefreshFuXieItemInfo();
							selectView.SafeClose();
						};
					}
					m_BagMask.SetActivate(active: false);
				}
			});
		}
		else
		{
			m_RemoveDaoJuBtn.SetActivate(active: true);
			m_AddDaoJuBtn.onClick.RemoveAllListeners();
			m_AddDaoIcon.sprite = m_FuXieAddDaoJu.Icon_NOS();
			m_AddDaoName.SetLocalText(m_FuXieAddDaoJu.Name_NOS);
		}
	}

	private void RefreshAddSkill()
	{
		if (m_FiXieAddSkill == null)
		{
			m_AddSkillName.SetLocalText("");
			m_AddSkillIcon.sprite = sp_AddItem;
			m_SkillDesPanel.SetActivate(active: false);
			m_RemoveSkillBtn.SetActivate(active: false);
			m_FuXieBtn.interactable = true;
			m_AddSkillBtn.onClick.RemoveAllListeners();
			m_AddSkillBtn.onClick.AddListener(delegate
			{
				ShowOrHideDetailPanel();
				if (m_SelectEquipItem == null)
				{
					Tools.ShowItemUsedPop(LocalString.selectweapon);
				}
				else
				{
					List<UIItemData> list = new List<UIItemData>();
					for (int i = 0; i < WorldManager.Instance.m_PlayerEntity.GetMystiques()?.Count; i++)
					{
						int num2 = WorldManager.Instance.m_PlayerEntity.GetMystiques()[i];
						if (Mystique.GetInfo(num2).type == 3)
						{
							list.Add(new FabricationView.FabricateMaterialData(num2));
						}
					}
					if (list.Count == 0)
					{
						Tools.ShowItemUsedPop(LocalString.nohavemishu);
					}
					else if (MystiquePanel.Instance.isOpen)
					{
						MystiquePanel.Instance.Close();
					}
					else
					{
						MystiquePanel.Instance.OpenPanel2((Vector2)Input.mousePosition + new Vector2(200f, 0f), list);
						MystiquePanel.Instance.OnChooseItemCallBack = delegate(MystiqueSelectSlot mysItem)
						{
							long itemid = mysItem.itemData.itemid;
							m_FiXieAddSkill = Mystique.GetInfo(itemid);
							RefreshFuXieItemInfo();
						};
					}
				}
			});
			return;
		}
		m_RemoveSkillBtn.SetActivate(active: true);
		m_AddSkillName.SetLocalText(Stringlang.GetStr(m_FiXieAddSkill.name));
		m_AddSkillIcon.sprite = sp_TeJi;
		m_SkillDesPanel.SetActivate(active: true);
		m_SkillDesText.SetLocalText(Stringlang.GetStr(m_FiXieAddSkill.des));
		m_SkillNeedItemText.SetLocalText("");
		List<FabricationView.FabricateMaterialData> costMaterial = Mystique.GetCostMaterial2(m_FiXieAddSkill);
		string text = "";
		bool interactable = true;
		foreach (FabricationView.FabricateMaterialData item in costMaterial)
		{
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.itemid);
			bool num = itemCount >= item.amount;
			if (!num)
			{
				interactable = false;
			}
			string arg = (num ? DataManager.Color(itemCount.ToString(), "f0f0f0") : DataManager.Color(itemCount.ToString(), "ffec6a"));
			text = text + ItemPrototype.GetNameStr(item.itemid) + $" {arg}/{item.amount}" + (AppGame.Instance.m_MobileTest ? "  " : "\r\n");
		}
		m_SkillNeedItemText.SetLocalText(text);
		m_FuXieBtn.interactable = interactable;
		if (m_FiXieAddSkill.subtype == 0)
		{
			m_FuXieDesText.SetLocalText(LocalString.zhidingOverwrite);
		}
	}

	public void OnFuXieBtnClick()
	{
		ShowOrHideDetailPanel();
		if (isInFuXie || doCloseAnim)
		{
			return;
		}
		if (m_SelectEquipItem == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectweapon);
			return;
		}
		if (m_FiXieAddSkill != null && m_FiXieAddSkill.subtype == 0)
		{
			if (!m_MaskOfCuiQuOrFuXie.gameObject.activeSelf)
			{
				SetMaskOfCuiQuOrFuXie(show: true, LocalString.zhidingOverwrite2);
				return;
			}
			if (m_SelectCuiQuWordEntryItem == null)
			{
				Tools.ShowItemUsedPop(LocalString.selectcitiao);
				return;
			}
		}
		WordEntry wordEntry = WordEntry.GetWordEntry(m_TianGongTuItem.m_CuiQuCiTiao.id);
		if (wordEntry != null)
		{
			WordEntryType wordEntryType = WordEntryType.GetWordEntryType(wordEntry.worldType);
			if (wordEntryType != null)
			{
				int wordEntryCountByType = m_SelectEquipItem.GetWordEntryCountByType(wordEntryType.wordtype);
				if (wordEntryType.limitCount != 0 && wordEntryCountByType >= wordEntryType.limitCount)
				{
					Tools.ShowItemUsedPop(LocalString.citiaolimit);
					OnClickClose();
					m_BagMask.SetActivate(active: false);
					isInFuXie = false;
					return;
				}
			}
		}
		isInFuXie = true;
		SetMaskOfCuiQuOrFuXie(show: false);
		m_FiXieProgress.fillAmount = 0f;
		float fuXieChengGongLv = m_TianGongTuItem.GetFuXieChengGongLv(m_FuXieAddDaoJu, m_SelectEquipItem);
		bool success = UnityEngine.Random.Range(0f, 1f) <= fuXieChengGongLv;
		m_BagMask.SetActivate(active: true);
		m_BagMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_FiXieProgress.DOFillAmount(1f, 2f))
			.OnComplete(delegate
			{
				m_BagMask.SetActivate(active: false);
				m_OnFuXieBtnClick?.Invoke();
				DoFuXieAnim(success);
				m_FiXieProgress.fillAmount = 0f;
			});
	}

	public void DoFuXieAnim(bool success)
	{
		if (m_SelectEquipItem == null)
		{
			Tools.ShowItemUsedPop(LocalString.overwritefail);
			OnClickClose();
			m_BagMask.SetActivate(active: false);
			isInFuXie = false;
			return;
		}
		if (!m_TianGongTuItem.m_IsCuiQu)
		{
			Tools.ShowItemUsedPop(LocalString.overwritefail2);
			OnClickClose();
			m_BagMask.SetActivate(active: false);
			isInFuXie = false;
			return;
		}
		WordEntry wordEntry = WordEntry.GetWordEntry(m_TianGongTuItem.m_CuiQuCiTiao.id);
		if (wordEntry != null)
		{
			WordEntryType wordEntryType = WordEntryType.GetWordEntryType(wordEntry.worldType);
			if (wordEntryType != null)
			{
				int wordEntryCountByType = m_SelectEquipItem.GetWordEntryCountByType(wordEntryType.wordtype);
				if (wordEntryType.limitCount != 0 && wordEntryCountByType >= wordEntryType.limitCount)
				{
					Tools.ShowItemUsedPop(LocalString.citiaolimit);
					OnClickClose();
					m_BagMask.SetActivate(active: false);
					isInFuXie = false;
					return;
				}
			}
		}
		m_FuXieResultImage.SetActivate(active: true);
		if (success)
		{
			m_FuXieResultImage.sprite = m_FuXieRestultSpriteSuccess;
		}
		else
		{
			m_FuXieResultImage.sprite = m_FuXieRestultSpriteUnSuccess;
		}
		m_FuXieResultImage.rectTransform.localScale = Vector3.zero;
		m_BagMask.SetActivate(active: true);
		m_BagMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = null;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_FuXieResultImage.rectTransform.DOScale(Vector3.one, 0.5f))
			.AppendInterval(1f)
			.OnComplete(delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_TianGongTuItem, 1);
				if (m_FuXieAddDaoJu != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_FuXieAddDaoJu, 1);
				}
				if (m_FiXieAddSkill != null)
				{
					foreach (FabricationView.FabricateMaterialData item in Mystique.GetCostMaterial2(m_FiXieAddSkill))
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item.itemid, item.amount);
					}
				}
				if (success)
				{
					if (m_SelectCuiQuWordEntryItem != null)
					{
						m_SelectEquipItem.FuXieCiTiao(m_SelectCuiQuWordEntryItem, m_TianGongTuItem.m_CuiQuCiTiao);
						DoReplaceCiTiaoAnim(m_SelectCuiQuWordEntryItem, m_TianGongTuItem.m_CuiQuCiTiao, delegate
						{
							Tools.ShowItemUsedPop(LocalString.overwritesuccess);
							OnClickClose();
							m_BagMask.SetActivate(active: false);
							isInFuXie = false;
						});
					}
					else
					{
						WordEntryItem wordEntryItem = m_SelectEquipItem.SuiJiFuXieCiTiao(m_TianGongTuItem.m_CuiQuCiTiao);
						if (wordEntryItem != null)
						{
							DoReplaceCiTiaoAnim(wordEntryItem, m_TianGongTuItem.m_CuiQuCiTiao, delegate
							{
								Tools.ShowItemUsedPop(LocalString.overwritesuccess);
								OnClickClose();
								m_BagMask.SetActivate(active: false);
								isInFuXie = false;
							});
						}
						else
						{
							RefreshCiTiaoList(show: true);
							DoReplaceCiTiaoAnim(null, m_TianGongTuItem.m_CuiQuCiTiao, delegate
							{
								Tools.ShowItemUsedPop(LocalString.overwritesuccess);
								OnClickClose();
								m_BagMask.SetActivate(active: false);
								isInFuXie = false;
							});
						}
					}
				}
				else
				{
					Tools.ShowItemUsedPop(LocalString.overwritefail3);
					OnClickClose();
					m_BagMask.SetActivate(active: false);
					isInFuXie = false;
				}
			});
	}

	private void DoReplaceCiTiaoAnim(WordEntryItem originWordEntryItem, WordEntryItem targetWordEntryItem, Action onfinish)
	{
		RectTransform selectCuiQuWordEntryItemUIOBJ = null;
		if (originWordEntryItem == null)
		{
			selectCuiQuWordEntryItemUIOBJ = m_LastCreatedCiTiaoRect;
		}
		else
		{
			selectCuiQuWordEntryItemUIOBJ = m_CreatedCiTiaoMapRect[originWordEntryItem];
		}
		if (selectCuiQuWordEntryItemUIOBJ == null)
		{
			onfinish?.Invoke();
			return;
		}
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		CanvasGroup orAddComponent = selectCuiQuWordEntryItemUIOBJ.GetOrAddComponent<CanvasGroup>();
		RectTransform tempRoot = selectCuiQuWordEntryItemUIOBJ.FindChildCustom<RectTransform>("root");
		if (originWordEntryItem == null)
		{
			orAddComponent.alpha = 0f;
		}
		else
		{
			orAddComponent.alpha = 1f;
			s.Append(orAddComponent.DOFade(0f, 0.25f)).AppendInterval(0.15f);
		}
		s.AppendCallback(delegate
		{
			tempRoot.anchoredPosition += new Vector2(800f, 0f);
			TextMeshProUGUI componentInChildren = selectCuiQuWordEntryItemUIOBJ.GetComponentInChildren<TextMeshProUGUI>();
			componentInChildren.SetLocalText(targetWordEntryItem.Name_NOS() + "   " + targetWordEntryItem.Description_NOS());
			Vector2 preferredValues = componentInChildren.GetPreferredValues(componentInChildren.text, componentInChildren.rectTransform.rect.width, 0f);
			selectCuiQuWordEntryItemUIOBJ.sizeDelta = new Vector2(selectCuiQuWordEntryItemUIOBJ.sizeDelta.x, preferredValues.y + 10f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_CiTiaoCentent);
		}).Append(tempRoot.DOAnchorPosX(329.5f, 0.25f)).Join(orAddComponent.DOFade(1f, 0.25f))
			.AppendInterval(2f)
			.AppendCallback(delegate
			{
				onfinish?.Invoke();
			});
	}

	public void OnFuXieCancleBtnClick()
	{
		m_SelectEquipItem = null;
		RefreshFuXieItemInfo();
	}

	public void SetMaskOfCuiQuOrFuXie(bool show, string des = "")
	{
		m_MaskOfCuiQuOrFuXie.SetActivate(show);
		if (show)
		{
			m_MaskOfCuiQuOrFuXie.FindChildCustom<TextMeshProUGUI>("MaskDes").SetLocalText(des);
		}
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
			foreach (ItemPrototype allItem in allItems)
			{
				ItemPrototype itemPrototype4 = allItem;
				if (itemPrototype4.type == 1)
				{
					if (itemPrototype4.subType == 1)
					{
						list.Add(allItem);
					}
					if ((itemPrototype4.subType >= 2) & (itemPrototype4.subType <= 4))
					{
						list.Add(allItem);
					}
					if ((itemPrototype4.subType >= 5) & (itemPrototype4.subType <= 8))
					{
						list.Add(allItem);
					}
				}
			}
			break;
		case 1:
			foreach (ItemPrototype allItem2 in allItems)
			{
				ItemPrototype itemPrototype3 = allItem2;
				if (itemPrototype3.type == 1 && itemPrototype3.subType == 1)
				{
					ItemEquip.mTemplateList.TryGetValue(itemPrototype3.itemId, out var value);
					if (m_FilterIndex == -1)
					{
						list.Add(allItem2);
					}
					else if (value != null && value.subTypeId == m_FilterIndex)
					{
						list.Add(allItem2);
					}
				}
			}
			break;
		case 2:
			foreach (ItemPrototype allItem3 in allItems)
			{
				ItemPrototype itemPrototype2 = allItem3;
				if (itemPrototype2.type == 1 && ((itemPrototype2.subType >= 2) & (itemPrototype2.subType <= 4)))
				{
					if (m_FilterIndex == -1)
					{
						list.Add(allItem3);
					}
					else if (m_FilterIndex + 2 == itemPrototype2.subType)
					{
						list.Add(allItem3);
					}
				}
			}
			break;
		case 3:
			foreach (ItemPrototype allItem4 in allItems)
			{
				ItemPrototype itemPrototype = allItem4;
				if (itemPrototype.type == 1 && ((itemPrototype.subType >= 5) & (itemPrototype.subType <= 8)))
				{
					if (m_FilterIndex == -1)
					{
						list.Add(allItem4);
					}
					else if (m_FilterIndex + 5 == itemPrototype.subType)
					{
						list.Add(allItem4);
					}
				}
			}
			break;
		}
		return list;
	}

	private void RefreshFilter(bool showContent = false, bool resetIndex = true)
	{
		if (resetIndex)
		{
			m_FilterIndex = -1;
			m_BagSelect.FindChildCustom<TextMeshProUGUI>("SelectText").SetLocalText(LocalString.title_all);
		}
		int num = 0;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				num = i;
			}
		}
		foreach (RectTransform item in m_BagSelectContentCreatedItem)
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
		m_BagSelectContentCreatedItem.Clear();
		List<string> list = new List<string>();
		switch (num)
		{
		case 0:
			m_BagSelect.SetActivate(active: false);
			break;
		case 1:
			m_BagSelect.SetActivate(active: true);
			list = new List<string>
			{
				LocalString.title_all,
				LocalString.sword,
				LocalString.knife,
				LocalString.attriName_qianggun,
				LocalString.attriName_boji
			};
			break;
		case 2:
			m_BagSelect.SetActivate(active: true);
			list = new List<string>
			{
				LocalString.title_all,
				LocalString.hujia,
				LocalString.xiezi,
				LocalString.yaodaihushou
			};
			break;
		case 3:
			m_BagSelect.SetActivate(active: true);
			list = new List<string>
			{
				LocalString.title_all,
				LocalString.jiezi,
				LocalString.xianglian,
				LocalString.peishidiaozui,
				LocalString.baowu
			};
			break;
		}
		if (m_BagSelect.gameObject.activeSelf)
		{
			Button component = m_BagSelect.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				RefreshFilter(!m_BagSelectContent.gameObject.activeSelf, resetIndex: false);
			});
		}
		m_BagSelectContent.SetActivate(showContent);
		RectTransform rectTransform = null;
		foreach (string name in list)
		{
			int index = list.IndexOf(name);
			RectTransform orCreatedOneFilterBtn = GetOrCreatedOneFilterBtn();
			if (index == 0)
			{
				rectTransform = orCreatedOneFilterBtn;
			}
			TextMeshProUGUI text = orCreatedOneFilterBtn.FindChildCustom<TextMeshProUGUI>("Text");
			Image itemselecticon = orCreatedOneFilterBtn.FindChildCustom<Image>("ItemSelectIcon");
			itemselecticon.SetActivate(m_FilterIndex == index - 1);
			text.SetLocalText(name);
			PointerInOutClickComponnet orAddComponent = orCreatedOneFilterBtn.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				itemselecticon.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (m_FilterIndex != index - 1)
				{
					itemselecticon.SetActivate(active: false);
				}
			};
			orAddComponent.On_MouseClick = delegate
			{
				m_FilterIndex = index - 1;
				m_BagSelect.FindChildCustom<TextMeshProUGUI>("SelectText").SetLocalText(name);
				RefreshBag();
				RefreshFilter(showContent: false, resetIndex: false);
			};
		}
		rectTransform?.SetAsLastSibling();
	}

	private RectTransform GetOrCreatedOneFilterBtn()
	{
		RectTransform rectTransform = null;
		for (int i = 0; i < m_BagSelectContentCreatedItem.Count; i++)
		{
			if (!m_BagSelectContentCreatedItem[i].gameObject.activeSelf)
			{
				rectTransform = m_BagSelectContentCreatedItem[i];
			}
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_BagSelectContentItemPrefab, m_BagSelectContent);
			m_BagSelectContentCreatedItem.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.SetAsLastSibling();
		return rectTransform;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_TIAN_GONG_TU_VIEW;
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
		LearnViewNew.Instance?.m_AttriAndBagView?.OnInit(initializeAttri: false);
		MPEventManager.Instance.AddNewEventImmediately(MPETypes.RefreshBagSelectedItem);
	}

	public void ShowOrHideDetailPanel(Item item = null)
	{
		m_ItemDetailView?.ShowItem(item);
		if (item == null)
		{
			m_CiTiaoScrollView.SetActivate(active: true);
		}
	}
}
