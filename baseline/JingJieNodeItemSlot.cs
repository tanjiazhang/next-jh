using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class JingJieNodeItemSlot : UIItemSlot
{
	public JingJieNodeInfo nodeInfo;

	public Image icon;

	public GameObject gbBg;

	public GameObject gbBgHui;

	public Image line;

	public GameObject gbActive;

	protected override void OnReset()
	{
		base.OnReset();
		nodeInfo = GetItemData<JingJieNodeInfo>();
		if (nodeInfo != null)
		{
			base.gameObject.transform.localPosition = nodeInfo.pos;
			base.gameObject.name = nIndex + "_" + nodeInfo.nodeId + "_" + nodeInfo.nodeGroupId;
			base.gameObject.SetActive(value: true);
			SetItemIcon(nodeInfo.nodeGroupId);
		}
	}

	private void SetItemIcon(int groupId)
	{
		JingJie_node_pos infoById = JingJie_node_pos.GetInfoById(groupId);
		if (infoById != null)
		{
			gbBg.transform.localScale = new Vector3((float)infoById.scale / 10000f, (float)infoById.scale / 10000f, 1f);
			nodeInfo.nodeId = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNodeId(nodeInfo.nodeGroupId);
			WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeCanShow(nodeInfo.nodeId);
			bool flag = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(nodeInfo.nodeId);
			gbActive.SetActive(flag);
			gbBgHui.SetActive(!flag);
			if (flag)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_JING_JIE, groupId + "_1");
			}
			else
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_JING_JIE, groupId + "_1_hui");
			}
			icon.SetNativeSize();
			if (Tools.IsStrAvailable(infoById.strlinepos))
			{
				line.sprite = Tools.GetIconSprite(IconType.IT_JING_JIE, "line_" + groupId);
				line.transform.localPosition = infoById.linepos;
				line.SetNativeSize();
				line.gameObject.SetActive(flag);
			}
			else
			{
				line.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnClickUpLv()
	{
		if (nodeInfo != null)
		{
			Dirty(isRightNow: true);
		}
	}

	protected override void OnSelected()
	{
		if (nodeInfo != null)
		{
			base.OnSelected();
		}
	}
}
