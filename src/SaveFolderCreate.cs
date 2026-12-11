using System.IO;
using UnityEngine;

public class SaveFolderCreate : MonoBehaviour
{
	public string newFolderPath;

	public string newFolderName;

	private void Start()
	{
		newFolderPath = Path.Combine(Application.dataPath, "SaveData");
		if (!Directory.Exists(newFolderPath))
		{
			Directory.CreateDirectory(newFolderPath);
		}
	}
}
