using TMPro;
using UnityEngine;

namespace SweetPotato.JingMai;

public class JingMaiDetailAttriItem : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public Color[] color_Name;

	public TextMeshProUGUI txt_Value;

	public Color[] color_Value;

	public void InitItem(NodeAttriItemData data, bool isActive)
	{
		base.gameObject.SetActive(value: true);
		txt_Name.SetLocalText(LocalStringArray.m_AttrName[(int)data.attriType]);
		txt_Value.SetLocalText("+" + data.value);
		ChangeFontColor(isActive);
	}

	public void ChangeFontColor(bool isActive)
	{
		txt_Name.color = color_Name[isActive ? 1 : 0];
		txt_Value.color = color_Value[isActive ? 1 : 0];
	}
}
