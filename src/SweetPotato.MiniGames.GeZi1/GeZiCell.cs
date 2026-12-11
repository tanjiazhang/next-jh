using System;
using UnityEngine;

namespace SweetPotato.MiniGames.GeZi1;

[Serializable]
public class GeZiCell : ScriptableObject
{
	public int x;

	public int y;

	public GeZiType type;

	public GameObject gameObject;

	public Sprite sprite;

	public bool isPlayer;
}
