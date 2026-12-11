using Excalibur;
using SweetPotato;
using UnityEngine.UI;

public class SelectedBtnSlot : UIItemSlot
{
	public Text text;

	private Button btn_This;

	private string content = string.Empty;

	private ExpSelectedBtnData data;

	protected override void Awake()
	{
		base.Awake();
		btn_This = GetComponent<Button>();
		btn_This.onClick.AddListener(OnClickThis);
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ExpSelectedBtnData>();
		if (data != null)
		{
			switch (data.type)
			{
			case 0:
				content = string.Format(LocalString.year2, Tools.NumberToChinese(data.time));
				break;
			case 1:
				content = Tools.NumberToChinese(data.time, first: true, isMonth: true);
				break;
			}
			text.text = content;
		}
	}

	private void OnClickThis()
	{
		if (data.type == 0)
		{
			Singleton<EventManager>.Instance.DispatchEvent(EventName.OnSelectYear, data.time, content);
		}
		else
		{
			Singleton<EventManager>.Instance.DispatchEvent(EventName.OnSelectMonth, data.time, content);
		}
	}
}
