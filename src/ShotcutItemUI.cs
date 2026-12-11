using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShotcutItemUI : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public Image img_Icon;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Level;

	public TextMeshProUGUI txt_Quality;

	public TextMeshProUGUI txt_Count;

	public Transform tf_Msgtip;

	public GameObject obj_Equip;

	private Item item;

	protected override void OnReset()
	{
		base.OnReset();
		item = GetItemData<Item>();
		if (item != null)
		{
			long pProtoId = item.m_pProtoId;
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(pProtoId);
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			txt_Name.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
			txt_Level.SetLocalText(Tools.GetLevelDes(item.m_Level, equip: false));
			txt_Quality.SetLocalText(Tools.GetQualityDes(item.m_Quality));
			txt_Count.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(pProtoId).ToString());
			obj_Equip.SetActive(MonoSingleton<ShotcutExecuter>.Instance.IsCurrentItemSelected(pProtoId));
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		Tools.ShowMsgTip(tf_Msgtip, item.Proto_NOS());
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Tools.ShowMsgTip(tf_Msgtip);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnClickItem();
		MonoSingleton<ShotcutExecuter>.Instance.EquipItem(item.m_pProtoId);
	}
}
