using System;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[Serializable]
public class DamageResult
{
	public int damage;

	[HideInInspector]
	public DamageSource source;

	[HideInInspector]
	public Vector3 point = Vector3.zero;

	[HideInInspector]
	public Vector3 direction = Vector3.zero;

	public DamageResult(DamageResult toClone)
	{
		damage = toClone.damage;
	}

	public DamageResult()
	{
	}
}
