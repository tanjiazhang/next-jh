using SweetPotato;
using TMPro;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class XiaYunLuViewGzHyHolder : UIItemSlotHolder
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI gangText;

	public TextMeshProUGUI chenghaoText;

	public TextMeshProUGUI mingwangText;

	public Image weaponIcon;

	private XiaYunLuViewGzHyListItemModel m_Model;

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
		views.GetComponentAtPath<TextMeshProUGUI>("rankicon/num", out mingwangText);
		views.GetComponentAtPath<Image>("weapon", out weaponIcon);
		views.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (m_Model.guid > 0)
			{
				OnClickItem();
			}
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		m_XiaYunLuView.OnClickBtnInfoGzHy(m_Model.guid, m_Model.mingwang);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Model = model as XiaYunLuViewGzHyListItemModel;
		if (!(WorldManager.Instance.GetEntity(m_Model.guid) is NpcEntity npcEntity))
		{
			nameText.SetLocalText("??");
			gangText.SetLocalText("??");
			mingwangText.SetLocalText("??");
			chenghaoText.SetLocalText("??");
			weaponIcon.SetActivate(active: false);
			return;
		}
		weaponIcon.SetActivate(active: true);
		nameText.SetLocalText(npcEntity.GetNpcName());
		if (MenPai.GetInfoById(npcEntity.sectid) == null)
		{
			gangText.SetLocalText(LocalString.unknown2);
		}
		else
		{
			gangText.SetLocalText(MenPai.GetInfoById(npcEntity.sectid).name);
		}
		if (npcEntity == WorldManager.Instance.m_PlayerEntity)
		{
			chenghaoText.SetLocalText(WorldManager.Instance.m_PlayerEntity.xiayunluChenghao);
			mingwangText.SetLocalText($"{npcEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang)}");
		}
		else
		{
			Npc_Mingwangbang npc_Mingwangbang = Npc_Mingwangbang.GetDataByGender(npcEntity.IsMale())[npcEntity.guid];
			chenghaoText.SetLocalText(npc_Mingwangbang.title);
			mingwangText.SetLocalText($"{npc_Mingwangbang.mingwang}");
		}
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
	}
}
