using UnityEngine;

namespace SweetPotato;

public class SpellLearnItemData : UIItemData
{
	public int guid;

	public TAOLU_TYPE taoluType;

	public int spellId;

	public Sprite icon;

	public string spellName;

	public string rangeDesc;

	public bool isOnlyShowBg;
}
