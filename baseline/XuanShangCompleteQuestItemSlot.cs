using SweetPotato;
using UnityEngine.UI;

public class XuanShangCompleteQuestItemSlot : UIItemSlot
{
	public Text text1;

	public Text text2;

	protected override void OnReset()
	{
		base.OnReset();
		QuestLog itemData = GetItemData<QuestLog>();
		text1.text = QuestPrototype.GetNameStr(itemData.m_questPro);
	}
}
