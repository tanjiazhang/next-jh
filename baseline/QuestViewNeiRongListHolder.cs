using Com.TheFallenGames.OSA.Core;
using UnityEngine;
using UnityEngine.UI;

public class QuestViewNeiRongListHolder : BaseItemViewsHolder
{
	public QuestViewNeiRongItem _questViewNeiRongItem;

	public ContentSizeFitter _ContentSizeFitter;

	public RectTransform _NeiRongText;

	public LayoutGroup _LayoutGroup;

	public int _left;

	public override void CollectViews()
	{
		base.CollectViews();
		_questViewNeiRongItem = root.GetComponent<QuestViewNeiRongItem>();
		_ContentSizeFitter = root.GetComponent<ContentSizeFitter>();
		_NeiRongText = _questViewNeiRongItem.m_NeiRongText.GetComponent<RectTransform>();
		_LayoutGroup = root.GetComponent<LayoutGroup>();
		_left = _LayoutGroup.padding.left;
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		_ContentSizeFitter.enabled = true;
	}

	public override void UnmarkForRebuild()
	{
		_ContentSizeFitter.enabled = false;
		base.UnmarkForRebuild();
	}
}
