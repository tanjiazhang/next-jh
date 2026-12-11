using SweetPotato;
using TMPro;
using UnityEngine;

public class ExpTimeSlotUI : MonoBehaviour
{
	[HideInInspector]
	private int day;

	private ExperienceElementData data;

	public ExperienceMapNew m_View;

	public TextMeshProUGUI dayText;

	public GameObject line;

	public Transform linePos;

	public RectTransform m_rect;

	public Transform m_root;

	public ExperienceElementData Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
			Day = data.day;
			line.SetActive(value: false);
			line.transform.localRotation = Quaternion.Euler(0f, 0f, -20 * m_View.sign);
		}
	}

	public int Day
	{
		get
		{
			return day;
		}
		set
		{
			day = value;
			dayText.SetLocalText(Tools.NumberToChinese(day) + " " + LocalString.day2);
		}
	}
}
