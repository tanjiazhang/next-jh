using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public class WashMenuItemSlot : MonoBehaviour
{
	public Image img_Select;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_Quality;

	[SerializeField]
	private Image img_IconBg;

	[SerializeField]
	private Image img_Type;

	[SerializeField]
	private TextMeshProUGUI txt_Count;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Lv;

	[SerializeField]
	private Sprite[] itemBGs;

	public void RefreshSlot(Item item)
	{
		img_Icon.sprite = item.Icon_NOS();
		txt_Name.SetLocalText(item.NameDesWithIntensify_NOS);
		img_Quality.sprite = item.QualityIcon_NOS();
		txt_Lv.SetLocalText((item.m_Intensify > 0) ? $"+{item.m_Intensify}" : string.Empty);
		img_IconBg.sprite = (AppGame.Instance.m_MobileTest ? Tools.GetIconByQua(item.m_Quality) : itemBGs[item.m_Quality]);
		img_Type.sprite = item.WeaponTypeIcon_NOS();
		txt_Count.SetLocalText("x" + item.Amount_NOS);
	}

	public void SetSelect(bool isSelect)
	{
		img_Select.SetActivate(isSelect);
	}
}
