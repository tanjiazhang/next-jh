using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class RelationAdapterModle : UIItemData
{
	public int npcid;

	public RELATION_TYPE type;

	public long compareGuid;

	public RelationAdapterModle(int _npcid, RELATION_TYPE _type, long _compareGuid)
	{
		npcid = _npcid;
		type = _type;
		compareGuid = _compareGuid;
	}
}
