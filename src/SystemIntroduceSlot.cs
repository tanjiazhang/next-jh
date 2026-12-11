using SweetPotato;
using TMPro;
using UnityEngine;

public class SystemIntroduceSlot : UIItemSlot
{
	private SystemIntroduceData data;

	[SerializeField]
	private TextMeshProUGUI txt_content;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<SystemIntroduceData>();
		if (data != null)
		{
			txt_content.SetLocalText(Stringlang.GetStr(SystemIntroduce.GetInfo(data.id).typedes));
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (data != null)
		{
			SystemIntroduceView.Instance?.UpdateDescrition(data);
		}
	}
}
