using SweetPotato;
using UnityEngine.UI;

public class TieziReplyItemSlot : UIItemSlot
{
	public TieziReplyItemData itemData;

	public Text replyerName;

	public Text replyDetail;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<TieziReplyItemData>();
		if (itemData != null)
		{
			if (replyerName != null)
			{
				replyerName.text = itemData.replyerName;
			}
			if (replyDetail != null)
			{
				replyDetail.text = itemData.replyDetail;
			}
		}
	}
}
