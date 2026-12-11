using SweetPotato;
using TMPro;
using UnityEngine;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiEventListAdapterHolder : UIItemSlotHolder
{
	public MenPaiEventListAdapterModle m_Model;

	public TextMeshProUGUI timeText;

	public TextMeshProUGUI desText;

	public MenPaiEventListAdapter m_Adapter => Adapter as MenPaiEventListAdapter;

	public override void CollectViews()
	{
		base.CollectViews();
		Transform transform = views.Find("root");
		transform.GetComponentAtPath<TextMeshProUGUI>("time", out timeText);
		transform.GetComponentAtPath<TextMeshProUGUI>("des", out desText);
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiEventListAdapterModle;
		if (m_Model.data != null)
		{
			MenPaiQuest data = m_Model.data;
			timeText.SetLocalText(Tools.GetGameTimeDate(data.startTime) + "-" + Tools.GetGameTimeDate(data.time));
			desText.SetLocalText(Stringlang.GetStr(data.GetProtype().description) + " " + data.GetRewardsDes(fromEvent: true) + "。" + data.finalRewards);
		}
	}
}
