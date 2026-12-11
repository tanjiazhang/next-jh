using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerRESlot : UIItemSlot
{
	[SerializeField]
	private Image img_Head;

	[SerializeField]
	private TextMeshProUGUI txt_Content;

	private Experience data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<Experience>();
		if (data != null)
		{
			img_Head.sprite = ((!(WorldManager.Instance.GetEntity(data.param0) as NpcEntity).IsRandomNpc()) ? Tools.GetIconSprite(IconType.IT_HEAD, data.param0.ToString()) : Tools.GetIconSprite(IconType.IT_HEAD, (WorldManager.Instance.GetEntity(data.param0) as NpcEntity).GetHeadIcon().ToString()));
			string xiaoxiGameTimeDate = Tools.GetXiaoxiGameTimeDate(data.time);
			string text = string.Empty;
			string npcName = (WorldManager.Instance.GetEntity(data.param0) as NpcEntity).GetNpcName();
			switch (data.relationType)
			{
			case RELATION_TYPE.RT_FRIEND:
				text = string.Format(LocalString.makefriend, npcName, xiaoxiGameTimeDate);
				break;
			case RELATION_TYPE.RT_ENEMY:
				text = string.Format(LocalString.makeenemy, npcName, xiaoxiGameTimeDate);
				break;
			}
			txt_Content.text = text;
		}
	}
}
