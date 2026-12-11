using TMPro;
using UnityEngine;

public class ShiLiTeSeItem : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Count;

	public void InitItem(string name, int count)
	{
		txt_Name.SetLocalText(name);
		txt_Count.SetLocalText("x" + count);
		base.gameObject.SetActive(value: true);
	}
}
