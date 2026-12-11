using UnityEngine;

namespace CTS;

[ExecuteInEditMode]
public class CTSTerrainStitcher : MonoBehaviour
{
	private void Start()
	{
		CTSSingleton<CTSTerrainManager>.Instance.RemoveWorldSeams();
	}
}
