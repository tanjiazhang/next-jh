using UnityEngine;
using UnityEngine.UI;

public class UILineMatching : MonoBehaviour
{
	private Image line;

	private Vector2 startPoint;

	private Vector2 endPoint;

	public float scaleSize;

	public void SetStartPoint(Vector2 newPoint)
	{
		startPoint = newPoint;
	}

	public void SetEndPoint(Vector2 newPoint)
	{
		endPoint = newPoint;
	}

	public void Reset()
	{
		if (line == null)
		{
			line = GetComponent<Image>();
			GetScaleSize();
		}
		line.transform.Rotate(0f, 0f, GetAngle() + 90f);
		line.transform.localRotation = Quaternion.AngleAxis(0f - GetAngle() - 90f, Vector3.forward);
		float b = Vector2.Distance(endPoint, startPoint);
		line.rectTransform.sizeDelta = new Vector2(Mathf.Max(1f * scaleSize, b), line.rectTransform.sizeDelta.y);
		line.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPoint, endPoint, 0.5f);
	}

	public float GetAngle()
	{
		Vector2 vector = endPoint - startPoint;
		return Vector2.SignedAngle(new Vector2(vector.x, vector.y), Vector2.down);
	}

	public void GetScaleSize()
	{
		if ((float)Screen.width / 2560f > (float)Screen.height / 1440f)
		{
			scaleSize = (float)Screen.height / 1440f;
		}
		else
		{
			scaleSize = (float)Screen.width / 2560f;
		}
	}
}
