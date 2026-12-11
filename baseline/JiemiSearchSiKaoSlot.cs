using SweetPotato;
using TMPro;

public class JiemiSearchSiKaoSlot : UIItemSlot
{
	public JiemiSearchSiKaoItemData itemData;

	public TextMeshProUGUI textIndex;

	public TextMeshProUGUI desc;

	public JiemiZhengHe jiemiZhengHe;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JiemiSearchSiKaoItemData>();
		if (itemData != null)
		{
			textIndex.SetLocalText(nIndex + 1 + ".");
			desc.SetLocalText(Stringlang.GetStr(itemData.id));
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (jiemiZhengHe != null)
		{
			jiemiZhengHe.CheckSiKaoAnswer(itemData.id);
		}
	}
}
