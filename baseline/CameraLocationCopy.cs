using UnityEngine;

public class CameraLocationCopy : MonoBehaviour
{
	public string LocationInfo;

	private float xIndex;

	private float yIndex;

	private float zIndex;

	private float o1Index;

	private float o2Index;

	private float o3Index;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.BackQuote))
		{
			xIndex = CameraControllerNew.Instance.transform.position.x;
			yIndex = CameraControllerNew.Instance.transform.position.y;
			zIndex = CameraControllerNew.Instance.transform.position.z;
			o1Index = CameraControllerNew.Instance.transform.eulerAngles.x;
			o2Index = CameraControllerNew.Instance.transform.eulerAngles.y;
			o3Index = CameraControllerNew.Instance.transform.eulerAngles.z;
			LocationInfo = xIndex + "," + yIndex + "," + zIndex + "," + o1Index + "," + o2Index + "," + o3Index.ToString("F4");
			CopyTextToClipboard(LocationInfo);
		}
	}

	public void CopyTextToClipboard(string text)
	{
		GUIUtility.systemCopyBuffer = text;
		if (Debuger.EnableLog)
		{
			Debuger.Log("Text copied to clipboard: " + text);
		}
	}
}
