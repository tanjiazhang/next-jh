using SweetPotato;

public class TuJianListItemModel
{
	public TuJianPrototype TuJianPrototype;

	public TuJianListItemViewsHolder VH;

	public TuJianListItemModel Parent { get; set; }

	public TuJianListItemModel[] Children { get; set; }

	public int Depth { get; set; }

	public string Title { get; set; }

	public bool Expanded { get; set; }
}
