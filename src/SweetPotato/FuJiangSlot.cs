using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class FuJiangSlot : MonoBehaviour
{
	public Image icon;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Realm;

	public bool isActive = true;

	public void InitSlot(long npcId)
	{
		base.gameObject.SetActivate(active: true);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		if (npcEntity != null)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			txt_Name.SetLocalText(npcEntity.GetNpcName());
		}
		string text = LocalString.jingjieName_14;
		if (npcEntity.jingjieGangLevel > 0)
		{
			text = LocalStringArray.JingJieMiaoShu[npcEntity.jingjieGangLevel - 1];
		}
		txt_Realm.SetLocalText(text);
		txt_Realm.color = Tools.GetRealmColor(npcEntity.jingjieGangLevel);
		base.gameObject.SetActive(value: true);
		base.transform.SetAsLastSibling();
		isActive = true;
	}

	public void HideSlot()
	{
		base.gameObject.SetActive(value: false);
		isActive = false;
	}
}
