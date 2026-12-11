using SweetPotato;
using UnityEngine.UI;

public class XuanShangQuestConditionItemSlot : UIItemSlot
{
	public Text text1;

	public Image iconFinish;

	protected override void OnReset()
	{
		base.OnReset();
		QuestPrototype.QuestCondition itemData = GetItemData<QuestPrototype.QuestCondition>();
		if (itemData != null)
		{
			if (itemData.condition_type == 0L)
			{
				base.gameObject.SetActive(value: false);
			}
			else if (itemData.txtid == 0L)
			{
				base.gameObject.SetActive(value: false);
			}
			else
			{
				iconFinish.gameObject.SetActive(value: false);
			}
		}
	}
}
