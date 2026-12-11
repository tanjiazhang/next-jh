using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ReflectIconGridSlot : UIModItemSlot
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private Button button;

	[SerializeField]
	private DataPanel datapanel;

	private ModIcon data;

	public override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ModIcon>();
		PropertyDescription propertyDescription = data.property as PropertyDescription;
		if (propertyDescription.target is NpcPrototype)
		{
			icon.sprite = SweetPotato.Tools.GetIconSprite(IconType.IT_NPCPortrait, data.path);
		}
		else if (propertyDescription.target is ItemPrototype)
		{
			icon.sprite = SweetPotato.Tools.GetIconSprite(IconType.IT_ITEM, data.path);
		}
		nameText.SetLocalText(data.path);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		datapanel?.CloseCallback(data);
	}
}
