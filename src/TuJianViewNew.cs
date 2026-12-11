using System.Collections.Generic;
using System.Linq;
using Com.TheFallenGames.OSA.Demos.Hierarchy;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class TuJianViewNew : Form
{
	public static TuJianViewNew Instance;

	public RectTransform bgMask;

	public TuJianTreeListAdapter m_TuJianTreeListAdapter;

	public TuJianListAdapter m_TuJianListAdapter;

	public TextMeshProUGUI m_ItemName;

	public TextMeshProUGUI m_DetailTitle;

	public Image m_ItemIcon;

	public Image m_ItemQuality;

	public TextMeshProUGUI m_ItenFenLeiText;

	public RectTransform m_DetailsContent;

	public RectTransform m_DetailsPrefab;

	public Button m_FanHuiBtn;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private CustomPassVolume customPassVolume;

	private ScreenSpaceCameraUIBlur uiBlurCustomPass;

	public TuJianListItemModel m_SelectedModel;

	public Sprite[] m_PanelSP;

	public Sprite[] m_QualitySP;

	private TuJianPrototype tuJianPrototype;

	private ItemPrototype m_SelectItem;

	[SerializeField]
	private GameObject m_ItemPanel;

	[SerializeField]
	private GameObject m_EntityPanel;

	[SerializeField]
	private GameObject m_AttryGO;

	[SerializeField]
	private GameObject m_EntryGO;

	[SerializeField]
	private GameObject m_AttryItem;

	[SerializeField]
	private GameObject m_EntryItem;

	[SerializeField]
	private GameObject m_JianrenGO;

	[SerializeField]
	private GameObject m_FengruiGO;

	[SerializeField]
	private Transform m_AttryContent;

	[SerializeField]
	private Transform m_EntryContent;

	[SerializeField]
	private GameObject[] m_OtherItems;

	public Transform m_rightRoot;

	public Transform m_rightMask;

	public Image m_EntityIcon;

	private TextMeshProUGUI text;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.TuJian);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.TuJian);
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_FanHuiBtn.onClick.RemoveAllListeners();
		m_FanHuiBtn.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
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
		m_AttryItem.SetActivate(active: false);
		m_EntryItem.SetActivate(active: false);
		text = m_DetailsPrefab.GetComponent<TextMeshProUGUI>();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public void Refresh()
	{
		RefreshTreeList();
		RefreshSelect();
	}

	public void RefreshSelect()
	{
		OnTuJianItemSelect(m_SelectedModel);
	}

	public void RefreshTreeList()
	{
		m_TuJianListAdapter.RefreshTreeList();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_TUJIAN;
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
	}

	private void SetDesInfo(bool isItem = true, bool isAssembly = false)
	{
		this.text.SetActivate(active: true);
		m_AttryGO.SetActivate(isItem);
		m_EntryGO.SetActivate(isItem);
		if (isItem)
		{
			Item item = new Item();
			item.Create(m_SelectItem);
			isItem = item.IsEquip_NOS || tuJianPrototype.type == TuJianType.Assembly;
			m_AttryGO.SetActivate(isItem);
			ItemPrototype value = m_SelectItem;
			if (isAssembly)
			{
				AssemblyData recipeidData = LivingAssemblyConfig.GetRecipeidData(tuJianPrototype.infoID);
				ItemPrototype.mTemplateList.TryGetValue(recipeidData.itemId, out value);
			}
			this.text.SetLocalText(Stringlang.GetStr(value.baseDescId));
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId((int)value.attributeId);
			int minOrMaxLevelProbabilityByID = BaseProbability.GetMinOrMaxLevelProbabilityByID(value.levelPro);
			int minOrMaxLevelProbabilityByID2 = BaseProbability.GetMinOrMaxLevelProbabilityByID(value.quality);
			int num = (minOrMaxLevelProbabilityByID + 1) * 10 + (minOrMaxLevelProbabilityByID2 + 1);
			foreach (FormulaBaseAttri item2 in infoListByGroupId)
			{
				if (item2.rate == num)
				{
					if (!dictionary.ContainsKey(item2.attriType))
					{
						dictionary.Add(item2.attriType, new List<int>());
					}
					dictionary[item2.attriType].Add(item2.minRandom);
					_ = item2.minRandom;
				}
			}
			int minOrMaxLevelProbabilityByID3 = BaseProbability.GetMinOrMaxLevelProbabilityByID(value.levelPro, min: false);
			minOrMaxLevelProbabilityByID2 = BaseProbability.GetMinOrMaxLevelProbabilityByID(value.quality, min: false);
			num = (minOrMaxLevelProbabilityByID3 + 1) * 10 + (minOrMaxLevelProbabilityByID2 + 1);
			foreach (FormulaBaseAttri item3 in infoListByGroupId)
			{
				if (item3.rate == num)
				{
					dictionary[item3.attriType].Add(item3.maxRandom);
					_ = item3.maxRandom;
				}
			}
			for (int i = 1; i < m_AttryContent.childCount; i++)
			{
				m_AttryContent.GetChild(i).name = "AttryItem(Clone)";
				m_AttryContent.GetChild(i).SetActivate(active: false);
			}
			foreach (KeyValuePair<int, List<int>> item4 in dictionary)
			{
				GameObject obj = (m_AttryContent.Find("AttryItem(Clone)") ? m_AttryContent.Find("AttryItem(Clone)").gameObject : Object.Instantiate(m_AttryItem, m_AttryItem.transform.parent));
				obj.SetActivate(active: true);
				obj.name = "AttryItem(Uesd)";
				TextMeshProUGUI component = obj.transform.Find("name").GetComponent<TextMeshProUGUI>();
				TextMeshProUGUI component2 = obj.transform.Find("value").GetComponent<TextMeshProUGUI>();
				component.SetLocalText(LocalStringArray.m_AttrName[item4.Key]);
				component2.SetLocalText($"{item4.Value[0]}~{item4.Value[1]}");
			}
			m_JianrenGO.transform.Find("value").GetComponent<TextMeshProUGUI>().SetLocalText($"{Tools.GetTSDByQuaAndLvl(0, value.itemId, 0, 0)}/{Tools.GetTSDByQuaAndLvl(0, value.itemId, 0, 0)}");
			m_FengruiGO.transform.Find("value").GetComponent<TextMeshProUGUI>().SetLocalText($"{Tools.GetTSDByQuaAndLvl(1, value.itemId, 0, 0)}/{Tools.GetTSDByQuaAndLvl(0, value.itemId, 0, 0) + Tools.GetTSDByQuaAndLvl(1, value.itemId, 0, 0)}");
			m_JianrenGO.transform.Find("bg").Find("fill").GetComponent<Image>()
				.fillAmount = 1f;
			m_FengruiGO.transform.Find("bg").Find("fill").GetComponent<Image>()
				.fillAmount = (float)Tools.GetTSDByQuaAndLvl(1, value.itemId, 0, 0) / ((float)Tools.GetTSDByQuaAndLvl(0, value.itemId, 0, 0) + (float)Tools.GetTSDByQuaAndLvl(1, value.itemId, 0, 0) * 1f);
			m_EntryGO.SetActivate(value.itemId >= 50500);
			if (value.itemId < 50500)
			{
				return;
			}
			List<WordEntry> wordEntryByGroup = WordEntry.GetWordEntryByGroup(value.wordentrygroup);
			for (int num2 = wordEntryByGroup.Count - 1; num2 >= 0; num2--)
			{
				if (wordEntryByGroup[num2].rate != 10000)
				{
					wordEntryByGroup.Remove(wordEntryByGroup[num2]);
				}
			}
			for (int j = 1; j < m_EntryContent.childCount; j++)
			{
				m_EntryContent.GetChild(j).name = "EntryItem(Clone)";
				m_EntryContent.GetChild(j).SetActivate(active: false);
			}
			for (int k = 0; k < wordEntryByGroup.Count; k++)
			{
				GameObject obj2 = (m_EntryContent.Find("EntryItem(Clone)") ? m_EntryContent.Find("EntryItem(Clone)").gameObject : Object.Instantiate(m_EntryItem, m_EntryItem.transform.parent));
				obj2.SetActivate(active: true);
				obj2.name = "EntryItem(Uesd)";
				TextMeshProUGUI component3 = obj2.transform.Find("name").GetComponent<TextMeshProUGUI>();
				TextMeshProUGUI component4 = obj2.transform.Find("value").GetComponent<TextMeshProUGUI>();
				WordEntryItem wordEntryItem = new WordEntryItem(wordEntryByGroup[k].id, Random.Range(wordEntryByGroup[k].min, wordEntryByGroup[k].max + 1));
				component3.SetLocalText(string.Format(Tools.GetQualityColorStr(wordEntryItem.Quality_NOS()), wordEntryItem.Name_NOS()));
				component4.SetLocalText(string.Format(Stringlang.GetStr(wordEntryByGroup[k].desId), "(" + wordEntryByGroup[k].min + (WordEntryLooter.Instance.GetIsPCT(wordEntryByGroup[k].id) ? "%" : "") + "~" + wordEntryByGroup[k].max + (WordEntryLooter.Instance.GetIsPCT(wordEntryByGroup[k].id) ? "%" : "") + ")"));
			}
		}
		else
		{
			string text = Stringlang.GetStr(tuJianPrototype.des1);
			if (AnswerViewNew.IsMatchMultCondition(tuJianPrototype.des2Condition, null))
			{
				text = text + "\n" + Stringlang.GetStr(tuJianPrototype.des2);
			}
			if (AnswerViewNew.IsMatchMultCondition(tuJianPrototype.des3Condition, null))
			{
				text = text + "\n" + Stringlang.GetStr(tuJianPrototype.des3);
			}
			this.text.SetLocalText(text);
		}
	}

	private void SetItemInfo(bool isAssembly = false)
	{
		bool flag = AnswerViewNew.IsMatchMultCondition(tuJianPrototype.showCondition2, null);
		if (flag)
		{
			CloseOtherItem();
		}
		else
		{
			OpenOtherItem();
		}
		m_ItemPanel.SetActivate(active: true);
		m_EntityPanel.SetActivate(active: false);
		Item item = new Item();
		item.Create(m_SelectItem);
		Item[] items = new Item[3];
		items[0] = item;
		int[] array = new int[3] { 1, 0, 0 };
		Sprite iconSprite;
		if (isAssembly)
		{
			AssemblyData recipeidData = LivingAssemblyConfig.GetRecipeidData(tuJianPrototype.infoID);
			ItemPrototype.mTemplateList.TryGetValue(recipeidData.itemId, out var value);
			using (Dictionary<long, int>.Enumerator enumerator = recipeidData.mainMaterial.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<long, int> current = enumerator.Current;
					Item item2 = new Item();
					item2.Create(ItemPrototype.mTemplateList[current.Key]);
					items[1] = item2;
					array[1] = current.Value;
				}
			}
			using (Dictionary<long, int>.Enumerator enumerator = recipeidData.fixedMaterial.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<long, int> current2 = enumerator.Current;
					Item item3 = new Item();
					item3.Create(ItemPrototype.mTemplateList[current2.Key]);
					items[2] = item3;
					array[2] = current2.Value;
				}
			}
			iconSprite = Tools.GetIconSprite(IconType.IT_ITEM, value.icon);
		}
		else
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_ITEM, m_SelectItem.icon);
		}
		m_ItemName.SetLocalText(string.Format(Tools.GetQualityColorStr(item.m_Quality), Stringlang.GetStr(tuJianPrototype.title)));
		if (iconSprite != null)
		{
			m_ItemIcon.SetActivate(active: true);
			m_ItemIcon.sprite = iconSprite;
		}
		else
		{
			m_ItemIcon.SetActivate(active: false);
		}
		int minOrMaxLevelProbabilityByID = BaseProbability.GetMinOrMaxLevelProbabilityByID(m_SelectItem.quality);
		m_ItemQuality.sprite = m_QualitySP[minOrMaxLevelProbabilityByID];
		string[] des = new string[3]
		{
			Stringlang.GetStr(tuJianPrototype.des1),
			Stringlang.GetStr(tuJianPrototype.des2),
			Stringlang.GetStr(tuJianPrototype.des3)
		};
		if (flag)
		{
			return;
		}
		for (int i = 0; i < m_OtherItems.Length; i++)
		{
			m_OtherItems[i].SetActivate(!string.IsNullOrEmpty(des[i]));
			if (string.IsNullOrEmpty(des[i]))
			{
				continue;
			}
			m_OtherItems[i].GetComponent<Image>().sprite = Tools.GetIconByQua(items[i].m_Quality);
			m_OtherItems[i].transform.Find("icon").GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_ITEM, items[i].Proto_NOS().icon);
			bool flag2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(items[i].m_pProtoId) < array[i];
			m_OtherItems[i].transform.Find("mask").GetComponent<Image>().SetActivate(flag2);
			string arg = $"{WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(items[i].m_pProtoId)}/{array[i]}";
			if (flag2)
			{
				arg = $"<color=#FA4B4B>{arg}</color>";
			}
			m_OtherItems[i].transform.Find("count").GetComponent<TextMeshProUGUI>().SetLocalText(arg);
			PointerInOutClickComponnet m_PointerInOutClickComponnet = m_OtherItems[i].GetOrAddComponent<PointerInOutClickComponnet>();
			m_PointerInOutClickComponnet.On_MouseIn = delegate
			{
				int index = m_PointerInOutClickComponnet.gameObject.GetComponent<XOtherTool>().index;
				CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
				commonTipView.m_QuestRewardItemTip.ShowItemTip(items[index], mbFromDaTing: false, equipRefresh: true);
				if (!des[index].Equals("0"))
				{
					commonTipView.m_TextMeshLinkTip.ShowTip(des[index], tujian: true);
				}
			};
			m_PointerInOutClickComponnet.On_MouseOut = delegate
			{
				CommonTipView obj = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
				obj.m_QuestRewardItemTip.HideItemTip();
				obj.m_TextMeshLinkTip.HideTip();
			};
			if (AppGame.Instance.m_MobileTest)
			{
				m_PointerInOutClickComponnet.On_MouseClick = m_PointerInOutClickComponnet.On_MouseIn;
				m_PointerInOutClickComponnet.On_MouseIn = null;
				m_PointerInOutClickComponnet.On_MouseOut = null;
			}
		}
	}

	private void CloseOtherItem()
	{
		for (int i = 0; i < m_OtherItems.Length; i++)
		{
			m_OtherItems[i].SetActivate(active: false);
		}
	}

	private void OpenOtherItem()
	{
		for (int i = 0; i < m_OtherItems.Length; i++)
		{
			m_OtherItems[i].SetActivate(active: true);
		}
	}

	private void SetEntityInfo()
	{
		m_EntityPanel.SetActivate(active: true);
		m_ItemPanel.SetActivate(active: false);
		CloseOtherItem();
		m_ItemName.SetLocalText(Stringlang.GetStr(tuJianPrototype.title));
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(tuJianPrototype.infoID) as NpcEntity;
		m_EntityIcon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
	}

	private void SetSectInfo()
	{
		m_EntityPanel.SetActivate(active: true);
		m_ItemPanel.SetActivate(active: false);
		CloseOtherItem();
		m_ItemName.SetLocalText(Stringlang.GetStr(tuJianPrototype.title));
		m_EntityIcon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, tuJianPrototype.infoID.ToString());
	}

	public void OnTuJianItemSelect(TuJianListItemModel data)
	{
		m_SelectedModel = data;
		if (m_SelectedModel == null)
		{
			m_ItemName.SetLocalText("");
			m_DetailTitle.SetLocalText("");
			m_ItenFenLeiText.SetLocalText("");
			m_ItemIcon.SetActivate(active: false);
			CheckAndAddDetail(0, "", null);
			CheckAndAddDetail(1, "", null);
			CheckAndAddDetail(2, "", null);
			return;
		}
		tuJianPrototype = data.TuJianPrototype;
		m_DetailTitle.SetLocalText(Stringlang.GetStr(tuJianPrototype.desTitle));
		m_ItenFenLeiText.SetLocalText(Stringlang.GetStr(tuJianPrototype.destype));
		if (!AnswerViewNew.IsMatchMultCondition(tuJianPrototype.showCondition, null))
		{
			m_rightRoot.SetActivate(active: false);
			m_rightMask.SetActivate(active: true);
			return;
		}
		m_rightRoot.SetActivate(active: true);
		m_rightMask.SetActivate(active: false);
		if (tuJianPrototype.infoID == 0)
		{
			m_ItemIcon.SetActivate(active: false);
		}
		else
		{
			switch (tuJianPrototype.type)
			{
			case TuJianType.Item:
				ItemPrototype.mTemplateList.TryGetValue(tuJianPrototype.infoID, out m_SelectItem);
				SetDesInfo();
				SetItemInfo();
				break;
			case TuJianType.Entity:
				SetEntityInfo();
				SetDesInfo(isItem: false);
				break;
			case TuJianType.Assembly:
				ItemPrototype.mTemplateList.TryGetValue(tuJianPrototype.infoID, out m_SelectItem);
				SetDesInfo(isItem: true, isAssembly: true);
				SetItemInfo(isAssembly: true);
				break;
			case TuJianType.Sect:
				SetSectInfo();
				SetDesInfo(isItem: false);
				break;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_DetailsContent);
	}

	private void CheckAndAddDetail(int index, string des, AnswerConditions[] condition)
	{
		if (!string.IsNullOrEmpty(des))
		{
			text.SetActivate(active: true);
			if (AnswerViewNew.IsMatchMultCondition(condition, null))
			{
				text.SetLocalText(des);
			}
			else
			{
				text.SetLocalText("?????????");
			}
		}
		else
		{
			text.SetActivate(active: false);
		}
	}
}
