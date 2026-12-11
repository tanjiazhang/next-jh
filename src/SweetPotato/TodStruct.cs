using ProceduralWorlds.HDRPTOD;
using UnityEngine;
using UnityEngine.Rendering;

namespace SweetPotato;

public class TodStruct
{
	public GameObject todObject;

	public Light dirLight;

	public float time;

	public HDRPTimeOfDay tod;

	public VolumeProfile todVolumeProfile;
}
