using System.Collections.Generic;
using SweetPotato;

public class BagChooseData : UIItemData
{
	public enum BagChooseType
	{
		None,
		ItemEquip,
		ItemPrototype,
		JingMaiChooseItemData,
		FixedItems,
		LivingFiltrate,
		TianGongTu,
		PaiMaiHang,
		JingYuZhu,
		Fish,
		FishRod,
		BaoWu
	}

	public BagChooseType chooseType;

	public ItemEquip.EQUIP_PART equipType;

	public ItemEquip.EQUIP_SUBTYPE equipSubType;

	public ItemPrototype._CLASS itemType;

	public ItemPrototype._SUB_CLASS itemSubtype;

	public ChooseItemData mChooseItemData;

	public List<long> fixedItemIDs;

	public LivingType livingType;

	public int chooseIndex;

	public int groupIndex;

	public int baowuIndex;

	public void SetChoose(ItemEquip.EQUIP_PART type, ItemEquip.EQUIP_SUBTYPE subType)
	{
		equipType = type;
		equipSubType = subType;
	}

	public void SetChoose(ItemPrototype._CLASS type, ItemPrototype._SUB_CLASS subType)
	{
		itemType = type;
		itemSubtype = subType;
	}

	public void SetChoose(List<long> fixedIDs)
	{
		fixedItemIDs = fixedIDs;
	}

	public void SetChoose(ChooseItemData chooseItemData)
	{
		mChooseItemData = chooseItemData;
	}

	public void SetChoose(LivingType livingType, List<long> expectedIDs)
	{
		this.livingType = livingType;
		fixedItemIDs = expectedIDs;
	}
}
