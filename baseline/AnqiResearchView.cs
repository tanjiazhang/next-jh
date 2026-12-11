using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnqiResearchView : Form
{
	public Toggle resToggle;

	public Toggle fabToggle;

	public RectTransform resPanel;

	public RectTransform fabPanel;

	public RectTransform levelParent;

	public RectTransform levelPrefab;

	public Image itemIcon;

	public TextMeshProUGUI itemName;

	public Image qualityIcon;

	public TextMeshProUGUI itemDescription;

	public TextMeshProUGUI itemWGProp;

	public TextMeshProUGUI itemNGProp;

	public TextMeshProUGUI itemFWProp;

	public TextMeshProUGUI itemEffectName;

	public TextMeshProUGUI itemEffectDes;

	public RectTransform conditionPrefab;

	public RectTransform conditionParent;

	public Button btn_Research;

	public List<Sprite> qualitySprites;

	public List<RectTransform> preRect;

	public List<RectTransform> postRect;

	public VirtualGrid itemList;

	public Image fabricateProgress;

	public TextMeshProUGUI itemName2;

	public Image itemIcon2;

	public Image itemIconBg;

	public TextMeshProUGUI levelText;

	public List<Image> circleParts;

	public Slider fabricateSlider;

	public TextMeshProUGUI fabricateNum;

	public Image ganwudu;

	public TextMeshProUGUI ganwuText;

	public Button btn_Fabricate;

	public Button btn_Hammer;

	public RectTransform arrow;

	public RectTransform rotateCenter;

	public TextMeshProUGUI costText;

	public RectTransform costItem;

	public TMP_InputField numInput;

	public Button btn_Add;

	public Button btn_Sub;

	public TextMeshProUGUI itemDes;

	public TextMeshProUGUI itemNameText;

	public Image itemQuaBg;

	public TextMeshProUGUI itemWGProp2;

	public TextMeshProUGUI itemNGProp2;

	public TextMeshProUGUI itemFWProp2;

	public TextMeshProUGUI itemEffectName2;

	public TextMeshProUGUI itemEffectDes2;

	public RectTransform mask;

	public Image icon;

	public Image bg;

	public TextMeshProUGUI numText;

	public TextMeshProUGUI qiaoshouText;

	public TextMeshProUGUI moxueText;

	public TextMeshProUGUI lianqiText;

	public List<Button> btn_CloseMask;

	public Sprite jingliSprite;

	public bool isFabricating;

	public TextMeshProUGUI moneyText;

	public TextMeshProUGUI jingliText;

	public List<Sprite> lightSprites;

	public List<Sprite> lineSprites;

	public List<Sprite> btnSprites;

	private Dictionary<int, UIItemGrid> levelLists = new Dictionary<int, UIItemGrid>();

	private AnqiResSlot curSelectedResSlot;

	private AnqiFabSlot curSelectedFabSlot;

	private bool isReached = true;

	private List<Color> colors = new List<Color>
	{
		new Color(0.9f, 0.9f, 0.9f),
		new Color(0.078f, 0.078f, 0.074f)
	};

	private int hammerTime;

	private int maxFabNum;

	private int curFabNum;

	private Vector2 initPos;

	private float curAngle = 50f;

	public float minRatoteAngle = 52f;

	public float maxRatoteAngle = 122f;

	public float stepAngle = 40f;

	public float radius = 830f;

	private bool toRight = true;

	private float ganwuVal;

	private List<Vector2> prePos = new List<Vector2>();

	private List<Vector2> postPos = new List<Vector2>();

	private Animator anim;

	private List<List<int>> addProps = new List<List<int>>
	{
		new List<int> { 1, 0, 0 },
		new List<int> { 2, 0, 0 },
		new List<int> { 3, 1, 1 },
		new List<int> { 4, 2, 2 },
		new List<int> { 5, 3, 3 }
	};

	protected override void Awake()
	{
		base.Awake();
		btn_Research.onClick.AddListener(delegate
		{
			OnClickResearch();
		});
		TextMeshProUGUI resText = resToggle.transform.FindChildCustom<TextMeshProUGUI>();
		TextMeshProUGUI fabText = fabToggle.transform.FindChildCustom<TextMeshProUGUI>();
		initPos = arrow.localPosition;
		anim = fabPanel.GetComponent<Animator>();
		for (int num = 0; num < preRect.Count; num++)
		{
			prePos.Add(preRect[num].localPosition);
		}
		for (int num2 = 0; num2 < postRect.Count; num2++)
		{
			postPos.Add(postRect[num2].localPosition);
		}
		resToggle.onValueChanged.AddListener(delegate(bool ison)
		{
			if (ison)
			{
				resText.fontSize = 46f;
				resText.color = colors[1];
				fabText.fontSize = 44f;
				fabText.color = colors[0];
				RefreshRes();
			}
		});
		fabToggle.onValueChanged.AddListener(delegate(bool ison)
		{
			if (ison)
			{
				fabText.fontSize = 46f;
				fabText.color = colors[1];
				resText.fontSize = 44f;
				resText.color = colors[0];
				anim.SetFloat("speed", 0f);
				RefreshFab();
			}
		});
		PointerInOutClickComponnet orAddComponent = btn_Research.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
		foreach (Button item in btn_CloseMask)
		{
			item.onClick.AddListener(delegate
			{
				mask.SetActivate(active: false);
				RefreshCailiaoAndBtn();
			});
		}
		btn_Fabricate.transform.FindChildCustom<TextMeshProUGUI>();
		btn_Fabricate.onClick.AddListener(delegate
		{
			if (curFabNum > 0)
			{
				if (maxFabNum == 0)
				{
					Tools.ShowItemUsedPop(LocalString.nomaterial);
				}
				else if (!WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(curSelectedFabSlot.data.peifangId))
				{
					Tools.ShowItemUsedPop(LocalString.xianjiesuopeifang);
				}
				else
				{
					isFabricating = true;
					InitUI();
					PlayAnim(isOpen: true);
				}
			}
		});
		btn_Hammer.onClick.AddListener(delegate
		{
			hammerTime++;
			AudioController.PlayBtn("sound_teshu_datie");
			if (curAngle < 70f || curAngle > 111f)
			{
				ganwuVal += 0.1f;
			}
			else if (curAngle < 84f || curAngle > 97f)
			{
				ganwuVal += 0.15f;
			}
			else
			{
				ganwuVal += 0.2f;
			}
			ShowCircle(hammerTime);
			ganwudu.fillAmount = ganwuVal;
			ganwuText.SetLocalText(LocalString.current + $"<color=#d88141>{(int)(ganwuVal * 100f)}%</color>");
			curAngle = maxRatoteAngle;
		});
		fabricateSlider.onValueChanged.AddListener(delegate(float value)
		{
			curFabNum = (int)(value * (float)(maxFabNum - 1) + 1f);
			fabricateNum.SetLocalText($"{curFabNum}/{maxFabNum}");
		});
		btn_Add.onClick.AddListener(delegate
		{
			curFabNum++;
			curFabNum = Mathf.Clamp(curFabNum, 0, maxFabNum);
			fabricateSlider.value = (float)curFabNum * 1f / (float)maxFabNum;
		});
		btn_Sub.onClick.AddListener(delegate
		{
			curFabNum--;
			curFabNum = Mathf.Clamp(curFabNum, 0, maxFabNum);
			fabricateSlider.value = (float)curFabNum * 1f / (float)maxFabNum;
		});
	}

	protected override void Start()
	{
		base.Start();
		RefreshMoney();
	}

	protected override void Update()
	{
		base.Update();
		if (!isFabricating || !(anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f))
		{
			return;
		}
		if (toRight)
		{
			curAngle += stepAngle * Time.unscaledDeltaTime;
			if (curAngle >= maxRatoteAngle)
			{
				toRight = false;
			}
		}
		else
		{
			curAngle -= stepAngle * Time.unscaledDeltaTime;
			if (curAngle <= minRatoteAngle)
			{
				toRight = true;
			}
		}
		curAngle = Mathf.Clamp(curAngle, minRatoteAngle, maxRatoteAngle);
		Vector2 vector = new Vector2(Mathf.Cos(MathF.PI / 180f * curAngle), Mathf.Sin(MathF.PI / 180f * curAngle));
		arrow.localPosition = (Vector2)rotateCenter.localPosition + vector * radius;
		arrow.localEulerAngles = new Vector3(0f, 0f, curAngle - 90f);
	}

	private void OnMouseIn(PointerEventData data)
	{
		btn_Research.transform.FindChildCustom<Image>("Image").SetActivate(active: true);
	}

	private void OnMouseOut(PointerEventData data)
	{
		btn_Research.transform.FindChildCustom<Image>("Image").SetActivate(active: false);
	}

	private void OnClickResearch()
	{
		if (!curSelectedResSlot)
		{
			return;
		}
		if (!isReached)
		{
			Tools.ShowItemUsedPop(LocalString.conditionunsatisifed);
			return;
		}
		btn_Research.SetActivate(active: false);
		curSelectedResSlot.UnLock();
		WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.TryAdd(curSelectedResSlot.data.peifangId, 1);
		if (curSelectedResSlot.data.costMoney != 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -curSelectedResSlot.data.costMoney);
		}
		if (Tools.IsStrAvailable(curSelectedResSlot.data.costItem))
		{
			string[] array = curSelectedResSlot.data.costItem.Split("|");
			int num = int.Parse(array[0]);
			int amount = int.Parse(array[1]);
			Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(num);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem, amount);
		}
		if (Tools.IsStrAvailable(curSelectedResSlot.data.costCailiao))
		{
			string[] array2 = curSelectedResSlot.data.costCailiao.Split("|");
			int num2 = int.Parse(array2[0]);
			int amount2 = int.Parse(array2[1]);
			Item firstItem2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(num2);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem2, amount2);
		}
		RefreshCondition(curSelectedResSlot.data);
		RefreshMoney();
	}

	private void RefreshRes()
	{
		resPanel.SetActivate(active: true);
		fabPanel.SetActivate(active: false);
		mask.SetActivate(active: false);
		levelLists.Clear();
		int childCount = levelParent.childCount;
		for (int i = 0; i < Anqi_Learn.mTemplateListGroupByLevel.Count; i++)
		{
			RectTransform rectTransform = ((i >= childCount) ? UnityEngine.Object.Instantiate(levelPrefab, levelParent) : (levelParent.GetChild(i) as RectTransform));
			rectTransform.FindChildCustom<TextMeshProUGUI>("LevelTitle").SetLocalText(LocalStringArray.RarityDes[i] + LocalString.attriName_anqi);
			UIItemGrid component = rectTransform.GetComponent<ScrollRect>().content.GetComponent<UIItemGrid>();
			List<UIItemData> list = new List<UIItemData>();
			foreach (Anqi_Learn item in Anqi_Learn.mTemplateListGroupByLevel[i + 1])
			{
				list.Add(item);
			}
			if (i == 0)
			{
				component.AutoSelect = true;
			}
			component.DataProvider = list;
			levelLists.Add(i, component);
		}
	}

	private void RefreshFab()
	{
		resPanel.SetActivate(active: false);
		fabPanel.SetActivate(active: true);
		mask.SetActivate(active: false);
		for (int i = 0; i < preRect.Count; i++)
		{
			preRect[i].localPosition = prePos[i];
		}
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<int, Anqi_Learn> mTemplate in Anqi_Learn.mTemplateList)
		{
			list.Add(mTemplate.Value);
		}
		itemList.ProvideDatas(list);
		StartFab();
		hammerTime = 0;
		ShowCircle(hammerTime);
	}

	private void StartFab(bool isStart = false)
	{
		foreach (RectTransform item in preRect)
		{
			item.SetActivate(!isStart);
		}
		foreach (RectTransform item2 in postRect)
		{
			item2.SetActivate(isStart);
		}
	}

	private void PlayAnim(bool isOpen = false)
	{
		if (isOpen)
		{
			anim.Play("anqi", 0, 0f);
			anim.SetFloat("speed", 1f);
		}
		else
		{
			anim.Play("anqi", 0, 1f);
			anim.SetFloat("speed", -1f);
		}
	}

	private void InitUI()
	{
		curAngle = maxRatoteAngle;
		arrow.localPosition = initPos;
		arrow.localEulerAngles = new Vector3(0f, 0f, curAngle - 90f);
		ganwudu.fillAmount = 0f;
		hammerTime = 0;
		ganwuVal = 0f;
		ShowCircle(hammerTime);
		ganwudu.fillAmount = ganwuVal;
		ganwuText.SetLocalText(LocalString.current + $"<color=#d88141>{(int)(ganwuVal * 100f)}%</color>");
		RectTransform parent = postRect[0];
		TextMeshProUGUI text = parent.FindChildCustom<TextMeshProUGUI>("Text");
		TextMeshProUGUI text2 = parent.FindChildCustom<TextMeshProUGUI>("Num");
		Image image = parent.FindChildCustom<Image>("Line");
		Image image2 = parent.FindChildCustom<Image>("Icon");
		text.SetLocalText(ItemPrototype.GetNameStr(curSelectedFabSlot.data.itemId, mbUseQuaColor: false));
		text2.SetLocalText(LocalString.makenum + $"{curFabNum}");
		image2.sprite = ItemPrototype.GetIcon(curSelectedFabSlot.data.itemId);
		image.sprite = lineSprites[curSelectedFabSlot.data.level - 1];
	}

	private void RefreshMoney()
	{
		moneyText.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money).ToString());
		jingliText.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi).ToString());
	}

	public void ShowInfo(AnqiResSlot slot)
	{
		Anqi_Learn data = slot.data;
		itemIcon.sprite = ItemPrototype.GetIcon(data.itemId);
		itemName.SetLocalText(ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false));
		qualityIcon.sprite = qualitySprites[data.level - 1];
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.itemId);
		itemDescription.SetLocalText(Stringlang.GetStr(itemPrototype.baseDescId));
		int waiGongWeiLi = 0;
		int neiGongWeiLi = 0;
		int spellId = itemPrototype.spellId;
		SpellPrototype.GetNeiGongWaiGongWeiLi(spellId, ref waiGongWeiLi, ref neiGongWeiLi);
		itemWGProp.SetLocalText($"{waiGongWeiLi}");
		itemNGProp.SetLocalText($"{neiGongWeiLi}");
		itemFWProp.SetLocalText(SpellPrototype.GetRangeDescStr(spellId));
		itemEffectDes.SetLocalText(SpellPrototype.GetDescStr(spellId));
		itemEffectName.SetLocalText("<color=#c39364>" + SpellPrototype.GetNameStr(spellId, mbUseQualityColor: false) + "</color>");
		RefreshCondition(data);
		if (curSelectedResSlot != null && curSelectedResSlot != slot)
		{
			curSelectedResSlot.IsSelected = false;
		}
		curSelectedResSlot = slot;
		bool flag = WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(data.peifangId);
		btn_Research.SetActivate(!flag);
	}

	private void RefreshCondition(Anqi_Learn data)
	{
		List<ResCondition> list = new List<ResCondition>();
		Anqi_Learn infoByPeifang = Anqi_Learn.GetInfoByPeifang(data.lastLearn);
		isReached = true;
		if (infoByPeifang != null)
		{
			bool flag = WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(data.lastLearn);
			list.Add(new ResCondition
			{
				name = ItemPrototype.GetNameStr(infoByPeifang.itemId, mbUseQuaColor: false),
				desc = string.Format("<color=#{0}>{1}</color>", flag ? "f0f0f0" : "ac4c4c", flag ? LocalString.locked : LocalString.unlock)
			});
			isReached = flag;
		}
		if (Tools.IsStrAvailable(data.costCailiao))
		{
			string[] array = data.costCailiao.Split("|");
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(int.Parse(array[0]));
			bool flag2 = itemCount >= int.Parse(array[1]);
			list.Add(new ResCondition
			{
				name = ItemPrototype.GetNameStr(int.Parse(array[0]), mbUseQuaColor: false),
				desc = ((!flag2) ? $"<color=#ac4c4c>{itemCount}/{int.Parse(array[1])}</color>" : $"<color=#f0f0f0>{itemCount}</color><color=#8e8e8e>/{int.Parse(array[1])}</color>")
			});
			isReached &= flag2;
		}
		if (Tools.IsStrAvailable(data.attribute))
		{
			string[] array2 = data.attribute.Split("&");
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split("|");
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult((AttriType)int.Parse(array3[0]));
				bool flag3 = attriResult >= int.Parse(array3[1]);
				list.Add(new ResCondition
				{
					name = LocalStringArray.m_AttrName[int.Parse(array3[0])],
					desc = ((!flag3) ? $"<color=#ac4c4c>{attriResult}/{int.Parse(array3[1])}</color>" : $"<color=#f0f0f0>{attriResult}</color><color=#8e8e8e>/{int.Parse(array3[1])}</color>")
				});
				isReached &= flag3;
			}
		}
		if (data.shenfen != 0)
		{
			bool flag4 = WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(data.shenfen);
			list.Add(new ResCondition
			{
				name = IdentityPrototype.GetLevelName(data.shenfen),
				desc = string.Format("<color=#{0}>{1}</color>", flag4 ? "f0f0f0" : "ac4c4c", flag4 ? LocalString.reach : LocalString.unreach)
			});
			isReached &= flag4;
		}
		if (Tools.IsStrAvailable(data.costItem))
		{
			string[] array4 = data.costItem.Split("|");
			int itemCount2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(int.Parse(array4[0]));
			bool flag5 = itemCount2 >= int.Parse(array4[1]);
			list.Add(new ResCondition
			{
				name = "<color=#965539>" + ItemPrototype.GetNameStr(int.Parse(array4[0]), mbUseQuaColor: false) + "</color>",
				desc = ((!flag5) ? $"<color=#ac4c4c>{itemCount2}/{int.Parse(array4[1])}</color>" : $"<color=#f0f0f0>{itemCount2}</color><color=#8e8e8e>/{int.Parse(array4[1])}</color>")
			});
			isReached &= flag5;
		}
		if (data.menpaiId != 0)
		{
			MenPaiEntity menPai = WorldManager.Instance.m_PlayerEntity.GetMenPai();
			bool flag6 = false;
			if (menPai != null)
			{
				flag6 = menPai.m_MenPaiId == data.menpaiId;
			}
			list.Add(new ResCondition
			{
				name = LocalString.join + MenPai.GetInfoById(data.menpaiId).name,
				desc = ((!flag6) ? $"<color=#ac4c4c>0/1</color>" : $"<color=#f0f0f0>1</color><color=#8e8e8e>/1</color>")
			});
			isReached &= flag6;
		}
		if (data.costMoney != 0)
		{
			bool flag7 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= data.costMoney;
			list.Add(new ResCondition
			{
				name = LocalString.attriName_tongqian,
				desc = ((!flag7) ? $"<color=#ac4c4c>{data.costMoney}</color>" : $"<color=#f0f0f0>{data.costMoney}</color>")
			});
			isReached &= flag7;
		}
		int childCount = conditionParent.childCount;
		for (int j = 0; j < list.Count; j++)
		{
			Transform transform = ((j >= childCount) ? UnityEngine.Object.Instantiate(conditionPrefab, conditionParent) : conditionParent.GetChild(j));
			transform.SetActivate(active: true);
			TextMeshProUGUI text = transform.FindChildCustom<TextMeshProUGUI>("Type");
			TextMeshProUGUI text2 = transform.FindChildCustom<TextMeshProUGUI>("Num");
			text.SetLocalText(list[j].name);
			text2.SetLocalText(list[j].desc);
		}
		for (int k = list.Count; k < childCount; k++)
		{
			conditionParent.GetChild(k).SetActivate(active: false);
		}
	}

	public void ShowCircle(int part)
	{
		for (int i = 0; i < circleParts.Count; i++)
		{
			circleParts[i].SetActivate(i < part);
		}
		if (part > 4)
		{
			FinishFabing();
		}
	}

	private void RefreshCailiaoAndBtn()
	{
		maxFabNum = 0;
		curFabNum = 0;
		Anqi_Dazao infoByItemId = Anqi_Dazao.GetInfoByItemId(curSelectedFabSlot.data.itemId);
		string[] array = infoByItemId.costItem.Split("&");
		Transform child = costItem.transform.GetChild(0);
		int childCount = costItem.transform.childCount;
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			Transform transform = ((i >= childCount) ? UnityEngine.Object.Instantiate(child, costItem.transform) : costItem.transform.GetChild(i));
			transform.SetActivate(active: true);
			Image image = transform.FindChildCustom<Image>("Icon");
			TextMeshProUGUI text = transform.FindChildCustom<TextMeshProUGUI>("Type");
			TextMeshProUGUI text2 = transform.FindChildCustom<TextMeshProUGUI>("Num");
			image.sprite = ItemPrototype.GetIcon(num);
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num);
			bool flag = itemCount >= num2;
			list.Add(itemCount / num2);
			text2.SetLocalText((!flag) ? string.Format("<color=#ac4c4c>{0}/{1}</color>", (itemCount > 999) ? "999" : ((object)itemCount), num2) : string.Format("<color=#f0f0f0>{0}</color><color=#8e8e8e>/{1}</color>", (itemCount > 999) ? "999" : ((object)itemCount), num2));
			text.SetLocalText(ItemPrototype.GetNameStr(num));
		}
		for (int j = array.Length; j < childCount; j++)
		{
			costItem.transform.GetChild(j).SetActivate(active: false);
		}
		if (infoByItemId.costJingli != 0)
		{
			Transform transform2 = ((array.Length >= costItem.transform.childCount) ? UnityEngine.Object.Instantiate(child, costItem.transform) : costItem.transform.GetChild(array.Length));
			transform2.SetActivate(active: true);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
			bool flag2 = attriResult >= infoByItemId.costJingli;
			list.Add(attriResult / infoByItemId.costJingli);
			TextMeshProUGUI text3 = transform2.FindChildCustom<TextMeshProUGUI>("Type");
			TextMeshProUGUI text4 = transform2.FindChildCustom<TextMeshProUGUI>("Num");
			Image image2 = transform2.FindChildCustom<Image>("Icon");
			text3.SetLocalText(LocalString.attriName_jingli);
			image2.sprite = jingliSprite;
			text4.SetLocalText((!flag2) ? $"<color=#ac4c4c>{infoByItemId.costJingli}</color>" : $"<color=#f0f0f0>{infoByItemId.costJingli}</color>");
		}
		if (list.Count > 0)
		{
			list.Sort();
			maxFabNum = list[0];
			curFabNum = Math.Min(1, maxFabNum);
		}
		fabricateNum.SetLocalText($"{curFabNum}/{maxFabNum}");
		fabricateSlider.value = 0f;
		fabricateSlider.SetActivate(maxFabNum > 0);
		btn_Fabricate.transform.FindChildCustom<TextMeshProUGUI>().SetLocalText((maxFabNum == 0) ? ("<color=#c23e3e>" + LocalString.nomaterial + "</color>") : ("<color=#141313>" + LocalString.startmake + "</color>"));
		btn_Fabricate.image.sprite = btnSprites[(maxFabNum == 0) ? 1 : 0];
	}

	public void ShowFabInfo(AnqiFabSlot slot)
	{
		curSelectedFabSlot = slot;
		Anqi_Learn data = slot.data;
		itemIcon2.sprite = ItemPrototype.GetIcon(data.itemId);
		itemIconBg.sprite = lightSprites[data.level - 1];
		levelText.SetLocalText(LocalString.attriName_anqi + LocalStringArray.RarityDes[data.level - 1]);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.itemId);
		RefreshCailiaoAndBtn();
		itemNameText.SetLocalText(ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false));
		itemQuaBg.sprite = qualitySprites[data.level - 1];
		int waiGongWeiLi = 0;
		int neiGongWeiLi = 0;
		int spellId = itemPrototype.spellId;
		SpellPrototype.GetNeiGongWaiGongWeiLi(spellId, ref waiGongWeiLi, ref neiGongWeiLi);
		itemWGProp2.SetLocalText($"{waiGongWeiLi}");
		itemNGProp2.SetLocalText($"{neiGongWeiLi}");
		itemFWProp2.SetLocalText(SpellPrototype.GetRangeDescStr(spellId));
		itemEffectDes2.SetLocalText(SpellPrototype.GetDescStr(spellId));
		itemEffectName2.SetLocalText("<color=#c39364>" + SpellPrototype.GetNameStr(spellId, mbUseQualityColor: false) + "</color>");
	}

	private void ShowMask(int num)
	{
		Anqi_Learn data = curSelectedFabSlot.data;
		icon.sprite = ItemPrototype.GetIcon(data.itemId);
		ItemPrototype.GetItemPrototype(data.itemId);
		bg.sprite = lightSprites[data.level - 1];
		numText.SetLocalText($"{ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false)}X{curFabNum}");
		qiaoshouText.SetLocalText($"{LocalString.attriName_qiaoshou}<color=#5fbe7a> +{addProps[num - 1][1]}</color>");
		moxueText.SetLocalText($"{LocalString.attriName_moxue}<color=#5fbe7a> +{addProps[num - 1][0]}</color>");
		lianqiText.SetLocalText($"{LocalString.attriName_lianqi}<color=#5fbe7a> +{addProps[num - 1][2]}</color>");
		mask.SetActivate(active: true);
	}

	private void FinishFabing()
	{
		int num = 0;
		if ((double)ganwuVal < 0.5)
		{
			num = 0;
		}
		else if ((double)ganwuVal < 0.6)
		{
			num = 1;
		}
		else if ((double)ganwuVal < 0.7)
		{
			num = 2;
		}
		else if ((double)ganwuVal < 0.8)
		{
			num = 3;
		}
		else if ((double)ganwuVal < 0.9)
		{
			num = 4;
		}
		else if (ganwuVal <= 1f)
		{
			num = 5;
		}
		ShowMask(num);
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(curSelectedFabSlot.data.itemId, curFabNum);
		Anqi_Dazao infoByItemId = Anqi_Dazao.GetInfoByItemId(curSelectedFabSlot.data.itemId);
		string[] array = infoByItemId.costItem.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			int num2 = int.Parse(array2[0]);
			int num3 = int.Parse(array2[1]);
			Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(num2);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem, curFabNum * num3);
		}
		if (infoByItemId.costJingli != 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -infoByItemId.costJingli * curFabNum);
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.QiaoShou, addProps[num - 1][1]);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.MoXue, addProps[num - 1][0]);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.LianQi, addProps[num - 1][2]);
		RefreshMoney();
		isFabricating = false;
		hammerTime = 0;
		ShowCircle(hammerTime);
		PlayAnim();
	}

	public void OnClickClose()
	{
		Close();
	}

	public override void Close()
	{
		if (!SafeClose())
		{
			base.Close();
		}
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Other);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Other);
	}
}
