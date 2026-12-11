using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementScroll : MonoBehaviour
{
	public CanvasScaler m_CanvasScaler;

	public List<AchievementScollItem> itemList;

	public float waitTime = 0.5f;

	public float curTime;

	public bool mouseClicked;

	public Vector3 mousePos;

	public float d;

	public float firstPosition;

	public float lastPosition;

	public int lastindex = 5;

	public bool begin;

	public float height = 130f;

	public float scalex;
}
