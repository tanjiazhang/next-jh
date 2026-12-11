using System.Collections.Generic;

namespace SweetPotato;

public class EntrustRewardData
{
	public long m_FromMenPaiNpcId;

	public List<Item> m_RewardItems = new List<Item>();

	public Dictionary<int, int> m_RewardAttris = new Dictionary<int, int>();

	public int m_FromMenPaiId;

	public int m_MenPaiEntrustYear;

	public int m_MenPaiEntrustMonth;

	public int m_MenPaiEntrustDay;
}
