using System.Collections.Generic;
using SweetPotato;

namespace Com.TheFallenGames.OSA.Demos.Hierarchy;

public class TuJianItemModel : IHierarchyNodeModel
{
	public TuJianPrototype TuJianPrototype;

	public TuJianTreeViewsHolder VH;

	public IHierarchyNodeModel Parent { get; set; }

	public IHierarchyNodeModel[] Children { get; set; }

	public int Depth { get; set; }

	public string Title { get; set; }

	public bool Expanded { get; set; }

	public bool IsDirectory()
	{
		return Children != null;
	}

	public bool IsRoot()
	{
		return Depth == 1;
	}

	public bool IsSubRoot()
	{
		if (Children != null)
		{
			return !IsRoot();
		}
		return false;
	}

	public List<IHierarchyNodeModel> GetFlattenedHierarchyAndExpandAll()
	{
		List<IHierarchyNodeModel> list = new List<IHierarchyNodeModel>();
		for (int i = 0; i < Children.Length; i++)
		{
			IHierarchyNodeModel hierarchyNodeModel = Children[i];
			list.Add(hierarchyNodeModel);
			hierarchyNodeModel.Expanded = true;
			if (hierarchyNodeModel.IsDirectory())
			{
				list.AddRange((hierarchyNodeModel as TuJianItemModel).GetFlattenedHierarchyAndExpandAll());
			}
		}
		return list;
	}
}
