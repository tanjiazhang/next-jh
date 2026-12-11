using System;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[Serializable]
public class ParticleElement : ListElementWithDelay<ParticleSystem>
{
	public Transform SpawnPoint;
}
