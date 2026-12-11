using System.IO;
using UnityEngine;

namespace CTS;

public class CTSSetup : MonoBehaviour
{
	public static void UpdatePipelineDefines()
	{
	}

	private static string GetSRPVersion()
	{
		return "7.2";
	}

	private static string GetRequiredDirectoryName(CTSConstants.EnvironmentRenderer environmentRenderer, string SRPVersion)
	{
		string result = "Built In";
		switch (environmentRenderer)
		{
		case CTSConstants.EnvironmentRenderer.LightWeight:
			result = "LWRP " + SRPVersion;
			break;
		case CTSConstants.EnvironmentRenderer.HighDefinition:
			result = "HDRP " + SRPVersion;
			break;
		case CTSConstants.EnvironmentRenderer.Universal:
			result = "URP " + SRPVersion;
			break;
		}
		return result;
	}

	public static bool CheckIfShaderInstallRequired()
	{
		string sRPVersion = GetSRPVersion();
		return CheckIfShaderInstallRequired(GetRequiredDirectoryName(CompleteTerrainShader.GetRenderPipeline(), sRPVersion));
	}

	private static bool CheckIfShaderInstallRequired(string requiredDirectoryName)
	{
		string cTSDirectory = CompleteTerrainShader.GetCTSDirectory();
		if (cTSDirectory == null || cTSDirectory == "")
		{
			return false;
		}
		DirectoryInfo[] directories = new DirectoryInfo(cTSDirectory + "Shaders").GetDirectories();
		bool result = true;
		DirectoryInfo[] array = directories;
		foreach (DirectoryInfo directoryInfo in array)
		{
			if (requiredDirectoryName == directoryInfo.Name)
			{
				result = false;
				break;
			}
		}
		return result;
	}
}
