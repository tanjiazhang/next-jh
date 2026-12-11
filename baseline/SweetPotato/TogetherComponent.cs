using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class TogetherComponent : MonoBehaviour
{
	private UnitController m_UnitController => base.gameObject.GetComponent<UnitController>();

	public List<int> GetTogetherList()
	{
		return new List<int>();
	}
}
