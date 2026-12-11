using SweetPotato;
using TMPro;
using UnityEngine;

public class RelationLineNew : MonoBehaviour
{
	private Transform initPos;

	private Transform connectPos;

	private RectTransform tagTrans;

	private TextMeshProUGUI tagText;

	public RectTransform rect => tagTrans;

	public string Tag { get; set; } = string.Empty;

	private void Awake()
	{
		initPos = base.transform.FindChildGameObjectRecursively("InitPoint").transform;
		connectPos = base.transform.FindChildGameObjectRecursively("ConnectPoint").transform;
		tagTrans = base.transform.FindChildGameObjectRecursively("ImageTag").transform as RectTransform;
		tagText = tagTrans.GetComponentInChildren<TextMeshProUGUI>();
	}

	public void OnInit(DirectionType direction, string tag)
	{
		Tag = tag;
		tagText.SetLocalText(tag);
		float num = 0f;
		switch (direction)
		{
		case DirectionType.Down:
			num = 180f;
			break;
		case DirectionType.Left:
			num = 90f;
			break;
		case DirectionType.Right:
			num = -90f;
			break;
		}
		base.transform.localRotation = Quaternion.Euler(0f, 0f, num);
		tagTrans.localRotation = Quaternion.Euler(0f, 0f, 0f - num);
	}

	public Vector3 GetInitPos(RectTransform targetRect)
	{
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(null, initPos.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRect, vector, null, out var localPoint))
		{
			vector = localPoint;
		}
		return vector;
	}

	public Vector3 GetConnectPos(RectTransform targetRect)
	{
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(null, connectPos.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRect, vector, null, out var localPoint))
		{
			vector = localPoint;
		}
		return vector;
	}
}
