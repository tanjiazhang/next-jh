using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BuffItemSlot : UIItemSlot
{
	public HeadInfoView m_HeadInfoView;

	public BuffItemData itemData;

	public Image icon;

	public Image typeIcon;

	public GameObject gbMeng;

	public Text diejiaText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<BuffItemData>();
		_ = itemData;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (itemData != null && !(WorldManager.Instance.GetUnit(itemData.guid) == null) && !(m_HeadInfoView == null))
		{
			m_HeadInfoView.ShowAllBuffDetails();
		}
	}
}
