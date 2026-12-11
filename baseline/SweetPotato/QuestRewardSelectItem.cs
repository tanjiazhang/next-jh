using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class QuestRewardSelectItem : MonoBehaviour
{
	private QuestRewardSelectView _view;

	private RewardItemData _items;

	private Toggle _tog;

	private Image _icon;

	private Image _qualityIcon;

	public void Init(QuestRewardSelectView questRewardSelectView, RewardItemData item)
	{
		_view = questRewardSelectView;
		_items = item;
		_tog = base.transform.GetComponent<Toggle>();
		_icon = base.transform.FindChildCustom<Image>("Icon");
		_qualityIcon = base.transform.FindChildCustom<Image>("QualityIcon");
		ResetSelect();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.itemId);
		_icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		_qualityIcon.sprite = Tools.GetIconByQua(itemPrototype.quality);
	}

	public RewardItemData GetItem()
	{
		return _items;
	}

	public void ResetSelect()
	{
		_tog.onValueChanged.RemoveAllListeners();
		_tog.isOn = _items.specialItem != 0;
		_tog.onValueChanged.AddListener(OnSelectItem);
		if (_items.specialItem != 0)
		{
			OnSelectItem(isOn: true);
		}
	}

	private void OnSelectItem(bool isOn)
	{
		if (!(_view == null))
		{
			_view.OnSelectItemChanged(isOn, this);
		}
	}
}
