using SweetPotato;
using TMPro;

public class DaTingQualityItemSlot : UIItemSlot
{
	public DaTingView m_DaTingView;

	public DaTingQualityItemData itemData;

	public TextMeshProUGUI descText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<DaTingQualityItemData>();
		if (itemData != null)
		{
			descText.SetLocalText($"<color=#B4B4B4>{(itemData.level + 1).ToString()}</color>");
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
		DaTingQualityItemSlot daTingQualityItemSlot = mItemGrid.LastSelectItem as DaTingQualityItemSlot;
		if (daTingQualityItemSlot != this)
		{
			if (daTingQualityItemSlot != null)
			{
				daTingQualityItemSlot.descText.SetLocalText($"<color=#B4B4B4>{(daTingQualityItemSlot.itemData.level + 1).ToString()}</color>");
			}
			descText.SetLocalText($"<color=#0C0C0C>{(itemData.level + 1).ToString()}</color>");
			if (m_DaTingView != null)
			{
				m_DaTingView.curLevel = itemData.level;
				m_DaTingView.Refresh();
			}
		}
	}
}
