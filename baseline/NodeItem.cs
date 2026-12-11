using SweetPotato;
using TMPro;
using UnityEngine;

public class NodeItem : UIItemSlot
{
	public MijiBookView_mobile mijiBookView;

	public RectTransform nodebg;

	public RectTransform nodeActive;

	public RectTransform nodeLock;

	public TextMeshProUGUI nodeText;

	private MiJiNodeInfo nodeInfo;

	private NpcEntity m_Entity;

	private MiJiGraphMgr m_MiJiGraph;

	protected override void OnReset()
	{
		base.OnReset();
		nodeInfo = GetItemData<MiJiNodeInfo>();
		if (LearnViewNew.Instance.isShowNpc)
		{
			m_Entity = LearnViewNew.Instance.npcEntity;
			m_MiJiGraph = LearnViewNew.Instance.npcEntity.m_MiJiMgr.m_graphMgr;
		}
		else
		{
			m_Entity = WorldManager.Instance.m_PlayerEntity;
			m_MiJiGraph = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr;
		}
		if (nodeInfo == null)
		{
			return;
		}
		if (nodeInfo.nodeId != 0L)
		{
			if (IsActive(nodeInfo))
			{
				nodeLock.SetActivate(active: false);
				nodeActive.SetActivate(active: true);
				if (ColorUtility.TryParseHtmlString("#e3b55e", out var color))
				{
					nodeText.color = color;
				}
			}
			else
			{
				nodeLock.SetActivate(active: true);
				nodeActive.SetActivate(active: false);
				if (ColorUtility.TryParseHtmlString("#b2a58c", out var color2))
				{
					nodeText.color = color2;
				}
			}
		}
		else
		{
			nodeLock.SetActivate(active: true);
			nodeActive.SetActivate(active: false);
			if (ColorUtility.TryParseHtmlString("#b2a58c", out var color3))
			{
				nodeText.color = color3;
			}
		}
	}

	private bool IsActive(MiJiNodeInfo nodeInfo)
	{
		return m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeInfo.nodeId);
	}
}
