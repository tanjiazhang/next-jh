using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StorageChooseSlot : UIItemSlot
{
	private RectTransform rect;

	private Image image;

	private TextMeshProUGUI text;

	private Button button;

	public BagChooseData data { get; set; }

	protected override void Awake()
	{
		base.Awake();
		rect = GetComponent<RectTransform>();
		button = GetComponent<Button>();
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(OnClickItem);
		image = GetComponent<Image>();
		if (image != null)
		{
			image.enabled = false;
		}
		text = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Text");
	}

	protected override void Update()
	{
		base.Update();
		image.enabled = RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, AppGame.Instance.uiCamera);
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<BagChooseData>();
		if (data != null)
		{
			if (text == null)
			{
				text = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Text");
			}
			text.SetLocalText(Tools.GetItemTypeDes(data));
			switch (data.chooseType)
			{
			case BagChooseData.BagChooseType.ItemPrototype:
				text.SetLocalText(LocalStringArray.FilterTitleTypeOfNameDic[data.groupIndex][data.chooseIndex]);
				break;
			case BagChooseData.BagChooseType.ItemEquip:
				text.SetLocalText(Tools.GetItemEquipDes(data.equipType, data.equipSubType));
				break;
			}
		}
	}
}
