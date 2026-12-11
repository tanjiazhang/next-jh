using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public class WashIntensifyCostSlotUI : UIItemSlot
{
	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[SerializeField]
	private Sprite sp_Money;

	[SerializeField]
	private WashIntensifyView view;

	[SerializeField]
	private TextMeshProUGUI txtName;

	private LivingElementData data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<LivingElementData>();
		if (data == null)
		{
			return;
		}
		Sprite icon = sp_Money;
		Item item = null;
		if (data.ID > 0)
		{
			item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(data.ID);
			icon = ItemPrototype.GetIcon(data.ID);
		}
		img_Icon.sprite = icon;
		int num = ((data.ID < 0) ? WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) : ((item != null) ? item.Amount_NOS : 0));
		string text = ((num >= data.Count) ? $"{num}/{data.Count}" : $"<color={NormalColor.CaiLiaoBuZu}>{num}</color>/{data.Count}");
		txtName.SetLocalText((data.ID < 0) ? LocalString.coin4 : (ItemPrototype.GetNameStr(data.ID) + "："));
		if (data.ID > 0 && item != null)
		{
			PointerInOutClickComponnet orAddComponent = txtName.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				WashIntensifyView.Instance.ShowCostItemInfo(item);
			};
			orAddComponent.On_MouseOut = delegate
			{
				WashIntensifyView.Instance.ShowCostItemInfo(null);
			};
		}
		txt_Des.SetLocalText(text);
		view.CheckCost(num >= data.Count);
		LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.GetComponent<RectTransform>());
	}
}
