using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class QuestConditionItemSlot : UIItemSlot
{
	public Text text1;

	public Image iconFinish;

	protected override void OnReset()
	{
		base.OnReset();
		QuestPrototype.QuestCondition itemData = GetItemData<QuestPrototype.QuestCondition>();
		if (itemData == null)
		{
			return;
		}
		if (itemData.condition_type == 0L)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		if (itemData.txtid == 0L)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		bool flag = false;
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingQuestLogById(itemData.questId) == null)
		{
			flag = WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(itemData.questId);
		}
		iconFinish.gameObject.SetActive(flag);
		text1.color = (flag ? Color.green : Color.red);
	}
}
