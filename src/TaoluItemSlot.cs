using SweetPotato;
using UnityEngine.UI;

public class TaoluItemSlot : UIItemSlot
{
	public SpellEditView spellEditView;

	public TaoluItemData itemData;

	public Image icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<TaoluItemData>();
		if (itemData == null)
		{
			return;
		}
		switch (itemData.taoluType)
		{
		case TAOLU_TYPE.TAOLU_NULL:
			if (itemData.index == -1)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_null");
			}
			else
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_add");
			}
			break;
		case TAOLU_TYPE.TAOLU_JIAN:
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_jian");
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_dao");
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_qiang");
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_quan");
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "taoluedit_anqi");
			break;
		}
		icon.SetNativeSize();
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			AudioController.PlayBtn("system_tongyongdj");
			if (itemData.index == -1)
			{
				spellEditView.SelectPendingTaoluSlot(itemData.taoluType);
			}
			else
			{
				spellEditView.ShowPendingTaoLu(this);
			}
		}
	}
}
