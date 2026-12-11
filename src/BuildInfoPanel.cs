using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildInfoPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Des;

	public Button btn_Create;

	public Button btn_Hide;

	public BuildPrototype _Data;

	public Item m_Item;

	public TextMeshProUGUI txt_ItemName;

	public TextMeshProUGUI txt_ItemCount;

	public TextMeshProUGUI txt_AttriName;

	public TextMeshProUGUI txt_AttriNum;

	public GameObject obj_Item;

	public Image img_Icon;

	public Image img_Quality;

	public Sprite[] sp_Quality;

	private void Awake()
	{
		btn_Create.onClick.AddListener(OnClickCreate);
		btn_Hide.onClick.AddListener(OnHide);
		PointerInOutClickComponnet orAddComponent = obj_Item.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(m_Item);
			};
			return;
		}
		orAddComponent.On_MouseIn = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(m_Item);
		};
		orAddComponent.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
		};
	}

	public void OnHide()
	{
		base.transform.SetActivate(active: false);
	}

	public void OnShow(BuildPrototype _data)
	{
		base.transform.SetActivate(active: true);
		_Data = _data;
		m_Item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(_Data.itemid);
		m_Item.Create(itemPrototype);
		Refresh();
	}

	public void Refresh()
	{
		txt_Title.SetLocalText(Stringlang.GetStr(_Data.name));
		string str = Stringlang.GetStr(_Data.desc);
		str = str.Replace("color=", "color=#");
		txt_Des.SetLocalText(str);
		img_Icon.sprite = ItemPrototype.GetIcon(m_Item.m_pProtoId);
		img_Quality.sprite = sp_Quality[m_Item.m_Quality];
		txt_ItemCount.SetLocalText($"{_Data.count}({WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(_Data.itemid)})");
		txt_ItemName.SetLocalText(m_Item.NameDes_NOS);
		MenPaiAttriType attritype = (MenPaiAttriType)_Data.attritype;
		txt_AttriName.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)attritype]);
		float num = WorldManager.Instance.m_PlayerEntity.GetMenPai().AttriManager.GetCurAttri(attritype);
		txt_AttriNum.SetLocalText($"{_Data.attrinum}({num})");
	}

	public void OnClickCreate()
	{
		if (Singleton<BuildManager>.Instance.CanCreate(_Data))
		{
			BuildView.Instance.OnClickCreate();
			OnHide();
		}
	}
}
