using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PropItemUI : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private Image img_Iconbg;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_Select;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Count;

	[SerializeField]
	private TextMeshProUGUI txt_Info;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	private Item item;

	public void RefreshUI(CommonTipView.OpenType openType, UIItemData data)
	{
		SetActive(data != null);
		item = data as Item;
		if (item == null)
		{
			return;
		}
		ItemPrototype itemPrototype = item.Proto_NOS();
		if (itemPrototype != null)
		{
			img_Iconbg.sprite = item.IconBGNotEquip_NOS();
			img_Icon.sprite = item.Icon_NOS();
			txt_Name.SetLocalText(item.Name_NOS);
			txt_Count.SetLocalText(item.Amount_NOS.ToString());
			txt_Des.gameObject.SetActive(value: false);
			switch (openType)
			{
			case CommonTipView.OpenType.FromLiving:
			case CommonTipView.OpenType.FromWash:
				txt_Info.SetLocalText(LocalString.addeffect);
				txt_Des.gameObject.SetActive(value: true);
				txt_Des.SetLocalText(Stringlang.GetStr(itemPrototype.baseDescId));
				break;
			case CommonTipView.OpenType.FromArtistry:
			{
				int rate = Tools.GetItemMiscvalue2Int(itemPrototype.miscvalue2) / 100;
				txt_Info.SetLocalText(GetRateStr(Singleton<ArtistrySystem>.Instance.ArtType, rate));
				break;
			}
			}
			IsSelected();
		}
	}

	public bool IsSelected()
	{
		bool flag = MonoSingleton<PropSlotUIKit>.Instance.IsPropItemSelected(item);
		SetSelected(flag);
		return flag;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		bool flag = IsSelected();
		SetSelected(!flag);
		Singleton<EventManager>.Instance.DispatchEvent(EventName.OnCommonPropMenuItemClick, item);
	}

	private void SetSelected(bool isSelected)
	{
		img_Select.gameObject.SetActive(isSelected);
	}

	public void SetActive(bool active)
	{
		base.gameObject.SetActive(active);
	}

	public static string GetRateStr(ArtistryType type, int rate)
	{
		string text = "";
		int num = int.Parse(rate.ToString().Substring(0, 1));
		string text2 = string.Empty;
		switch (type)
		{
		case ArtistryType.Fish:
			text2 = LocalString.shanggou;
			switch (num)
			{
			case -1:
			case 0:
			case 1:
			case 2:
				text = LocalString.low;
				_ = NormalColor.LVL_1;
				break;
			case 3:
			case 4:
				text = LocalString.mid;
				_ = NormalColor.LVL_2;
				break;
			case 5:
			case 6:
			case 7:
				text = LocalString.high;
				_ = NormalColor.LVL_3;
				break;
			case 8:
			case 9:
				text = LocalString.JIGAO;
				_ = NormalColor.LVL_4;
				break;
			}
			break;
		case ArtistryType.Plant:
			text2 = LocalString.chenghuo;
			switch (num)
			{
			case -1:
			case 0:
			case 1:
			case 2:
				text = LocalString.DUAN;
				_ = NormalColor.LVL_1;
				break;
			case 3:
			case 4:
				text = LocalString.mid;
				_ = NormalColor.LVL_2;
				break;
			case 5:
			case 6:
			case 7:
				text = LocalString.CHANG;
				_ = NormalColor.LVL_3;
				break;
			case 8:
			case 9:
				text = LocalString.JICHANG;
				_ = NormalColor.LVL_4;
				break;
			}
			break;
		}
		return text2 + text;
	}
}
