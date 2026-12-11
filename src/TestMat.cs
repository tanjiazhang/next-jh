using UnityEngine;

public class TestMat : MonoBehaviour
{
	private void Update()
	{
		if (!Input.GetKeyDown(KeyCode.F11))
		{
			return;
		}
		Material[] sharedMaterials = GetComponent<MeshRenderer>().sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if (material != null)
			{
				Debug.Log("1111 XXX " + material.name + " " + material.GetInstanceID());
				Texture texture = material.GetTexture("_MainAlbedoTex");
				if (texture != null)
				{
					Debug.Log("6_zc_diji_04_D SSS " + texture.name + " " + texture.GetInstanceID());
				}
				else
				{
					Debug.Log("6_zc_diji_04_D EEE");
				}
			}
		}
	}
}
