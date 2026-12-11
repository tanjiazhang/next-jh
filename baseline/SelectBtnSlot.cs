using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class SelectBtnSlot : UIItemSlot
{
	public TextMeshProUGUI content;

	private LivingSelectBtnData data;

	public LivingSelectBtnData Data => data;

	protected override void Awake()
	{
		base.Awake();
		GetComponent<Button>().onClick.AddListener(OnBtnClick);
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<LivingSelectBtnData>();
		if (data != null)
		{
			if (data.SubType == Singleton<LivingSystem>.Instance.GetFirstEquipType())
			{
				OnBtnClick();
			}
			content.SetLocalText(data.Name);
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	private void OnBtnClick()
	{
		OnClickItem();
		base.IsSelected = true;
		Singleton<EventManager>.Instance.DispatchEvent(EventName.OnLivingSelectBtnClicked, data.SubType);
	}
}
