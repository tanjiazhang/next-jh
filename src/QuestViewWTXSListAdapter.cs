using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using SweetPotato;

public class QuestViewWTXSListAdapter : UIItemGridOSA<QuestViewWTXSListAdapterModle, QuestViewWTXSListAdapterHolder>
{
	protected override CellGroupViewsHolder<QuestViewWTXSListAdapterHolder> GetNewCellGroupViewsHolder()
	{
		return new MyCellGroupViewsHolder();
	}
}
