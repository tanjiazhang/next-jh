using System.Collections.Generic;

namespace SweetPotato;

public class RemovableDic<TKey, TValue> : Dictionary<TKey, TValue>
{
	private List<TKey> removeList = new List<TKey>();

	private bool m_isLock;

	public bool IsLock
	{
		get
		{
			return m_isLock;
		}
		set
		{
			if (m_isLock == value)
			{
				return;
			}
			if (m_isLock && !value)
			{
				for (int i = 0; i < removeList.Count; i++)
				{
					Remove(removeList[i]);
				}
				removeList.Clear();
			}
			m_isLock = value;
		}
	}

	public bool RemoveKey(TKey key)
	{
		if (IsLock)
		{
			removeList.Add(key);
			return true;
		}
		return Remove(key);
	}
}
