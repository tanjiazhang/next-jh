using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementView : Form
{
	public static Dictionary<AchievemenMapType, Dictionary<int, List<AchievementTrigger>>> achievementTrigger = new Dictionary<AchievemenMapType, Dictionary<int, List<AchievementTrigger>>>();

	public Dictionary<AchievemenMapType, Dictionary<int, List<AchievementTrigger>>> m_AchievementTrigger = achievementTrigger;

	public Dictionary<AchievemenMapType, List<AchievemenType>> mapToType = new Dictionary<AchievemenMapType, List<AchievemenType>>();

	public static Dictionary<int, List<long>> achievementListByMap = new Dictionary<int, List<long>>();

	public Dictionary<int, List<long>> m_AchievementListByMap = achievementListByMap;

	public static int allYouLi;

	private static AchievementView instance;

	public RectTransform youliContent;

	public RectTransform content;

	private Queue<AchievementItem> itemQueue = new Queue<AchievementItem>();

	private Queue<AchievementYouli> itemYouliQueue = new Queue<AchievementYouli>();

	public Queue<AchievementPrefab> jieduanQueue = new Queue<AchievementPrefab>();

	public Queue<AchievementItemPrefab> rewardQueue = new Queue<AchievementItemPrefab>();

	public AchievementYouli youliPrefab;

	public AchievementItem itemPrefab;

	public AchievementPrefab jieduanPrefab;

	public AchievementItemPrefab rewardPrefab;

	public RectTransform itemPoolContent;

	public RectTransform itemYouliPoolContent;

	public RectTransform jieduanPoolContent;

	public RectTransform rewardPoolContent;

	public Slider youliSlider;

	public GameObject oneRoot;

	public GameObject twoRoot;

	public AchievementItem lastItem;

	public RectTransform toggleContent;

	private List<Toggle> toggles = new List<Toggle>();

	public RectTransform toggleTitleContent;

	private List<Toggle> togglesTitle = new List<Toggle>();

	private AchievemenType type;

	public AchievemenMapType mapType;

	public Button[] btn_Maps;

	public Image[] img_Maps;

	public Button btn_return;

	public TextMeshProUGUI txt_youlivalue;

	public AchievementTip m_tip;

	private int maxYouli;

	public Color[] toggleColor;

	public GameObject[] itemList;

	public AchievementTitleItem[] titleItems;

	public int curIndex;

	public int maxIndex;

	public TextMeshProUGUI txt_index;

	public Button btn_left;

	public Button btn_right;

	public int clickGroup;

	public Button btn_back;

	public Button btn_close;

	public bool isMainView;

	public RectTransform yun_left;

	public RectTransform yun_right;

	public GameObject yun_mask;

	public CanvasGroup group;

	[SerializeField]
	private Button[] btn_SelectList;

	[SerializeField]
	private Image[] img_SelectListRed;

	[SerializeField]
	private Button btn_Select;

	[SerializeField]
	private CanvasGroup selectGroup;

	[SerializeField]
	private Button btn_Other;

	[SerializeField]
	private Button btn_All;

	[SerializeField]
	private TextMeshProUGUI txt_Select;

	[SerializeField]
	private string[] titleDes;

	[SerializeField]
	private Image img_ChengHao;

	[SerializeField]
	private TextMeshProUGUI ChengHaoTitle;

	[SerializeField]
	private Sprite[] sp_ChengHao;

	[SerializeField]
	private TextMeshProUGUI txt_ChengHao;

	[SerializeField]
	private TextMeshProUGUI txt_AllChengJiu;

	[SerializeField]
	private Button btn_AllRewards;

	private int[] typeListRed = new int[4];

	[SerializeField]
	private GameObject[] typeListRedGO;

	public AchievementScroll srollView;

	private bool select;

	public float waitYunTime = 0.5f;

	public float waitMaskTime = 0.3f;

	public AchievementItem m_achievementItem;

	[SerializeField]
	private float[] chenghaoValue;

	public static AchievementView Instance => instance;

	private new void OnEnable()
	{
		WorldManager.Instance.FreezeTime();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Achievement);
	}

	private new void OnDisable()
	{
		OnPool();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Achievement);
		WorldManager.Instance.UnFreezeTime();
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		titleDes = LocalStringArray.achieveTitle;
		m_tip.gameObject.SetActivate(active: false);
		itemPrefab.gameObject.SetActive(value: false);
		youliPrefab.gameObject.SetActivate(active: false);
		jieduanPrefab.gameObject.SetActive(value: false);
		rewardPrefab.gameObject.SetActive(value: false);
		mapToType.Add(AchievemenMapType.JiangHuJiShi, new List<AchievemenType>
		{
			AchievemenType.ZhuXian,
			AchievemenType.ZhiXian,
			AchievemenType.QiYu
		});
		mapToType.Add(AchievemenMapType.ZongMenFengYun, new List<AchievemenType>
		{
			AchievemenType.MenPai,
			AchievemenType.ShuFa
		});
		mapToType.Add(AchievemenMapType.TaoSuo, new List<AchievemenType>
		{
			AchievemenType.WuXue,
			AchievemenType.YangCheng,
			AchievemenType.Boss,
			AchievemenType.ShenBing
		});
		mapToType.Add(AchievemenMapType.ShiJin, new List<AchievemenType>
		{
			AchievemenType.ZhiZuo,
			AchievemenType.JinJie,
			AchievemenType.SouJi,
			AchievemenType.NiangZao
		});
		btn_Select.onClick.AddListener(OnSelectClick);
		for (int i = 0; i < toggleContent.transform.childCount; i++)
		{
			int j = i;
			Toggle component = toggleContent.transform.GetChild(i).GetComponent<Toggle>();
			component.onValueChanged.AddListener(delegate(bool ison)
			{
				if (ison)
				{
					OnSetType(j);
					OnRefreshTitle();
				}
			});
			toggles.Add(component);
		}
		for (int num = 0; num < btn_SelectList.Length; num++)
		{
			Button btn = btn_SelectList[num];
			btn_SelectList[num].onClick.AddListener(delegate
			{
				SelectOpenItemView(btn);
			});
			PointerInOutClickComponnet orAddComponent = btn.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				OnShowSelectTip(btn.gameObject);
				RefreshTitleText(btn);
			};
			orAddComponent.On_MouseOut = delegate
			{
				OnHideSelectTip(btn.gameObject);
				RefreshTitleText(null);
			};
		}
		if (img_Maps != null && img_Maps.Length != 0)
		{
			for (int num2 = 0; num2 < img_Maps.Length; num2++)
			{
				img_Maps[num2].SetActivate(active: false);
			}
		}
		btn_return.onClick.AddListener(delegate
		{
			OpenMainView();
		});
		btn_back.onClick.AddListener(delegate
		{
			OnRefreshTitle(isInit: false);
		});
		btn_left.onClick.AddListener(OnClickLeft);
		btn_right.onClick.AddListener(OnClickRight);
		if (btn_close != null)
		{
			btn_close.onClick.AddListener(OnCloseClick);
		}
		btn_AllRewards.onClick.AddListener(AllRewardsClick);
	}

	public override bool ProcessEscKey()
	{
		OnCloseClick();
		return true;
	}

	protected override void Update()
	{
	}

	private void OnShowTip(PointerEventData obj)
	{
	}

	private void OnHideTip(PointerEventData obj)
	{
	}

	private void OnShowSelectTip(GameObject obj)
	{
		if (!(obj == null))
		{
			XOtherTool component = obj.transform.GetComponent<XOtherTool>();
			if (component != null)
			{
				component._Image.SetActivate(active: true);
			}
		}
	}

	private void OnHideSelectTip(GameObject obj)
	{
		if (!(obj == null))
		{
			XOtherTool component = obj.transform.GetComponent<XOtherTool>();
			if (!component.isSelected)
			{
				component._Image.SetActivate(active: false);
			}
		}
	}

	private void OnSelectClick()
	{
		select = !select;
		if (select)
		{
			ShowSelect();
		}
		else
		{
			HideSelect();
		}
	}

	private void ShowSelect()
	{
		select = true;
	}

	private void HideSelect()
	{
		for (int i = 0; i < btn_SelectList.Length; i++)
		{
			XOtherTool component = btn_SelectList[i].transform.GetComponent<XOtherTool>();
			component._Image.SetActivate(active: false);
			component.isSelected = false;
		}
		select = false;
	}

	private void CheckRedPoint()
	{
		List<AchievemenMapType> list = new List<AchievemenMapType>
		{
			AchievemenMapType.JiangHuJiShi,
			AchievemenMapType.ZongMenFengYun,
			AchievemenMapType.TaoSuo,
			AchievemenMapType.ShiJin
		};
		List<int> list2 = new List<int> { 0, 0, 0, 0, 0, 0, 0 };
		if (img_Maps != null && img_Maps.Length != 0)
		{
			for (int i = 0; i < img_Maps.Length; i++)
			{
				img_Maps[i].SetActivate(active: false);
			}
		}
		for (int j = 0; j < img_SelectListRed.Length; j++)
		{
			img_SelectListRed[j].SetActivate(active: false);
		}
		foreach (KeyValuePair<AchievemenMapType, Dictionary<int, List<AchievementTrigger>>> item in m_AchievementTrigger)
		{
			foreach (KeyValuePair<int, List<AchievementTrigger>> item2 in item.Value)
			{
				for (int k = 0; k < item2.Value.Count; k++)
				{
					if (mapToType.TryGetValue(item2.Value[k].map, out var value))
					{
						if (!value.Contains(item2.Value[k].type) && Debuger.EnableLog)
						{
							Debuger.LogError($"成就id={item2.Value[k].id}类型配置有误！");
						}
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError($"成就id={item2.Value[k].id}类型配置有误！");
					}
					if (CheckFinish(item2.Value[k]) == 1)
					{
						if (list.Contains(item2.Value[k].map))
						{
							if (img_Maps != null && img_Maps.Length != 0)
							{
								img_Maps[(int)(item2.Value[k].map - 1)].SetActivate(active: true);
							}
							img_SelectListRed[(int)(item2.Value[k].map - 1)].SetActivate(active: true);
						}
					}
					else if (CheckFinish(item2.Value[k]) == 2)
					{
						list2[(int)(item2.Value[k].map - 1)]++;
					}
				}
			}
		}
		if (btn_Maps != null)
		{
			for (int l = 0; l < btn_Maps.Length; l++)
			{
				btn_Maps[l].GetComponent<XOtherTool>()._Text.SetLocalText($"{list2[l]}/{m_AchievementListByMap[l + 1].Count}");
			}
		}
	}

	public void OnEnQueueYouLiItem(AchievementYouli prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(itemYouliPoolContent, worldPositionStays: false);
		itemYouliQueue.Enqueue(prefab);
	}

	public AchievementYouli OnDeQueueYouLiItem()
	{
		return itemYouliQueue.Dequeue();
	}

	public void OnEnQueueItem(AchievementItem prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(itemPoolContent, worldPositionStays: false);
		itemQueue.Enqueue(prefab);
	}

	public AchievementItem OnDeQueueItem()
	{
		return itemQueue.Dequeue();
	}

	public void OnEnQueueJieduan(AchievementPrefab prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(jieduanPoolContent, worldPositionStays: false);
		jieduanQueue.Enqueue(prefab);
	}

	public AchievementPrefab OnDeQueueJieduan()
	{
		return jieduanQueue.Dequeue();
	}

	public void OnEnQueueReward(AchievementItemPrefab prefab)
	{
		prefab.gameObject.SetActive(value: false);
		prefab.transform.SetParent(rewardPoolContent, worldPositionStays: false);
		rewardQueue.Enqueue(prefab);
	}

	public AchievementItemPrefab OnDeQueueReward()
	{
		return rewardQueue.Dequeue();
	}

	private void OnSetType(int index)
	{
		List<AchievemenType> list = mapToType[mapType];
		type = list[index];
	}

	public void OnPool()
	{
		if (!(youliContent == null))
		{
			for (int num = youliContent.childCount - 1; num >= 0; num--)
			{
				AchievementYouli component = youliContent.GetChild(num).GetComponent<AchievementYouli>();
				component.gameObject.SetActive(value: false);
				OnEnQueueYouLiItem(component);
			}
		}
	}

	private IEnumerator WaitOpen()
	{
		AudioController.Play("system_qingongxxcg");
		group.alpha = 0f;
		yun_left.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(1f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		group.alpha = 1f;
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(0f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yun_left.DOAnchorPosX(0f - yun_left.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(yun_right.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_mask.SetActivate(active: false);
		OpenMainView();
	}

	public void OnOpen(bool isFromMainView)
	{
		isMainView = isFromMainView;
		StartCoroutine(WaitOpen());
		btn_AllRewards.SetActivate(!isMainView);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_Achievement;
	}

	private IEnumerator WaitClose()
	{
		AudioController.Play("system_qingongxxcg");
		yun_left.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		yun_mask.SetActivate(active: true);
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(1f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		group.alpha = 0f;
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(0f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yun_left.DOAnchorPosX(0f - yun_left.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(yun_right.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
		yield return new WaitForSecondsRealtime(waitYunTime);
		SafeClose();
	}

	public void OnCloseClick()
	{
		if (itemList[1].activeInHierarchy)
		{
			OnRefreshTitle(isInit: false);
		}
		else if (twoRoot.activeInHierarchy)
		{
			OpenMainView();
		}
		else
		{
			StartCoroutine(WaitClose());
		}
	}

	private void OpenMainView()
	{
		m_tip.OnHide();
		oneRoot.SetActivate(active: true);
		twoRoot.SetActivate(active: false);
		CheckRedPoint();
		HideSelect();
		mapType = AchievemenMapType.None;
		CheckChengHao();
	}

	public void OpenItemView(GameObject obj)
	{
		if (obj == null)
		{
			mapType = AchievemenMapType.JiangHuJiShi;
		}
		else
		{
			obj.transform.DOScale(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
			mapType = (AchievemenMapType)obj.GetComponent<XOtherTool>().index;
		}
		oneRoot.SetActivate(active: false);
		twoRoot.SetActivate(active: true);
		List<AchievemenType> list = mapToType[mapType];
		for (int i = 0; i < toggles.Count; i++)
		{
			if (i < list.Count)
			{
				toggles[i].SetActivate(active: true);
				toggles[i].transform.FindChildCustom<TextMeshProUGUI>().SetLocalText(LocalStringArray.achieveTogNames[(int)(list[i] - 1)]);
			}
			else
			{
				toggles[i].SetActivate(active: false);
			}
		}
		toggles[list.Count - 1].SetIsOnWithoutNotify(value: true);
		toggles[0].isOn = true;
		XOtherTool component = btn_SelectList[(int)(mapType - 1)].GetComponent<XOtherTool>();
		component._Image.SetActivate(active: true);
		component.isSelected = true;
		RefreshTitleText(btn_SelectList[(int)(mapType - 1)]);
		OnRefreshTitle();
	}

	private void RefreshTitleText(Button button)
	{
		Button[] array = btn_SelectList;
		foreach (Button button2 in array)
		{
			XOtherTool component = button2.GetComponent<XOtherTool>();
			ColorUtility.TryParseHtmlString((button == button2 || component.isSelected) ? "#141313" : "#a1a1a1", out var color);
			button2.transform.FindChildCustom<TextMeshProUGUI>().color = color;
		}
	}

	private void SelectOpenItemView(Button btn)
	{
		GameObject gameObject = btn.gameObject;
		mapType = (AchievemenMapType)gameObject.GetComponent<XOtherTool>().index;
		oneRoot.SetActivate(active: false);
		twoRoot.SetActivate(active: true);
		List<AchievemenType> list = mapToType[mapType];
		for (int i = 0; i < toggles.Count; i++)
		{
			if (i < list.Count)
			{
				toggles[i].SetActivate(active: true);
				toggles[i].transform.FindChildCustom<TextMeshProUGUI>().SetLocalText(LocalStringArray.achieveTogNames[(int)(list[i] - 1)]);
			}
			else
			{
				toggles[i].SetActivate(active: false);
			}
		}
		toggles[list.Count - 1].SetIsOnWithoutNotify(value: true);
		toggles[0].isOn = true;
		OnRefreshTitle();
		HideSelect();
		txt_Select.SetLocalText(titleDes[(int)(mapType - 1)]);
		XOtherTool component = btn.transform.GetComponent<XOtherTool>();
		if (component != null)
		{
			component._Image.SetActivate(active: true);
			component.isSelected = true;
		}
		RefreshTitleText(btn);
	}

	private void OnInitYouli(List<AchievementTrigger> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = ((itemYouliQueue.Count == 0) ? UnityEngine.Object.Instantiate(youliPrefab.gameObject, youliContent) : OnDeQueueYouLiItem().gameObject);
			gameObject.SetActivate(active: true);
			gameObject.transform.SetParent(youliContent);
			gameObject.GetComponent<AchievementYouli>().OnInit(list[i]);
		}
		maxYouli = list[list.Count - 1].value1;
		SetSliderValue();
	}

	public void SetSliderValue()
	{
	}

	private void OnClickLeft()
	{
		if (curIndex > 0)
		{
			curIndex--;
			OnRefreshTitle(isInit: false);
		}
	}

	private void OnClickRight()
	{
		if (curIndex < maxIndex - 1)
		{
			curIndex++;
			OnRefreshTitle(isInit: false);
		}
	}

	public void OnRefreshTitle(bool isInit = true)
	{
		if (isInit)
		{
			curIndex = 0;
		}
		txt_Select.SetLocalText(titleDes[(int)(mapType - 1)]);
		itemList[0].SetActivate(active: true);
		itemList[1].SetActivate(active: false);
		btn_AllRewards.SetActivate(active: true);
		for (int i = 0; i < typeListRed.Length; i++)
		{
			typeListRed[i] = 0;
		}
		List<List<AchievementTrigger>> list = new List<List<AchievementTrigger>>();
		List<AchievemenType> list2 = mapToType[mapType];
		foreach (KeyValuePair<int, List<AchievementTrigger>> item in m_AchievementTrigger[mapType])
		{
			bool flag = CheckGroupFinish(item.Value);
			if (flag)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2[j] == item.Value[0].type)
					{
						typeListRed[j]++;
					}
				}
			}
			if (item.Value[0].type == type)
			{
				if (flag)
				{
					list.Insert(0, item.Value);
				}
				else
				{
					list.Add(item.Value);
				}
			}
		}
		for (int k = 0; k < typeListRed.Length; k++)
		{
			typeListRedGO[k].SetActivate(typeListRed[k] > 0);
		}
		int num = titleItems.Length;
		maxIndex = (int)Math.Ceiling((float)list.Count * 1f / (float)num);
		for (int l = 0; l < num; l++)
		{
			if (list.Count - curIndex * num <= l)
			{
				titleItems[l].SetActivate(active: false);
			}
			else
			{
				titleItems[l].OnInit(list[l + curIndex * num]);
			}
		}
		if (list.Count == 0)
		{
			txt_index.SetLocalText("0/0");
		}
		else
		{
			txt_index.SetLocalText($"{curIndex + 1}/{maxIndex}");
		}
		SelectablePanel componentInParent = titleItems[0].gameObject.GetComponentInParent<SelectablePanel>();
		componentInParent.ReCalcSelectables();
		componentInParent.CurrentSelection(null);
		componentInParent.FirstSelectable = (titleItems[0].gameObject.activeInHierarchy ? titleItems[0].GetComponent<Selectable>() : null);
		componentInParent.OnFocus();
		CheckChengHao();
	}

	private void HideToggles()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			toggles[i].SetActivate(active: true);
		}
		toggles[(int)type].SetActivate(active: false);
		toggles[(int)type].isOn = false;
	}

	public void OnRefresh(int group)
	{
		clickGroup = group;
		itemList[1].SetActivate(active: true);
		itemList[0].SetActivate(active: false);
		btn_AllRewards.SetActivate(active: false);
		_ = 5;
		m_AchievementTrigger[mapType].TryGetValue(clickGroup, out var value);
		m_achievementItem.OnInit(value);
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
	}

	public static Dictionary<int, int> GetRewards(AchievementTrigger data)
	{
		if (!Tools.IsStrAvailable(data.rewards))
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string[] array = data.rewards.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			List<int> list = (from e in array[i].Split("|")
				select int.Parse(e)).ToList();
			if (list.Count >= 2)
			{
				int key = list[0];
				int num = list[1];
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] += num;
				}
				else
				{
					dictionary.Add(key, num);
				}
			}
		}
		return dictionary;
	}

	private bool CheckGroupFinish(List<AchievementTrigger> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (CheckFinish(list[i]) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public int CheckFinish(AchievementTrigger data)
	{
		List<long> obj = (isMainView ? AppGame.Instance.m_AchievementList : WorldManager.Instance.m_PlayerEntity.m_AchievementList);
		int result = 0;
		if (obj.Contains(data.id))
		{
			return 2;
		}
		if (AnswerViewNew.IsMatchAnswerExtraConditions(data.condition))
		{
			return 1;
		}
		return result;
	}

	public bool CheckFinish(AchievementPrefab prefab)
	{
		bool result = false;
		prefab.img_finish.SetActivate(active: false);
		prefab.btn_finish.SetActivate(active: false);
		if ((isMainView ? AppGame.Instance.m_AchievementList : WorldManager.Instance.m_PlayerEntity.m_AchievementList).Contains(prefab.data.id))
		{
			prefab.img_finish.SetActivate(active: true);
			return true;
		}
		if (AnswerViewNew.IsMatchAnswerExtraConditions(prefab.data.condition))
		{
			prefab.btn_finish.SetActivate(!isMainView);
			return true;
		}
		return result;
	}

	public bool CheckFinish(AchievementTip prefab)
	{
		bool result = false;
		prefab.img_finish.SetActivate(active: false);
		prefab.btn_finish.SetActivate(active: false);
		if (WorldManager.Instance.m_PlayerEntity.m_AchievementList.Contains(prefab.data.id))
		{
			prefab.img_finish.SetActivate(active: true);
		}
		else if (AnswerViewNew.IsMatchAnswerExtraConditions(prefab.data.condition))
		{
			prefab.btn_finish.SetActivate(!isMainView);
			return true;
		}
		return result;
	}

	private void RefreshAllChengJiu()
	{
		int num = 0;
		int num2 = 0;
		string text = "";
		List<long> list = (isMainView ? AppGame.Instance.m_AchievementList : WorldManager.Instance.m_PlayerEntity.m_AchievementList);
		if (mapType == AchievemenMapType.None)
		{
			foreach (KeyValuePair<int, List<long>> item in m_AchievementListByMap)
			{
				num += item.Value.Count;
			}
			num2 = list.Count;
			text = LocalString.allAchieve;
		}
		else
		{
			num = m_AchievementListByMap[(int)mapType].Count;
			for (int i = 0; i < list.Count; i++)
			{
				if (m_AchievementListByMap[(int)mapType].Contains(list[i]))
				{
					num2++;
				}
			}
			text = titleDes[(int)(mapType - 1)];
		}
		txt_AllChengJiu.SetLocalText($"{text}:{num2}/{num}");
	}

	public void RewardRed(AchievemenType type)
	{
		List<AchievemenType> list = mapToType[mapType];
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == type)
			{
				num = i;
				break;
			}
		}
		typeListRedGO[num].SetActivate(typeListRed[num] - 1 > 0);
		CheckRedPoint();
	}

	public void CheckChengHao()
	{
		float num = (float)WorldManager.Instance.m_PlayerEntity.m_AchievementYouli / (float)allYouLi;
		for (int num2 = chenghaoValue.Length - 1; num2 >= 0; num2--)
		{
			if (num >= chenghaoValue[num2])
			{
				string arg = ((num2 != chenghaoValue.Length - 1) ? ((float)allYouLi * chenghaoValue[num2 + 1]).ToString("0") : allYouLi.ToString());
				txt_ChengHao.SetLocalText($"({WorldManager.Instance.m_PlayerEntity.m_AchievementYouli}/{arg})");
				img_ChengHao.sprite = sp_ChengHao[num2];
				if (ChengHaoTitle != null)
				{
					ChengHaoTitle.SetLocalText(LocalStringArray.achieveNames[num2]);
				}
				break;
			}
		}
		RefreshAllChengJiu();
	}

	private void AllRewardsClick()
	{
		StartCoroutine(GetAllRewards());
	}

	private IEnumerator GetAllRewards()
	{
		while (titleItems[0].gameObject.activeInHierarchy && titleItems[0].img_redPoint.isActiveAndEnabled)
		{
			for (int i = 0; i < titleItems[0].m_achievementTrigger.Count; i++)
			{
				if (CheckFinish(titleItems[0].m_achievementTrigger[i]) == 1)
				{
					AddRewards(titleItems[0].m_achievementTrigger[i]);
				}
			}
			curIndex = 0;
			OnRefreshTitle();
			CheckRedPoint();
			yield return null;
		}
	}

	public void AddRewards(AchievementTrigger data)
	{
		foreach (KeyValuePair<int, int> reward in GetRewards(data))
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(reward.Key, reward.Value);
		}
		WorldManager.Instance.m_PlayerEntity.m_AchievementList.Add(data.id);
		WorldManager.Instance.m_PlayerEntity.m_AchievementYouli += data.value1;
		if (!data.steamAPIName.Equals(string.Empty))
		{
			if (AppGame.Instance.m_IsSteamTest)
			{
				AchievementSteam.SetAchiByName(data.steamAPIName);
			}
			else if (AppGame.Instance.m_IsHey)
			{
				HeyboxUnityClient.Instance.UnlockAchievement(data.steamAPIName);
			}
			if (JHTapSDK.Instance != null)
			{
				JHTapSDK.Instance.UnlockAchievement(data.steamAPIName);
			}
		}
		HintUILayer.Instance.PopGetItemMsg(LocalString.gettalentpoint + $"{data.addTalent}");
		HintUILayer.Instance.PopGetItemMsg(LocalString.getinheritpoint + $"{data.inheritPoint}");
		AppGame.Instance.OnAchievementComplete(data.id);
		GameSaving.Instance.SaveLocalFile();
		SetSliderValue();
		CheckChengHao();
	}
}
