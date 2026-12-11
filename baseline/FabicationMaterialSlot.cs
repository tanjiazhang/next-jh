using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FabicationMaterialSlot : UIItemSlot
{
	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private TextMeshProUGUI amountText;

	[SerializeField]
	private GameObject mainGO;

	[SerializeField]
	private GameObject fixedGO;

	private ButtonGroupElement btn;

	[SerializeField]
	private Sprite baseBg;

	[SerializeField]
	private RectTransform input;

	[SerializeField]
	private Button decreaseBtn;

	[SerializeField]
	private Button increaseBtn;

	[SerializeField]
	private TextMeshProUGUI inputAmount;

	private long itemid;

	public Item item;

	private int haveItemCount;

	private int needCtn;

	private FabricationView.FabricateMaterialData data;

	private bool isMifa;

	public static string LESS = "#D71345";

	public static string MORE = "#49FF00";

	private new void Awake()
	{
		if (input != null)
		{
			increaseBtn.onClick.AddListener(delegate
			{
				if (!FabricationView.Instance.Fabricating)
				{
					if (!isMifa)
					{
						FabricationView.Instance.OnAddMaterials();
					}
					else if (isMifa && needCtn < haveItemCount)
					{
						needCtn++;
						data.amount++;
						ShowMiFaData(data);
					}
				}
			});
			decreaseBtn.onClick.AddListener(delegate
			{
				if (!FabricationView.Instance.Fabricating)
				{
					if (!isMifa)
					{
						FabricationView.Instance.OnReduceMaterials();
					}
					else if (isMifa && needCtn > 1)
					{
						needCtn--;
						data.amount--;
						ShowMiFaData(data);
					}
				}
			});
		}
		PointerInOutComponnet orAddComponent = iconBGImg.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
		Button component = GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnClickItem);
		}
	}

	public override bool CanSelect()
	{
		FabricationView.FabricateMaterialData itemData = GetItemData<FabricationView.FabricateMaterialData>();
		if (itemData != null && (itemData.isFixed || itemData.isMain))
		{
			return false;
		}
		return true;
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG/道具框-";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	protected override void OnReset()
	{
		base.OnReset();
		switch (FabricationView.Instance.CurrentFabrication)
		{
		case FabricationView.Fabrication.Delegate:
			ShowMiFaData(GetItemData<FabricationView.FabricateMaterialData>());
			break;
		case FabricationView.Fabrication.SelfMake:
			ShowData(GetItemData<FabricationView.FabricateMaterialData>());
			break;
		}
	}

	public void ShowData(FabricationView.FabricateMaterialData baseRequestData)
	{
		if (baseRequestData == null)
		{
			return;
		}
		mDirty = false;
		haveItemCount = 0;
		needCtn = 0;
		isMifa = false;
		data = baseRequestData;
		FabricationView instance = FabricationView.Instance;
		item = instance.Storage.GetFirstItem(baseRequestData.itemid);
		bool flag = item == null;
		itemid = baseRequestData.itemid;
		input.SetActivate(active: false);
		switch (instance.CurrentFabrication)
		{
		case FabricationView.Fabrication.Delegate:
		{
			iconBGImg.sprite = GetIconByQua(BaseProbability.GetMinimumValue(ItemPrototype.GetItemPrototype(baseRequestData.itemid).quality));
			iconImg.sprite = ItemPrototype.GetIcon(baseRequestData.itemid);
			haveItemCount = instance.Storage.GetItemCount(baseRequestData.itemid);
			needCtn = ((instance.AssemblyAmount > 0) ? (baseRequestData.amount * instance.AssemblyAmount) : baseRequestData.amount);
			string arg = ((haveItemCount >= needCtn) ? MORE : LESS);
			amountText.SetLocalText($"<color={arg}>{haveItemCount}</color>/{needCtn}");
			if (input != null)
			{
				inputAmount.SetLocalText($"{needCtn}");
			}
			break;
		}
		case FabricationView.Fabrication.SelfMake:
			if (mainGO != null)
			{
				mainGO.SetActivate(baseRequestData.isMain);
			}
			if (fixedGO != null)
			{
				fixedGO.SetActivate(baseRequestData.isFixed);
			}
			if (baseRequestData.isFixed)
			{
				haveItemCount = instance.Storage.GetItemCount(baseRequestData.itemid);
				iconImg.SetActivate(active: true);
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(baseRequestData.itemid);
				iconBGImg.sprite = GetIconByQua(BaseProbability.GetMinimumValue(itemPrototype.quality));
				iconImg.sprite = ItemPrototype.GetIcon(baseRequestData.itemid);
				needCtn = instance.GetSelfMakeRequestMaterialsCount(baseRequestData);
				string arg = ((haveItemCount >= needCtn) ? MORE : LESS);
				amountText.SetLocalText($"<color={arg}>{haveItemCount}</color>/{needCtn}");
				if (input != null)
				{
					inputAmount.SetLocalText($"{needCtn}");
				}
				break;
			}
			if (baseRequestData.isMain)
			{
				haveItemCount = instance.Storage.GetItemCount(baseRequestData.itemid);
				iconImg.SetActivate(active: true);
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(baseRequestData.itemid);
				if (itemPrototype2 != null)
				{
					iconBGImg.sprite = GetIconByQua(BaseProbability.GetMinimumValue(itemPrototype2.quality));
				}
				needCtn = instance.GetSelfMakeRequestMaterialsCount(baseRequestData);
				iconImg.sprite = ItemPrototype.GetIcon(baseRequestData.itemid);
				string arg = ((haveItemCount >= needCtn) ? MORE : LESS);
				amountText.SetLocalText($"<color={arg}>{haveItemCount}</color>/{needCtn}");
				if (input != null)
				{
					inputAmount.SetLocalText($"{needCtn}");
				}
				break;
			}
			haveItemCount = instance.Storage.GetItemCount(baseRequestData.itemid);
			needCtn = instance.GetSelfMakeRequestMaterialsCount(baseRequestData);
			iconBGImg.sprite = (flag ? baseBg : GetIconByQua(item.m_Quality));
			input.SetActivate(!flag && !baseRequestData.isMain);
			iconImg.SetActivate(item != null);
			if (item != null)
			{
				iconImg.sprite = item.Icon_NOS();
				amountText.SetLocalText(needCtn.ToString());
				if (input != null)
				{
					inputAmount.SetLocalText($"{needCtn}");
				}
			}
			else
			{
				amountText.SetLocalText(string.Empty);
				if (input != null)
				{
					inputAmount.SetLocalText("");
				}
			}
			break;
		}
	}

	public void ShowMiFaData(FabricationView.FabricateMaterialData baseRequestData)
	{
		mDirty = false;
		if (baseRequestData != null)
		{
			data = baseRequestData;
			isMifa = true;
			item = FabricationView.Instance.Storage.GetFirstItem(baseRequestData.itemid);
			itemid = baseRequestData.itemid;
			if (baseRequestData.itemid != 0L)
			{
				iconBGImg.sprite = GetIconByQua(BaseProbability.GetMinimumValue(ItemPrototype.GetItemPrototype(baseRequestData.itemid).quality));
			}
			iconImg.sprite = ItemPrototype.GetIcon(baseRequestData.itemid);
			haveItemCount = FabricationView.Instance.Storage.GetItemCount(baseRequestData.itemid);
			needCtn = baseRequestData.amount;
			string arg = ((haveItemCount >= needCtn) ? MORE : LESS);
			amountText.SetLocalText($"<color={arg}>{haveItemCount}</color>/{needCtn}");
			if (input != null)
			{
				inputAmount.SetLocalText($"{needCtn}");
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (itemid > 0)
		{
			Item item = new Item();
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
			item.Create(itemPrototype);
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(item);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (itemid > 0)
		{
			CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.m_TextMeshLinkTip.HideTip();
				commonTipView.HideQuestRewardItem();
			}
		}
	}

	public void OnDisable()
	{
		if (itemid > 0)
		{
			CommonTipView.Instance.ShowMsgTipString(base.transform);
		}
	}

	public override void OnClickItem()
	{
		if (CanSelect())
		{
			base.OnClickItem();
			FabricationView.Instance.SelectSlot(this);
		}
	}
}
