using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class AnimationClipDescription : ScriptableObject
{
	[SerializeField]
	public List<AnimationClipProxy> m_ResourceDescriptions = new List<AnimationClipProxy>();

	[SerializeField]
	public List<AnimationStateProxy> m_States = new List<AnimationStateProxy>();

	private Dictionary<string, AnimationStateProxy> m_dirs = new Dictionary<string, AnimationStateProxy>();

	public void Init()
	{
		foreach (AnimationStateProxy state in m_States)
		{
			m_dirs.TryAdd(state.name, state);
		}
	}

	public void GetAnimationClipPath(string name, ref AnimationStateProxy animationState, ref AnimationClipProxy animationClipProxy)
	{
		if (m_dirs.TryGetValue(name, out animationState))
		{
			animationClipProxy = m_ResourceDescriptions[animationState.animationClipIndex];
		}
	}
}
