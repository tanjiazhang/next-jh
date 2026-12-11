using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using UnityEngine;
using UnityEngine.UI;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MyCellGroupViewsHolder : CellGroupViewsHolder<MainViewQuestListItemViewsHolder>
{
	public ContentSizeFitter contentSizeFitterComponent;

	public HorizontalLayoutGroup horizontalLayoutGroup;

	public override void CollectViews()
	{
		base.CollectViews();
		horizontalLayoutGroup = root.gameObject.GetComponent<HorizontalLayoutGroup>();
		horizontalLayoutGroup.childAlignment = TextAnchor.UpperLeft;
		contentSizeFitterComponent = root.gameObject.AddComponent<ContentSizeFitter>();
		contentSizeFitterComponent.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		contentSizeFitterComponent.enabled = true;
	}
}
