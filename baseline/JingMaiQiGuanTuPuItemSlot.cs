using SweetPotato;
using UnityEngine.UI;

public class JingMaiQiGuanTuPuItemSlot : UIItemSlot
{
	public Text nameText;

	public Text valueText;

	public JingMaiQiguanTupuData itemData;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiQiguanTupuData>();
		_ = itemData;
	}
}
public class JingMaiQiGuanTupuItemSlot : UIItemSlot
{
	public Text nameText;

	public Text valueText;

	public JingMaiQiguanSlotItemData itemData;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiQiguanSlotItemData>();
		if (itemData != null)
		{
			nameText.text = LocalStringArray.m_AttrName[(int)itemData.numericType];
			valueText.text = "+" + itemData.value.ToString();
		}
	}
}
