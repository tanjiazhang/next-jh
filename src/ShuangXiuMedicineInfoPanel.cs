using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShuangXiuMedicineInfoPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_MedicineName;

	[SerializeField]
	private TextMeshProUGUI txt_MedicineDes;

	[SerializeField]
	private GameObject go_NoMedicine;

	[SerializeField]
	private Image img_MedicineIcon;

	public void OpenPanel(int itemId = -1)
	{
		base.gameObject.SetActive(value: true);
		RefreshPanel(itemId);
	}

	public void RefreshPanel(int itemId)
	{
		if (itemId == -1)
		{
			txt_MedicineName.SetLocalText(LocalString.wumiyao);
			txt_MedicineDes.SetLocalText(LocalString.nousemiyao);
			go_NoMedicine.SetActive(value: true);
			img_MedicineIcon.SetActivate(active: false);
		}
		else
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
			txt_MedicineName.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
			txt_MedicineDes.SetLocalText(Stringlang.GetStr(itemPrototype.baseDescId));
			go_NoMedicine.SetActivate(active: false);
			img_MedicineIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			img_MedicineIcon.SetActivate(active: true);
		}
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}
}
