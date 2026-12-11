using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Utility/Texture Mover", 0)]
[HelpURL("https://runemarkstudio.com/deadly-dungeon-traps/documentation/trap/")]
public class TextureMover : MonoBehaviour
{
	[Serializable]
	public class State
	{
		public string stateName;

		public Vector2 offset;
	}

	public List<State> states = new List<State>();

	private List<Renderer> renderers;

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>().ToList();
	}

	public void SetState(string name)
	{
		State state = states.Find((State x) => string.Equals(x.stateName, name));
		renderers.ForEach(delegate(Renderer r)
		{
			r.material.mainTextureOffset = state.offset;
		});
	}

	public void ResetState()
	{
		renderers.ForEach(delegate(Renderer r)
		{
			r.material.mainTextureOffset = states[0].offset;
		});
	}
}
