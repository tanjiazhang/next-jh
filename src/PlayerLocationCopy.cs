using SweetPotato;
using UnityEngine;

public class PlayerLocationCopy : MonoBehaviour
{
	public string LocationInfo;

	private float xIndex;

	private float yIndex;

	private float zIndex;

	private float oIndex;

	private float o1Index;

	private float o2Index;

	private float o3Index;

	private void Update()
	{
		PlayerSpaceFun();
		PlayerDouFun();
		PlayerAndFun();
		CameraDouFun();
		CameraAndFun();
	}

	public void CopyTextToClipboard(string text)
	{
		GUIUtility.systemCopyBuffer = text;
		if (Debuger.EnableLog)
		{
			Debuger.Log("Text copied to clipboard: " + text);
		}
	}

	private string FormatHorizontalData(string[] data)
	{
		return string.Join("\t", data);
	}

	public void PlayerSpaceFun()
	{
		if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			xIndex = PlayerController.Instance.transform.position.x;
			yIndex = PlayerController.Instance.transform.position.y;
			zIndex = PlayerController.Instance.transform.position.z;
			oIndex = PlayerController.Instance.transform.eulerAngles.y;
			string[] data = new string[4]
			{
				xIndex.ToString(),
				yIndex.ToString(),
				zIndex.ToString(),
				oIndex.ToString()
			};
			string text = FormatHorizontalData(data);
			CopyTextToClipboard(text);
		}
	}

	public void PlayerDouFun()
	{
		if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Alpha7))
		{
			xIndex = PlayerController.Instance.transform.position.x;
			yIndex = PlayerController.Instance.transform.position.y;
			zIndex = PlayerController.Instance.transform.position.z;
			oIndex = PlayerController.Instance.transform.eulerAngles.y;
			LocationInfo = xIndex + "," + yIndex + "," + zIndex + "," + oIndex;
			CopyTextToClipboard(LocationInfo);
		}
	}

	public void PlayerAndFun()
	{
		if (Input.GetKeyDown(KeyCode.Alpha8))
		{
			xIndex = PlayerController.Instance.transform.position.x;
			yIndex = PlayerController.Instance.transform.position.y;
			zIndex = PlayerController.Instance.transform.position.z;
			oIndex = PlayerController.Instance.transform.eulerAngles.y;
			LocationInfo = xIndex + "&" + yIndex + "&" + zIndex + "&" + oIndex;
			CopyTextToClipboard(LocationInfo);
		}
	}

	public void CameraDouFun()
	{
		if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			xIndex = CameraControllerNew.Instance.transform.position.x;
			yIndex = CameraControllerNew.Instance.transform.position.y;
			zIndex = CameraControllerNew.Instance.transform.position.z;
			o1Index = CameraControllerNew.Instance.transform.eulerAngles.x;
			o2Index = CameraControllerNew.Instance.transform.eulerAngles.y;
			o3Index = CameraControllerNew.Instance.transform.eulerAngles.z;
			LocationInfo = xIndex + "," + yIndex + "," + zIndex + "," + o1Index + "," + o2Index + "," + o3Index.ToString("F4") + ",55,1";
			CopyTextToClipboard(LocationInfo);
		}
	}

	public void CameraAndFun()
	{
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			xIndex = CameraControllerNew.Instance.transform.position.x;
			yIndex = CameraControllerNew.Instance.transform.position.y;
			zIndex = CameraControllerNew.Instance.transform.position.z;
			o1Index = CameraControllerNew.Instance.transform.eulerAngles.x;
			o2Index = CameraControllerNew.Instance.transform.eulerAngles.y;
			o3Index = CameraControllerNew.Instance.transform.eulerAngles.z;
			LocationInfo = xIndex + "&" + yIndex + "&" + zIndex + "&" + o1Index + "&" + o2Index + "&" + o3Index.ToString("F4") + "&55&1";
			CopyTextToClipboard(LocationInfo);
		}
	}
}
