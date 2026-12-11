using System.Collections.Generic;

namespace SweetPotato;

public class VirtualSpell
{
	public long spellId;

	public int npcSpellDynamicId;

	public List<VirtualEffect> effectList;

	public int xinfaSpellId;

	public int slotIndex = -1;

	public int spellJingJie_NOS;

	public List<WordEntryItem> m_WordEntryList_NOS;

	public string spellName;

	public void SetVirtualEffect(VirtualEffect virtualEffect, int slot)
	{
		effectList[slot] = virtualEffect;
	}
}
