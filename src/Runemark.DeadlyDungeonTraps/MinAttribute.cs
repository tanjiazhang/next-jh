using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

public class MinAttribute : PropertyAttribute
{
	public bool isInt;

	public int minValueInt;

	public float minValueFloat;

	public MinAttribute(int min)
	{
		minValueInt = min;
		isInt = true;
	}

	public MinAttribute(float min)
	{
		minValueFloat = min;
		isInt = false;
	}
}
