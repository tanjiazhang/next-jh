using System;
using System.Collections.Generic;
using Com.TheFallenGames.OSA.CustomParams;
using UnityEngine;

namespace Com.TheFallenGames.OSA.Demos.Hierarchy;

[Serializable]
public class TuJianViewParams : BaseParamsWithPrefab, IHierarchyParams
{
	[Range(0f, 10f)]
	public int maxHierarchyDepth;

	public bool animatedFoldOut = true;

	public IHierarchyNodeModel HierarchyRootNode { get; set; }

	public List<IHierarchyNodeModel> FlattenedVisibleHierarchy { get; set; }
}
