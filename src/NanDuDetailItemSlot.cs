using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class NanDuDetailItemSlot : UIItemSlot
{
	public NanDuDetailItemData itemData;

	public TextMeshProUGUI detailText;

	public Image icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<NanDuDetailItemData>();
		if (itemData != null)
		{
			detailText.SetLocalText(DataManager.GetStringLangById(itemData.detailId));
			LayoutRebuilder.ForceRebuildLayoutImmediate(detailText.rectTransform);
			string text = (AppGame.Instance.m_MobileTest ? "_mobile" : "");
			switch (AppGame.Instance.m_GAME_DIFF)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				icon.sprite = Tools.GetIconSprite(IconType.IT_NanDu, "jianghuxiaozu" + text);
				break;
			case GameSaving.GAME_DIFF.GD_WULINXINXIU:
				icon.sprite = Tools.GetIconSprite(IconType.IT_NanDu, "wulinxinxiu" + text);
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				icon.sprite = Tools.GetIconSprite(IconType.IT_NanDu, "wudaozongshi" + text);
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				icon.sprite = Tools.GetIconSprite(IconType.IT_NanDu, "gaishibazhu" + text);
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				icon.sprite = Tools.GetIconSprite(IconType.IT_NanDu, "dubutianxia" + text);
				break;
			}
		}
	}
}
