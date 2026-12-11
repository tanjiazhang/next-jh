using SweetPotato;
using UnityEngine;

public class JiemiSearchProgressSlot : UIItemSlot
{
	public JiemiSearchProgressItemData itemData;

	public GameObject gbLiang;

	protected override void OnReset()
	{
		base.OnReset();
		gbLiang.SetActive(value: false);
		itemData = GetItemData<JiemiSearchProgressItemData>();
		_ = itemData;
	}

	public void ShowLiang()
	{
		gbLiang.SetActive(value: true);
	}
}
