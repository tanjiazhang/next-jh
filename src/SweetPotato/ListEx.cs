using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace SweetPotato;

public static class ListEx
{
	public static void ClearListGameObject(this IList list)
	{
		foreach (object item in list)
		{
			if (item != null && item is Object obj && obj != null)
			{
				Object.DestroyImmediate(obj.GameObject());
			}
		}
		list.Clear();
	}
}
