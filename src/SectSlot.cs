using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SectSlot : UIItemSlot
{
	public Image icon;

	public TextMeshProUGUI nameText;

	public MainPanel mainPanel;

	public PVE_Data data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<PVE_Data>();
		icon.sprite = Tools.GetIconSprite(IconType.IT_PVE, $"{data.id}");
		nameText.SetLocalText(Stringlang.GetStr(data.placeName));
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMouseClick;
	}

	private void OnMouseClick(PointerEventData data1)
	{
		OnClickItem();
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		mainPanel.RefreshSectInfo(data);
		Singleton<HuaShanLunJianManager>.Instance.selectedSect = data;
	}
}
