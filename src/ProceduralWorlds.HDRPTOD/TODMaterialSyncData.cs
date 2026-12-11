using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TODMaterialSyncData
{
	[Header("Global Settings")]
	public string m_name;

	public bool m_isDayMaterialData = true;

	public MaterialSyncPropertyType m_propertyType;

	[Header("Property Values")]
	public bool m_isSettingHDRPEmission;

	public string m_propertyName;

	public float m_floatValue;

	public int m_intValue;

	public Color m_colorValue;

	[Header("Materials")]
	public List<Material> m_materials = new List<Material>();

	public void Apply()
	{
		if (string.IsNullOrEmpty(m_propertyName))
		{
			return;
		}
		foreach (Material material in m_materials)
		{
			if (!material.HasProperty(m_propertyName))
			{
				continue;
			}
			switch (m_propertyType)
			{
			case MaterialSyncPropertyType.Float:
				material.SetFloat(m_propertyName, m_floatValue);
				break;
			case MaterialSyncPropertyType.Color:
				if (m_isSettingHDRPEmission)
				{
					material.SetColor(m_propertyName, m_colorValue * m_floatValue);
				}
				else
				{
					material.SetColor(m_propertyName, m_colorValue);
				}
				break;
			case MaterialSyncPropertyType.Int:
				material.SetInt(m_propertyName, m_intValue);
				break;
			}
		}
	}
}
