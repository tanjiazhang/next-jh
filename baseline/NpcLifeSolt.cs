using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcLifeSolt : UIItemSlot
{
	private npclife data;

	public Text des;

	public GameObject desobj;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<npclife>();
		if (data.isdirup)
		{
			desobj.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 200f, 0f);
		}
		else
		{
			desobj.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
		}
		des.text = data.content;
	}

	private new void Update()
	{
	}
}
