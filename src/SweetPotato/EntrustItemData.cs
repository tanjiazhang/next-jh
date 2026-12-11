using System.Collections.Generic;

namespace SweetPotato;

public class EntrustItemData
{
	public long m_WaitEntrustRandomItemId;

	public long m_WaitEntrustGiveItemId;

	public long m_WaitEntrustRemoveItemId;

	public long m_WaitPlayerZhiZuoItemId;

	public Dictionary<long, int> m_GaveItemIdCount = new Dictionary<long, int>();

	public List<long> m_PlayerZhiZuoItemIds = new List<long>();

	public List<long> m_WaitPlayerUseItemIds = new List<long>();

	public Dictionary<int, int> m_WaitPlayerUseItemsCount = new Dictionary<int, int>();

	public Dictionary<long, int> m_WaitPlayerUsedItemsCount = new Dictionary<long, int>();

	public Dictionary<long, int> m_ReadedBookCount = new Dictionary<long, int>();

	public int m_WaitEntrustRandomItemIdCount;

	public int m_WaitEntrustGiveItemCount;

	public int m_WaitEntrustGiveItemDialogId;

	public int m_WaitEntrustRemoveItemCount;

	public int m_WaitEntrustRemoveItemId_HaveDialogId;

	public int m_WaitEntrustRemoveItemId_HaveNotDialogId;

	public int m_WaitPlayerZhiZuoItemIdCount;
}
