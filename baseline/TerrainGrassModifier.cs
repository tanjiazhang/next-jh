using SweetPotato;
using UnityEngine;

public class TerrainGrassModifier : MonoBehaviour
{
	public float m_InitDetailObjectDensity;

	public string ctsProfilePath = "";

	[HideInInspector]
	public AssetObjectRef normalTexture;

	[HideInInspector]
	public AssetObjectRef albedoTexture;

	public void OnDestroy()
	{
		if (normalTexture != null)
		{
			normalTexture.Del();
			normalTexture = null;
		}
		if (albedoTexture != null)
		{
			albedoTexture.Del();
			albedoTexture = null;
		}
	}
}
