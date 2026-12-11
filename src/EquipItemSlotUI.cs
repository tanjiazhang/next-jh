using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EquipItemSlotUI : MonoBehaviour
{
	private Image img_EquipBackground;

	private Image img_EquipIcon;

	private Button btn_This;

	public ItemDetailView itemDetail { get; set; }

	public Item eItem { get; set; }

	private void Awake()
	{
		img_EquipBackground = base.transform.GetChild(0).GetComponent<Image>();
		img_EquipIcon = base.transform.GetChild(1).GetComponent<Image>();
		btn_This = img_EquipIcon.transform.GetComponent<Button>();
	}

	private void Start()
	{
		btn_This.onClick.AddListener(OnClickCurrentEquipItemUI);
	}

	public void Refresh(Item eItem, int equipPart)
	{
		this.eItem = eItem;
		int equipType = ((equipPart > 0) ? 1 : 0);
		img_EquipBackground.sprite = ((eItem == null) ? Tools.GetEquipBGByQua(equipType) : Tools.GetEquipBGByQua(equipType, eItem.m_Quality));
		img_EquipIcon.sprite = ((eItem == null) ? Tools.GetDefaultEquipSprite(equipPart) : Tools.GetIconSprite(IconType.IT_ITEM, eItem.GetItemPro().icon));
	}

	private void OnClickCurrentEquipItemUI()
	{
		if (itemDetail != null)
		{
			itemDetail.ShowItem(eItem);
			itemDetail.SetPosition(itemDetail.rtf_FromEquip.localPosition);
		}
	}
}
