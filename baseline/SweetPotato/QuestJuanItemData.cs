using System.Collections.Generic;

namespace SweetPotato;

public class QuestJuanItemData : UIItemData
{
	public int juanId;

	public QUEST_TYPE juanQuestType;

	public List<QuestPrototype> m_QuestList = new List<QuestPrototype>();
}
