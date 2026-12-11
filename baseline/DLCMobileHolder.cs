using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DLCMobileHolder : UIItemSlotHolder
{
	public Image icon;

	public TextMeshProUGUI name;

	public Image hadkuang;

	public Image had;

	private DLCMobileModel model;

	public override void CollectViews()
	{
		base.CollectViews();
		icon = root.FindChildCustom<Image>("icon");
		name = root.FindChildCustom<TextMeshProUGUI>("name");
		hadkuang = root.FindChildCustom<Image>("hadkuang");
		had = root.FindChildCustom<Image>("had");
		selectImage = root.FindChildCustom<Transform>("select").gameObject;
		root.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (!string.IsNullOrEmpty(model.dlcId))
			{
				OnClickItem();
			}
		};
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		this.model = model as DLCMobileModel;
		if (string.IsNullOrEmpty(this.model.dlcId))
		{
			Image image = icon;
			Sprite sprite = (icon.sprite = Tools.GetIconSprite(IconType.IT_DLC, "more"));
			image.sprite = sprite;
			hadkuang.SetActivate(active: false);
			name.SetLocalText(LocalString.more);
			had.SetActivate(active: false);
		}
		else
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_DLC, DLC_Data.mTemplateList[this.model.id].sprite_bg);
			name.SetLocalText(Stringlang.GetStr(DLC_Prototype_Mobile.mTemplateListForName[this.model.dlcId]));
			had.SetActivate(active: true);
		}
		had.sprite = (Adapter as DLCMobileItemAdapter).sprites[(!this.model.isPurchased) ? 1 : 0];
		ColorUtility.TryParseHtmlString((!string.IsNullOrEmpty(this.model.dlcId)) ? "#f0f0f0" : "#646464", out var color);
		name.color = color;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (!string.IsNullOrEmpty(model.dlcId))
		{
			(Adapter as DLCMobileItemAdapter).view.RefreshDetals(this);
		}
	}
}
