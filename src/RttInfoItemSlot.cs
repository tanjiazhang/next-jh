using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class RttInfoItemSlot : UIItemSlot
{
	public RttAllView rttAllView;

	public RawImage rttImage;

	public RttInfoItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<RttInfoItemData>();
		if (rttImage != null && rttAllView != null)
		{
			StartCoroutine(DrawImageRoutine());
		}
	}

	private IEnumerator DrawImageRoutine()
	{
		itemData = GetItemData<RttInfoItemData>();
		yield return new WaitForSecondsRealtime((float)nIndex * 1f);
		RTTManager.Instance.DrawImage(rttAllView, rttImage, itemData.modelpath, nIndex);
	}
}
