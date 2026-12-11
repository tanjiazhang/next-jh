using System.Collections.Generic;
using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiCangBaoGeListAdapterModle : UIItemData
{
	public MenPaiShopStoreItemData data;

	public int count;

	public Item m_Item;

	public ItemPrototype proto;

	public int level;

	public MenPaiCangBaoGeListAdapterModle(MenPaiShopStoreItemData _data)
	{
		data = _data;
		GetLevel();
	}

	public int GetLevel()
	{
		level = 0;
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(MenPaiBuildType.藏宝阁);
		for (int num = infoListByType.Count - 1; num >= 0; num--)
		{
			if (data.item.m_Level == infoListByType[num].fabricationLevel)
			{
				level = infoListByType[num].level;
				break;
			}
		}
		return level;
	}
}
