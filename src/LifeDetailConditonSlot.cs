using SweetPotato;
using TMPro;
using UnityEngine;

public class LifeDetailConditonSlot : UIItemSlot
{
	public LifeCondition data;

	public TextMeshProUGUI text;

	public GameObject gbLine;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<LifeCondition>();
		text.SetLocalText(Stringlang.GetStr(ConditionPrototype.mTemplateList[data.conditionid].desc));
		if (!data.isachieve)
		{
			text.color = new Color(0.3f, 0.3f, 0.3f);
		}
		gbLine.SetActive(data.isachieve);
	}
}
