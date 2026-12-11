using UnityEngine;

public class DropdownArrow : MonoBehaviour
{
	public RectTransform arrow;

	private void Start()
	{
		if (base.name == "Dropdown List")
		{
			arrow.eulerAngles = new Vector3(0f, 0f, 180f);
		}
	}

	private void OnDestroy()
	{
		if (base.name == "Dropdown List")
		{
			arrow.eulerAngles = Vector3.zero;
		}
	}
}
