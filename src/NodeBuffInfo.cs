using System;
using UnityEngine;

[Serializable]
public class NodeBuffInfo
{
	[SerializeField]
	public long spellPrototypeId;

	[SerializeField]
	public int spellEffectId;

	public NodeBuffInfo()
	{
	}

	public NodeBuffInfo(long skillId, int effectId)
	{
		spellPrototypeId = skillId;
		spellEffectId = effectId;
	}
}
