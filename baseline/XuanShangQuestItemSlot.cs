using SweetPotato;
using UnityEngine.UI;

public class XuanShangQuestItemSlot : UIItemSlot
{
	public Text text1;

	public Text text2;

	protected override void OnReset()
	{
		base.OnReset();
		QuestPrototype itemData = GetItemData<QuestPrototype>();
		text1.text = QuestPrototype.GetNameStr(itemData);
	}
}
