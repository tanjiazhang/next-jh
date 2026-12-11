using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class AssetBundleResourceDescription : ScriptableObject
{
	[SerializeField]
	public List<ResourceDescription> m_ResourceDescriptions = new List<ResourceDescription>();

	public Dictionary<string, ResourceDescription> m_Dir = new Dictionary<string, ResourceDescription>();

	private bool m_Init;

	public void Init()
	{
		if (m_ResourceDescriptions.Count == 0)
		{
			m_Init = true;
		}
		else
		{
			if (m_Init && m_Dir.Count != 0)
			{
				return;
			}
			m_Dir.Clear();
			m_Init = true;
			foreach (ResourceDescription resourceDescription in m_ResourceDescriptions)
			{
				if (!m_Dir.ContainsKey(resourceDescription.name))
				{
					m_Dir.Add(resourceDescription.name, resourceDescription);
				}
			}
		}
	}
}
