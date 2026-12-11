using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FabricationResultItemSlot : VirtualSlot
{
	[SerializeField]
	private FabricationResult resultPanel;

	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private GameObject failGO;

	private Item data;

	private bool suc;

	protected override void OnRefresh()
	{
		data = GetItemData<Item>();
		suc = resultPanel.GetResult(data);
		iconBGImg.sprite = data.IconBGNotEquip_NOS();
		iconImg.sprite = data.Icon_NOS();
		nameText.SetLocalText(data.NameDes_NOS);
		failGO.SetActivate(!suc);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (suc)
		{
			CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		if (!AppGame.Instance.m_MobileTest && suc)
		{
			CommonTipView.Instance.ShowItemDetailOnHover(null, Vector2.zero);
		}
	}
}
