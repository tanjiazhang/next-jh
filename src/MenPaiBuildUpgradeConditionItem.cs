using SweetPotato;
using TMPro;
using UnityEngine;

public class MenPaiBuildUpgradeConditionItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Condition;

	[SerializeField]
	private GameObject go_MatchCondition;

	public bool IsItemShow { get; private set; }

	public void InitItem(string name, string condition, bool isMatch)
	{
		base.gameObject.SetActivate(active: true);
		IsItemShow = true;
		txt_Name.SetLocalText(name + ":");
		txt_Condition.SetLocalText(condition);
		go_MatchCondition.SetActivate(isMatch);
	}

	public void HideItem()
	{
		base.gameObject.SetActivate(active: false);
		IsItemShow = false;
	}
}
