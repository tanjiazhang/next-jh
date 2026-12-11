using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class RewardItemDetail : MonoBehaviour
{
	private CanvasGroup _group;

	private Transform _top;

	private Transform _middle;

	private Transform _bottom;

	private Image _backIcon;

	private Image _icon;

	private Text _itemName;

	private Text _itemLevel;

	private Text _itemProperty;

	private Text _itemNeed;

	private Slider _tough;

	private Slider _sharp;

	private Text _toughDesc;

	private Text _toughName;

	private Text _sharpName;

	private Text _sharpDesc;

	private const int MaxCount = 99;

	private void Awake()
	{
		_group = GetComponent<CanvasGroup>();
		FindComponent();
		HideDetail();
	}

	private void FindComponent()
	{
		_top = base.transform.FindChildCustom("Top");
		_backIcon = _top.FindChildCustom<Image>("IconBackground");
		_icon = _top.FindChildCustom<Image>("Icon");
		_itemName = _top.FindChildCustom<Text>("ItemName");
		_itemLevel = _top.FindChildCustom<Text>("ItemLevel");
		_itemProperty = _top.FindChildCustom<Text>("ItemProperty");
		_itemNeed = _top.FindChildCustom<Text>("ItemNeed");
		_middle = base.transform.FindChildCustom("Middle");
		_tough = _middle.FindChildCustom<Slider>("Tough");
		_toughDesc = _tough.transform.FindChildCustom<Text>("Num");
		_toughName = _tough.transform.FindChildCustom<Text>("Name");
		_sharp = _middle.FindChildCustom<Slider>("Sharp");
		_sharpDesc = _tough.transform.FindChildCustom<Text>("Num");
		_sharpName = _tough.transform.FindChildCustom<Text>("Name");
		_bottom = base.transform.FindChildCustom("Bottom");
	}

	public string GetQualityStr(uint quality)
	{
		return quality switch
		{
			0u => LocalString.quality_1, 
			1u => LocalString.quality_2, 
			2u => LocalString.quality_3, 
			3u => LocalString.quality_4, 
			4u => LocalString.quality_5, 
			_ => LocalString.quality_1, 
		};
	}

	public string GetItemLevelStr(uint itemlevel)
	{
		return itemlevel switch
		{
			0u => LocalString.itemLevel_1, 
			1u => LocalString.itemLevel_2, 
			2u => LocalString.itemLevel_3, 
			3u => LocalString.itemLevel_4, 
			4u => LocalString.itemLevel_5, 
			5u => LocalString.itemLevel_6, 
			6u => LocalString.itemLevel_7, 
			_ => LocalString.itemLevel_1, 
		};
	}

	public void HideDetail()
	{
		_group.alpha = 0f;
	}
}
