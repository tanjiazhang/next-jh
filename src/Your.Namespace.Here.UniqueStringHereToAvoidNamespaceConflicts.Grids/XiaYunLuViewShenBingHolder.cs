using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class XiaYunLuViewShenBingHolder : UIItemSlotHolder
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI ownerText;

	public TextMeshProUGUI rankText;

	public Image weaponIcon;

	public Image rankIcon;

	private XiaYunLuViewShenBingListItemModel m_Model;

	private XiaYunLuView m_XiaYunLuView;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = views.FindChildGameObjectRecursively("highlight");
		if (selectImage != null)
		{
			selectImage.SetActive(value: false);
		}
		m_XiaYunLuView = FormManager.Instance.Find("XiaYunLuView") as XiaYunLuView;
		views.GetComponentAtPath<TextMeshProUGUI>("name", out nameText);
		views.GetComponentAtPath<TextMeshProUGUI>("owner", out ownerText);
		views.GetComponentAtPath<TextMeshProUGUI>("rankicon/num", out rankText);
		views.GetComponentAtPath<Image>("weapon", out weaponIcon);
		views.GetComponentAtPath<Image>("rankicon", out rankIcon);
		PointerInOutClickComponnet orAddComponent = views.GetOrAddComponent<PointerInOutClickComponnet>();
		if (orAddComponent != null)
		{
			orAddComponent.On_MouseClick = delegate
			{
				OnClickItem();
			};
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		m_XiaYunLuView.OnClickBtnInfoShenBing(m_Model.shenBingId, ItemIndex + 1);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Model = model as XiaYunLuViewShenBingListItemModel;
		ItemShenBing info = ItemShenBing.GetInfo(m_Model.shenBingId);
		if (info == null)
		{
			return;
		}
		ItemEquip entry = ItemEquip.GetEntry(info.equipId);
		if (entry != null && ItemPrototype.GetItemPrototype(info.equipId) != null)
		{
			nameText.SetLocalText(ItemPrototype.GetNameStr(info.equipId));
			weaponIcon.sprite = Tools.GetIconSprite(IconType.IT_WEAPONTYPE, entry.subTypeId.ToString());
			ownerText.SetLocalText(LocalString.unknown2);
			long shenBingOwnerGuid = Singleton<XiaYunLuManager>.Instance.GetShenBingOwnerGuid(m_Model.shenBingId);
			if (WorldManager.Instance.GetEntity(shenBingOwnerGuid, mbFromUI: true) is NpcEntity npcEntity)
			{
				ownerText.SetLocalText(npcEntity.GetNpcName());
			}
			int rankNum = m_Model.rankNum;
			switch (rankNum)
			{
			case 1:
				rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, rankNum + "_icon");
				rankText.SetLocalText($"<color=#E0C87D>{rankNum.ToString()}</color>");
				break;
			case 2:
				rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, rankNum + "_icon");
				rankText.SetLocalText($"<color=#ACB5BE>{rankNum.ToString()}</color>");
				break;
			case 3:
				rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, rankNum + "_icon");
				rankText.SetLocalText($"<color=#B5A190>{rankNum.ToString()}</color>");
				break;
			default:
				rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "normal_icon");
				rankText.SetLocalText($"<color=#CBC6BF>{rankNum.ToString()}</color>");
				break;
			}
			if (selectImage != null)
			{
				selectImage.gameObject.SetActive(Adapter.CurrentSelectedIndex() == ItemIndex);
			}
		}
	}
}
