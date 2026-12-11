using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiQuestPeiFangPrefab : MonoBehaviour
{
	[SerializeField]
	private MenPaiFaZhanPanel m_Panel;

	public Button btn;

	public MenPaiPeiFangProtype data;

	public Image selected;

	public Image iconBGImg;

	public Image iconImg;

	public Image weaponTypeImg;

	public TextMeshProUGUI nameText;

	public Image ConditionImg;

	public TextMeshProUGUI conditionText;

	public int miniQua;

	public int miniLvl;

	private Item m_Item;

	private ItemPrototype proto;

	public bool isSelect => m_Panel.IsPeiFangSelect(data.id);

	private void Awake()
	{
		btn.onClick.AddListener(OnClick);
	}

	public void Init(MenPaiPeiFangProtype _data)
	{
		data = _data;
		OnRefresh();
	}

	public void OnRefresh()
	{
		proto = ItemPrototype.GetItemPrototype(data.itemId);
		m_Item = new Item();
		m_Item.Create(proto);
		miniQua = BaseProbability.GetMinimumValue(proto.quality);
		miniLvl = BaseProbability.GetMinimumValue(proto.levelPro);
		iconBGImg.sprite = Tools.GetIconByQua(miniQua);
		iconImg.sprite = ItemPrototype.GetIcon(data.itemId);
		nameText.SetLocalText(string.Format(Tools.GetQualityColorStr(miniQua), ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false)));
		weaponTypeImg.SetActivate(active: true);
		if (m_Item.IsEquip_NOS)
		{
			weaponTypeImg.sprite = m_Item.WeaponTypeIcon_NOS();
		}
		else
		{
			weaponTypeImg.sprite = m_Item.ItemTypeIcon_NOS();
		}
		bool active = MenPaiPeiFangProtype.CheckLock(data.id);
		ConditionImg.SetActivate(active);
		conditionText.SetActivate(active);
		conditionText.SetLocalText(Stringlang.GetStr(data.des));
	}

	public void OnClick()
	{
		m_Panel.OnPeiFangSelect(this);
		OnRefresh();
	}
}
