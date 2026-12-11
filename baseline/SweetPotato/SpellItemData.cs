using UnityEngine;

namespace SweetPotato;

public class SpellItemData : UIItemData
{
	public int guid;

	public Sprite icon;

	public int spellId;

	public bool isClickOnlyShowDesc;

	public bool mbEnable;

	public bool mbPermit;

	public int monsterGuid;

	public string nameText;

	public bool mbSteal;

	public TAOLU_TYPE taoluType;

	public int mTotalTime;
}
