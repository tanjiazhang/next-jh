using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EffectItemSlotNew : UIItemSlot
{
	public EffectItemData itemData;

	public Text effectName;

	public Image effectImageBg;

	public Image effectImageIcon;

	public Transform equiped;

	public Text effectDetailDesc;

	public GameObject parent;

	private static int m_curSelectEffectId;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<EffectItemData>();
		if (itemData != null)
		{
			if (equiped != null)
			{
				equiped.gameObject.SetActive(!itemData.isOnlyShowBg);
			}
			if (effectImageBg != null)
			{
				effectImageBg.gameObject.SetActive(!itemData.isOnlyShowBg);
			}
			if (effectImageIcon != null)
			{
				effectImageIcon.gameObject.SetActive(!itemData.isOnlyShowBg);
				_ = itemData.isOnlyShowBg;
			}
			if (effectDetailDesc != null)
			{
				effectDetailDesc.text = $"<color=#E1CAAB>{LocalString.effecttip}</color>";
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		if (!itemData.isBeiXuan)
		{
			m_curSelectEffectId = itemData.effectId;
			if (effectDetailDesc != null && itemData.isOnlyShowBg)
			{
				effectDetailDesc.text = $"<color=#E1CAAB>{LocalString.effecttip}</color>";
			}
		}
		base.OnSelected();
	}
}
