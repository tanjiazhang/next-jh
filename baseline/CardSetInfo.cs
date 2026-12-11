using System.Collections.Generic;
using SweetPotato;

public class CardSetInfo
{
	public static void SetSlotInfo(int setID, int value)
	{
		List<int> cardSlots = WorldManager.Instance.m_PlayerEntity.m_CardSlots;
		if (cardSlots.Count - 1 < setID)
		{
			cardSlots.Add(value);
		}
		else
		{
			cardSlots[setID] = value;
		}
	}
}
