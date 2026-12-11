using TMPro;
using UnityEngine;

namespace SweetPotato.JingMai;

public class WuZangInfoAttriItem : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Value;

	public void InitItem(AttriType type, int value)
	{
		base.gameObject.SetActive(value: true);
		txt_Name.SetLocalText(LocalStringArray.m_AttrName[(int)type] + ":");
		txt_Value.SetLocalText("+" + value);
	}
}
