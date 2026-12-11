using System.Collections.Generic;

namespace SweetPotato;

public class ItemEquipData
{
	public int weaponWeiLi;

	public int m_Sharp;

	public int m_Tenacity;

	public int m_Intensify;

	public int m_Durability;

	public int m_MaxTenacity;

	public int m_UseTime;

	public bool m_IsCuiQu;

	public WordEntryItem m_CuiQuCiTiao = new WordEntryItem();

	public Dictionary<int, int> m_BaseAttri = new Dictionary<int, int>();

	public Dictionary<int, int> m_RandomAttri = new Dictionary<int, int>();

	public List<WordEntryItem> m_WordEntryList = new List<WordEntryItem>();
}
