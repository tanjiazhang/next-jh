using System;
using System.Collections.Generic;
using System.IO;
using SweetPotato;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class AnimationClipDescriptionList : ScriptableObject
{
	[SerializeField]
	public List<string> m_AnimationClipDescriptionList = new List<string>();

	private Dictionary<string, AnimationClipDescription> m_dirs = new Dictionary<string, AnimationClipDescription>();

	public void Init()
	{
		foreach (string animationClipDescription2 in m_AnimationClipDescriptionList)
		{
			AnimationClipDescription animationClipDescription = ResourceManager.Instance.GetLoadedBundle("Prefab/prefabext").LoadAsset<AnimationClipDescription>(animationClipDescription2);
			if (animationClipDescription != null)
			{
				animationClipDescription.Init();
				m_dirs.Add(Path.GetFileNameWithoutExtension(animationClipDescription2), animationClipDescription);
			}
		}
	}

	public AnimationClipDescription GetAnimationClipDescription(string name)
	{
		if (m_dirs.ContainsKey(name))
		{
			return m_dirs[name];
		}
		return null;
	}
}
