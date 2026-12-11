using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class RankTypeItemSlotNew : EnhanceItemSlot
{
	public RankViewNew m_RankViewNew;

	public RankTypeItemData itemData;

	public GameObject WuxueView;

	public UIItemGrid rankDetailGrid;

	public Text textTitle;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<RankTypeItemData>();
		_ = itemData;
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
		if (enhanceScrollView != null)
		{
			enhanceScrollView.SetHorizontalTargetItemIndex(this);
			if (enhanceScrollView.enableLerpTween)
			{
				ShowRankDetail();
			}
		}
	}

	private void ShowRankDetail()
	{
	}

	private void ShowJueXuePanel()
	{
	}
}
