using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayPresetManager : MonoBehaviour
{
	[SerializeField]
	private static HDRPTimeOfDayPresetManager m_instance;

	public bool AskBeforeApplying = true;

	public HDRPTimeOfDayPresetProfile PresetProfile;

	public static HDRPTimeOfDayPresetManager Instance
	{
		get
		{
			return m_instance;
		}
		set
		{
			if (m_instance != value)
			{
				m_instance = value;
			}
		}
	}

	private void OnEnable()
	{
		m_instance = this;
	}
}
