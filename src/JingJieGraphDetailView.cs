using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class JingJieGraphDetailView : MonoBehaviour
{
	protected JingJieNodeItemSlot m_selectedNode;

	public JingJieGraphView m_JingJieGraphView;

	public bool bShow;

	public bool isNodeActive;

	public bool bUp;

	protected bool mbOpen;

	public virtual void OnOpen(UIItemSlot selectedNode)
	{
		m_selectedNode = null;
		if (!(m_JingJieGraphView == null) && !(selectedNode == null))
		{
			JingJieNodeItemSlot component = selectedNode.GetComponent<JingJieNodeItemSlot>();
			if (!(component == null) && component.nodeInfo != null)
			{
				m_selectedNode = component;
				bShow = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeCanShow(m_selectedNode.nodeInfo.nodeId);
				isNodeActive = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(m_selectedNode.nodeInfo.nodeId);
				bool bForceUpdate = false;
				bUp = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.UpGradeNode(m_selectedNode.nodeInfo.nodeGroupId, bCheck: true, bForceUpdate);
				base.gameObject.SetActive(value: true);
				ShowDetail();
			}
		}
	}

	public virtual void OnClose()
	{
		base.gameObject.SetActive(value: false);
		m_selectedNode = null;
		mbOpen = false;
	}

	public virtual void ShowDetail()
	{
	}

	protected virtual void ShowSameText(Text[] _textArray, int _spellid)
	{
	}

	protected virtual bool ShowCurLevelDetail()
	{
		return true;
	}

	protected virtual bool ShowNextLevelDetail()
	{
		return true;
	}

	private bool RefreshUnlockCondition()
	{
		return false;
	}

	private void ShowUpDes()
	{
	}

	private bool RefreshUpCondition()
	{
		return false;
	}
}
