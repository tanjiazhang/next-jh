using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class WuZangNodeItemSlot : UIItemSlot
{
	public Button btn_Item;

	public GameObject go_Inactive;

	public GameObject go_Active;

	public RectTransform rect_Effect;

	public Image img_Select;

	public GameObject go_Equip;

	private JingMaiQiguanDetailItemData m_Data;

	private WuZangPanel m_BasePanel;

	private bool m_IsEquipped;

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		btn_Item.onClick.AddListener(OnClickItem);
		go_Inactive.SetActive(value: false);
		go_Active.SetActive(value: false);
		rect_Effect.localEulerAngles = Vector3.zero;
		img_Select.SetActivate(active: false);
		go_Equip.SetActive(value: false);
		mSelectSprite = img_Select;
	}

	protected override void OnReset()
	{
		if (m_BasePanel == null)
		{
			m_BasePanel = GetComponentInParent<WuZangPanel>();
		}
		base.OnReset();
		JingMaiQiguanDetailItemData itemData = GetItemData<JingMaiQiguanDetailItemData>();
		if (itemData != null)
		{
			if (m_Data != null && m_Data.nodeId == itemData.nodeId)
			{
				Refresh();
				return;
			}
			m_Data = itemData;
			Refresh();
		}
	}

	private void Refresh()
	{
		bool flag = GraphView.IsNodeActive(m_Data.nodeId);
		m_IsEquipped = flag && GraphView.IsWuZangNodeEquiped(m_Data.nodeId);
		go_Inactive.SetActive(!flag);
		go_Active.SetActive(flag);
		go_Equip.SetActive(m_IsEquipped);
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		AudioController.PlayBtn("system_jingmaidian");
		m_BasePanel.OnNodeSelect(m_Data.nodeId);
		Dirty(isRightNow: true);
	}

	private new void Update()
	{
		if (m_IsEquipped)
		{
			rect_Effect.localEulerAngles += new Vector3(0f, 0f, (0f - Time.unscaledDeltaTime) * 6f);
		}
	}
}
