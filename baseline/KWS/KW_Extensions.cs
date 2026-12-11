using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using UnityEngine;

namespace KWS;

public static class KW_Extensions
{
	public enum AsyncInitializingStatusEnum
	{
		NonInitialized,
		StartedInitialize,
		Initialized,
		Failed,
		BakingStarted
	}

	[Flags]
	public enum WaterLogMessageType
	{
		Info = 1,
		Release = 2,
		Initialize = 3,
		InitializeRT = 4,
		Error = 5
	}

	private static float prevRealTime;

	private static float lastDeltaTime;

	private static int renderdFrames;

	private static bool _isEditorTimeUpdated;

	private static WaterLogMessageType _debugFlags = WaterLogMessageType.Info;

	public static Vector3 GetRelativeToCameraAreaPos(Camera cam, float areaSize, float waterLevel)
	{
		Vector3 position = cam.transform.position;
		Vector3 normalized = (cam.ViewportToWorldPoint(new Vector3(0.5f, 0f, cam.nearClipPlane)) - position).normalized;
		float t = Vector3.Dot(normalized, Vector3.right) / 2f + 0.5f;
		float t2 = Vector3.Dot(normalized, Vector3.forward) / 2f + 0.5f;
		float num = Mathf.Lerp(0f - areaSize, areaSize, t) * 0.5f;
		float num2 = Mathf.Lerp(0f - areaSize, areaSize, t2) * 0.5f;
		return new Vector3(position.x + num, waterLevel, position.z + num2);
	}

	public static void SafeDestroy(params UnityEngine.Object[] components)
	{
		UnityEngine.Object[] array;
		if (!Application.isPlaying)
		{
			array = components;
			foreach (UnityEngine.Object obj in array)
			{
				if (obj != null)
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
			return;
		}
		array = components;
		foreach (UnityEngine.Object obj2 in array)
		{
			if (obj2 != null)
			{
				UnityEngine.Object.Destroy(obj2);
			}
		}
	}

	public static float TotalTime()
	{
		if (!Application.isPlaying)
		{
			return Time.realtimeSinceStartup;
		}
		return Time.time;
	}

	public static float DeltaTime()
	{
		if (Application.isPlaying)
		{
			return Time.deltaTime;
		}
		return Mathf.Max(0.0001f, lastDeltaTime);
	}

	public static void UpdateEditorDeltaTime()
	{
		if (!Application.isPlaying && !_isEditorTimeUpdated)
		{
			_isEditorTimeUpdated = true;
			lastDeltaTime = Time.realtimeSinceStartup - prevRealTime;
			prevRealTime = Time.realtimeSinceStartup;
		}
	}

	public static void SetEditorDeltaTime()
	{
		_isEditorTimeUpdated = false;
	}

	public static string GetPathToStreamingAssetsFolder()
	{
		string text = Path.Combine(Application.streamingAssetsPath, "WaterSystemData");
		if (Directory.Exists(text))
		{
			return text;
		}
		string[] directories = Directory.GetDirectories(Application.dataPath, "WaterSystemData", SearchOption.AllDirectories);
		if (directories.Length != 0 && Directory.Exists(directories[0]))
		{
			return directories[0];
		}
		Debug.LogError("Can't find 'Assets/StreamingAssets/WaterSystemData' data folder");
		return string.Empty;
	}

	public static void SerializeToFile(string pathToFileWithoutExtenstion, object data)
	{
		string directoryName = Path.GetDirectoryName(pathToFileWithoutExtenstion);
		if (directoryName == null || data == null)
		{
			Debug.LogError("Can't find directory: " + pathToFileWithoutExtenstion);
			return;
		}
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string contents = JsonUtility.ToJson(data, prettyPrint: true);
		File.WriteAllText(pathToFileWithoutExtenstion + ".txt", contents);
	}

	public static async Task<T> DeserializeFromFile<T>(string pathToFileWithoutExtenstion)
	{
		try
		{
			string path = pathToFileWithoutExtenstion + ".txt";
			if (!Directory.Exists(Path.GetDirectoryName(pathToFileWithoutExtenstion)) || !File.Exists(path))
			{
				return default(T);
			}
			using StreamReader reader = File.OpenText(path);
			return JsonUtility.FromJson<T>(await reader.ReadToEndAsync());
		}
		catch (Exception ex)
		{
			Debug.Log("Error Deserialize From File " + Path.GetFileName(pathToFileWithoutExtenstion) + Environment.NewLine + ex.Message);
			return default(T);
		}
	}

	public static byte[] Combine(byte[] first, byte[] second)
	{
		byte[] array = new byte[first.Length + second.Length];
		Buffer.BlockCopy(first, 0, array, 0, first.Length);
		Buffer.BlockCopy(second, 0, array, first.Length, second.Length);
		return array;
	}

	public static async Task<Texture2D> ReadTextureFromFileAsync(string pathToFileWithoutExtension, bool linear = true, FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Repeat)
	{
		if (!File.Exists(pathToFileWithoutExtension + ".gz"))
		{
			Debug.LogError("Can't find the file: " + pathToFileWithoutExtension);
			return null;
		}
		try
		{
			Texture2D texture2D;
			using (FileStream fileStream = File.Open(pathToFileWithoutExtension + ".gz", FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
			{
				using (GZipStream gzip = new GZipStream(fileStream, CompressionMode.Decompress))
				{
					using MemoryStream stream = new MemoryStream();
					await gzip.CopyToAsync(stream);
					byte[] rawTextureDataWithInfo = new byte[stream.Length];
					stream.Seek(0L, SeekOrigin.Begin);
					await stream.ReadAsync(rawTextureDataWithInfo, 0, rawTextureDataWithInfo.Length);
					TextureFormat textureFormat = (TextureFormat)BitConverter.ToInt32(rawTextureDataWithInfo, 0);
					int width = BitConverter.ToInt32(rawTextureDataWithInfo, 4);
					int height = BitConverter.ToInt32(rawTextureDataWithInfo, 8);
					byte[] array = new byte[rawTextureDataWithInfo.Length - 12];
					Array.Copy(rawTextureDataWithInfo, 12, array, 0, array.Length);
					texture2D = new Texture2D(width, height, textureFormat, mipChain: false, linear: true);
					texture2D.filterMode = filterMode;
					texture2D.wrapMode = wrapMode;
					texture2D.LoadRawTextureData(array);
					texture2D.Apply();
					stream.Close();
					gzip.Close();
				}
				fileStream.Close();
			}
			return texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("ReadTextureFromFileAsync error: " + ex.Message);
			return null;
		}
	}

	public static void SaveTextureToFile(this Texture2D tex, string pathToFileWithoutExtension)
	{
		string directoryName = Path.GetDirectoryName(pathToFileWithoutExtension);
		if (directoryName == null)
		{
			Debug.LogError("Can't find directory: " + pathToFileWithoutExtension);
			return;
		}
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string path = pathToFileWithoutExtension + ".gz";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Delete);
			int width = tex.width;
			int height = tex.height;
			byte[] rawTextureData = tex.GetRawTextureData();
			List<byte> list = new List<byte>();
			list.AddRange(BitConverter.GetBytes((uint)tex.format));
			list.AddRange(BitConverter.GetBytes(width));
			list.AddRange(BitConverter.GetBytes(height));
			rawTextureData = Combine(list.ToArray(), rawTextureData);
			using (GZipStream gZipStream = new GZipStream(fileStream, CompressionMode.Compress))
			{
				gZipStream.Write(rawTextureData, 0, rawTextureData.Length);
				gZipStream.Close();
			}
			fileStream.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("SaveTextureToFile error: " + ex.Message);
		}
	}

	public static void SaveRenderTextureToFile(this RenderTexture rt, string pathToFileWithoutExtension, TextureFormat targetFormat)
	{
	}

	public static void WaterLog(this object sender, string message, WaterLogMessageType logType = WaterLogMessageType.Info)
	{
	}

	public static void WaterLog(this object sender, params RenderTexture[] renderTextures)
	{
	}

	public static void WaterLog(this object sender, params KWS_RTHandle[] renderTextures)
	{
	}
}
