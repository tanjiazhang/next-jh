using TMPro;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public class PanelSelectItemViewsHolder : UIItemSlotHolder
{
	private PanelSelectItemModel m_Data;

	private TextMeshProUGUI txt_Name;

	private Image img_Select;

	public override void CollectViews()
	{
		base.CollectViews();
		views.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
		selectImage = img_Select.gameObject;
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		m_Data = model as PanelSelectItemModel;
		if (m_Data != null)
		{
			switch (m_Data.panelType)
			{
			case LivingType.L_WASH:
				txt_Name.SetLocalText(LocalString.huiduan);
				break;
			case LivingType.L_INTENSIFY:
				txt_Name.SetLocalText(LocalString.chuilian);
				break;
			}
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		WashIntensifyView.Instance.SwitchPanel(m_Data.panelType);
	}
}
