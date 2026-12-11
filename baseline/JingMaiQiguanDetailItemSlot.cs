using SweetPotato;
using UnityEngine;

public class JingMaiQiguanDetailItemSlot : UIItemSlot
{
	public JingmaiGraphQiguanView m_JingmaiGraphQiguanView;

	public JingMaiGraphView m_JingMaiGraphView;

	public JingMaiQiguanDetailItemData itemData;

	public GameObject gbUnActive;

	public GameObject gbActive;

	public GameObject gbEquip;

	public GameObject gbActiveBg;

	private new void Awake()
	{
		gbUnActive.SetActive(value: false);
		gbActive.SetActive(value: false);
		gbEquip.SetActive(value: false);
		gbActiveBg.transform.localEulerAngles = Vector3.zero;
		mSelectSprite.gameObject.SetActive(value: false);
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiQiguanDetailItemData>();
		if (itemData != null)
		{
			bool flag = m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsNodeActive(itemData.nodeId);
			gbUnActive.gameObject.SetActive(!flag);
			gbActive.gameObject.SetActive(flag);
			gbEquip.SetActive(value: false);
			if (flag)
			{
				bool active = m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsWuZangNodeEquiped(itemData.nodeId);
				gbEquip.SetActive(active);
			}
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		AudioController.PlayBtn("system_jingmaidian");
		if (m_JingMaiGraphView != null)
		{
			bool flag = true;
			if (mItemGrid.LastSelectItem != this)
			{
				m_JingMaiGraphView.CloseAllSmallUI();
			}
			else if (flag)
			{
				if (!m_JingMaiGraphView.m_JingmaiGraphWuZangView.mbEquipState)
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			m_JingMaiGraphView.m_JingmaiGraphDetailView.OnOpen(this);
			m_JingMaiGraphView.m_JingmaiGraphWuZangView.m_selectedNodeDetail = this;
		}
		if (!m_JingmaiGraphQiguanView.mbEquipState)
		{
			return;
		}
		mSelectSprite.gameObject.SetActive(value: false);
		if (m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsNodeActive(itemData.nodeId))
		{
			if (m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsWuZangNodeEquiped(itemData.nodeId))
			{
				OnClickUnEquip();
			}
			else
			{
				OnClickEquip();
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	private bool IsZhenLiValueEnough(int nodeId)
	{
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		if (infoById == null)
		{
			return false;
		}
		int editZhenLiValue = m_JingmaiGraphQiguanView.targetNpcEntity.m_GuanTongManager.GetEditZhenLiValue();
		if (infoById.costzhenli > editZhenLiValue)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nozhenqi);
			return false;
		}
		return true;
	}

	private void OnClickEquip()
	{
		if (IsZhenLiValueEnough(itemData.nodeId))
		{
			m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.EquipWuZangNode(itemData.nodeId);
			if (m_JingmaiGraphQiguanView != null)
			{
				m_JingmaiGraphQiguanView.Refresh();
			}
			Dirty(isRightNow: true);
		}
	}

	private void OnClickUnEquip()
	{
		m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.UnEquipWuZangNode(itemData.nodeId);
		if (m_JingmaiGraphQiguanView != null)
		{
			m_JingmaiGraphQiguanView.Refresh();
		}
		Dirty(isRightNow: true);
	}

	private new void Update()
	{
		if (m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsNodeActive(itemData.nodeId) && m_JingmaiGraphQiguanView.targetJingMaiGraphMgr.IsWuZangNodeEquiped(itemData.nodeId))
		{
			gbActiveBg.transform.localEulerAngles += new Vector3(0f, 0f, (0f - Time.unscaledDeltaTime) * 6f);
		}
	}
}
