using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class PresentListAdapterHolder : UIItemSlotHolder
{
	public PresentListAdapter m_Adapter;

	public PresentListAdapterModle m_Model;

	public Image select;

	public Image iconBGImg;

	public Image iconImg;

	public Image weaponTypeImg;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI learnText;

	public TextMeshProUGUI priceText;

	public TextMeshProUGUI amountText;

	public Button btn;

	public Image img_Money;

	public Slider slider;

	public Image ConditionImg;

	public TextMeshProUGUI conditionText;

	public PresentItemSlot slotData => views.parent.GetComponent<PresentItemSlot>();

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = root.FindChildGameObjectRecursively("Image_Select");
		if (selectImage != null)
		{
			selectImage.SetActive(value: false);
		}
		slotData.btn_Select.onClick.AddListener(OnClickItem);
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		slotData.OnClickItem();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as PresentListAdapterModle;
		m_Model.data = (modle as PresentListAdapterModle).data;
		if (m_Model.data != null)
		{
			slotData.OnReset(m_Model.data);
		}
	}
}
