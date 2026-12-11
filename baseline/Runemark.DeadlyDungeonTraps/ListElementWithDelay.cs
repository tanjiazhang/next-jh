using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

public class ListElementWithDelay<T> where T : Object
{
	public T Element;

	public float Delay;
}
