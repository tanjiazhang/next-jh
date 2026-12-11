using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class XiaYunLuViewRoleHolder : UIItemSlotHolder
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI gangText;

	public TextMeshProUGUI chenghaoText;

	public TextMeshProUGUI rankText;

	public Image weaponIcon;

	public Image rankIcon;

	private XiaYunLuViewRoleListItemModel m_Model;

	private XiaYunLuView m_XiaYunLuView;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = views.FindChildGameObjectRecursively("highlight");
		if (selectImage != null)
		{
			selectImage.gameObject.SetActive(value: false);
		}
		m_XiaYunLuView = FormManager.Instance.Find("XiaYunLuView") as XiaYunLuView;
		views.GetComponentAtPath<TextMeshProUGUI>("name", out nameText);
		views.GetComponentAtPath<TextMeshProUGUI>("gang", out gangText);
		views.GetComponentAtPath<TextMeshProUGUI>("chenghao", out chenghaoText);
		views.GetComponentAtPath<TextMeshProUGUI>("rankicon/num", out rankText);
		views.GetComponentAtPath<Image>("weapon", out weaponIcon);
		views.GetComponentAtPath<Image>("rankicon", out rankIcon);
		PointerInOutClickComponnet orAddComponent = views.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!(orAddComponent != null))
		{
			return;
		}
		orAddComponent.On_MouseClick = delegate
		{
			if (WorldManager.Instance.GetEntity(m_Model.guid) is NpcEntity npcEntity && !npcEntity.IsRandomNpc())
			{
				OnClickItem();
			}
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		m_XiaYunLuView.bangSelect = false;
		m_XiaYunLuView.OnClickBtnInfoWuShuang(m_Model.guid, ItemIndex + 1);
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
		m_Model = model as XiaYunLuViewRoleListItemModel;
		if (!(WorldManager.Instance.GetEntity(m_Model.guid) is NpcEntity npcEntity) || npcEntity.IsRandomNpc())
		{
			nameText.SetLocalText(LocalString.WU);
			gangText.SetLocalText(LocalString.unknown2);
			chenghaoText.SetLocalText(LocalString.WU2);
			weaponIcon.SetActivate(active: false);
			rankText.SetLocalText("");
			rankIcon.SetActivate(active: false);
			return;
		}
		nameText.SetLocalText(npcEntity.GetNpcName());
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity.guid);
		if (npcMenPai == null || npcMenPai.m_MenPaiId == 0)
		{
			gangText.SetLocalText(LocalString.unknown2);
		}
		else
		{
			gangText.SetLocalText(npcMenPai.GetMenPaiName());
		}
		string text = "";
		text = ((npcEntity.titleId != 0L) ? Stringlang.GetStr(npcEntity.titleId) : LocalString.WU);
		if (!Tools.IsStrAvailable(text))
		{
			text = LocalString.unknown2;
		}
		weaponIcon.SetActivate(active: true);
		rankIcon.SetActivate(active: true);
		switch (npcEntity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			weaponIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "jian");
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			weaponIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "dao");
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			weaponIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "qiang");
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			weaponIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "quan");
			break;
		}
		int num = m_Model.rankNum;
		if (num > 30)
		{
			num -= 30;
		}
		else if (num > 10)
		{
			num -= 10;
		}
		switch (num)
		{
		case 1:
			rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, num + "_icon");
			chenghaoText.SetLocalText($"<color=#F9D280>{text}</color>");
			rankText.SetLocalText($"<color=#E0C87D>{num.ToString()}</color>");
			break;
		case 2:
			rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, num + "_icon");
			chenghaoText.SetLocalText($"<color=#A76AE3>{text}</color>");
			rankText.SetLocalText($"<color=#ACB5BE>{num.ToString()}</color>");
			break;
		case 3:
			rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, num + "_icon");
			chenghaoText.SetLocalText($"<color=#6AC7E3>{text}</color>");
			rankText.SetLocalText($"<color=#B5A190>{num.ToString()}</color>");
			break;
		default:
			rankIcon.sprite = Tools.GetIconSprite(IconType.IT_XIAYUNLU, "normal_icon");
			chenghaoText.SetLocalText($"<color=#F0F0F0>{text}</color>");
			rankText.SetLocalText($"<color=#CBC6BF>{num.ToString()}</color>");
			break;
		}
	}
}
