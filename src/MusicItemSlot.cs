using SweetPotato;
using UnityEngine.UI;

public class MusicItemSlot : UIItemSlot
{
	public MusicView m_MusicView;

	public MusicItemData itemData;

	public Text musicName;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MusicItemData>();
		if (itemData != null && musicName != null)
		{
			musicName.text = itemData.musicName;
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null && (!(m_MusicView != null) || !m_MusicView.mbCheckedMusic))
		{
			base.OnSelected();
		}
	}
}
