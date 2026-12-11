using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QingLouView : Form
{
	public List<Toggle> toggles;

	public List<RectTransform> parts;

	public RectTransform shuangxiuMask;

	public RectTransform staffMask;

	public UIItemGrid staffGrid;

	public RectTransform noStaffRect;

	public RectTransform hasStaffRect;

	[Header("职位")]
	public RectTransform midHave;

	public RectTransform midNoHave;

	public Image midIcon;

	public TextMeshProUGUI midName;

	public TextMeshProUGUI midDesc;

	public Image midTitleBg;

	public TextMeshProUGUI midTitleText;

	public TextMeshProUGUI totalIncomeText;

	[Header("人员")]
	public RectTransform staffScroll;

	public RectTransform details;

	public RectTransform noStaffTip;

	public UIItemGrid staffInfoGrid;

	public TextMeshProUGUI moneyText;

	public Image rightIcon;

	public TextMeshProUGUI qinyiText;

	public TextMeshProUGUI qiyiText;

	public TextMeshProUGUI shufaText;

	public TextMeshProUGUI huayiText;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI descriptionText;

	public Button btn_Check;

	public Button btn_Fire;

	public Button btn_Tip;

	public RectTransform staffTip;

	[Header("收益")]
	public TextMeshProUGUI moneyText2;

	public TextMeshProUGUI curGotMoneyText;

	public RectTransform itemParent;

	public TextMeshProUGUI daibiText;

	public TMP_InputField exchangeInput;

	public TextMeshProUGUI costMoneyText;

	public Button btn_Get;

	public Button btn_Exchange;

	public Button btn_Sub;

	public Button btn_Add;

	public List<Sprite> lightSprites;

	public List<Sprite> addSprites;

	private int selectStaffIndex;

	private long selectNpcId;

	private List<float> rate = new List<float> { 2f, 1.7f, 1.3f };

	private List<string> colorStr = new List<string> { "ffc36b", "eb6868", "83d5e4" };

	private float baseRate = 0.2f;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					OnClickToggle(j);
				}
			});
		}
		btn_Check.onClick.AddListener(delegate
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(selectNpcId, mbFromUI: true) as NpcEntity;
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npcEntity);
		});
		btn_Fire.onClick.AddListener(delegate
		{
			Singleton<QingLouManager>.Instance.Fire(selectNpcId);
			RefreshStaffs();
		});
		btn_Tip.onClick.AddListener(delegate
		{
			staffTip.SetActivate(active: true);
		});
		btn_Get.onClick.AddListener(delegate
		{
			if (Singleton<QingLouManager>.Instance.items.Count <= 0 && Singleton<QingLouManager>.Instance.curGotMoney <= 0)
			{
				Tools.ShowItemUsedPop(LocalString.noitem5);
			}
			else
			{
				Singleton<QingLouManager>.Instance.GetIncome();
				RefreshItemsAndGotMoney();
				RefreshMoney();
			}
		});
		btn_Exchange.onClick.AddListener(delegate
		{
			int num = int.Parse(exchangeInput.text);
			if (num > 0)
			{
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
				if (num * 1000 > attriResult)
				{
					Tools.ShowItemUsedPop(LocalString.nomoney2);
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -num * 1000);
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(65052L, num);
					exchangeInput.text = "0";
					RefreshMoney();
				}
			}
		});
		btn_Sub.onClick.AddListener(delegate
		{
			int num = int.Parse(exchangeInput.text) - 1;
			if (num >= 0)
			{
				exchangeInput.text = $"{num}";
			}
		});
		btn_Add.onClick.AddListener(delegate
		{
			int num = int.Parse(exchangeInput.text) + 1;
			if (num <= 999)
			{
				exchangeInput.text = $"{num}";
			}
		});
		exchangeInput.onValueChanged.AddListener(delegate(string value)
		{
			int value2 = int.Parse(value);
			value2 = Mathf.Clamp(value2, 0, 999);
			costMoneyText.SetLocalText($"{value2 * 1000}");
		});
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Other);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Other);
	}

	public override void Open()
	{
		base.Open();
		toggles[0].isOn = true;
	}

	private void OnClickToggle(int index)
	{
		shuangxiuMask.SetActivate(active: false);
		staffMask.SetActivate(active: false);
		for (int i = 0; i < parts.Count; i++)
		{
			parts[i].SetActivate(active: false);
		}
		parts[index].SetActivate(active: true);
		switch (index)
		{
		case 0:
			RefreshWorkers();
			return;
		case 1:
			RefreshStaffs();
			return;
		}
		RefreshItemsAndGotMoney();
		RefreshMoney();
		exchangeInput.text = "0";
	}

	private void RefreshWorkers()
	{
		UIItemGrid component = parts[0].GetComponent<UIItemFixGrid>();
		int count = component.GetItemSlots().Count;
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < count; i++)
		{
			list.Add(new UIItemData());
		}
		component.DataProvider = list;
		if (Singleton<QingLouManager>.Instance.workers.Count > 0)
		{
			midHave.SetActivate(active: true);
			midNoHave.SetActivate(active: false);
			using Dictionary<int, long>.Enumerator enumerator = Singleton<QingLouManager>.Instance.workers.GetEnumerator();
			if (enumerator.MoveNext())
			{
				component.SelectItemSlot(enumerator.Current.Key);
			}
		}
		else
		{
			midHave.SetActivate(active: false);
			midNoHave.SetActivate(active: true);
		}
		RefreshTotalIncome();
	}

	private void RefreshStaffs()
	{
		moneyText.SetLocalText($"{WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money)}");
		if (Singleton<QingLouManager>.Instance.staffs.Count > 0)
		{
			staffScroll.SetActivate(active: true);
			details.SetActivate(active: true);
			noStaffTip.SetActivate(active: false);
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < Singleton<QingLouManager>.Instance.staffs.Count; i++)
			{
				if (WorldManager.Instance.GetEntity(Singleton<QingLouManager>.Instance.staffs[i], mbFromUI: true) is NpcEntity npcEntity && !npcEntity.IsDead())
				{
					list.Add(new StaffData(npcEntity));
				}
			}
			staffInfoGrid.AutoSelect = true;
			staffInfoGrid.DataProvider = list;
			details.SetActivate(list.Count > 0);
		}
		else
		{
			staffScroll.SetActivate(active: false);
			details.SetActivate(active: false);
			noStaffTip.SetActivate(active: true);
		}
	}

	private void RefreshTotalIncome()
	{
		int num = 0;
		foreach (KeyValuePair<int, long> worker in Singleton<QingLouManager>.Instance.workers)
		{
			long value = worker.Value;
			int key = worker.Key;
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(value, mbFromUI: true) as NpcEntity;
			int num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.QinYi) + npcEntity.m_AttriManager.GetAttriResult(AttriType.QiYi) + npcEntity.m_AttriManager.GetAttriResult(AttriType.ShuFa) + npcEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao);
			num += (int)((float)num2 * baseRate * rate[key / 4]);
		}
		totalIncomeText.SetLocalText(LocalString.time2, num);
	}

	public void RefreshMidInfo(int index)
	{
		long npcByJob = Singleton<QingLouManager>.Instance.GetNpcByJob(index);
		bool flag = npcByJob != 0;
		midHave.SetActivate(flag);
		midNoHave.SetActivate(!flag);
		if (flag)
		{
			List<string> list = new List<string>
			{
				LocalString.toupai,
				LocalString.hongpai,
				LocalString.kuilian
			};
			midDesc.SetLocalText(LocalStringArray.qingloutags[index]);
			midTitleText.SetLocalText(list[index / 4] + "・" + LocalStringArray.qingloutitles[index]);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcByJob, mbFromUI: true) as NpcEntity;
			string iconName = npcEntity.GetHeadIcon().ToString();
			midIcon.sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			midIcon.SetNativeSize();
			midName.SetLocalText(npcEntity.GetNpcName());
		}
	}

	public void OpenStaffMask(int index)
	{
		selectStaffIndex = index;
		staffMask.SetActivate(active: true);
		bool flag = Singleton<QingLouManager>.Instance.staffs.Count > 0;
		noStaffRect.SetActivate(!flag);
		hasStaffRect.SetActivate(flag);
		if (!flag)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < Singleton<QingLouManager>.Instance.staffs.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(Singleton<QingLouManager>.Instance.staffs[i], mbFromUI: true) is NpcEntity npcEntity && !npcEntity.IsDead())
			{
				list.Add(new StaffData(npcEntity));
			}
		}
		staffGrid.AutoSelect = true;
		staffGrid.DataProvider = list;
	}

	public void OnClickSelectStaff(long npcId)
	{
		staffMask.SetActivate(active: false);
		Singleton<QingLouManager>.Instance.AppointEntity(npcId, selectStaffIndex);
		RefreshWorkers();
	}

	public void OnClickSelectStaffInfo(StaffData staff)
	{
		selectNpcId = staff.entity.guid;
		NpcEntity entity = staff.entity;
		string iconName = entity.GetHeadIcon().ToString();
		rightIcon.sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		rightIcon.SetNativeSize();
		qinyiText.SetLocalText(LocalString.qin, entity.m_AttriManager.GetAttriResult(AttriType.QinYi));
		qiyiText.SetLocalText(LocalString.qi, entity.m_AttriManager.GetAttriResult(AttriType.QiYi));
		shufaText.SetLocalText(LocalString.shu, entity.m_AttriManager.GetAttriResult(AttriType.ShuFa));
		huayiText.SetLocalText(LocalString.hua, entity.m_AttriManager.GetAttriResult(AttriType.HuaDao));
		if (staff.HasWork())
		{
			int job = staff.GetJob();
			nameText.SetLocalText("<color=#" + colorStr[job / 4] + "> " + LocalStringArray.qingloutitles[job] + "</color>" + entity.GetNpcName());
			descriptionText.SetLocalText(LocalStringArray.qingloutags[job] ?? "");
		}
		else
		{
			nameText.SetLocalText(entity.GetNpcName());
			descriptionText.SetLocalText(LocalString.resting);
		}
	}

	public void RefreshMoney()
	{
		moneyText2.SetLocalText($"{WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money)}");
	}

	public void RefreshItemsAndGotMoney()
	{
		curGotMoneyText.SetLocalText(LocalString.max, Singleton<QingLouManager>.Instance.curGotMoney, Singleton<QingLouManager>.Instance.maxMoney);
		for (int i = 0; i < itemParent.childCount; i++)
		{
			Transform child = itemParent.GetChild(i);
			Image image = child.FindChildCustom<Image>("icon");
			TextMeshProUGUI text = child.FindChildCustom<TextMeshProUGUI>("num");
			if (i < Singleton<QingLouManager>.Instance.items.Count)
			{
				image.SetActivate(active: true);
				Loot_items infoById = Loot_items.GetInfoById(Singleton<QingLouManager>.Instance.items[i]);
				ItemPrototype proto = ItemPrototype.GetItemPrototype(infoById.lootItemid);
				image.sprite = Tools.GetIconSprite(IconType.IT_ITEM, proto.icon);
				text.SetLocalText($"{infoById.countMin}");
				PointerInOutClickComponnet orAddComponent = child.GetOrAddComponent<PointerInOutClickComponnet>();
				orAddComponent.enabled = true;
				if (AppGame.Instance.m_MobileTest)
				{
					orAddComponent.On_MouseClick = delegate
					{
						Item item = new Item();
						item.Create(proto);
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
					};
					continue;
				}
				orAddComponent.On_MouseIn = delegate
				{
					Item item = new Item();
					item.Create(proto);
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
				};
				orAddComponent.On_MouseOut = delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
				};
			}
			else
			{
				image.SetActivate(active: false);
				PointerInOutComponnet component = child.GetComponent<PointerInOutComponnet>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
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
	}
}
