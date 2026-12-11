using System.Collections.Generic;
using SweetPotato;

public class MenPaiPeiFangListAdapterModle : UIItemData
{
	public AssemblyData data;

	public ItemPrototype proto;

	public ItemEquip entry;

	public Item m_Item;

	public int level;

	public Item peifang;

	public MenPaiPeiFangListAdapterModle(AssemblyData _data)
	{
		data = _data;
		peifang = new Item();
		peifang.Create(ItemPrototype.GetItemPrototype(data.recipeId));
		GetLevel();
	}

	public int GetLevel()
	{
		level = 0;
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(MenPaiBuildType.天工坊);
		for (int num = infoListByType.Count - 1; num >= 0; num--)
		{
			if (peifang.m_Level == infoListByType[num].fabricationLevel)
			{
				level = infoListByType[num].level;
				break;
			}
		}
		return level;
	}
}
