using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayMaterialSync : MonoBehaviour
{
	[Header("Data Settings")]
	public MaterialApplyType m_applyType;

	public List<TODMaterialSyncData> m_materialData = new List<TODMaterialSyncData>();

	private bool m_lastIsDayValue;

	private void OnEnable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			m_lastIsDayValue = HDRPTimeOfDay.Instance.AddMaterialSync(this);
		}
	}

	private void OnDisable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			HDRPTimeOfDay.Instance.RemoveMaterialSync(this);
		}
	}

	public void Process(bool isDay, bool forceApply = false)
	{
		if (!forceApply)
		{
			if (isDay != m_lastIsDayValue)
			{
				ApplyMaterials(isDay);
			}
		}
		else
		{
			ApplyMaterials(isDay);
		}
	}

	private void ApplyMaterials(bool isDay)
	{
		m_lastIsDayValue = isDay;
		if (m_applyType != MaterialApplyType.TimeOfDaySync)
		{
			return;
		}
		foreach (TODMaterialSyncData materialDatum in m_materialData)
		{
			if (materialDatum.m_isDayMaterialData == isDay)
			{
				materialDatum.Apply();
			}
		}
	}
}
