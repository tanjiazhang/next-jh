using System.Collections.Generic;

public class RelationRandom
{
	public long id;

	public Dictionary<int, uint> m_Rela = new Dictionary<int, uint>();

	public Dictionary<int, int> m_HeadIconId = new Dictionary<int, int>();

	public Dictionary<int, int> m_DescId = new Dictionary<int, int>();

	public Dictionary<int, bool> m_dead = new Dictionary<int, bool>();
}
