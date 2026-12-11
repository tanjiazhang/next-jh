using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManualView : Form
{
	public Button closeBtn;

	public Toggle[] tagToggles;

	public Button searchBtn;

	public TMP_InputField searchInput;

	public RectTransform qualityGroup;

	public ScrollRect qualityScrollRect;

	public Toggle[] qualityToggles;

	public RectTransform itemsPanel;

	public RectTransform itemsGroup;

	public GameObject itemTemplate;

	public RectTransform accessGroup;

	public GameObject accessItemTemplate;

	public RectTransform detailsPanel;

	public Image itemTypeIcon;

	public TextMeshProUGUI itemName;

	public TextMeshProUGUI itemQuality;

	public TextMeshProUGUI itemDescription;

	public Image normalIllustration;

	public Image sectIllustration;

	public Image roleIllustration;

	public Image roleIllustrationBg;

	public Sprite[] manualTypeIcons;

	public Material manualItemCheckMat;

	private GameManualItemType m_CurrentType;

	private List<GameManualData> m_CurrentGameManualDatas;

	private GameManualData m_CurrentGameManualData;

	protected override void Awake()
	{
		base.Awake();
		InitUI();
	}

	public override FormType GetFormType()
	{
		return FormType.GAME_MANUAL;
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Youji);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Youji);
	}

	protected override void Start()
	{
		base.Start();
		if (!tagToggles[5].isOn)
		{
			tagToggles[5].isOn = true;
		}
		DisplayGameManual(GameManualItemType.Anecdotes);
		Canvas.ForceUpdateCanvases();
		Vector3[] array = new Vector3[4];
		itemsPanel.GetWorldCorners(array);
		Vector3[] array2 = new Vector3[4];
		for (int i = 0; i < 4; i++)
		{
			array2[i] = AppGame.Instance.uiCamera.WorldToScreenPoint(array[i]);
		}
		manualItemCheckMat.SetVector("_MinAndMaxXY", new Vector4(array2[0].x, array2[0].y, array2[2].x, array2[2].y));
	}

	private void InitUI()
	{
		closeBtn.onClick.AddListener(delegate
		{
			Singleton<GameManualManager>.Instance.MarkAllAsRead();
			Form.SafeClose(this);
		});
		for (int num = 0; num < tagToggles.Length; num++)
		{
			int index = num;
			tagToggles[num].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					DisplayGameManual((GameManualItemType)(index + 1));
				}
			});
		}
		for (int num2 = 0; num2 < qualityToggles.Length; num2++)
		{
			int index2 = num2;
			qualityToggles[num2].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					m_CurrentGameManualDatas = Singleton<GameManualManager>.Instance.GetTypeLevelDatas(m_CurrentType, (ItemLevel)index2);
					DisplayQualityManual(m_CurrentGameManualDatas);
				}
			});
		}
		searchBtn.onClick.AddListener(delegate
		{
			DisplayQualityManual(SearchManualDatas(searchInput.text));
		});
		searchInput.onValueChanged.AddListener(delegate(string value)
		{
			if (!Tools.IsStrAvailable(value))
			{
				DisplayQualityManual(m_CurrentGameManualDatas);
			}
		});
	}

	private void ShowTypeManual(bool bShow)
	{
		qualityGroup.gameObject.SetActive(bShow);
		itemsPanel.gameObject.SetActive(bShow);
		detailsPanel.gameObject.SetActive(bShow);
	}

	private void DisplayGameManual(GameManualItemType type)
	{
		m_CurrentType = type;
		List<GameManualData> typeDatas = Singleton<GameManualManager>.Instance.GetTypeDatas(type);
		if (typeDatas == null || typeDatas.Count == 0)
		{
			m_CurrentGameManualDatas = null;
			ShowTypeManual(bShow: false);
			return;
		}
		ShowTypeManual(bShow: true);
		float height = GetHeight();
		itemsPanel.sizeDelta = new Vector2(itemsPanel.sizeDelta.x, height);
		if (m_CurrentType >= GameManualItemType.Sect && m_CurrentType <= GameManualItemType.Anecdotes)
		{
			qualityGroup.gameObject.SetActive(value: false);
			m_CurrentGameManualDatas = typeDatas;
			DisplayQualityManual(typeDatas);
			return;
		}
		ItemLevel level;
		List<GameManualData> validTypeLevelDatas = Singleton<GameManualManager>.Instance.GetValidTypeLevelDatas(m_CurrentType, out level);
		if (level != ItemLevel.None)
		{
			m_CurrentGameManualDatas = validTypeLevelDatas;
			int num = (int)level;
			float horizontalNormalizedPosition = (float)num / 6f;
			qualityScrollRect.horizontalNormalizedPosition = horizontalNormalizedPosition;
			if (!qualityToggles[num].isOn)
			{
				qualityToggles[num].isOn = true;
			}
			else
			{
				DisplayQualityManual(validTypeLevelDatas);
			}
		}
		else
		{
			ShowTypeManual(bShow: false);
		}
	}

	private float GetHeight()
	{
		if (m_CurrentType >= GameManualItemType.Sect && m_CurrentType <= GameManualItemType.Anecdotes)
		{
			if (!AppGame.Instance.m_MobileTest)
			{
				return 960f;
			}
			return 760f;
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			return 880f;
		}
		return 690f;
	}

	private void DisplayQualityManual(List<GameManualData> gameManualDatas)
	{
		for (int i = 0; i < itemsGroup.childCount; i++)
		{
			Object.Destroy(itemsGroup.GetChild(i).gameObject);
		}
		bool flag = gameManualDatas == null || gameManualDatas.Count == 0;
		itemsPanel.gameObject.SetActive(!flag);
		detailsPanel.gameObject.SetActive(!flag);
		if (flag)
		{
			return;
		}
		for (int j = 0; j < gameManualDatas.Count; j++)
		{
			GameManualData gameManualData = gameManualDatas[j];
			GameObject gameObject = Object.Instantiate(itemTemplate);
			gameObject.transform.SetParent(itemsGroup);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			GameManualItem component = gameObject.GetComponent<GameManualItem>();
			if (gameManualData.type < 1 || gameManualData.type > 6)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("game_manual type wrong,  id: " + gameManualData.id);
				}
				component.SetData(gameManualData, null);
			}
			else
			{
				component.SetData(gameManualData, manualTypeIcons[gameManualData.type - 1]);
			}
			bool num = gameManualData.unlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualData.unlockCondition, null);
			Toggle component2 = gameObject.GetComponent<Toggle>();
			if (!num)
			{
				component2.interactable = false;
			}
			else
			{
				component2.interactable = true;
				component2.onValueChanged.AddListener(delegate(bool isOn)
				{
					if (isOn)
					{
						DisplayManualDetail(gameManualData);
					}
				});
			}
			gameObject.SetActive(value: true);
		}
		Toggle component3 = itemsGroup.GetChild(0).GetComponent<Toggle>();
		if (component3.interactable)
		{
			if (!component3.isOn)
			{
				component3.isOn = true;
			}
			DisplayManualDetail(gameManualDatas[0]);
		}
		else
		{
			detailsPanel.gameObject.SetActive(value: false);
		}
	}

	private void DisplayManualDetail(GameManualData gameManualData)
	{
		if (m_CurrentGameManualData == gameManualData)
		{
			return;
		}
		m_CurrentGameManualData = gameManualData;
		bool flag = gameManualData.unlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualData.unlockCondition, null);
		detailsPanel.gameObject.SetActive(flag);
		normalIllustration.gameObject.SetActive(value: false);
		sectIllustration.gameObject.SetActive(value: false);
		roleIllustration.gameObject.SetActive(value: false);
		roleIllustrationBg.gameObject.SetActive(value: false);
		if (!flag)
		{
			return;
		}
		itemTypeIcon.sprite = manualTypeIcons[gameManualData.type - 1];
		itemName.SetLocalText(Stringlang.GetStr(gameManualData.name));
		itemDescription.SetLocalText(Stringlang.GetStr(gameManualData.description).Replace("&&", "#"));
		GameManualItemType type = (GameManualItemType)gameManualData.type;
		Image image = null;
		Sprite sprite = null;
		itemQuality.SetLocalText("");
		if (type >= GameManualItemType.Prop && type <= GameManualItemType.RareBook)
		{
			normalIllustration.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
			sprite = Tools.GetIconSprite(IconType.IT_ITEM, gameManualData.illustration);
			image = normalIllustration;
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(gameManualData.item);
			if (itemPrototype != null)
			{
				int probabilityById = BaseProbability.GetProbabilityById(itemPrototype.levelPro);
				itemQuality.SetLocalText(LocalStringArray.qualityColorNames[gameManualData.colorIndex] + "·" + Tools.GetLevelDesNew(probabilityById, equip: false));
			}
		}
		else
		{
			normalIllustration.transform.localScale = Vector3.one;
			switch (type)
			{
			case GameManualItemType.Sect:
				sprite = Tools.GetIconSprite(IconType.IT_GameManual, gameManualData.illustration);
				image = sectIllustration;
				break;
			case GameManualItemType.Role:
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(gameManualData.item);
				if (infoById != null)
				{
					NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
					if (npcPrototypeBase != null)
					{
						sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, npcPrototypeBase.headicon.ToString());
					}
				}
				if (sprite != null)
				{
					roleIllustrationBg.gameObject.SetActive(value: true);
					roleIllustration.gameObject.SetActive(value: true);
					if (roleIllustration.material.HasTexture("_BaseTex") && roleIllustration.material.HasFloat("_WidthRatio") && roleIllustration.material.HasFloat("_HeightRatio"))
					{
						Texture texture = sprite.texture;
						float num = texture.width;
						float num2 = texture.height;
						Rect textureRect = sprite.textureRect;
						float value = textureRect.width / num;
						float value2 = textureRect.height / num2;
						float num3 = (textureRect.x + textureRect.width * 0.5f) / num;
						float num4 = (textureRect.y + textureRect.height * 0.5f) / num2;
						float value3 = num3 - 0.5f;
						float value4 = num4 - 0.5f;
						roleIllustration.material.SetTexture("_BaseTex", texture);
						roleIllustration.material.SetFloat("_WidthRatio", value);
						roleIllustration.material.SetFloat("_HeightRatio", value2);
						roleIllustration.material.SetFloat("_OffsetU", value3);
						roleIllustration.material.SetFloat("_OffsetV", value4);
					}
					else
					{
						roleIllustration.sprite = sprite;
					}
				}
				break;
			}
			case GameManualItemType.Anecdotes:
				sprite = Tools.GetIconSprite(IconType.IT_GameManual, "AnecdotesIllustration");
				image = normalIllustration;
				break;
			}
		}
		if (sprite != null && image != null)
		{
			if (type != GameManualItemType.Role)
			{
				image.sprite = sprite;
				image.rectTransform.sizeDelta = Vector2.one * 252f;
			}
			image.gameObject.SetActive(value: true);
		}
		for (int i = 0; i < accessGroup.childCount; i++)
		{
			Object.Destroy(accessGroup.GetChild(i).gameObject);
		}
		List<GameManualClueData> groupDatas = GameManualClueData.GetGroupDatas(gameManualData.clueGroupId);
		if (groupDatas == null)
		{
			return;
		}
		for (int j = 0; j < groupDatas.Count; j++)
		{
			GameManualClueData gameManualClueData = groupDatas[j];
			if (gameManualClueData.clueUnlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualClueData.clueUnlockCondition, null))
			{
				GameObject obj = Object.Instantiate(accessItemTemplate);
				obj.transform.SetParent(accessGroup);
				obj.transform.localScale = Vector3.one;
				obj.transform.localPosition = Vector3.zero;
				obj.GetComponent<GameManualItemClue>().SetData(gameManualClueData);
				obj.SetActive(value: true);
			}
		}
	}

	private List<GameManualData> SearchManualDatas(string searchStr)
	{
		if (!Tools.IsStrAvailable(searchStr) || m_CurrentGameManualDatas == null)
		{
			return m_CurrentGameManualDatas;
		}
		List<GameManualData> list = new List<GameManualData>();
		for (int i = 0; i < m_CurrentGameManualDatas.Count; i++)
		{
			if (Stringlang.GetStr(m_CurrentGameManualDatas[i].name).Contains(searchStr))
			{
				list.Add(m_CurrentGameManualDatas[i]);
			}
		}
		return list;
	}
}
