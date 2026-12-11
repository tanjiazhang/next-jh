using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PresentItemSlot : MonoBehaviour
{
	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_Type;

	public TextMeshProUGUI m_Level;

	public Image m_quality;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Amount;

	[SerializeField]
	private InteractOther present;

	[SerializeField]
	private GameObject go_price;

	[SerializeField]
	private TextMeshProUGUI txt_price;

	public Image img_Select;

	public Item data;

	private PointerEnterToShowDetail showDetail;

	[SerializeField]
	private Image img_haogan;

	[SerializeField]
	private Sprite[] sp_haogan;

	[SerializeField]
	private Image img_equip;

	public TextMeshProUGUI m_AddHaoGanText;

	public RectTransform m_AddQingFenIcon;

	public TextMeshProUGUI m_AddQingFenText;

	public Toggle m_Toggle;

	public Slider m_Slider;

	public TextMeshProUGUI txt_Count;

	public int curCount = 1;

	public Button btn_Select;

	[Space]
	[Header("New")]
	public GameObject haoGanGo;

	private void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Other);
	}

	private void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Other);
	}

	private void Awake()
	{
		img_Type = base.transform.GetChildComponentRecursively<Image>("Image_type");
		showDetail = GetComponent<PointerEnterToShowDetail>();
		if ((bool)m_Toggle)
		{
			m_Toggle.onValueChanged.AddListener(OnToggleChange);
		}
		if ((bool)m_Slider)
		{
			m_Slider.onValueChanged.AddListener(OnSliderChange);
		}
	}

	private void OnSliderChange(float _value)
	{
		int value = (int)_value;
		curCount = Mathf.Clamp(value, 1, InteractOther.Instance.CheckAddPresentItem() + curCount);
		RefreshCount();
	}

	private void RefreshCount()
	{
		if ((bool)m_Slider)
		{
			m_Slider.value = curCount;
			txt_Count.SetLocalText(curCount.ToString());
		}
	}

	private void OnToggleChange(bool isOn)
	{
		if (isOn && InteractOther.Instance.CheckAddPresentItem() <= 0)
		{
			m_Toggle.isOn = false;
			Tools.ShowItemUsedPop(LocalString.nojingli6);
			return;
		}
		m_Slider?.SetActivate(isOn);
		txt_Count?.SetActivate(isOn);
		curCount = 1;
		RefreshCount();
		InteractOther.Instance.OnPresentToggleClick(this);
	}

	public void OnReset(Item _item)
	{
		data = _item;
		if (data == null)
		{
			return;
		}
		img_Icon.sprite = data.Icon_NOS();
		if (data.IsEquip_NOS)
		{
			img_Type.sprite = data.WeaponTypeIcon_NOS();
		}
		else
		{
			img_Type.sprite = data.ItemTypeIcon_NOS();
		}
		if (m_Level != null)
		{
			m_Level.SetLocalText(data.LevelDes_NOSNew);
		}
		if (m_quality != null)
		{
			m_quality.sprite = RoleBagItemListHolder.GetIconByQua(data.m_Quality);
		}
		int qingFenValue = RelationShipManager.Instance.GetQingFenValue(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID);
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID);
		int giftPointToHaogan = Gift.GetGiftPointToHaogan(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID, data.m_pProtoId, isHaogan: true);
		giftPointToHaogan += Mathf.RoundToInt(giftPointToHaogan / 2) * data.m_Level;
		if (haoganValue + giftPointToHaogan > 100)
		{
			giftPointToHaogan = Mathf.Max(0, 100 - haoganValue);
		}
		int giftPointToHaogan2 = Gift.GetGiftPointToHaogan(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID, data.m_pProtoId, isHaogan: false);
		int num = giftPointToHaogan2 + (int)((float)giftPointToHaogan2 * ((float)data.m_Quality * ShopStoreSystem.EquipItem_QualityGradeRate + (float)data.m_Level * ShopStoreSystem.EquipItem_LevelGradeRate + (float)data.m_Intensify * 0.01f));
		txt_Name.SetLocalText(data.NameDes_NOS);
		txt_Amount.SetLocalText(data.Amount_NOS.ToString());
		if (AppGame.Instance.m_MobileTest)
		{
			bool flag = InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO;
			haoGanGo.SetActivate(!flag);
			m_AddQingFenText.SetLocalText(flag ? $"-{InteractOther.Instance.GetQingYiPrice(data)}" : $"+{num}");
			if (!flag)
			{
				m_AddHaoGanText.SetLocalText($"+{giftPointToHaogan}");
			}
		}
		else
		{
			txt_price.SetLocalText($"{qingFenValue}(-{InteractOther.Instance.GetQingYiPrice(data)})");
			go_price.SetActivate(InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO);
			m_AddHaoGanText.SetActivate(InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT);
			m_AddHaoGanText.SetLocalText(LocalString.haogan5, haoganValue, giftPointToHaogan);
			m_AddQingFenIcon.SetActivate(InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT);
			m_AddQingFenText.SetLocalText($"{qingFenValue}(+{num})");
			img_haogan.gameObject.SetActivate(InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT);
		}
		int num2 = Gift.NpcFeelPresent(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID, data.m_pProtoId);
		img_haogan.sprite = sp_haogan[num2 + 1];
		bool active = MonoSingleton<ShotcutExecuter>.Instance.CheckIsEquped(data.m_pProtoId);
		img_equip.SetActivate(active);
		if ((bool)m_Slider)
		{
			m_Slider.value = 1f;
			m_Slider.maxValue = data.Amount_NOS;
		}
		OnHideSelect();
		m_Toggle?.SetActivate(InteractOther.Instance.iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT && !AppGame.Instance.m_MobileTest);
		if (!AppGame.Instance.m_MobileTest)
		{
			if (showDetail == null)
			{
				showDetail = base.transform.AddComponentSelf<PointerEnterToShowDetail>();
			}
			showDetail.SetData(data);
		}
	}

	public void OnHideSelect()
	{
		m_Slider?.SetActivate(active: false);
		txt_Count?.SetActivate(active: false);
		if ((bool)m_Toggle)
		{
			m_Toggle.isOn = false;
		}
	}

	public void OnClickItem()
	{
		present.data = data;
		InteractOther.Instance.OnRefresh();
		if (AppGame.Instance.m_MobileTest)
		{
			InteractOther.Instance.ShowDetails(data);
		}
	}
}
