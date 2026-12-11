using System;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MsgSlot : UIItemSlot
{
	public TextMeshProUGUI floorText;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI timeText;

	public TextMeshProUGUI descText;

	public RectTransform likeRect;

	public RectTransform dislikeRect;

	public TextMeshProUGUI likeText;

	public TextMeshProUGUI dislikeText;

	protected override void OnReset()
	{
		base.OnReset();
		Refresh();
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	private void Refresh()
	{
		floorText.SetLocalText($"{nIndex + 1}¥");
		nameText.SetLocalText(Singleton<HuaShanLunJianManager>.Instance.account ?? "");
		timeText.SetLocalText(DateTime.UtcNow.ToString());
		descText.SetLocalText("");
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
