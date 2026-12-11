using SweetPotato;
using UnityEngine.UI;

public class BagTeamItemSlot : UIItemSlot
{
	private UnitInfoItemData itemData;

	public Text txtname;

	public Text attr1;

	public Text attr2;

	public Image headIcon;

	public Text tip;

	public Text xiuwei;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<UnitInfoItemData>();
		UnitEntity entity = WorldManager.Instance.GetEntity(itemData.guid);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			DebugManager.ExDebugLogError("m_Entity is null！！！");
		}
		if (itemData != null)
		{
			txtname.text = itemData.roleName;
			int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			int attriResult2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
			attr1.text = LocalStringArray.m_AttrName[0] + " " + attriResult;
			attr2.text = LocalStringArray.m_AttrName[1] + " " + attriResult2;
			headIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, itemData.headIcon);
			headIcon.SetNativeSize();
			if (tip != null && xiuwei != null)
			{
				tip.gameObject.SetActive(value: false);
				xiuwei.gameObject.SetActive(value: false);
			}
		}
	}
}
