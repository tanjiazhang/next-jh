using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class InputTypeItem : UIItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private UIItemGrid uigrid_This;

	[SerializeField]
	private InputViewNew view;

	private KeyData data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<KeyData>();
		if (data != null)
		{
			txt_Title.SetLocalText(Stringlang.GetStr(data.Config.typeDes));
			List<UIItemData> datas = view.GetDatas(data.Config.type);
			uigrid_This.DataProvider = datas;
		}
	}
}
