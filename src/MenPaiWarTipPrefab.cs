using SweetPotato;
using TMPro;
using UnityEngine;

public class MenPaiWarTipPrefab : UIItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_MenPai;

	[SerializeField]
	private TextMeshProUGUI txt_NpcName;

	[SerializeField]
	private TextMeshProUGUI txt_Realm;

	protected override void OnReset()
	{
		base.OnReset();
		MenPaiWarTipTeamInfo itemData = GetItemData<MenPaiWarTipTeamInfo>();
		txt_MenPai.SetLocalText(itemData.teamInfo.SelfMenPai.GetMenPaiName());
		NpcEntity mainNpc = itemData.teamInfo.MainNpc;
		if (mainNpc != null)
		{
			txt_NpcName.SetLocalText(mainNpc.GetNpcName());
			string text = LocalString.jingjieName_14;
			if (mainNpc.jingjieGangLevel > 0)
			{
				text = LocalStringArray.JingJieMiaoShu[mainNpc.jingjieGangLevel - 1];
			}
			txt_Realm.SetLocalText(text);
			txt_Realm.color = Tools.GetRealmColor(mainNpc.jingjieGangLevel);
		}
	}
}
