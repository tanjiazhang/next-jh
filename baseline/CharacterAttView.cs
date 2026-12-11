using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class CharacterAttView : MonoBehaviour
{
	public Text[] m_Value;

	public void OnRefreshValue(Dictionary<AttriType, int> dic)
	{
		int num = 0;
		foreach (KeyValuePair<AttriType, int> item in dic)
		{
			if ((int)item.Key < LocalStringArray.m_AttrName.Length)
			{
				m_Value[num].text = LocalStringArray.m_AttrName[(int)item.Key] + " " + item.Value.ToString("0");
			}
			num++;
		}
	}
}
