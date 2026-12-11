using System.Collections.Generic;

namespace SweetPotato;

public class UIItemFixGrid : UIItemGrid
{
	public List<UIItemSlot> m_FixItemSlots = new List<UIItemSlot>();

	public override List<UIItemSlot> GetItemSlots()
	{
		if (m_FixItemSlots == null || m_FixItemSlots.Count == 0)
		{
			UIItemSlot[] componentsInChildren = base.gameObject.transform.GetComponentsInChildren<UIItemSlot>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].nIndex = ((componentsInChildren[i].nIndex == -1) ? i : componentsInChildren[i].nIndex);
				componentsInChildren[i].SetItemGrid(this);
				m_FixItemSlots.Add(componentsInChildren[i]);
			}
		}
		return m_FixItemSlots;
	}
}
