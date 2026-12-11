using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LivingItemSlot : MonoBehaviour
{
	[SerializeField]
	private Image _imgQuality;

	[SerializeField]
	private Image _imgIcon;

	[SerializeField]
	private TextMeshProUGUI _txtName;

	[SerializeField]
	private Button _button;

	[SerializeField]
	private GameObject _objSelect;

	[SerializeField]
	private GameObject _objLock;

	private AssemblyData _asmData;

	public bool IsSelected
	{
		get
		{
			bool result = false;
			switch (Singleton<LivingSystem>.Instance.SkillType)
			{
			case LivingType.L_SMELT:
			case LivingType.L_SEW:
				result = Singleton<LivingSystem>.Instance.LivingView.weaponPageSelectedID == _asmData.itemId;
				break;
			case LivingType.L_ELIXIR:
			case LivingType.L_DAB:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				result = Singleton<LivingSystem>.Instance.LivingView.otherPageSelectedID == _asmData.itemId;
				break;
			}
			return result;
		}
		set
		{
			_objSelect.SetActive(value);
		}
	}

	private void Awake()
	{
		_button.onClick.AddListener(OnClickCurItemSlot);
	}

	public void RefreshUI(UIItemData data = null)
	{
		base.gameObject.SetActive(data != null);
		if (data != null)
		{
			_asmData = data as AssemblyData;
			int itemId = _asmData.itemId;
			ItemPrototype itemPrototype = ItemPrototype.mTemplateList[itemId];
			_txtName.SetLocalText(ItemPrototype.GetNameStr(itemId, mbUseQuaColor: false));
			int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
			_imgQuality.sprite = Tools.GetIconByQua(minimumValue);
			_imgIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			_objLock.SetActive(value: false);
		}
	}

	private void OnClickCurItemSlot()
	{
		if (_asmData != null)
		{
			switch (Singleton<LivingSystem>.Instance.SkillType)
			{
			case LivingType.L_SMELT:
			case LivingType.L_SEW:
				Singleton<LivingSystem>.Instance.LivingView.weaponPageSelectedID = _asmData.itemId;
				break;
			case LivingType.L_ELIXIR:
			case LivingType.L_DAB:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				Singleton<LivingSystem>.Instance.LivingView.otherPageSelectedID = _asmData.itemId;
				break;
			}
			MonoSingleton<PropSlotUIKit>.Instance.Clear();
			Singleton<LivingSystem>.Instance.clickedItem = _asmData;
			Singleton<EventManager>.Instance.DispatchEvent(EventName.OnMenuItemClicked, _asmData);
		}
	}
}
