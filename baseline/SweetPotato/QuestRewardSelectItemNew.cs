using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class QuestRewardSelectItemNew : MonoBehaviour
{
	private QuestRewardSelectViewNew _view;

	private RewardItemData _rewardItemData;

	private Toggle _tog;

	private Image _icon;

	private Image _qualityIcon;

	public void Init(QuestRewardSelectViewNew questRewardSelectView, RewardItemData rewardItemData)
	{
		_view = questRewardSelectView;
		_rewardItemData = rewardItemData;
		_tog = base.transform.GetComponent<Toggle>();
		_icon = base.transform.FindChildCustom<Image>("Icon");
		_qualityIcon = base.transform.FindChildCustom<Image>("QualityIcon");
		_tog.onValueChanged.AddListener(OnSelectItem);
		ResetSelect();
		_icon.sprite = rewardItemData.item.Icon_NOS();
		_qualityIcon.sprite = rewardItemData.item.IconBGNotEquip_NOS();
	}

	public RewardItemData GetRewardItemData()
	{
		return _rewardItemData;
	}

	public void ResetSelect()
	{
		_tog.SetIsOnWithoutNotify(value: false);
	}

	private void OnSelectItem(bool isOn)
	{
		if (!(_view == null))
		{
			_view.OnSelectItemChanged(isOn, this);
		}
	}
}
