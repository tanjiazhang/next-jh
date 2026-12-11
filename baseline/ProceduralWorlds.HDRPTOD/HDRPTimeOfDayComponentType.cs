using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayComponentType : MonoBehaviour
{
	public TimeOfDayComponentType m_componentType;

	public Light m_lightSource;

	public WindZone m_windZone;

	public Volume m_componentVolume;

	public VolumeProfile m_volumeProfile;

	public LocalVolumetricFog m_localFog;

	private void OnEnable()
	{
		if (m_lightSource == null)
		{
			m_lightSource = GetComponent<Light>();
		}
		if (m_windZone == null)
		{
			m_windZone = GetComponent<WindZone>();
		}
		if (m_localFog == null)
		{
			m_localFog = GetComponent<LocalVolumetricFog>();
		}
		if (m_componentVolume == null)
		{
			m_componentVolume = GetComponent<Volume>();
		}
		if (m_componentVolume != null)
		{
			m_volumeProfile = m_componentVolume.sharedProfile;
		}
	}

	public Volume GetVolume()
	{
		if (m_componentVolume == null)
		{
			m_componentVolume = GetComponent<Volume>();
		}
		return m_componentVolume;
	}
}
