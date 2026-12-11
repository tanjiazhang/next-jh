using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato.MiniGames.GeZi1;

public class GeZiCellSaveData : ScriptableObject
{
	[SerializeField]
	public List<GeZiCell> Datas = new List<GeZiCell>();
}
