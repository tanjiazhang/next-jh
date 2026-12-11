using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using UnityEngine.UI;

public class MyCellGroupViewsHolder : CellGroupViewsHolder<QuestViewWTXSListAdapterHolder>
{
	public ContentSizeFitter contentSizeFitterComponent;

	public HorizontalOrVerticalLayoutGroup LayoutGroup;

	public override void CollectViews()
	{
		base.CollectViews();
		contentSizeFitterComponent = root.gameObject.AddComponent<ContentSizeFitter>();
		contentSizeFitterComponent.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		contentSizeFitterComponent.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		LayoutGroup = root.gameObject.GetComponent<HorizontalOrVerticalLayoutGroup>();
		LayoutGroup.childControlHeight = false;
		LayoutGroup.childControlWidth = false;
		contentSizeFitterComponent.enabled = false;
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (contentSizeFitterComponent != null)
		{
			contentSizeFitterComponent.enabled = true;
		}
	}

	public override void UnmarkForRebuild()
	{
		if (contentSizeFitterComponent != null)
		{
			contentSizeFitterComponent.enabled = false;
		}
		base.UnmarkForRebuild();
	}
}
