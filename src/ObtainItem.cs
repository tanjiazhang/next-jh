using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObtainItem : MonoBehaviour
{
	[SerializeField]
	private GameObject go_HuoDe;

	[SerializeField]
	private GameObject go_KouChu;

	[SerializeField]
	private TextMeshProUGUI txt_Content;

	[SerializeField]
	private TextMeshProUGUI txt_Description;

	[SerializeField]
	private Image img_ItemIcon;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	public void SetContent(string content, string title = "", ItemPrototype item = null)
	{
		go_HuoDe.SetActivate(active: false);
		go_KouChu.SetActivate(active: false);
		txt_Content.SetActivate(active: false);
		txt_Title.SetLocalText(title);
		txt_Description.SetLocalText(content);
		img_ItemIcon.SetActivate(item != null);
		if (item != null)
		{
			img_ItemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.icon);
			Image component = txt_Description.transform.FindChildCustom<Image>("Image");
			if (item.quality == 6)
			{
				component.SetActivate(active: true);
			}
			else
			{
				component.SetActivate(active: false);
			}
		}
		else
		{
			txt_Description.transform.FindChildCustom<Image>("Image").SetActivate(active: false);
		}
	}
}
